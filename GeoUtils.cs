using System;

/// <summary>
/// Перевод координат
/// </summary>
public static class GeoUtils
{
    // Экватор радиус (большая полуось) метров
    private static readonly double a = 6378137.0;
    // Полярный радиус (малая полуось) метров
    private static readonly double b = 6356752.314245;
    private static readonly double f = (a - b) / a;
    private static readonly double e_sq = f * (2 - f);
    private static readonly double pi = 3.14159265358979323846;

    /// <summary>
    /// Тип координат
    /// </summary>
    public struct Coordinate
    {
        public readonly double Latitude;
        public readonly double Longitude;
        public readonly double Altitude;

        public Coordinate(double latitude, double longitude, double altitude)
        {
            Latitude = latitude;
            Longitude = longitude;
            Altitude = altitude;
        }
    }

    /// <summary>
    /// Перевод координат в wgs84
    /// </summary>
    /// <param name="x">Координата x</param>
    /// <param name="y">Координата y</param>
    /// <param name="z">Координата z</param>
    /// <returns>Координаты или null если конвертация не удалась</returns>
    public static Coordinate? ToWgs84(double x, double y, double z)
    {
        var eps = e_sq / (1.0 - e_sq);
        var p = Math.Sqrt(x * x + y * y);
        var q = Math.Atan2(z * a, p * b);
        var sin_q = Math.Sin(q);
        var cos_q = Math.Cos(q);
        var sin_q_3 = sin_q * sin_q * sin_q;
        var cos_q_3 = cos_q * cos_q * cos_q;
        var phi = Math.Atan2(z + eps * b * sin_q_3, p - e_sq * a * cos_q_3);
        var lambda = Math.Atan2(y, x);
        var v = a / Math.Sqrt(1.0 - e_sq * Math.Sin(phi) * Math.Sin(phi));

        var h = (p / Math.Cos(phi)) - v;
        var lat = phi * (180 / pi);
        var lon = lambda * (180 / pi);

        if (!IsNormal(lat) || !IsNormal(lon) || !IsNormal(h))
        {
            return null;
        }

        return new Coordinate(lat, lon, h);
    }

    /// <summary>
    /// Проверяет, является ли число нормальным (аналог std::isnormal)
    /// </summary>
    private static bool IsNormal(double value)
    {
        return !double.IsNaN(value) && !double.IsInfinity(value) && value != 0.0;
    }
}

class Program
{
    static void Main()
    {
        ulong x2 = 4704360656557335037;
        ulong y2 = 4702390459907220188;
        ulong z2 = 4707001753076533979;
        
        double x = BitConverter.ToDouble(BitConverter.GetBytes(x2), 0);
        double y = BitConverter.ToDouble(BitConverter.GetBytes(y2), 0);
        double z = BitConverter.ToDouble(BitConverter.GetBytes(z2), 0);
        
        var result = GeoUtils.ToWgs84(x, y, z);
        if (result.HasValue)
        {
            var coord = result.Value;
            Console.WriteLine($"Latitude: {coord.Latitude}");
            Console.WriteLine($"Longitude: {coord.Longitude}");
            Console.WriteLine($"Altitude: {coord.Altitude}");
        }
        else
        {
            Console.WriteLine("Conversion failed - invalid coordinates");
        }
    }
}