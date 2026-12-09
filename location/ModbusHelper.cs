using System;
using System.Net.Sockets;
using NModbus;
using System.Runtime.InteropServices;

namespace location
{
    public class ModbusHelper
    {
        // 1. PLC network communication settings
        private string plcIp = "192.168.1.88";
        private int plcPort = 502;
        private byte unitId = 1;

        // 2. PLC register addresses

        // Control word from PLC to PC
        private ushort controlAddress = 500;

        // Status word from PC to PLC
        private ushort statusAddress = 501;

        // X coordinate from PC to PLC
        private ushort xAddress = 510;

        // Y coordinate from PC to PLC
        private ushort yAddress = 512;

        // 3. Modbus TCP connection objects
        private TcpClient tcpClient;
        private IModbusMaster modbusMaster;

        // 4. Connect to the PLC.
        public bool Connect(out string errorMessage)
        {
            // Reuse the existing connection when available.
            if (tcpClient != null && tcpClient.Connected)
            {
                errorMessage = "PLC 已经连接，无需重复连接！";
                return true;
            }
            try
            {
                // Open the TCP connection.
                tcpClient = new TcpClient();
                tcpClient.Connect(plcIp, plcPort);

                // Create the Modbus client.
                ModbusFactory factory = new ModbusFactory();
                modbusMaster = factory.CreateMaster(tcpClient);

                errorMessage = "PLC 连接成功！";
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "PLC 连接失败：" + ex.Message;

                if (tcpClient != null)
                {
                    tcpClient.Close();
                    tcpClient.Dispose();
                    tcpClient = null;
                }

                modbusMaster = null;

                return false;
            }
        }

        // Read PLC control word -> which position to capture(0: not running, 1: position 1, 2: position 2...)
        public bool TryReadControlWord(out ushort controlValue, out string errorMessage)
        {
            controlValue = 0;

            try
            {
                // Check whether the PLC is already connected
                if (modbusMaster == null || tcpClient == null || !tcpClient.Connected)
                {
                    errorMessage = "PLC 尚未连接！";
                    return false;
                }

                // Read the control word register
                ushort[] registers = modbusMaster.ReadHoldingRegisters(
                    unitId,
                    controlAddress,
                    1
                );

                controlValue = registers[0];

                errorMessage = "读取控制字成功！";
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "读取控制字失败：" + ex.Message;

                // Clean up the invalid PLC connection
                Disconnect();

                return false;
            }
        }

        // Write the PLC control word from the PC.
        public bool WriteControlWord(ushort controlValue, out string errorMessage)
        {
            try
            {
                if (modbusMaster == null || tcpClient == null || !tcpClient.Connected)
                {
                    errorMessage = "PLC 尚未连接！";
                    return false;
                }

                modbusMaster.WriteSingleRegister(
                    unitId,
                    controlAddress,
                    controlValue
                );

                errorMessage = "控制字写入成功！";
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "控制字写入失败：" + ex.Message;
                return false;
            }
        }
        // 6. Write the PLC status word. Zero is idle and positive values mark completed positions.
        public bool WriteStatusWord(ushort statusValue, out string errorMessage)
        {
            try
            {
                // Check whether the PLC is connected.
                if (modbusMaster == null || tcpClient == null || !tcpClient.Connected)
                {
                    errorMessage = "PLC 尚未连接！";
                    return false;
                }

                // Write to the status-word register.
                modbusMaster.WriteSingleRegister(
                    unitId,
                    statusAddress,
                    statusValue
                );

                errorMessage = "状态字写入成功！";
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "状态字写入失败：" + ex.Message;
                return false;
            }
        }

        // 7. Convert a float to two 16-bit registers in ABCD order, high word first.
        private ushort[] FloatToRegisters(float value)
        {
            byte[] bytes = BitConverter.GetBytes(value);

            ushort[] registers = new ushort[2];

            registers[0] = (ushort)((bytes[3] << 8) | bytes[2]);
            registers[1] = (ushort)((bytes[1] << 8) | bytes[0]);

            return registers;
        }
        // 8. Write X and Y coordinates to the PLC
        public bool WriteCoordinates(float x, float y, out string errorMessage)
        {
            try
            {
                if (modbusMaster == null || tcpClient == null || !tcpClient.Connected)
                {
                    errorMessage = "PLC 尚未连接！";
                    return false;
                }

                // Convert the X and Y floats into two registers each
                ushort[] xRegisters = FloatToRegisters(x);
                ushort[] yRegisters = FloatToRegisters(y);

                // Write the X coordinate (510, 511)
                modbusMaster.WriteMultipleRegisters(
                    unitId,
                    xAddress,
                    xRegisters
                );

                // Write the Y coordinate (512, 513)
                modbusMaster.WriteMultipleRegisters(
                    unitId,
                    yAddress,
                    yRegisters
                );

                errorMessage = "X、Y 坐标写入成功！";
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "X、Y 坐标写入失败：" + ex.Message;
                return false;
            }
        }
        // 9. Disconnect from the PLC.
        public void Disconnect()
        {
            if (tcpClient != null)
            {
                tcpClient.Close();
                tcpClient.Dispose();
                tcpClient = null;
            }

            modbusMaster = null;
        }
    }
}
