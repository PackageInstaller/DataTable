using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCProductFinish : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "build")]
	public WorldMapHomeBuild build { get; set; }

	[ProtoMember(2, Name = "reward")]
	public Rewards reward { get; set; }

	[ProtoMember(3, Name = "special_reward")]
	public Rewards specialReward { get; set; }

	[ProtoMember(4, Name = "triggered_affix_ids")]
	public uint[] triggeredAffixIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (build != null)
		{
			ProtoFactory.Recycle(build);
			build = null;
		}
		if (reward != null)
		{
			ProtoFactory.Recycle(reward);
			reward = null;
		}
		if (specialReward != null)
		{
			ProtoFactory.Recycle(specialReward);
			specialReward = null;
		}
		triggeredAffixIds = null;
	}
}
