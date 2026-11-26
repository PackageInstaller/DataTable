using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCRepeatEventSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "finished_level_data")]
	public List<RepeatEventLevelFinishedData> finishedLevelDatas { get; } = new List<RepeatEventLevelFinishedData>();

	[ProtoMember(2, Name = "extra_reward_data")]
	public RepeatEventExtraRewardData extraRewardData { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (RepeatEventLevelFinishedData finishedLevelData in finishedLevelDatas)
		{
			if (finishedLevelData != null)
			{
				ProtoFactory.Recycle(finishedLevelData);
			}
		}
		finishedLevelDatas.Clear();
		if (extraRewardData != null)
		{
			ProtoFactory.Recycle(extraRewardData);
			extraRewardData = null;
		}
	}
}
