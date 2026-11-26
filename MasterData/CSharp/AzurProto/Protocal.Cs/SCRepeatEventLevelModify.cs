using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCRepeatEventLevelModify : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "level_data")]
	public RepeatEventLevelFinishedData levelData { get; set; }

	[ProtoMember(2, Name = "extra_reward_data")]
	public RepeatEventExtraRewardData extraRewardData { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (levelData != null)
		{
			ProtoFactory.Recycle(levelData);
			levelData = null;
		}
		if (extraRewardData != null)
		{
			ProtoFactory.Recycle(extraRewardData);
			extraRewardData = null;
		}
	}
}
