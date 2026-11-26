using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MallGoodsReddot : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__goodsId;

	private uint? __pbn__status;

	private ulong? __pbn__cycleTime;

	[ProtoMember(1, Name = "goods_id")]
	public uint goodsId
	{
		get
		{
			return __pbn__goodsId.GetValueOrDefault();
		}
		set
		{
			__pbn__goodsId = value;
		}
	}

	[ProtoMember(2, Name = "status")]
	public uint status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	[ProtoMember(3, Name = "cycle_time")]
	public ulong cycleTime
	{
		get
		{
			return __pbn__cycleTime.GetValueOrDefault();
		}
		set
		{
			__pbn__cycleTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGoodsId(uint goodsId)
	{
		if (!ProtoPoolBase.CheckDefault(goodsId))
		{
			this.goodsId = goodsId;
		}
	}

	public bool ShouldSerializeGoodsId()
	{
		return __pbn__goodsId.HasValue;
	}

	public void ResetGoodsId()
	{
		__pbn__goodsId = null;
	}

	public void SetStatus(uint status)
	{
		if (!ProtoPoolBase.CheckDefault(status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public void SetCycleTime(ulong cycleTime)
	{
		if (!ProtoPoolBase.CheckDefault(cycleTime))
		{
			this.cycleTime = cycleTime;
		}
	}

	public bool ShouldSerializeCycleTime()
	{
		return __pbn__cycleTime.HasValue;
	}

	public void ResetCycleTime()
	{
		__pbn__cycleTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGoodsId();
		ResetStatus();
		ResetCycleTime();
	}
}
