using Protocal.Cs;

namespace Lens.Gameplay.Modules.Azur;

public class SequenceProcessShot : NetProcessQuickShot
{
	public int curIndex;

	protected override void Reset()
	{
		curIndex = 0;
	}

	public override void ToProto(uint offset, WorldObjCommonValueSync blackBoard)
	{
		WorldSyncCommonValue worldSyncCommonValue = ProtoFactory.Get<WorldSyncCommonValue>();
		worldSyncCommonValue.key = offset + 1;
		worldSyncCommonValue.value = ProtoFactory.Get<WorldSyncCommonValue.Value>();
		worldSyncCommonValue.value.intValue = curIndex;
		blackBoard.values.Add(worldSyncCommonValue);
	}

	public override void SerializedProto(uint offset, AttributeEntry blackBoard)
	{
	}
}
