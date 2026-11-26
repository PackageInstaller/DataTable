namespace Lens.Framework.Managers;

public class QHLODRuntimeParam
{
	public int HLod1_X;

	public int HLod1_Y;

	public int HLod0_X;

	public override string ToString()
	{
		return $"HLod1:({HLod1_X},{HLod1_Y}), HLod0:{HLod0_X}";
	}
}
