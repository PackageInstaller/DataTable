using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Args;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SummonProperty : BaseProperty
{
	private Dictionary<ESummonCountType, SummonCounterData> m_summonCounterDatas = new Dictionary<ESummonCountType, SummonCounterData>(4);

	public EntityHandle owner { get; private set; }

	public float summonTime { get; private set; }

	public float totalTime { get; private set; }

	public bool dieWithOwner { get; private set; }

	public CommonSummonAgent summonAgent { get; private set; }

	public bool dieWithOutBattle { get; private set; }

	public int dieOutTimeSkill { get; private set; }

	public int dieOutMaxCountSkill { get; private set; }

	public int dieWithChangeHeroSkill { get; private set; }

	public int dieWithOwnerSkill { get; private set; }

	public bool dieWithChangeHero { get; private set; }

	public bool customDieEffect { get; private set; }

	public DeadStateArgs.EEffectStageType dieEffectStageType { get; private set; }

	public string dieEffectMediaPack { get; private set; }

	public int dieFadeDuration { get; private set; }

	public string dieStateName { get; private set; }

	public int counterId { get; private set; }

	public bool isCombot { get; private set; }

	public bool isSkillBornShowEnd { get; private set; }

	public bool itemUseHpBar { get; private set; }

	public Vector3 itemHpBarOffset { get; private set; }

	public CustomBattleVerifyInfo verifyInfo { get; private set; }

	public ESummonedEntityType summonType { get; private set; }

	public ESummonInheritType summonInheritType { get; private set; }

	public ESummonCountType summonCountType { get; private set; }

	public int summonSkillId { get; private set; }

	public bool followOwnerControl { get; private set; } = true;

	public int GetSummonCount(int configId, ESummonCountType countType)
	{
		if (m_summonCounterDatas.TryGetValue(countType, out var value))
		{
			return value.GetSummonCount(configId);
		}
		return 0;
	}

	public void GetSummonedEntities(List<EntityHandle> targets)
	{
		if (m_summonCounterDatas.TryGetValue(ESummonCountType.SkillOrElement, out var value))
		{
			value.GetSummonedEntities(targets);
		}
		if (m_summonCounterDatas.TryGetValue(ESummonCountType.SummonId, out var value2))
		{
			value2.GetSummonedEntities(targets);
		}
	}

	public void SetSummonAgent(CommonSummonAgent agent)
	{
		summonAgent = agent;
	}

	public bool IsSummon()
	{
		return summonAgent != null;
	}

	public void SetVerifyInfo(CustomBattleVerifyInfo verifyInfo)
	{
		this.verifyInfo = verifyInfo;
	}

	public void SetBornSkillShowEnd(bool flag)
	{
		isSkillBornShowEnd = flag;
	}

	public void SetCounterId(int counterId)
	{
		this.counterId = counterId;
	}

	public void SetOwner(EntityHandle e)
	{
		if (e.entity is IndependentEntity independentEntity)
		{
			owner = independentEntity.data.owner;
		}
		else
		{
			owner = e;
		}
	}

	public void InitSummonPropertyBySkillConfig(int skillId, long behaviorIndex)
	{
		ConfigSkillControlConfig skillControlConfig = SkillConfigManager.GetSkillControlConfig(skillId);
		if (!(skillControlConfig != null))
		{
			return;
		}
		foreach (ConfigSkillPlayerData skillPlayer in skillControlConfig.skillControlData.skillPlayers)
		{
			if (skillPlayer == null)
			{
				continue;
			}
			foreach (ConfigBehaviorlineTrackControlData item in skillPlayer.skillTrackDatas.AsRealConfigArray<ConfigBehaviorlineTrackControlData>())
			{
				if (item == null || item.mute)
				{
					continue;
				}
				foreach (ConfigBehaviorlineControlData item2 in item.behaviorlineControl)
				{
					if (!(item != null) || item2.behaviorList.Count <= 0)
					{
						continue;
					}
					foreach (UObjectId behavior in item2.behaviorList)
					{
						IConfigSkillBehaviorData realConfig;
						using ConfigInterfaceHandle configInterfaceHandle = behavior.ReadAsInterface<IConfigSkillBehaviorData>(out realConfig);
						if (configInterfaceHandle.isValid && realConfig.behaviorIndex == behaviorIndex && realConfig is ConfigSummonBehaviorData configSummonBehaviorData)
						{
							dieWithOwner = configSummonBehaviorData.dieWithOwner;
							dieWithChangeHero = configSummonBehaviorData.dieWithChangeHero;
							dieWithOutBattle = configSummonBehaviorData.dieWithOutBattle;
							dieOutTimeSkill = configSummonBehaviorData.dieOutTimeSkill;
							dieOutMaxCountSkill = configSummonBehaviorData.dieOutMaxCountSkill;
							dieWithOwnerSkill = configSummonBehaviorData.dieWithOwnerSkill;
							dieWithChangeHeroSkill = configSummonBehaviorData.dieWithOwnerSkill;
							summonTime = (float)configSummonBehaviorData.summonLifeTime / 1000f;
							isCombot = configSummonBehaviorData.isCombo;
							followOwnerControl = configSummonBehaviorData.followOwnerControl;
							customDieEffect = configSummonBehaviorData.customDieEffect;
							dieFadeDuration = configSummonBehaviorData.dieFadeDuration;
							dieStateName = configSummonBehaviorData.dieStateName;
							dieEffectMediaPack = configSummonBehaviorData.dieEffectMediaPack;
							dieEffectStageType = configSummonBehaviorData.dieEffectStageType;
							itemUseHpBar = configSummonBehaviorData.itemUseHpBar;
							itemHpBarOffset = configSummonBehaviorData.itemHpBarOffset;
							totalTime = summonTime;
						}
					}
				}
			}
		}
	}

	public void InitSummonPropertyByElementConfig(int elementId)
	{
		ConfigTSummonElementParams value = SkillConfigManager.GetElement(elementId).TryReadAs<ConfigTSummonElementParams>();
		if (value != null)
		{
			dieWithOwner = value.dieWithOwner;
			dieWithChangeHero = value.dieWithChangeHero;
			dieWithOutBattle = value.dieWithOutBattle;
			dieOutTimeSkill = value.dieOutTimeSkill;
			dieOutMaxCountSkill = value.dieOutMaxCountSkill;
			dieWithOwnerSkill = value.dieWithOwnerSkill;
			dieWithChangeHeroSkill = value.dieWithOwnerSkill;
			summonTime = (float)value.summonLifeTime / 1000f;
			isCombot = value.isCombo;
			followOwnerControl = value.followOwnerControl;
			itemUseHpBar = value.itemUseHpBar;
			itemHpBarOffset = value.itemHpBarOffset;
			totalTime = summonTime;
		}
	}

	public void SetDieWithOwner(bool die)
	{
		dieWithOwner = die;
	}

	public void SetDieWithOutBattle(bool die)
	{
		dieWithOutBattle = die;
	}

	public void SetDieWithChangeHero(bool die)
	{
		dieWithChangeHero = die;
	}

	public void SetSummonTime(float time)
	{
		summonTime = time;
	}

	public ulong GetAndRemoveEarlyEntity(int counterId, ESummonCountType summonCountType)
	{
		if (m_summonCounterDatas.TryGetValue(summonCountType, out var value))
		{
			return value.GetAndRemoveEarlyEntity(counterId);
		}
		return 0uL;
	}

	public void AddSummonedEntity(int counterId, ulong uid, ESummonCountType summonCountType, ulong timeStamp = 0uL)
	{
		AddSummonCounter(summonCountType, counterId, uid, timeStamp);
	}

	private void AddSummonCounter(ESummonCountType summonCountType, int counterId, ulong uid, ulong timeStamp)
	{
		if (m_summonCounterDatas.TryGetValue(summonCountType, out var value))
		{
			value.AddSummon(counterId, uid, timeStamp);
			return;
		}
		value = ClassManager.Get<SummonCounterData>();
		value.SetSummonCountType(summonCountType);
		value.AddSummon(counterId, uid, timeStamp);
		m_summonCounterDatas.Add(summonCountType, value);
	}

	public void RemoveSummonedEntity(ulong uuid, int configId, ESummonCountType summonCountType)
	{
		if (m_summonCounterDatas.TryGetValue(summonCountType, out var value))
		{
			value.RemoveSummon(configId, uuid);
		}
	}

	public void SetFollowOwnerControl(bool followOwnerControl)
	{
		this.followOwnerControl = followOwnerControl;
	}

	public void SetSummonType(ESummonedEntityType type)
	{
		summonType = type;
	}

	public void SetSummonInheritType(ESummonInheritType type)
	{
		summonInheritType = type;
	}

	public void SetSummonCountType(ESummonCountType type)
	{
		summonCountType = type;
	}

	public void SetSummonSkillId(int skillId)
	{
		summonSkillId = skillId;
	}

	private void RemoveAllSummonedEntities()
	{
		foreach (KeyValuePair<ESummonCountType, SummonCounterData> summonCounterData in m_summonCounterDatas)
		{
			ClassManager.Free(summonCounterData.Value);
		}
		m_summonCounterDatas.Clear();
	}

	public override void OnReset()
	{
		if (Macro.IsBattleSimulator)
		{
			RemoveAllSummonedEntities();
			if (IsSummon())
			{
				if (owner != null && owner.IsValid())
				{
					owner.GetData<AliveData>().summonProperty.RemoveSummonedEntity(aliveData.UUID, counterId, summonCountType);
				}
				ClassManager.Free(summonAgent);
				summonAgent = null;
			}
		}
		base.OnReset();
		dieWithOwner = false;
		dieWithChangeHero = false;
		dieWithOutBattle = false;
		summonType = ESummonedEntityType.Enemy;
		summonInheritType = ESummonInheritType.Attribute;
		summonCountType = ESummonCountType.SkillOrElement;
		summonSkillId = 0;
		isSkillBornShowEnd = false;
		customDieEffect = false;
		dieEffectStageType = DeadStateArgs.EEffectStageType.None;
		dieEffectMediaPack = string.Empty;
		dieFadeDuration = 0;
		dieStateName = string.Empty;
		itemUseHpBar = false;
		itemHpBarOffset = Vector3.zero;
		followOwnerControl = true;
		if (summonAgent != null)
		{
			ClassManager.Free(summonAgent);
			summonAgent = null;
		}
		owner = null;
		totalTime = 0f;
		dieOutTimeSkill = 0;
		dieOutMaxCountSkill = 0;
		dieWithOwnerSkill = 0;
		dieWithChangeHeroSkill = 0;
		counterId = 0;
		verifyInfo = default;
		summonTime = 0f;
		isCombot = false;
	}
}
