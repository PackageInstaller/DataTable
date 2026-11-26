using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelPetAttrInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__special;

	private uint? __pbn__petConfId;

	private uint? __pbn__petLv;

	private uint? __pbn__petColor;

	private uint? __pbn__colorful;

	[ProtoMember(1, Name = "pet_guid")]
	public TrialPet petGuid { get; set; }

	[ProtoMember(2, Name = "attrs")]
	public FightAttr attrs { get; set; }

	[ProtoMember(3, Name = "skills")]
	public List<HeroAttrModuleInfo> skills { get; } = new List<HeroAttrModuleInfo>();

	[ProtoMember(8, Name = "gene_list")]
	public uint[] geneLists { get; set; }

	[ProtoMember(4, Name = "special")]
	public uint special
	{
		get
		{
			return __pbn__special.GetValueOrDefault();
		}
		set
		{
			__pbn__special = value;
		}
	}

	[ProtoMember(5, Name = "pet_conf_id")]
	public uint petConfId
	{
		get
		{
			return __pbn__petConfId.GetValueOrDefault();
		}
		set
		{
			__pbn__petConfId = value;
		}
	}

	[ProtoMember(6, Name = "pet_lv")]
	public uint petLv
	{
		get
		{
			return __pbn__petLv.GetValueOrDefault();
		}
		set
		{
			__pbn__petLv = value;
		}
	}

	[ProtoMember(7, Name = "pet_color")]
	public uint petColor
	{
		get
		{
			return __pbn__petColor.GetValueOrDefault();
		}
		set
		{
			__pbn__petColor = value;
		}
	}

	[ProtoMember(9, Name = "colorful")]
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

	public void SetSpecial(uint special)
	{
		if (!ProtoPoolBase.CheckDefault(special))
		{
			this.special = special;
		}
	}

	public bool ShouldSerializeSpecial()
	{
		return __pbn__special.HasValue;
	}

	public void ResetSpecial()
	{
		__pbn__special = null;
	}

	public void SetPetConfId(uint petConfId)
	{
		if (!ProtoPoolBase.CheckDefault(petConfId))
		{
			this.petConfId = petConfId;
		}
	}

	public bool ShouldSerializePetConfId()
	{
		return __pbn__petConfId.HasValue;
	}

	public void ResetPetConfId()
	{
		__pbn__petConfId = null;
	}

	public void SetPetLv(uint petLv)
	{
		if (!ProtoPoolBase.CheckDefault(petLv))
		{
			this.petLv = petLv;
		}
	}

	public bool ShouldSerializePetLv()
	{
		return __pbn__petLv.HasValue;
	}

	public void ResetPetLv()
	{
		__pbn__petLv = null;
	}

	public void SetPetColor(uint petColor)
	{
		if (!ProtoPoolBase.CheckDefault(petColor))
		{
			this.petColor = petColor;
		}
	}

	public bool ShouldSerializePetColor()
	{
		return __pbn__petColor.HasValue;
	}

	public void ResetPetColor()
	{
		__pbn__petColor = null;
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
		if (petGuid != null)
		{
			ProtoFactory.Recycle(petGuid);
			petGuid = null;
		}
		if (attrs != null)
		{
			ProtoFactory.Recycle(attrs);
			attrs = null;
		}
		foreach (HeroAttrModuleInfo skill in skills)
		{
			if (skill != null)
			{
				ProtoFactory.Recycle(skill);
			}
		}
		skills.Clear();
		geneLists = null;
		ResetSpecial();
		ResetPetConfId();
		ResetPetLv();
		ResetPetColor();
		ResetColorful();
	}
}
