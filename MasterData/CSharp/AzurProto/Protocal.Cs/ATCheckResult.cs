using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ATCheckResult : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__roll;

	private int? __pbn__attrBonus;

	private int? __pbn__traitBonus;

	private int? __pbn__totalBonus;

	private int? __pbn__total;

	private int? __pbn__optionId;

	private int? __pbn__difficulty;

	private bool? __pbn__success;

	[ProtoMember(1, Name = "roll")]
	public int roll
	{
		get
		{
			return __pbn__roll.GetValueOrDefault();
		}
		set
		{
			__pbn__roll = value;
		}
	}

	[ProtoMember(2)]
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

	[ProtoMember(3)]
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

	[ProtoMember(4)]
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

	[ProtoMember(5, Name = "total")]
	public int total
	{
		get
		{
			return __pbn__total.GetValueOrDefault();
		}
		set
		{
			__pbn__total = value;
		}
	}

	[ProtoMember(6)]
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

	[ProtoMember(7, Name = "difficulty")]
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

	[ProtoMember(8, Name = "success")]
	public bool success
	{
		get
		{
			return __pbn__success == true;
		}
		set
		{
			__pbn__success = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRoll(int roll)
	{
		if (!ProtoPoolBase.CheckDefault(roll))
		{
			this.roll = roll;
		}
	}

	public bool ShouldSerializeRoll()
	{
		return __pbn__roll.HasValue;
	}

	public void ResetRoll()
	{
		__pbn__roll = null;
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

	public void SetTotal(int total)
	{
		if (!ProtoPoolBase.CheckDefault(total))
		{
			this.total = total;
		}
	}

	public bool ShouldSerializeTotal()
	{
		return __pbn__total.HasValue;
	}

	public void ResetTotal()
	{
		__pbn__total = null;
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

	public void SetSuccess(bool success)
	{
		if (!ProtoPoolBase.CheckDefault(success))
		{
			this.success = success;
		}
	}

	public bool ShouldSerializeSuccess()
	{
		return __pbn__success.HasValue;
	}

	public void ResetSuccess()
	{
		__pbn__success = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRoll();
		ResetAttrBonus();
		ResetTraitBonus();
		ResetTotalBonus();
		ResetTotal();
		ResetOptionId();
		ResetDifficulty();
		ResetSuccess();
	}
}
