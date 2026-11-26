using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCAddChatRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__banTime;

	[ProtoMember(1, Name = "ban_time")]
	public uint banTime
	{
		get
		{
			return __pbn__banTime.GetValueOrDefault();
		}
		set
		{
			__pbn__banTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBanTime(uint banTime)
	{
		if (!ProtoPoolBase.CheckDefault(banTime))
		{
			this.banTime = banTime;
		}
	}

	public bool ShouldSerializeBanTime()
	{
		return __pbn__banTime.HasValue;
	}

	public void ResetBanTime()
	{
		__pbn__banTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBanTime();
	}
}
