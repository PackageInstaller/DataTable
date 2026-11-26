using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SyncDamageDoge : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private ulong? __pbn__attackUid;

	[ProtoMember(3, Name = "unit_id")]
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

	[ProtoMember(4, Name = "attack_uid")]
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetAttackUid();
	}
}
