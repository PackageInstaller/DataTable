using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetlendBasicInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__canLendNum;

	private int? __pbn__lastLendTime;

	[ProtoMember(1, Name = "can_lend_num")]
	public uint canLendNum
	{
		get
		{
			return __pbn__canLendNum.GetValueOrDefault();
		}
		set
		{
			__pbn__canLendNum = value;
		}
	}

	[ProtoMember(2, Name = "last_lend_time")]
	public int lastLendTime
	{
		get
		{
			return __pbn__lastLendTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastLendTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCanLendNum(uint canLendNum)
	{
		if (!ProtoPoolBase.CheckDefault(canLendNum))
		{
			this.canLendNum = canLendNum;
		}
	}

	public bool ShouldSerializeCanLendNum()
	{
		return __pbn__canLendNum.HasValue;
	}

	public void ResetCanLendNum()
	{
		__pbn__canLendNum = null;
	}

	public void SetLastLendTime(int lastLendTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastLendTime))
		{
			this.lastLendTime = lastLendTime;
		}
	}

	public bool ShouldSerializeLastLendTime()
	{
		return __pbn__lastLendTime.HasValue;
	}

	public void ResetLastLendTime()
	{
		__pbn__lastLendTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCanLendNum();
		ResetLastLendTime();
	}
}
