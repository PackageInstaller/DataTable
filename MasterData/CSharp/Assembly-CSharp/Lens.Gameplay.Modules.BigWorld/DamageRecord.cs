using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Utility;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class DamageRecord : IClass, IDamageRecord, IDisposable
{
	public EntityHandle attacker;

	public float damage;

	public Vector3 position;

	public MyFloat time;

	public EDamageType type;

	public EDamageElementalType damageElementalType;

	public int dmgSkillId;

	public bool isCritical;

	public Vector3 direction;

	public int elementId;

	public ulong uniqueId;

	public float restraintValue;

	public EntityHandle TargetEntity;

	public bool IsLockBlood;

	public float RealDamage;

	public int ExpectedHpChange;

	public int BreakItemDmgRate = 10000;

	public int shieldID = -1;

	public MyFloat shieldChg;

	public List<int> tags = new List<int>();

	public bool forceSync;

	public float preShieldDamage;

	public float shieldedValue;

	public string formula;

	public string hpLockDesc;

	public bool isBreak;

	public int criticalRandom;

	public float hpBefore;

	public float hpAfter;

	public int damageCategory;

	public uint objIndex { get; set; }

	public int version { get; set; }

	float IDamageRecord.damage
	{
		get
		{
			return (MyFloat)damage;
		}
		set
		{
			damage = value;
		}
	}

	ICombatNumericalUnit IDamageRecord.attacker
	{
		get
		{
			return attacker?.GetEntity<AliveEntity>();
		}
		set
		{
			attacker = ((AliveEntity)value)?.CncBindHandle;
		}
	}

	int IDamageRecord.dmgSkillId
	{
		get
		{
			return dmgSkillId;
		}
		set
		{
			dmgSkillId = value;
		}
	}

	bool IDamageRecord.IsLockBlood
	{
		get
		{
			return IsLockBlood;
		}
		set
		{
			IsLockBlood = value;
		}
	}

	int IDamageRecord.RealDamage
	{
		get
		{
			return (int)RealDamage;
		}
		set
		{
			RealDamage = value;
		}
	}

	int IDamageRecord.ExpectedHpChange
	{
		get
		{
			return ExpectedHpChange;
		}
		set
		{
			ExpectedHpChange = value;
		}
	}

	float IDamageRecord.restraintValue
	{
		get
		{
			return restraintValue;
		}
		set
		{
			restraintValue = value;
		}
	}

	int IDamageRecord.elementId
	{
		get
		{
			return elementId;
		}
		set
		{
			elementId = value;
		}
	}

	ulong IDamageRecord.uniqueId
	{
		get
		{
			return uniqueId;
		}
		set
		{
			uniqueId = value;
		}
	}

	bool IDamageRecord.forceSync
	{
		get
		{
			return forceSync;
		}
		set
		{
			forceSync = value;
		}
	}

	int IDamageRecord.BreakItemDmgRate
	{
		get
		{
			return BreakItemDmgRate;
		}
		set
		{
			BreakItemDmgRate = value;
		}
	}

	ICombatNumericalUnit IDamageRecord.TargetEntity
	{
		get
		{
			return TargetEntity?.GetEntity<AliveEntity>();
		}
		set
		{
			TargetEntity = ((AliveEntity)value)?.CncBindHandle;
		}
	}

	float IDamageRecord.preShieldDamage
	{
		get
		{
			return preShieldDamage;
		}
		set
		{
			preShieldDamage = value;
		}
	}

	float IDamageRecord.shieldedValue
	{
		get
		{
			return shieldedValue;
		}
		set
		{
			shieldedValue = value;
		}
	}

	string IDamageRecord.formula
	{
		get
		{
			return formula;
		}
		set
		{
			formula = value;
		}
	}

	string IDamageRecord.hpLockDesc
	{
		get
		{
			return hpLockDesc;
		}
		set
		{
			hpLockDesc = value;
		}
	}

	List<int> IDamageRecord.tags => tags;

	bool IDamageRecord.isBreak
	{
		get
		{
			return isBreak;
		}
		set
		{
			isBreak = value;
		}
	}

	int IDamageRecord.damageType
	{
		get
		{
			return (int)type;
		}
		set
		{
			type = (EDamageType)value;
		}
	}

	int IDamageRecord.damageCategory
	{
		get
		{
			return damageCategory;
		}
		set
		{
			damageCategory = value;
		}
	}

	int IDamageRecord.damageElementalType
	{
		get
		{
			return (int)damageElementalType;
		}
		set
		{
			damageElementalType = (EDamageElementalType)value;
		}
	}

	bool IDamageRecord.isCritical
	{
		get
		{
			return isCritical;
		}
		set
		{
			isCritical = value;
		}
	}

	int IDamageRecord.criticalRandom
	{
		get
		{
			return criticalRandom;
		}
		set
		{
			criticalRandom = value;
		}
	}

	float IDamageRecord.hpBefore
	{
		get
		{
			return hpBefore;
		}
		set
		{
			hpBefore = value;
		}
	}

	float IDamageRecord.hpAfter
	{
		get
		{
			return hpAfter;
		}
		set
		{
			hpAfter = value;
		}
	}

	public void OnReset()
	{
		dmgSkillId = 0;
		shieldID = -1;
		shieldChg = 0;
		damage = 0f;
		RealDamage = 0f;
		ExpectedHpChange = 0;
		tags.Clear();
		elementId = 0;
		uniqueId = 0uL;
		TargetEntity = null;
		forceSync = false;
		preShieldDamage = 0f;
		shieldedValue = 0f;
		formula = null;
		hpLockDesc = null;
		BreakItemDmgRate = 10000;
		isBreak = false;
		criticalRandom = 0;
		hpBefore = 0f;
		hpAfter = 0f;
		damageCategory = 0;
		type = EDamageType.None;
		damageElementalType = EDamageElementalType.None;
		isCritical = false;
	}

	public void Dispose()
	{
		ClassManager.Free(this);
	}

	void IDamageRecord.AddTag(int tag)
	{
		tags.Add(tag);
	}

	void IDamageRecord.AddTags(List<int> addTags)
	{
		if (addTags != null)
		{
			for (int i = 0; i < addTags.Count; i++)
			{
				tags.Add(addTags.get_Item(i));
			}
		}
	}
}
