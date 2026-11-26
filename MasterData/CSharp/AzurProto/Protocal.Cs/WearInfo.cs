using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WearInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__pos;

	private uint? __pbn__weaponGuid;

	[ProtoMember(1, Name = "pos")]
	public uint pos
	{
		get
		{
			return __pbn__pos.GetValueOrDefault();
		}
		set
		{
			__pbn__pos = value;
		}
	}

	[ProtoMember(2, Name = "weapon_guid")]
	public uint weaponGuid
	{
		get
		{
			return __pbn__weaponGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__weaponGuid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPos(uint pos)
	{
		if (!ProtoPoolBase.CheckDefault(pos))
		{
			this.pos = pos;
		}
	}

	public bool ShouldSerializePos()
	{
		return __pbn__pos.HasValue;
	}

	public void ResetPos()
	{
		__pbn__pos = null;
	}

	public void SetWeaponGuid(uint weaponGuid)
	{
		if (!ProtoPoolBase.CheckDefault(weaponGuid))
		{
			this.weaponGuid = weaponGuid;
		}
	}

	public bool ShouldSerializeWeaponGuid()
	{
		return __pbn__weaponGuid.HasValue;
	}

	public void ResetWeaponGuid()
	{
		__pbn__weaponGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPos();
		ResetWeaponGuid();
	}
}
