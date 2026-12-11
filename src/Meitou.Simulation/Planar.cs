using System.Numerics;

namespace Meitou.Simulation;

/// <summary>
/// The ground plane (X, Z) that distances, facings and reaches are measured on. Callers import it with <c>using static</c>.
/// </summary>
internal static class Planar
{
    /// <summary>
    /// A point on the ground plane (X, Z): the one shared projection; never write a private <c>Flat(Vector3)</c> copy.
    /// </summary>
    public static Vector2 Flat(Vector3 p) => new(p.X, p.Z);
}
