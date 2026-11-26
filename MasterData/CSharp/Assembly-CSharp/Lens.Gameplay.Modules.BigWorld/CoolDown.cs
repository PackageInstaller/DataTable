using System;
using Lens.Framework.Core;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class CoolDown
{
	public ECoolDownType coolDownType;

	public int chargeMaxCount;

	private int m_currentChargeCount;

	public bool isInfiniteCooldown;

	public float lastCastTime;

	public float coolDownHintTime;

	private MyFloat m_coolDown = MyFloat.Zero;

	public int coolDownCDSlotType;

	private AliveProperty m_ownerAliveProperty;

	private SkillProperty.Skill m_skill;

	internal int ownerEntityId = -1;

	public int currentChargeCount
	{
		get
		{
			if (!isInfiniteCooldown)
			{
				return m_currentChargeCount;
			}
			return chargeMaxCount;
		}
		set
		{
			if (m_currentChargeCount != value)
			{
				m_currentChargeCount = value;
				NotifySkillCooldownChanged();
			}
		}
	}

	public MyFloat coolTime { get; private set; } = 0;

	public MyFloat coolDown
	{
		get
		{
			if (m_ownerAliveProperty != null)
			{
				BattlePropertyData battlePropertyData = m_ownerAliveProperty.GetBattlePropertyData(115);
				if (battlePropertyData != null)
				{
					float num = battlePropertyData.dynamicChangePercentValue.GetValue() + battlePropertyData.dynamicExtraChangeValue.GetValue();
					MyFloat myFloat = MyFloat.Zero;
					if (coolDownCDSlotType > 0)
					{
						BattlePropertyData battlePropertyData2 = m_ownerAliveProperty.GetBattlePropertyData(coolDownCDSlotType);
						if (battlePropertyData2 != null)
						{
							myFloat = battlePropertyData2.dynamicChangePercentValue.GetValue() + battlePropertyData2.dynamicExtraChangeValue.GetValue();
						}
					}
					MyFloat myFloat2 = m_coolDown * (1f + num + myFloat);
					if (Macro.DEBUG_AllSkillCDMultiValue > 0)
					{
						return Math.Max(myFloat2, minCd) * (float)Macro.DEBUG_AllSkillCDMultiValue;
					}
					return Math.Max(myFloat2, minCd);
				}
			}
			if (Macro.DEBUG_AllSkillCDMultiValue > 0)
			{
				return m_coolDown * Macro.DEBUG_AllSkillCDMultiValue;
			}
			return m_coolDown;
		}
	}

	public float minCd => m_coolDown * ((float)skillMinCdPer * 0.0001f);

	public int skillMinCdPer => m_ownerAliveProperty.skillMinCdPer;

	public bool Ready()
	{
		if (coolDownType == ECoolDownType.Default || coolDownType == ECoolDownType.Hint)
		{
			return coolTime <= 0;
		}
		if (coolDownType == ECoolDownType.FixedUseCount)
		{
			if (coolTime <= 0)
			{
				return currentChargeCount > 0;
			}
			return false;
		}
		return currentChargeCount > 0;
	}

	public void SetCoolDown(MyFloat coolDown)
	{
		m_coolDown = coolDown;
	}

	public void SetCoolTime(MyFloat coolTime)
	{
		bool flag = InCD();
		MyFloat myFloat = this.coolTime;
		this.coolTime = coolTime;
		bool flag2 = InCD();
		if (flag != flag2 || myFloat != this.coolTime)
		{
			NotifySkillCooldownChanged();
		}
	}

	public void SetAliveProperty(AliveProperty aliveProperty)
	{
		m_ownerAliveProperty = aliveProperty;
	}

	public void SetOwner(SkillProperty.Skill skill)
	{
		m_skill = skill;
	}

	public bool InCD()
	{
		if (coolDownType == ECoolDownType.Default || coolDownType == ECoolDownType.Hint || coolDownType == ECoolDownType.FixedUseCount)
		{
			return coolTime > 0;
		}
		if (currentChargeCount >= chargeMaxCount)
		{
			return coolTime > 0;
		}
		return true;
	}

	public void RefreshCoolTime(MyFloat dt)
	{
		RefreshCoolTimeCore(dt, TimeManager.globalTime);
	}

	public void RefreshCoolTimeRecord(MyFloat dt)
	{
		RefreshCoolTimeCore(dt, Singleton<RecordInputManager>.Instance.GetRecordGlobalTime(ownerEntityId));
	}

	private void RefreshCoolTimeCore(MyFloat dt, float cdNow)
	{
		bool flag = InCD();
		if (coolDownType == ECoolDownType.Default || coolDownType == ECoolDownType.Hint)
		{
			coolTime -= dt;
			if (coolDownType == ECoolDownType.Hint && coolTime <= 0)
			{
				currentChargeCount = chargeMaxCount;
				lastCastTime = cdNow - coolDownHintTime;
			}
		}
		else if (coolDownType == ECoolDownType.FixedUseCount)
		{
			coolTime -= dt;
		}
		else
		{
			if (currentChargeCount >= chargeMaxCount)
			{
				return;
			}
			coolTime -= dt;
			if (coolTime <= 0 && currentChargeCount < chargeMaxCount)
			{
				coolTime = coolDown;
				currentChargeCount++;
			}
		}
		bool flag2 = InCD();
		if (flag != flag2 || (flag2 && dt < 0))
		{
			NotifySkillCooldownChanged();
		}
	}

	[BlackList]
	public void Cast(bool costHint)
	{
		if (coolDownType != ECoolDownType.Hint || costHint)
		{
			Cast();
		}
	}

	public void Cast()
	{
		float skillCdTime = Singleton<RecordInputManager>.Instance.GetSkillCdTime(ownerEntityId);
		bool flag = skillCdTime - lastCastTime > coolDownHintTime;
		if (coolDownType == ECoolDownType.Default)
		{
			coolTime = coolDown;
		}
		else if (coolDownType == ECoolDownType.Charge)
		{
			if (currentChargeCount > 0)
			{
				currentChargeCount--;
				if (coolTime <= 0)
				{
					coolTime = coolDown;
				}
			}
		}
		else if (coolDownType == ECoolDownType.Hint)
		{
			if (flag)
			{
				currentChargeCount = chargeMaxCount;
				currentChargeCount--;
				lastCastTime = skillCdTime;
			}
			else
			{
				currentChargeCount--;
				if (currentChargeCount <= 0)
				{
					currentChargeCount = 0;
					coolTime = coolDown;
				}
			}
		}
		else if (coolDownType == ECoolDownType.FixedUseCount)
		{
			currentChargeCount--;
			if (currentChargeCount <= 0)
			{
				currentChargeCount = 0;
			}
			coolTime = coolDown;
		}
		if (InCD())
		{
			NotifySkillCooldownChanged();
		}
	}

	public void SetCurrentCoolTime(MyFloat coolTime)
	{
		bool flag = InCD();
		MyFloat myFloat = this.coolTime;
		if (coolTime == 0)
		{
			if (Singleton<RecordInputManager>.Instance.IsRecordOrReplayEntity(ownerEntityId))
			{
				RefreshCoolTimeRecord(this.coolTime);
			}
			else
			{
				RefreshCoolTime(this.coolTime);
			}
		}
		else
		{
			this.coolTime = coolTime;
		}
		bool flag2 = InCD();
		if (flag != flag2 || myFloat != this.coolTime)
		{
			NotifySkillCooldownChanged();
		}
	}

	private void NotifySkillCooldownChanged()
	{
		m_skill?.owner?.GetEntity<AliveEntity>()?.data?.skillProperty?.NotifySkillCooldownChanged();
	}

	public void OnReset()
	{
		coolTime = 0;
		lastCastTime = -1f;
		m_ownerAliveProperty = null;
		m_skill = null;
		ownerEntityId = -1;
		isInfiniteCooldown = false;
	}
}
