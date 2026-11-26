using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DamageTextInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__attackUid;

	private ulong? __pbn__receiveUid;

	private uint? __pbn__value;

	private uint? __pbn__elementId;

	private bool? __pbn__isWeak;

	private bool? __pbn__isCritical;

	private int? __pbn__restraintValue;

	[ProtoMember(1, Name = "attack_uid")]
	public ulong attackUid
	{
		get
		{
			return __pbn__attackUid.GetValueOrDefault();
		}
		set
		{
			__pbn__attackUid = value;
		}
	}

	[ProtoMember(2, Name = "receive_uid")]
	public ulong receiveUid
	{
		get
		{
			return __pbn__receiveUid.GetValueOrDefault();
		}
		set
		{
			__pbn__receiveUid = value;
		}
	}

	[ProtoMember(3, Name = "value")]
	public uint value
	{
		get
		{
			return __pbn__value.GetValueOrDefault();
		}
		set
		{
			__pbn__value = value;
		}
	}

	[ProtoMember(4)]
	public Position hitPoint { get; set; }

	[ProtoMember(5)]
	public uint elementId
	{
		get
		{
			return __pbn__elementId.GetValueOrDefault();
		}
		set
		{
			__pbn__elementId = value;
		}
	}

	[ProtoMember(6)]
	public bool isWeak
	{
		get
		{
			return __pbn__isWeak == true;
		}
		set
		{
			__pbn__isWeak = value;
		}
	}

	[ProtoMember(7)]
	public bool isCritical
	{
		get
		{
			return __pbn__isCritical == true;
		}
		set
		{
			__pbn__isCritical = value;
		}
	}

	[ProtoMember(8, DataFormat = DataFormat.ZigZag)]
	public int restraintValue
	{
		get
		{
			return __pbn__restraintValue.GetValueOrDefault();
		}
		set
		{
			__pbn__restraintValue = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAttackUid(ulong attackUid)
	{
		if (!ProtoPoolBase.CheckDefault(attackUid))
		{
			this.attackUid = attackUid;
		}
	}

	public bool ShouldSerializeAttackUid()
	{
		return __pbn__attackUid.HasValue;
	}

	public void ResetAttackUid()
	{
		__pbn__attackUid = null;
	}

	public void SetReceiveUid(ulong receiveUid)
	{
		if (!ProtoPoolBase.CheckDefault(receiveUid))
		{
			this.receiveUid = receiveUid;
		}
	}

	public bool ShouldSerializeReceiveUid()
	{
		return __pbn__receiveUid.HasValue;
	}

	public void ResetReceiveUid()
	{
		__pbn__receiveUid = null;
	}

	public void SetValue(uint value)
	{
		if (!ProtoPoolBase.CheckDefault(value))
		{
			this.value = value;
		}
	}

	public bool ShouldSerializeValue()
	{
		return __pbn__value.HasValue;
	}

	public void ResetValue()
	{
		__pbn__value = null;
	}

	public void SetElementId(uint elementId)
	{
		if (!ProtoPoolBase.CheckDefault(elementId))
		{
			this.elementId = elementId;
		}
	}

	public bool ShouldSerializeElementId()
	{
		return __pbn__elementId.HasValue;
	}

	public void ResetElementId()
	{
		__pbn__elementId = null;
	}

	public void SetIsWeak(bool isWeak)
	{
		if (!ProtoPoolBase.CheckDefault(isWeak))
		{
			this.isWeak = isWeak;
		}
	}

	public bool ShouldSerializeIsWeak()
	{
		return __pbn__isWeak.HasValue;
	}

	public void ResetIsWeak()
	{
		__pbn__isWeak = null;
	}

	public void SetIsCritical(bool isCritical)
	{
		if (!ProtoPoolBase.CheckDefault(isCritical))
		{
			this.isCritical = isCritical;
		}
	}

	public bool ShouldSerializeIsCritical()
	{
		return __pbn__isCritical.HasValue;
	}

	public void ResetIsCritical()
	{
		__pbn__isCritical = null;
	}

	public void SetRestraintValue(int restraintValue)
	{
		if (!ProtoPoolBase.CheckDefault(restraintValue))
		{
			this.restraintValue = restraintValue;
		}
	}

	public bool ShouldSerializeRestraintValue()
	{
		return __pbn__restraintValue.HasValue;
	}

	public void ResetRestraintValue()
	{
		__pbn__restraintValue = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAttackUid();
		ResetReceiveUid();
		ResetValue();
		if (hitPoint != null)
		{
			ProtoFactory.Recycle(hitPoint);
			hitPoint = null;
		}
		ResetElementId();
		ResetIsWeak();
		ResetIsCritical();
		ResetRestraintValue();
	}
}
