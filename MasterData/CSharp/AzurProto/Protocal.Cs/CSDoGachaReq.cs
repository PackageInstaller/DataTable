using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSDoGachaReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__poolId;

	private uint? __pbn__drawCount;

	[ProtoMember(1, Name = "pool_id")]
	public uint poolId
	{
		get
		{
			return __pbn__poolId.GetValueOrDefault();
		}
		set
		{
			__pbn__poolId = value;
		}
	}

	[ProtoMember(2, Name = "draw_count")]
	public uint drawCount
	{
		get
		{
			return __pbn__drawCount.GetValueOrDefault();
		}
		set
		{
			__pbn__drawCount = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPoolId(uint poolId)
	{
		if (!ProtoPoolBase.CheckDefault(poolId))
		{
			this.poolId = poolId;
		}
	}

	public bool ShouldSerializePoolId()
	{
		return __pbn__poolId.HasValue;
	}

	public void ResetPoolId()
	{
		__pbn__poolId = null;
	}

	public void SetDrawCount(uint drawCount)
	{
		if (!ProtoPoolBase.CheckDefault(drawCount))
		{
			this.drawCount = drawCount;
		}
	}

	public bool ShouldSerializeDrawCount()
	{
		return __pbn__drawCount.HasValue;
	}

	public void ResetDrawCount()
	{
		__pbn__drawCount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPoolId();
		ResetDrawCount();
	}
}
