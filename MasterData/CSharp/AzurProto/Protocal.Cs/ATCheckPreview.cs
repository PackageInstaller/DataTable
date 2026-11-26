using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ATCheckPreview : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__attrBonus;

	private int? __pbn__traitBonus;

	private int? __pbn__totalBonus;

	private int? __pbn__optionId;

	private int? __pbn__difficulty;

	private float? __pbn__probability;

	[ProtoMember(1)]
	public int attrBonus
	{
		get
		{
			return __pbn__attrBonus.GetValueOrDefault();
		}
		set
		{
			__pbn__attrBonus = value;
		}
	}

	[ProtoMember(2)]
	public int traitBonus
	{
		get
		{
			return __pbn__traitBonus.GetValueOrDefault();
		}
		set
		{
			__pbn__traitBonus = value;
		}
	}

	[ProtoMember(3)]
	public int totalBonus
	{
		get
		{
			return __pbn__totalBonus.GetValueOrDefault();
		}
		set
		{
			__pbn__totalBonus = value;
		}
	}

	[ProtoMember(4)]
	public int optionId
	{
		get
		{
			return __pbn__optionId.GetValueOrDefault();
		}
		set
		{
			__pbn__optionId = value;
		}
	}

	[ProtoMember(5, Name = "difficulty")]
	public int difficulty
	{
		get
		{
			return __pbn__difficulty.GetValueOrDefault();
		}
		set
		{
			__pbn__difficulty = value;
		}
	}

	[ProtoMember(6, Name = "probability")]
	public float probability
	{
		get
		{
			return __pbn__probability.GetValueOrDefault();
		}
		set
		{
			__pbn__probability = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAttrBonus(int attrBonus)
	{
		if (!ProtoPoolBase.CheckDefault(attrBonus))
		{
			this.attrBonus = attrBonus;
		}
	}

	public bool ShouldSerializeAttrBonus()
	{
		return __pbn__attrBonus.HasValue;
	}

	public void ResetAttrBonus()
	{
		__pbn__attrBonus = null;
	}

	public void SetTraitBonus(int traitBonus)
	{
		if (!ProtoPoolBase.CheckDefault(traitBonus))
		{
			this.traitBonus = traitBonus;
		}
	}

	public bool ShouldSerializeTraitBonus()
	{
		return __pbn__traitBonus.HasValue;
	}

	public void ResetTraitBonus()
	{
		__pbn__traitBonus = null;
	}

	public void SetTotalBonus(int totalBonus)
	{
		if (!ProtoPoolBase.CheckDefault(totalBonus))
		{
			this.totalBonus = totalBonus;
		}
	}

	public bool ShouldSerializeTotalBonus()
	{
		return __pbn__totalBonus.HasValue;
	}

	public void ResetTotalBonus()
	{
		__pbn__totalBonus = null;
	}

	public void SetOptionId(int optionId)
	{
		if (!ProtoPoolBase.CheckDefault(optionId))
		{
			this.optionId = optionId;
		}
	}

	public bool ShouldSerializeOptionId()
	{
		return __pbn__optionId.HasValue;
	}

	public void ResetOptionId()
	{
		__pbn__optionId = null;
	}

	public void SetDifficulty(int difficulty)
	{
		if (!ProtoPoolBase.CheckDefault(difficulty))
		{
			this.difficulty = difficulty;
		}
	}

	public bool ShouldSerializeDifficulty()
	{
		return __pbn__difficulty.HasValue;
	}

	public void ResetDifficulty()
	{
		__pbn__difficulty = null;
	}

	public void SetProbability(float probability)
	{
		if (!ProtoPoolBase.CheckDefault(probability))
		{
			this.probability = probability;
		}
	}

	public bool ShouldSerializeProbability()
	{
		return __pbn__probability.HasValue;
	}

	public void ResetProbability()
	{
		__pbn__probability = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAttrBonus();
		ResetTraitBonus();
		ResetTotalBonus();
		ResetOptionId();
		ResetDifficulty();
		ResetProbability();
	}
}
