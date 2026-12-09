# Screwdriving Vision System

A Windows Forms application that finds screws in camera images and reports their physical X/Y coordinates to a programmable logic controller (PLC) over Modbus TCP. It includes an operator interface for inspecting the image, detection overlay, and communication state.

## Project highlights

- Acquire images from a Daheng camera or open a local image for inspection.
- Detect screw contours and centers using HALCON and visualize the results in the operator interface.
- Map pixel coordinates to millimeters using nine-point calibration and position-specific offsets.
- Poll PLC control words, write coordinates and completion status, and reconnect after communication loss.

## Technology and repository layout

| Path | Contents |
| --- | --- |
| [`location.sln`](location.sln) | Visual Studio solution |
| [`location/Form1.cs`](location/Form1.cs) | Image capture, detection, calibration, and operator workflow |
| [`location/ModbusHelper.cs`](location/ModbusHelper.cs) | Modbus TCP connection and register handling |
| [`docs/architecture.md`](docs/architecture.md) | Inspection sequence and equipment configuration |

## Build on Windows

1. Install Visual Studio with the .NET desktop workload and the .NET Framework 4.8 targeting pack.
2. Open `location.sln` and restore NuGet packages to install NModbus 3.0.83.
3. Install the HALCON runtime and .NET bindings, Daheng Galaxy SDK, and Hikrobot MVS SDK. Create a local `lib/` folder next to `location.sln` and place `halcondotnet.dll`, `GxIAPINET.dll`, and `MvCameraControl.Net.dll` there. The [project file](location/location.csproj) resolves these three assemblies from that folder. Git ignores the folder.
4. Select an architecture that matches the vendor SDK assemblies and build the solution.

## Try the inspection workflow

Once the app starts with the required vendor runtimes and a valid HALCON license, use the local image picker to open [sample 1](examples/sample-1.png) or [sample 2](examples/sample-2.png). Click the test button to run detection and view the overlay. Connect the camera and PLC for the automatic workflow. For a different station, review the equipment settings in the [architecture notes](docs/architecture.md) before using live equipment.

The operator interface is in Chinese. Vendor binaries and device drivers are not included.
