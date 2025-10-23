# C++ to C# Coordinate Conversion

This project contains a C# conversion of the C++ `geo_utils` class that performs coordinate conversion to WGS84 format.

## Key Changes from C++ to C#

### 1. Class Structure
- **C++**: `class geo_utils` with static methods
- **C#**: `public static class GeoUtils` (following C# naming conventions)

### 2. Struct Definition
- **C++**: `struct coordinate_t` with const members
- **C#**: `public struct Coordinate` with readonly properties and constructor

### 3. Return Type
- **C++**: `std::optional<coordinate_t>`
- **C#**: `Coordinate?` (nullable struct)

### 4. Constants
- **C++**: `static constexpr` members
- **C#**: `static readonly` fields

### 5. Error Handling
- **C++**: `std::isnormal()` function
- **C#**: Custom `IsNormal()` method checking for NaN, Infinity, and zero

### 6. Bit Conversion
- **C++**: `reinterpret_cast<double const *>(&x2)`
- **C#**: `BitConverter.ToDouble(BitConverter.GetBytes(x2), 0)`

## Usage

```csharp
// Convert coordinates
var result = GeoUtils.ToWgs84(x, y, z);
if (result.HasValue)
{
    var coord = result.Value;
    Console.WriteLine($"Latitude: {coord.Latitude}");
    Console.WriteLine($"Longitude: {coord.Longitude}");
    Console.WriteLine($"Altitude: {coord.Altitude}");
}
```

## Mathematical Algorithm

The conversion algorithm uses the WGS84 ellipsoid parameters:
- Semi-major axis (a): 6378137.0 meters
- Semi-minor axis (b): 6356752.314245 meters
- Flattening (f): (a - b) / a
- Eccentricity squared (e_sq): f * (2 - f)

The method converts Cartesian coordinates (x, y, z) to geodetic coordinates (latitude, longitude, altitude) using iterative calculations.