using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MatchTeamHeroData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__heroId;

	private uint? __pbn__petId;

	private uint? __pbn__petSpecialType;

	private uint? __pbn__color;

	private uint? __pbn__heroSkinId;

	private uint? __pbn__colorful;

	[ProtoMember(1, Name = "hero_id")]
	public uint heroId
	{
		get
		{
			return __pbn__heroId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroId = value;
		}
	}

	[ProtoMember(2, Name = "pet_id")]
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

	[ProtoMember(3, Name = "pet_special_type")]
	public uint petSpecialType
	{
		get
		{
			return __pbn__petSpecialType.GetValueOrDefault();
		}
		set
		{
			__pbn__petSpecialType = value;
		}
	}

	[ProtoMember(4, Name = "color")]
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

	[ProtoMember(5, Name = "hero_skin_id")]
	public uint heroSkinId
	{
		get
		{
			return __pbn__heroSkinId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroSkinId = value;
		}
	}

	[ProtoMember(6, Name = "colorful")]
	public uint colorful
	{
		get
		{
			return __pbn__colorful.GetValueOrDefault();
		}
		set
		{
			__pbn__colorful = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeroId(uint heroId)
	{
		if (!ProtoPoolBase.CheckDefault(heroId))
		{
			this.heroId = heroId;
		}
	}

	public bool ShouldSerializeHeroId()
	{
		return __pbn__heroId.HasValue;
	}

	public void ResetHeroId()
	{
		__pbn__heroId = null;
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

	public void SetPetSpecialType(uint petSpecialType)
	{
		if (!ProtoPoolBase.CheckDefault(petSpecialType))
		{
			this.petSpecialType = petSpecialType;
		}
	}

	public bool ShouldSerializePetSpecialType()
	{
		return __pbn__petSpecialType.HasValue;
	}

	public void ResetPetSpecialType()
	{
		__pbn__petSpecialType = null;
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

	public void SetHeroSkinId(uint heroSkinId)
	{
		if (!ProtoPoolBase.CheckDefault(heroSkinId))
		{
			this.heroSkinId = heroSkinId;
		}
	}

	public bool ShouldSerializeHeroSkinId()
	{
		return __pbn__heroSkinId.HasValue;
	}

	public void ResetHeroSkinId()
	{
		__pbn__heroSkinId = null;
	}

	public void SetColorful(uint colorful)
	{
		if (!ProtoPoolBase.CheckDefault(colorful))
		{
			this.colorful = colorful;
		}
	}

	public bool ShouldSerializeColorful()
	{
		return __pbn__colorful.HasValue;
	}

	public void ResetColorful()
	{
		__pbn__colorful = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroId();
		ResetPetId();
		ResetPetSpecialType();
		ResetColor();
		ResetHeroSkinId();
		ResetColorful();
	}
}
