using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class DamageRecordProperty : BaseProperty
{
	public const int CAPACITY = 20;

	private int recordsCount;

	public DamageRecord[] attackerRecords { get; private set; }

	public DamageRecord latestRecord
	{
		get
		{
			if (recordsTail != -1)
			{
				return attackerRecords[recordsTail];
			}
			return null;
		}
	}

	public EntityHandle latestAttacker { get; set; }

	public int recordsTail { get; private set; }

	public int latestDamagedFrame { get; private set; }

	public MyFloat latestDamagedTime { get; private set; }

	public bool risingDamageText { get; private set; }

	public bool independenceRisingDamageText { get; private set; }

	public float linkDmg { get; private set; }

	public event Action<int, AliveData, MyFloat> damageTextHandle;

	public void SetLinkDmg(float linkDmg)
	{
		this.linkDmg = linkDmg;
	}

	public DamageRecordProperty()
	{
		if (attackerRecords == null)
		{
			DamageRecord[] array = (attackerRecords = new DamageRecord[20]);
		}
		recordsTail = -1;
		recordsCount = 0;
		latestDamagedFrame = -1;
		latestAttacker = null;
		latestDamagedTime = 0;
		risingDamageText = false;
		independenceRisingDamageText = false;
	}

	public DamageRecord DealDamage(EntityHandle attacker, MyFloat damage, BaseElement element, EDamageType type = EDamageType.MeleePhysical, EDamageElementalType eType = EDamageElementalType.None, int skillGroupId = 0, bool isCritical = false, int shieldID = -1, MyFloat shieldChg = default(MyFloat))
	{
		recordsCount = MyMath.Min(recordsCount + 1, 20);
		recordsTail = (recordsTail + 1) % 20;
		latestDamagedTime = TimeManager.globalTime.ToFloat();
		DamageRecord damageRecord = null;
		damageRecord = ((attackerRecords[recordsTail] == null) ? ClassManager.Get<DamageRecord>() : attackerRecords[recordsTail]);
		damageRecord.tags.Clear();
		damageRecord.isBreak = false;
		damageRecord.preShieldDamage = 0f;
		damageRecord.shieldedValue = 0f;
		damageRecord.formula = null;
		damageRecord.hpLockDesc = null;
		damageRecord.criticalRandom = 0;
		damageRecord.hpBefore = 0f;
		damageRecord.hpAfter = 0f;
		damageRecord.damageCategory = 0;
		damageRecord.attacker = attacker;
		damageRecord.damage = damage;
		damageRecord.ExpectedHpChange = 0;
		damageRecord.time = TimeManager.globalTime.ToFloat();
		damageRecord.type = type;
		damageRecord.damageElementalType = eType;
		damageRecord.isCritical = isCritical;
		damageRecord.dmgSkillId = skillGroupId;
		damageRecord.elementId = element.elementId;
		damageRecord.uniqueId = element.uniqueId;
		damageRecord.shieldID = shieldID;
		damageRecord.shieldChg = shieldChg;
		attackerRecords[recordsTail] = damageRecord;
		latestAttacker = attacker;
		return damageRecord;
	}

	public void Heal(MyFloat num, AliveData attacker)
	{
		damageTextHandle?.Invoke(3, attacker, num);
	}

	public void Immune(AliveData attacker)
	{
		damageTextHandle?.Invoke(4, attacker, 0);
	}

	public DamageRecord GetRecord(int index)
	{
		return attackerRecords[(recordsTail + index) % 20];
	}

	public void SetRisingDamageText(bool show)
	{
		risingDamageText = show;
	}

	public void SetIndependenceRisingDamageText(bool show)
	{
		independenceRisingDamageText = show;
	}

	public void Shield(MyFloat num)
	{
	}

	public void Shield()
	{
	}

	public override void OnReset()
	{
		base.OnReset();
		risingDamageText = false;
		independenceRisingDamageText = false;
		recordsTail = -1;
		recordsCount = 0;
		latestDamagedFrame = -1;
		latestDamagedTime = 0;
		linkDmg = 0f;
		latestAttacker = null;
		for (int i = 0; i < attackerRecords.Length; i++)
		{
			if (attackerRecords[i] != null)
			{
				ClassManager.Free(attackerRecords[i]);
				attackerRecords[i] = null;
			}
		}
		damageTextHandle = null;
	}
}
