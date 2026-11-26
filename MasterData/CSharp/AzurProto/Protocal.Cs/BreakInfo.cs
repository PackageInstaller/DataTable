using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BreakInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__tarId;

	private ulong? __pbn__attackerId;

	[ProtoMember(1)]
	public ulong tarId
	{
		get
		{
			return __pbn__tarId.GetValueOrDefault();
		}
		set
		{
			__pbn__tarId = value;
		}
	}

	[ProtoMember(2, Name = "val")]
	public BreakVal val { get; set; }

	[ProtoMember(3)]
	public ulong attackerId
	{
		get
		{
			return __pbn__attackerId.GetValueOrDefault();
		}
		set
		{
			__pbn__attackerId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTarId(ulong tarId)
	{
		if (!ProtoPoolBase.CheckDefault(tarId))
		{
			this.tarId = tarId;
		}
	}

	public bool ShouldSerializeTarId()
	{
		return __pbn__tarId.HasValue;
	}

	public void ResetTarId()
	{
		__pbn__tarId = null;
	}

	public void SetAttackerId(ulong attackerId)
	{
		if (!ProtoPoolBase.CheckDefault(attackerId))
		{
			this.attackerId = attackerId;
		}
	}

	public bool ShouldSerializeAttackerId()
	{
		return __pbn__attackerId.HasValue;
	}

	public void ResetAttackerId()
	{
		__pbn__attackerId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTarId();
		if (val != null)
		{
			ProtoFactory.Recycle(val);
			val = null;
		}
		ResetAttackerId();
	}
}
