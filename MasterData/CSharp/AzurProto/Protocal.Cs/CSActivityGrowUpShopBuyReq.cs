using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSActivityGrowUpShopBuyReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__goodId;

	[ProtoMember(1, Name = "activity_id")]
	public uint activityId
	{
		get
		{
			return __pbn__activityId.GetValueOrDefault();
		}
		set
		{
			__pbn__activityId = value;
		}
	}

	[ProtoMember(2, Name = "good_id")]
	public uint goodId
	{
		get
		{
			return __pbn__goodId.GetValueOrDefault();
		}
		set
		{
			__pbn__goodId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetActivityId(uint activityId)
	{
		if (!ProtoPoolBase.CheckDefault(activityId))
		{
			this.activityId = activityId;
		}
	}

	public bool ShouldSerializeActivityId()
	{
		return __pbn__activityId.HasValue;
	}

	public void ResetActivityId()
	{
		__pbn__activityId = null;
	}

	public void SetGoodId(uint goodId)
	{
		if (!ProtoPoolBase.CheckDefault(goodId))
		{
			this.goodId = goodId;
		}
	}

	public bool ShouldSerializeGoodId()
	{
		return __pbn__goodId.HasValue;
	}

	public void ResetGoodId()
	{
		__pbn__goodId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetGoodId();
	}
}
