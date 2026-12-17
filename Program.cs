using System.Globalization;
using System.Numerics;

var app = WebApplication.Create(args);
app.MapGet("/anxchywl_gmail_com", (string? x, string? y) =>
    IsNatural(x, out var a) && IsNatural(y, out var b) ? Lcm(a, b).ToString() : "NaN");
app.Run();

static bool IsNatural(string? text, out BigInteger value) =>
    BigInteger.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value);

static BigInteger Lcm(BigInteger a, BigInteger b) =>
    a == 0 || b == 0 ? 0 : a / BigInteger.GreatestCommonDivisor(a, b) * b;
