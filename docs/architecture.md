# Architecture

```mermaid
flowchart LR
    PLC["PLC control word"] --> App["Windows Forms application"]
    Camera["Daheng camera"] --> App
    App --> Detection["HALCON screw detection"]
    Detection --> Calibration["Pixel-to-millimeter transform"]
    Calibration --> Overlay["Operator overlay and coordinates"]
    Calibration --> Result["Modbus coordinates, then completion status"]
    Result --> PLC
```

## Inspection sequence

The app polls the PLC control word. Values 1 through 4 select the inspection position, and 0 puts the system in standby. For an active position, the app captures an image, detects a screw center, and converts pixel coordinates to physical millimeters. Positions 1 and 3 have separate calibration matrices. Positions 2 and 4 reuse the corresponding reference matrix with measured platform offsets.

The app writes X/Y coordinates before signaling completion. Polling avoids overlapping inspection cycles. Reconnection uses the current control word as a new baseline after a communication interruption.

## Equipment configuration

[`Form1.cs`](../location/Form1.cs) contains the calibration points, platform offsets, capture settings, and detection parameters. [`ModbusHelper.cs`](../location/ModbusHelper.cs) contains the PLC endpoint and register mappings. Coordinates are encoded as floating-point values over two 16-bit registers in high-word-first order. Check those settings against the equipment and register map for the test station.
