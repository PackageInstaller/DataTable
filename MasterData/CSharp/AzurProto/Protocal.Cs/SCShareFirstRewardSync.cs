using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCShareFirstRewardSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__shareFirstRewardType;

	[ProtoMember(1, Name = "share_first_reward_type")]
	public uint shareFirstRewardType
	{
		get
		{
			return __pbn__shareFirstRewardType.GetValueOrDefault();
		}
		set
		{
			__pbn__shareFirstRewardType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetShareFirstRewardType(uint shareFirstRewardType)
	{
		if (!ProtoPoolBase.CheckDefault(shareFirstRewardType))
		{
			this.shareFirstRewardType = shareFirstRewardType;
		}
	}

	public bool ShouldSerializeShareFirstRewardType()
	{
		return __pbn__shareFirstRewardType.HasValue;
	}

	public void ResetShareFirstRewardType()
	{
		__pbn__shareFirstRewardType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetShareFirstRewardType();
	}
}
