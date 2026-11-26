using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GuaranteeInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guaranteeId;

	private uint? __pbn__guaranteeNum;

	private ulong? __pbn__hatchTimes;

	[ProtoMember(1, Name = "guarantee_id")]
	public uint guaranteeId
	{
		get
		{
			return __pbn__guaranteeId.GetValueOrDefault();
		}
		set
		{
			__pbn__guaranteeId = value;
		}
	}

	[ProtoMember(2, Name = "guarantee_num")]
	public uint guaranteeNum
	{
		get
		{
			return __pbn__guaranteeNum.GetValueOrDefault();
		}
		set
		{
			__pbn__guaranteeNum = value;
		}
	}

	[ProtoMember(3, Name = "hatch_times")]
	public ulong hatchTimes
	{
		get
		{
			return __pbn__hatchTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__hatchTimes = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuaranteeId(uint guaranteeId)
	{
		if (!ProtoPoolBase.CheckDefault(guaranteeId))
		{
			this.guaranteeId = guaranteeId;
		}
	}

	public bool ShouldSerializeGuaranteeId()
	{
		return __pbn__guaranteeId.HasValue;
	}

	public void ResetGuaranteeId()
	{
		__pbn__guaranteeId = null;
	}

	public void SetGuaranteeNum(uint guaranteeNum)
	{
		if (!ProtoPoolBase.CheckDefault(guaranteeNum))
		{
			this.guaranteeNum = guaranteeNum;
		}
	}

	public bool ShouldSerializeGuaranteeNum()
	{
		return __pbn__guaranteeNum.HasValue;
	}

	public void ResetGuaranteeNum()
	{
		__pbn__guaranteeNum = null;
	}

	public void SetHatchTimes(ulong hatchTimes)
	{
		if (!ProtoPoolBase.CheckDefault(hatchTimes))
		{
			this.hatchTimes = hatchTimes;
		}
	}

	public bool ShouldSerializeHatchTimes()
	{
		return __pbn__hatchTimes.HasValue;
	}

	public void ResetHatchTimes()
	{
		__pbn__hatchTimes = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuaranteeId();
		ResetGuaranteeNum();
		ResetHatchTimes();
	}
}
