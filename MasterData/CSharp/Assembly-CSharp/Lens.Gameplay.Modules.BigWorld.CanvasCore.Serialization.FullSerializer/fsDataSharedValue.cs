using System.Runtime.InteropServices;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;

[StructLayout(LayoutKind.Explicit, Size = 8)]
public struct fsDataSharedValue
{
	[FieldOffset(0)]
	public bool boolValue;

	[FieldOffset(0)]
	public long longValue;

	[FieldOffset(0)]
	public double doubleValue;

	public override int GetHashCode()
	{
		return (int)(longValue >> 32);
	}
}
