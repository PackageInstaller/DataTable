using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSKiboCastUltraSkill : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__guid;

	private bool? __pbn__castUltraSkill;

	[ProtoMember(1, Name = "guid")]
	public ulong guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "cast_ultra_skill")]
	public bool castUltraSkill
	{
		get
		{
			return __pbn__castUltraSkill == true;
		}
		set
		{
			__pbn__castUltraSkill = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(ulong guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetCastUltraSkill(bool castUltraSkill)
	{
		if (!ProtoPoolBase.CheckDefault(castUltraSkill))
		{
			this.castUltraSkill = castUltraSkill;
		}
	}

	public bool ShouldSerializeCastUltraSkill()
	{
		return __pbn__castUltraSkill.HasValue;
	}

	public void ResetCastUltraSkill()
	{
		__pbn__castUltraSkill = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetCastUltraSkill();
	}
}
