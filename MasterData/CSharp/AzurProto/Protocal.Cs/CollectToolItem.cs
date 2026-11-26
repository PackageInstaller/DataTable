using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CollectToolItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__id;

	private uint? __pbn__endurance;

	private bool? __pbn__select;

	[ProtoMember(1, Name = "guid")]
	public uint guid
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

	[ProtoMember(2, Name = "id")]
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

	[ProtoMember(3, Name = "endurance")]
	public uint endurance
	{
		get
		{
			return __pbn__endurance.GetValueOrDefault();
		}
		set
		{
			__pbn__endurance = value;
		}
	}

	[ProtoMember(4, Name = "select")]
	public bool select
	{
		get
		{
			return __pbn__select == true;
		}
		set
		{
			__pbn__select = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(uint guid)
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

	public void SetEndurance(uint endurance)
	{
		if (!ProtoPoolBase.CheckDefault(endurance))
		{
			this.endurance = endurance;
		}
	}

	public bool ShouldSerializeEndurance()
	{
		return __pbn__endurance.HasValue;
	}

	public void ResetEndurance()
	{
		__pbn__endurance = null;
	}

	public void SetSelect(bool select)
	{
		if (!ProtoPoolBase.CheckDefault(select))
		{
			this.select = select;
		}
	}

	public bool ShouldSerializeSelect()
	{
		return __pbn__select.HasValue;
	}

	public void ResetSelect()
	{
		__pbn__select = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetId();
		ResetEndurance();
		ResetSelect();
	}
}
