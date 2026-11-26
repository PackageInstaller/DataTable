using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CustomPetParam : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__level;

	private uint? __pbn__petId;

	private uint? __pbn__builderRule;

	private bool? __pbn__isRelease;

	private uint? __pbn__talentDna;

	private int? __pbn__mountSpeed;

	private uint? __pbn__laborTalent;

	private uint? __pbn__catchItem;

	private uint? __pbn__favorLevel;

	private uint? __pbn__sourceLevel;

	[ProtoMember(1, Name = "level")]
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

	[ProtoMember(3, Name = "builder_rule")]
	public uint builderRule
	{
		get
		{
			return __pbn__builderRule.GetValueOrDefault();
		}
		set
		{
			__pbn__builderRule = value;
		}
	}

	[ProtoMember(4, Name = "pet_attr")]
	public List<CustomPetAttr> petAttrs { get; } = new List<CustomPetAttr>();

	[ProtoMember(5, Name = "is_release")]
	public bool isRelease
	{
		get
		{
			return __pbn__isRelease == true;
		}
		set
		{
			__pbn__isRelease = value;
		}
	}

	[ProtoMember(6, Name = "star_color_param")]
	public List<CustomPetColor> starColorParams { get; } = new List<CustomPetColor>();

	[ProtoMember(7, Name = "color_param")]
	public List<CustomPetColor> colorParams { get; } = new List<CustomPetColor>();

	[ProtoMember(8, Name = "talent_dna")]
	public uint talentDna
	{
		get
		{
			return __pbn__talentDna.GetValueOrDefault();
		}
		set
		{
			__pbn__talentDna = value;
		}
	}

	[ProtoMember(9, Name = "dna")]
	public uint[] dnas { get; set; }

	[ProtoMember(10, Name = "labor_score")]
	public int[] laborScores { get; set; }

	[ProtoMember(11, Name = "mount_speed")]
	public int mountSpeed
	{
		get
		{
			return __pbn__mountSpeed.GetValueOrDefault();
		}
		set
		{
			__pbn__mountSpeed = value;
		}
	}

	[ProtoMember(12, Name = "labor_talent")]
	public uint laborTalent
	{
		get
		{
			return __pbn__laborTalent.GetValueOrDefault();
		}
		set
		{
			__pbn__laborTalent = value;
		}
	}

	[ProtoMember(13, Name = "catch_item")]
	public uint catchItem
	{
		get
		{
			return __pbn__catchItem.GetValueOrDefault();
		}
		set
		{
			__pbn__catchItem = value;
		}
	}

	[ProtoMember(14, Name = "favor_level")]
	public uint favorLevel
	{
		get
		{
			return __pbn__favorLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__favorLevel = value;
		}
	}

	[ProtoMember(15, Name = "source_level")]
	public uint sourceLevel
	{
		get
		{
			return __pbn__sourceLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceLevel = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetBuilderRule(uint builderRule)
	{
		if (!ProtoPoolBase.CheckDefault(builderRule))
		{
			this.builderRule = builderRule;
		}
	}

	public bool ShouldSerializeBuilderRule()
	{
		return __pbn__builderRule.HasValue;
	}

	public void ResetBuilderRule()
	{
		__pbn__builderRule = null;
	}

	public void SetIsRelease(bool isRelease)
	{
		if (!ProtoPoolBase.CheckDefault(isRelease))
		{
			this.isRelease = isRelease;
		}
	}

	public bool ShouldSerializeIsRelease()
	{
		return __pbn__isRelease.HasValue;
	}

	public void ResetIsRelease()
	{
		__pbn__isRelease = null;
	}

	public void SetTalentDna(uint talentDna)
	{
		if (!ProtoPoolBase.CheckDefault(talentDna))
		{
			this.talentDna = talentDna;
		}
	}

	public bool ShouldSerializeTalentDna()
	{
		return __pbn__talentDna.HasValue;
	}

	public void ResetTalentDna()
	{
		__pbn__talentDna = null;
	}

	public void SetMountSpeed(int mountSpeed)
	{
		if (!ProtoPoolBase.CheckDefault(mountSpeed))
		{
			this.mountSpeed = mountSpeed;
		}
	}

	public bool ShouldSerializeMountSpeed()
	{
		return __pbn__mountSpeed.HasValue;
	}

	public void ResetMountSpeed()
	{
		__pbn__mountSpeed = null;
	}

	public void SetLaborTalent(uint laborTalent)
	{
		if (!ProtoPoolBase.CheckDefault(laborTalent))
		{
			this.laborTalent = laborTalent;
		}
	}

	public bool ShouldSerializeLaborTalent()
	{
		return __pbn__laborTalent.HasValue;
	}

	public void ResetLaborTalent()
	{
		__pbn__laborTalent = null;
	}

	public void SetCatchItem(uint catchItem)
	{
		if (!ProtoPoolBase.CheckDefault(catchItem))
		{
			this.catchItem = catchItem;
		}
	}

	public bool ShouldSerializeCatchItem()
	{
		return __pbn__catchItem.HasValue;
	}

	public void ResetCatchItem()
	{
		__pbn__catchItem = null;
	}

	public void SetFavorLevel(uint favorLevel)
	{
		if (!ProtoPoolBase.CheckDefault(favorLevel))
		{
			this.favorLevel = favorLevel;
		}
	}

	public bool ShouldSerializeFavorLevel()
	{
		return __pbn__favorLevel.HasValue;
	}

	public void ResetFavorLevel()
	{
		__pbn__favorLevel = null;
	}

	public void SetSourceLevel(uint sourceLevel)
	{
		if (!ProtoPoolBase.CheckDefault(sourceLevel))
		{
			this.sourceLevel = sourceLevel;
		}
	}

	public bool ShouldSerializeSourceLevel()
	{
		return __pbn__sourceLevel.HasValue;
	}

	public void ResetSourceLevel()
	{
		__pbn__sourceLevel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetLevel();
		ResetPetId();
		ResetBuilderRule();
		foreach (CustomPetAttr petAttr in petAttrs)
		{
			if (petAttr != null)
			{
				ProtoFactory.Recycle(petAttr);
			}
		}
		petAttrs.Clear();
		ResetIsRelease();
		foreach (CustomPetColor starColorParam in starColorParams)
		{
			if (starColorParam != null)
			{
				ProtoFactory.Recycle(starColorParam);
			}
		}
		starColorParams.Clear();
		foreach (CustomPetColor colorParam in colorParams)
		{
			if (colorParam != null)
			{
				ProtoFactory.Recycle(colorParam);
			}
		}
		colorParams.Clear();
		ResetTalentDna();
		dnas = null;
		laborScores = null;
		ResetMountSpeed();
		ResetLaborTalent();
		ResetCatchItem();
		ResetFavorLevel();
		ResetSourceLevel();
	}
}
