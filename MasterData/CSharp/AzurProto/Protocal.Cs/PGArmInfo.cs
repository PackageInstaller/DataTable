using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PGArmInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__pos;

	private uint? __pbn__armLv;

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

	[ProtoMember(2, Name = "arm_lv")]
	public uint armLv
	{
		get
		{
			return __pbn__armLv.GetValueOrDefault();
		}
		set
		{
			__pbn__armLv = value;
		}
	}

	[ProtoMember(3, Name = "weapon_guid")]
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

	public void SetArmLv(uint armLv)
	{
		if (!ProtoPoolBase.CheckDefault(armLv))
		{
			this.armLv = armLv;
		}
	}

	public bool ShouldSerializeArmLv()
	{
		return __pbn__armLv.HasValue;
	}

	public void ResetArmLv()
	{
		__pbn__armLv = null;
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
		ResetArmLv();
		ResetWeaponGuid();
	}
}
