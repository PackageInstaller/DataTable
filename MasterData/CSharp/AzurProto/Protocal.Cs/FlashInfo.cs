using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FlashInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private uint? __pbn__collisionType;

	private uint? __pbn__burstId;

	[ProtoMember(1, Name = "unit_id")]
	public ulong unitId
	{
		get
		{
			return __pbn__unitId.GetValueOrDefault();
		}
		set
		{
			__pbn__unitId = value;
		}
	}

	[ProtoMember(2)]
	public uint collisionType
	{
		get
		{
			return __pbn__collisionType.GetValueOrDefault();
		}
		set
		{
			__pbn__collisionType = value;
		}
	}

	[ProtoMember(3)]
	public Position hitPoint { get; set; }

	[ProtoMember(4)]
	public uint burstId
	{
		get
		{
			return __pbn__burstId.GetValueOrDefault();
		}
		set
		{
			__pbn__burstId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUnitId(ulong unitId)
	{
		if (!ProtoPoolBase.CheckDefault(unitId))
		{
			this.unitId = unitId;
		}
	}

	public bool ShouldSerializeUnitId()
	{
		return __pbn__unitId.HasValue;
	}

	public void ResetUnitId()
	{
		__pbn__unitId = null;
	}

	public void SetCollisionType(uint collisionType)
	{
		if (!ProtoPoolBase.CheckDefault(collisionType))
		{
			this.collisionType = collisionType;
		}
	}

	public bool ShouldSerializeCollisionType()
	{
		return __pbn__collisionType.HasValue;
	}

	public void ResetCollisionType()
	{
		__pbn__collisionType = null;
	}

	public void SetBurstId(uint burstId)
	{
		if (!ProtoPoolBase.CheckDefault(burstId))
		{
			this.burstId = burstId;
		}
	}

	public bool ShouldSerializeBurstId()
	{
		return __pbn__burstId.HasValue;
	}

	public void ResetBurstId()
	{
		__pbn__burstId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetCollisionType();
		if (hitPoint != null)
		{
			ProtoFactory.Recycle(hitPoint);
			hitPoint = null;
		}
		ResetBurstId();
	}
}
