using Lens.Framework.Utility;

namespace Lens.Gameplay.Modules.BigWorld;

public class CombatNumericalCalculation_DpsRecordContext : IDPSRecordContext
{
	private readonly DPSRecordManager.DpsRecordContext _ctx;

	public int skillId
	{
		get
		{
			return _ctx.skillId;
		}
		set
		{
			_ctx.skillId = value;
		}
	}

	public int elementId
	{
		get
		{
			return _ctx.elementId;
		}
		set
		{
			_ctx.elementId = value;
		}
	}

	public float damage
	{
		get
		{
			return _ctx.damage;
		}
		set
		{
			_ctx.damage = (int)value;
		}
	}

	public float rDamage
	{
		get
		{
			return _ctx.rDamage;
		}
		set
		{
			_ctx.rDamage = value;
		}
	}

	public float atk
	{
		get
		{
			return _ctx.atk;
		}
		set
		{
			_ctx.atk = value;
		}
	}

	public float pDef
	{
		get
		{
			return _ctx.pDef;
		}
		set
		{
			_ctx.pDef = value;
		}
	}

	float IDPSRecordContext.mDef { get; set; }

	public MyFloat mDef => 0;

	public float pDmgUp
	{
		get
		{
			return _ctx.pDmgUp;
		}
		set
		{
			_ctx.pDmgUp = value;
		}
	}

	public float pDefUp
	{
		get
		{
			return _ctx.pDefUp;
		}
		set
		{
			_ctx.pDefUp = value;
		}
	}

	float IDPSRecordContext.phyDmgUp { get; set; }

	float IDPSRecordContext.phyDef { get; set; }

	float IDPSRecordContext.magDmgUp { get; set; }

	float IDPSRecordContext.magDef { get; set; }

	public MyFloat phyDmgUp => 0;

	public MyFloat phyDef => 0;

	public MyFloat magDmgUp => 0;

	public MyFloat magDef => 0;

	public float dmgUp
	{
		get
		{
			return _ctx.dmgUp;
		}
		set
		{
			_ctx.dmgUp = value;
		}
	}

	public float sDmgUp
	{
		get
		{
			return _ctx.sDmgUp;
		}
		set
		{
			_ctx.sDmgUp = value;
		}
	}

	public float critDmg
	{
		get
		{
			return _ctx.critDmg;
		}
		set
		{
			_ctx.critDmg = value;
		}
	}

	public float critDef
	{
		get
		{
			return _ctx.critDef;
		}
		set
		{
			_ctx.critDef = value;
		}
	}

	public bool isCritical
	{
		get
		{
			return _ctx.isCritical;
		}
		set
		{
			_ctx.isCritical = value;
		}
	}

	public float criticalValue
	{
		get
		{
			return _ctx.criticalValue;
		}
		set
		{
			_ctx.criticalValue = value;
		}
	}

	public float realCriValue
	{
		get
		{
			return _ctx.realCriValue;
		}
		set
		{
			_ctx.realCriValue = value;
		}
	}

	public int criticalRandom
	{
		get
		{
			return _ctx.criticalRandom;
		}
		set
		{
			_ctx.criticalRandom = value;
		}
	}

	public float criticalRateDef
	{
		get
		{
			return _ctx.criticalRateDef;
		}
		set
		{
			_ctx.criticalRateDef = value;
		}
	}

	public float masteryCriValue
	{
		get
		{
			return _ctx.masteryCriValue;
		}
		set
		{
			_ctx.masteryCriValue = value;
		}
	}

	public float skillDmgUp
	{
		get
		{
			return _ctx.skillDmgUp;
		}
		set
		{
			_ctx.skillDmgUp = value;
		}
	}

	public float weaknessRatioUp
	{
		get
		{
			return _ctx.weaknessRatioUp;
		}
		set
		{
			_ctx.weaknessRatioUp = value;
		}
	}

	public float restraintValue
	{
		get
		{
			return _ctx.restraintValue;
		}
		set
		{
			_ctx.restraintValue = value;
		}
	}

	public float attackerRestraintDamageRate
	{
		get
		{
			return _ctx.attackerRestraintDamageRate;
		}
		set
		{
			_ctx.attackerRestraintDamageRate = value;
		}
	}

	public float executorBeRestraintDamageRate
	{
		get
		{
			return _ctx.executorBeRestraintDamageRate;
		}
		set
		{
			_ctx.executorBeRestraintDamageRate = value;
		}
	}

	public float restraintDamageRate
	{
		get
		{
			return _ctx.restraintDamageRate;
		}
		set
		{
			_ctx.restraintDamageRate = value;
		}
	}

	public string formula
	{
		get
		{
			return _ctx.formula;
		}
		set
		{
			_ctx.formula = value;
		}
	}

	public float baseAtk
	{
		get
		{
			return _ctx.baseAtk;
		}
		set
		{
			_ctx.baseAtk = value;
		}
	}

	public bool isBreakState
	{
		get
		{
			return _ctx.isBreakState;
		}
		set
		{
			_ctx.isBreakState = value;
		}
	}

	public float breakDmgUp
	{
		get
		{
			return _ctx.breakDmgUp;
		}
		set
		{
			_ctx.breakDmgUp = value;
		}
	}

	public float breakDirectDmgUp
	{
		get
		{
			return _ctx.breakDirectDmgUp;
		}
		set
		{
			_ctx.breakDirectDmgUp = value;
		}
	}

	public float mastery
	{
		get
		{
			return _ctx.mastery;
		}
		set
		{
			_ctx.mastery = value;
		}
	}

	public float masteryConstant
	{
		get
		{
			return _ctx.masteryConstant;
		}
		set
		{
			_ctx.masteryConstant = value;
		}
	}

	public int damageType
	{
		get
		{
			return (int)_ctx.damageType;
		}
		set
		{
			_ctx.damageType = (EDamageType)value;
		}
	}

	public int damageElementalType
	{
		get
		{
			return (int)_ctx.damageElementalType;
		}
		set
		{
			_ctx.damageElementalType = (EDamageElementalType)value;
		}
	}

	public float weaknessDamageRate
	{
		get
		{
			return _ctx.weaknessDamageRate;
		}
		set
		{
			_ctx.weaknessDamageRate = value;
		}
	}

	public float weaknessSkillDmgUp
	{
		get
		{
			return _ctx.weaknessSkillDmgUp;
		}
		set
		{
			_ctx.weaknessSkillDmgUp = value;
		}
	}

	public float weaknessTypeDmgUp
	{
		get
		{
			return _ctx.weaknessTypeDmgUp;
		}
		set
		{
			_ctx.weaknessTypeDmgUp = value;
		}
	}

	public float weaknessDmgUp
	{
		get
		{
			return _ctx.weaknessDmgUp;
		}
		set
		{
			_ctx.weaknessDmgUp = value;
		}
	}

	public float breakValue
	{
		get
		{
			return _ctx.breakValue;
		}
		set
		{
			_ctx.breakValue = value;
		}
	}

	public float minBreakValue
	{
		get
		{
			return _ctx.minBreakValue;
		}
		set
		{
			_ctx.minBreakValue = value;
		}
	}

	public float maxBreakValue
	{
		get
		{
			return _ctx.maxBreakValue;
		}
		set
		{
			_ctx.maxBreakValue = value;
		}
	}

	public float levelpressure
	{
		get
		{
			return _ctx.levelpressure;
		}
		set
		{
			_ctx.levelpressure = value;
		}
	}

	public bool isMasteryCrit
	{
		get
		{
			return _ctx.isMasteryCrit;
		}
		set
		{
			_ctx.isMasteryCrit = value;
		}
	}

	public float breakAbility
	{
		get
		{
			return _ctx.breakAbility;
		}
		set
		{
			_ctx.breakAbility = value;
		}
	}

	public float breakLevelPressure
	{
		get
		{
			return _ctx.breakLevelPressure;
		}
		set
		{
			_ctx.breakLevelPressure = value;
		}
	}

	public int hitInterruptionLevel
	{
		get
		{
			return _ctx.hitInterruptionLevel;
		}
		set
		{
			_ctx.hitInterruptionLevel = value;
		}
	}

	public int interruptionLevel
	{
		get
		{
			return _ctx.interruptionLevel;
		}
		set
		{
			_ctx.interruptionLevel = value;
		}
	}

	public bool isShielded
	{
		get
		{
			return _ctx.isShielded;
		}
		set
		{
			_ctx.isShielded = value;
		}
	}

	public float shieldedValue
	{
		get
		{
			return _ctx.shieldedValue;
		}
		set
		{
			_ctx.shieldedValue = value;
		}
	}

	public bool isLockBlood
	{
		get
		{
			return _ctx.isLockBlood;
		}
		set
		{
			_ctx.isLockBlood = value;
		}
	}

	public string hpLockDesc
	{
		get
		{
			return _ctx.hpLockDesc;
		}
		set
		{
			_ctx.hpLockDesc = value;
		}
	}

	public float hpRequested
	{
		get
		{
			return _ctx.hpRequested;
		}
		set
		{
			_ctx.hpRequested = value;
		}
	}

	public float hpBefore
	{
		get
		{
			return _ctx.hpBefore;
		}
		set
		{
			_ctx.hpBefore = value;
		}
	}

	public float miscellaneous
	{
		get
		{
			return _ctx.miscellaneous;
		}
		set
		{
			_ctx.miscellaneous = value;
		}
	}

	public ulong elementUniqueId
	{
		get
		{
			return _ctx.elementUniqueId;
		}
		set
		{
			_ctx.elementUniqueId = value;
		}
	}

	public string appendixCategory
	{
		get
		{
			return _ctx.appendixCategory;
		}
		set
		{
			_ctx.appendixCategory = value;
		}
	}

	public string appendixDetails
	{
		get
		{
			return _ctx.appendixDetails;
		}
		set
		{
			_ctx.appendixDetails = value;
		}
	}

	public CombatNumericalCalculation_DpsRecordContext(DPSRecordManager.DpsRecordContext ctx)
	{
		_ctx = ctx;
	}

	public static implicit operator DPSRecordManager.DpsRecordContext(CombatNumericalCalculation_DpsRecordContext wrapper)
	{
		return wrapper._ctx;
	}

	public void OutputRecordContext(int attackerLevel, int executorLevel, int attackerEntityId, int executorEntityId, int sourceEntityId)
	{
		_ctx.OutputRecordContext(attackerLevel, executorLevel, attackerEntityId, executorEntityId);
	}

	public void OutputRealRecordContext(int attackerLevel)
	{
		_ctx.OutputRealRecordContext(attackerLevel);
	}

	public void OutputAppendixContext(int attackerEntityId, int executorEntityId)
	{
		_ctx.OutputAppendixContext(attackerEntityId, executorEntityId);
	}
}
