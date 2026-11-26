using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SPSystem : ISystem, IClass, IUpdate, ITransmit
{
	private const float UPDATE_INTERVAL = 0.1f;

	private EntityHandle m_entityHandle;

	private float m_updateTimer;

	private float m_lockGetTimer;

	private Dictionary<ulong, double> m_recoverTimerMap = new Dictionary<ulong, double>();

	private TDSkillsubLogic m_skillSubLogic;

	private float m_kiboPassiveRegen;

	private int m_kiboBeHitSpPercent1;

	private int m_kiboBeHitSpPercent2;

	private int m_kiboBeHitSpValuek;

	private int m_kiboBeHitSpValueb;

	private float m_kiboBeHitSpMax;

	private KiBoEntity kibo;

	private AliveEntity m_entity => m_entityHandle.GetEntity<AliveEntity>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "SPSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public void OnReset()
	{
		m_entityHandle = null;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
		m_updateTimer = 0.1f;
		InitKiboRingConfig();
	}

	public void InitKiboRingConfig()
	{
		if (m_entity is KiBoEntity kiBoEntity)
		{
			kibo = kiBoEntity;
			m_kiboPassiveRegen = TDGameTable.GetData("KiBo_Passive_Sp_Regen").floatVal;
			m_kiboBeHitSpMax = TDGameTable.GetData("KiBo_Behit_Sp").floatVal;
			m_kiboBeHitSpPercent1 = TDGameTable.GetData("KiBo_Behit_Sp_Percent").listVal.get_Item(0);
			m_kiboBeHitSpPercent2 = TDGameTable.GetData("KiBo_Behit_Sp_Percent").listVal.get_Item(1);
			m_kiboBeHitSpValuek = TDGameTable.GetData("KiBo_Behit_Sp_Value").listVal.get_Item(0);
			m_kiboBeHitSpValueb = TDGameTable.GetData("KiBo_Behit_Sp_Value").listVal.get_Item(1);
			SkillProperty.Skill skillBySlot = kiBoEntity.data.skillProperty.GetSkillBySlot(206);
			if (skillBySlot != null)
			{
				m_skillSubLogic = skillBySlot.config;
				kiBoEntity.data.aliveProperty.SetBaseAttribute(6, m_skillSubLogic.kiBoSpMax);
				kiBoEntity.data.aliveProperty.SetBaseAttribute(110, 0f);
				kiBoEntity.data.aliveProperty.SetBaseAttribute(226, 0f);
				kiBoEntity.data.aliveProperty.SetBaseAttribute(105, 0f);
				kiBoEntity.data.aliveProperty.SetBaseAttribute(227, 0f);
				kiBoEntity.data.aliveProperty.SetSp(m_skillSubLogic.kiBoInitialSp, fromServer: true);
			}
			else
			{
				MJLog.LogError("初始化奇波对战能量系统时没找到奇波大招，请检查配置");
			}
		}
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (!m_entity.data.isMainControl || TimeManager.serverPause || !BattleManager.IsInBattle(m_entity.BindHandle))
		{
			return;
		}
		if (m_lockGetTimer > 0f)
		{
			m_lockGetTimer -= deltaTime;
		}
		int num = 0;
		while (deltaTime > 0f && num < 100)
		{
			num++;
			if (m_updateTimer >= deltaTime)
			{
				m_updateTimer -= deltaTime;
				deltaTime = 0f;
			}
			else
			{
				deltaTime -= m_updateTimer;
				m_updateTimer = 0f;
			}
			if (m_updateTimer != 0f)
			{
				continue;
			}
			m_updateTimer = 0.1f;
			EntityHandle entityHandle = m_entity.BindHandle;
			if (m_entity is PetEntity petEntity)
			{
				entityHandle = petEntity.data.heroEntity;
			}
			float num2 = 0f;
			float battlePropertyCurrentValue = m_entity.data.aliveProperty.GetBattlePropertyCurrentValue(227, isRatio: true);
			if (kibo != null)
			{
				KiBoCardProperty.State state = kibo.data.kiBoCardProperty.state;
				if (state == KiBoCardProperty.State.Battle || state == KiBoCardProperty.State.None)
				{
					float battlePropertyCurrentValue2 = kibo.data.aliveProperty.GetBattlePropertyCurrentValue(110);
					num2 = (m_kiboPassiveRegen + battlePropertyCurrentValue2) * 0.1f;
				}
				else if (kibo.data.kiBoCardProperty.state == KiBoCardProperty.State.Card)
				{
					num2 = kibo.data.aliveProperty.GetBattlePropertyCurrentValue(226) * 0.1f;
				}
			}
			else
			{
				num2 = ((EntityManager.ControllingHeroEntity == entityHandle) ? m_entity.data.aliveProperty.GetBattlePropertyCurrentValue(110, isRatio: true) : m_entity.data.aliveProperty.GetBattlePropertyCurrentValue(226, isRatio: true));
				num2 *= 0.1f;
			}
			RecoverSP(TSpElementParams.ERecoverTagType.AutoRecoverySp, num2, num2 * (1f + battlePropertyCurrentValue));
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.OnSkillStart)
		{
			m_recoverTimerMap.Clear();
		}
		if (type == ETransmitType.LockGetSp)
		{
			m_lockGetTimer = m_skillSubLogic.kiBoVersusCoolDown.ToFloat() / 1000.ToFloat();
		}
		if (type == ETransmitType.RecoverSP && args is RecoverSPArgs recoverSPArgs)
		{
			double value;
			if (recoverSPArgs.isAddition)
			{
				RecoverSP(recoverSPArgs.tagType, recoverSPArgs.baseDelta, recoverSPArgs.delta);
				if (DPSRecordManager.outputConsole && recoverSPArgs.tagType != TSpElementParams.ERecoverTagType.AutoRecoverySp && recoverSPArgs.delta > 0f)
				{
					AliveEntity aliveEntity = EntityManager.GetEntity(recoverSPArgs.additionId)?.GetEntity<AliveEntity>();
					_ = $"[{aliveEntity?.data.entityId}-{aliveEntity?.data.configId}-{aliveEntity?.data.configName}]";
					_ = $"[{m_entity.data.entityId}-{m_entity.data.configId}-{m_entity.data.configName}]";
				}
			}
			else if (!m_recoverTimerMap.TryGetValue(recoverSPArgs.id, out value) || (double)TimeManager.localTime - value >= (double)recoverSPArgs.interval)
			{
				m_recoverTimerMap.set_Item(recoverSPArgs.id, (double)TimeManager.localTime);
				RecoverSP(recoverSPArgs.tagType, recoverSPArgs.baseDelta, recoverSPArgs.delta);
				if (DPSRecordManager.outputConsole && recoverSPArgs.tagType != TSpElementParams.ERecoverTagType.AutoRecoverySp)
				{
					_ = recoverSPArgs.delta;
					_ = 0f;
				}
				if (!recoverSPArgs.isAddition && m_entity is HeroEntity heroEntity)
				{
					recoverSPArgs.isAddition = true;
					recoverSPArgs.additionId = m_entity.data.entityId;
					float baseDelta = recoverSPArgs.baseDelta;
					float delta = recoverSPArgs.delta;
					float petDelta = recoverSPArgs.petDelta;
					PetEntity petEntity = heroEntity.data?.petEntity?.GetEntity<PetEntity>();
					if (petEntity != null)
					{
						PetData data = petEntity.data;
						if (data != null && data.isMainControl && petEntity.isAlive)
						{
							recoverSPArgs.delta = petDelta * recoverSPArgs.mainPetSharePercent * (1f + GetPetSpGetUp(petEntity, recoverSPArgs));
							petEntity.Transmit(ETransmitType.RecoverSP, recoverSPArgs);
						}
					}
					foreach (EntityHandle aliveHero in EntityManager.GetAliveHeros())
					{
						HeroEntity entity = aliveHero.GetEntity<HeroEntity>();
						if (!entity.data.isMainControl || entity.data.entityId == heroEntity.data?.entityId || !(recoverSPArgs.sharePercent > 0f))
						{
							continue;
						}
						recoverSPArgs.delta = delta * recoverSPArgs.sharePercent;
						recoverSPArgs.baseDelta = baseDelta * recoverSPArgs.sharePercent;
						entity.Transmit(ETransmitType.RecoverSP, recoverSPArgs);
						PetEntity petEntity2 = entity.data?.petEntity?.GetEntity<PetEntity>();
						if (petEntity2 != null)
						{
							PetData data = petEntity2.data;
							if (data != null && data.isMainControl && petEntity2.isAlive)
							{
								recoverSPArgs.delta = petDelta * recoverSPArgs.petSharePercent * (1f + GetPetSpGetUp(petEntity2, recoverSPArgs));
								petEntity2.Transmit(ETransmitType.RecoverSP, recoverSPArgs);
							}
						}
					}
				}
			}
		}
		if (type == ETransmitType.RecoverKiboSP && args is RecoverKiboSPArgs recoverKiboSPArgs)
		{
			float battlePropertyCurrentValue = m_entity.data.aliveProperty.GetBattlePropertyCurrentValue(105, isRatio: true);
			if (recoverKiboSPArgs.isAttacker)
			{
				RecoverSP(TSpElementParams.ERecoverTagType.AttackRecoverySp, recoverKiboSPArgs.recoverSp, recoverKiboSPArgs.recoverSp * (1f + battlePropertyCurrentValue));
				return;
			}
			float num = (recoverKiboSPArgs.baseDamage * (float)m_kiboBeHitSpPercent1 + recoverKiboSPArgs.damage * (float)m_kiboBeHitSpPercent2) / ((float)m_kiboBeHitSpValuek * recoverKiboSPArgs.level + (float)m_kiboBeHitSpValueb);
			float val = num * (1f + battlePropertyCurrentValue);
			val = Math.Min(m_kiboBeHitSpMax, val);
			RecoverSP(TSpElementParams.ERecoverTagType.AttackRecoverySp, num, val);
		}
	}

	private void RecoverSP(TSpElementParams.ERecoverTagType recoverTagType, float baseDelta, float delta)
	{
		if ((Macro.IsBattleSimulator || Macro.IsKiboDuelSimulator || Macro.IsKiboRingSimulator) && !(m_lockGetTimer > 0f))
		{
			float value = m_entity.data.aliveProperty.sp + delta;
			value = Mathf.Clamp(value, 0f, m_entity.data.aliveProperty.maxSp);
			m_entity.data.aliveProperty.SetSp(value);
			m_entity.data.aliveProperty.spChangeEvent.Invoke(recoverTagType, baseDelta, delta);
		}
	}

	private float GetPetSpGetUp(PetEntity pet, RecoverSPArgs args)
	{
		float num = pet.data.aliveProperty.GetBattlePropertyCurrentValue(105, isRatio: true);
		if (args.petUseAtkUp)
		{
			num += pet.data.aliveProperty.GetBattlePropertyCurrentValue(228, isRatio: true);
		}
		return num;
	}
}
