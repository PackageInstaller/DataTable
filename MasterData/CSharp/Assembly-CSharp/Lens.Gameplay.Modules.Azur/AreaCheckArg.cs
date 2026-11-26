using System.Runtime.InteropServices;

namespace Lens.Gameplay.Modules.Azur;

[StructLayout(LayoutKind.Explicit)]
public struct AreaCheckArg
{
	[FieldOffset(0)]
	public int cfgId;

	[FieldOffset(0)]
	public DynamicAreaArg dyArg;
}
