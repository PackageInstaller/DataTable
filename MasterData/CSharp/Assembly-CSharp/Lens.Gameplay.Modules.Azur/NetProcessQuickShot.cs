using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.Azur;

public abstract class NetProcessQuickShot : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	protected abstract void Reset();

	public abstract void ToProto(uint offset, WorldObjCommonValueSync blackBoard);

	public abstract void SerializedProto(uint offset, AttributeEntry blackBoard);

	public void OnReset()
	{
		Reset();
	}
}
