using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamMemberPetDuel : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__level;

	private uint? __pbn__speccial;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "level")]
	public uint level
	{
		get
		{
			return __pbn__level.GetValueOrDefault();
		}
		set
		{
			__pbn__level = value;
		}
	}

	[ProtoMember(3, Name = "speccial")]
	public uint speccial
	{
		get
		{
			return __pbn__speccial.GetValueOrDefault();
		}
		set
		{
			__pbn__speccial = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetLevel(uint level)
	{
		if (!ProtoPoolBase.CheckDefault(level))
		{
			this.level = level;
		}
	}

	public bool ShouldSerializeLevel()
	{
		return __pbn__level.HasValue;
	}

	public void ResetLevel()
	{
		__pbn__level = null;
	}

	public void SetSpeccial(uint speccial)
	{
		if (!ProtoPoolBase.CheckDefault(speccial))
		{
			this.speccial = speccial;
		}
	}

	public bool ShouldSerializeSpeccial()
	{
		return __pbn__speccial.HasValue;
	}

	public void ResetSpeccial()
	{
		__pbn__speccial = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetLevel();
		ResetSpeccial();
	}
}
