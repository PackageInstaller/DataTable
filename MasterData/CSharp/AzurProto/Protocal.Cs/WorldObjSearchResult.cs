using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldObjSearchResult : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__objId;

	private uint? __pbn__searchType;

	private uint? __pbn__specialType;

	private uint? __pbn__petId;

	private uint? __pbn__color;

	[ProtoMember(1, Name = "obj_id")]
	public uint objId
	{
		get
		{
			return __pbn__objId.GetValueOrDefault();
		}
		set
		{
			__pbn__objId = value;
		}
	}

	[ProtoMember(2, Name = "pos")]
	public Position pos { get; set; }

	[ProtoMember(3, Name = "search_type")]
	public uint searchType
	{
		get
		{
			return __pbn__searchType.GetValueOrDefault();
		}
		set
		{
			__pbn__searchType = value;
		}
	}

	[ProtoMember(4, Name = "special_type")]
	public uint specialType
	{
		get
		{
			return __pbn__specialType.GetValueOrDefault();
		}
		set
		{
			__pbn__specialType = value;
		}
	}

	[ProtoMember(5, Name = "pet_id")]
	public uint petId
	{
		get
		{
			return __pbn__petId.GetValueOrDefault();
		}
		set
		{
			__pbn__petId = value;
		}
	}

	[ProtoMember(6, Name = "color")]
	public uint color
	{
		get
		{
			return __pbn__color.GetValueOrDefault();
		}
		set
		{
			__pbn__color = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetObjId(uint objId)
	{
		if (!ProtoPoolBase.CheckDefault(objId))
		{
			this.objId = objId;
		}
	}

	public bool ShouldSerializeObjId()
	{
		return __pbn__objId.HasValue;
	}

	public void ResetObjId()
	{
		__pbn__objId = null;
	}

	public void SetSearchType(uint searchType)
	{
		if (!ProtoPoolBase.CheckDefault(searchType))
		{
			this.searchType = searchType;
		}
	}

	public bool ShouldSerializeSearchType()
	{
		return __pbn__searchType.HasValue;
	}

	public void ResetSearchType()
	{
		__pbn__searchType = null;
	}

	public void SetSpecialType(uint specialType)
	{
		if (!ProtoPoolBase.CheckDefault(specialType))
		{
			this.specialType = specialType;
		}
	}

	public bool ShouldSerializeSpecialType()
	{
		return __pbn__specialType.HasValue;
	}

	public void ResetSpecialType()
	{
		__pbn__specialType = null;
	}

	public void SetPetId(uint petId)
	{
		if (!ProtoPoolBase.CheckDefault(petId))
		{
			this.petId = petId;
		}
	}

	public bool ShouldSerializePetId()
	{
		return __pbn__petId.HasValue;
	}

	public void ResetPetId()
	{
		__pbn__petId = null;
	}

	public void SetColor(uint color)
	{
		if (!ProtoPoolBase.CheckDefault(color))
		{
			this.color = color;
		}
	}

	public bool ShouldSerializeColor()
	{
		return __pbn__color.HasValue;
	}

	public void ResetColor()
	{
		__pbn__color = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetObjId();
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
		ResetSearchType();
		ResetSpecialType();
		ResetPetId();
		ResetColor();
	}
}
