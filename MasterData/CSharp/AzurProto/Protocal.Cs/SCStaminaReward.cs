using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCStaminaReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "reward")]
	public Rewards reward { get; set; }

	[ProtoMember(2, Name = "extra_reward")]
	public Rewards extraReward { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (reward != null)
		{
			ProtoFactory.Recycle(reward);
			reward = null;
		}
		if (extraReward != null)
		{
			ProtoFactory.Recycle(extraReward);
			extraReward = null;
		}
	}
}
