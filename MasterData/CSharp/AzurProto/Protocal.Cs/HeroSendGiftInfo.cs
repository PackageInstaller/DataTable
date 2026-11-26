using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HeroSendGiftInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__giftNum;

	private uint? __pbn__lastTime;

	[ProtoMember(1, Name = "gift_num")]
	public uint giftNum
	{
		get
		{
			return __pbn__giftNum.GetValueOrDefault();
		}
		set
		{
			__pbn__giftNum = value;
		}
	}

	[ProtoMember(2, Name = "last_time")]
	public uint lastTime
	{
		get
		{
			return __pbn__lastTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGiftNum(uint giftNum)
	{
		if (!ProtoPoolBase.CheckDefault(giftNum))
		{
			this.giftNum = giftNum;
		}
	}

	public bool ShouldSerializeGiftNum()
	{
		return __pbn__giftNum.HasValue;
	}

	public void ResetGiftNum()
	{
		__pbn__giftNum = null;
	}

	public void SetLastTime(uint lastTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastTime))
		{
			this.lastTime = lastTime;
		}
	}

	public bool ShouldSerializeLastTime()
	{
		return __pbn__lastTime.HasValue;
	}

	public void ResetLastTime()
	{
		__pbn__lastTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGiftNum();
		ResetLastTime();
	}
}
