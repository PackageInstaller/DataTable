using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCBattlePassLevelRewardSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "recved_free_rewards")]
	public uint[] recvedFreeRewards { get; set; }

	[ProtoMember(2, Name = "recved_pay_rewards")]
	public uint[] recvedPayRewards { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		recvedFreeRewards = null;
		recvedPayRewards = null;
	}
}
