using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleGuideManager : Singleton<BattleGuideManager>
{
	private readonly List<TriggerGuideParamEventArgs> m_bufferedGuideArgs = new List<TriggerGuideParamEventArgs>();

	private bool m_enable;

	private int m_delayID;

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
	}

	public override void EnterGame()
	{
		base.EnterGame();
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.ExitBattle, ExitBattle);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.CDReady, OnCDReady);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnCanCatch, OnCanCatch);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnCanWeakBreak, OnCanWeakBreak);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnCanCounter, OnCanCounter);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnCanEnterWitchTime, OnCanEnterWitchTime);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnEnterWitchTime, OnEnterWitchTime);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnSkillStart, OnSkillStart);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnElementInjected, OnElementInjected);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnDead, OnDead);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleStateChange, OnBattleStateChange);
		EventManager.AddEvent(EEventType.TriggerSuccessCatchKibo, TriggerSuccessCatchKibo);
		DriveManager.AddDrive(EExternalDrive.SystemUnlock, OnSystemUnlock);
	}

	public override void ExitGame()
	{
		base.ExitGame();
		ExitBattle();
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.ExitBattle, ExitBattle);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.CDReady, OnCDReady);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnCanCatch, OnCanCatch);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnCanWeakBreak, OnCanWeakBreak);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnCanCounter, OnCanCounter);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnCanEnterWitchTime, OnCanEnterWitchTime);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnEnterWitchTime, OnEnterWitchTime);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnSkillStart, OnSkillStart);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnElementInjected, OnElementInjected);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnDead, OnDead);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleStateChange);
		EventManager.RemoveEvent(EEventType.TriggerSuccessCatchKibo, TriggerSuccessCatchKibo);
		DriveManager.RemoveDrive(EExternalDrive.SystemUnlock, OnSystemUnlock);
	}

	private static void OnBattleStateChange(EBattleEvents id, VarList args)
	{
		EBattleFieldState eBattleFieldState = (EBattleFieldState)args.GetInt(1);
		args.GetInt(3);
		if (id == EBattleEvents.BattleStateChange && eBattleFieldState == EBattleFieldState.EnterState)
		{
			EnterBattle();
		}
	}

	private void ExitBattle(BaseTriggerParams obj = null)
	{
		TimerMgr.instance.Stop(m_delayID);
		foreach (TriggerGuideParamEventArgs bufferedGuideArg in m_bufferedGuideArgs)
		{
			ClassManager.Free(bufferedGuideArg);
		}
		m_bufferedGuideArgs.Clear();
		m_enable = false;
		m_delayID = 0;
	}

	private static void OnCanCatch(BaseTriggerParams obj)
	{
		if (obj is OnCanCatchTriggerParams onCanCatchTriggerParams)
		{
			AddGuide(new GuideParam
			{
				type = 2002,
				param = onCanCatchTriggerParams.entity.entity.data.configId.ToString()
			});
		}
	}

	private static void OnCanCounter(BaseTriggerParams obj)
	{
		if (EntityManager.ControllingHeroEntity != null)
		{
			AliveSkillSystem system = EntityManager.ControllingHeroEntity.entity.GetSystem<AliveSkillSystem>();
			if (system != null && system.GetSkillCanRelease(209))
			{
				AddGuide(new GuideParam
				{
					type = 2009,
					param = "0"
				});
			}
		}
	}

	private static void OnCanWeakBreak(BaseTriggerParams obj)
	{
		if (!(obj is OnCanWeakBreakTriggerParams onCanWeakBreakTriggerParams))
		{
			return;
		}
		AliveSkillSystem system = EntityManager.ControllingHeroEntity.entity.GetSystem<AliveSkillSystem>();
		if (system != null && !system.GetSkillCanRelease(208))
		{
			return;
		}
		GuideParam[] array = new GuideParam[onCanWeakBreakTriggerParams.entities.Count];
		for (int i = 0; i < onCanWeakBreakTriggerParams.entities.Count; i++)
		{
			if (onCanWeakBreakTriggerParams.entities.get_Item(i).IsValid())
			{
				array[i] = new GuideParam
				{
					type = 2003,
					param = onCanWeakBreakTriggerParams.entities.get_Item(i).classObj.data.configId.ToString()
				};
			}
		}
		AddGuide(array);
	}

	private static void OnCDReady(BaseTriggerParams obj)
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer) && obj is CDReadyTriggerParams { entity: not null, entity: var entity } cDReadyTriggerParams && entity?.entity == EntityManager.ControllingHeroEntity?.entity)
		{
			AliveEntity entity2 = EntityManager.ControllingHeroEntity.GetEntity<AliveEntity>();
			if (cDReadyTriggerParams.skill == entity2.data.skillProperty.GetSkillBySlot(4))
			{
				AddGuide(new GuideParam
				{
					type = 2004,
					param = "0"
				});
			}
			else if (cDReadyTriggerParams.skill == entity2.data.skillProperty.GetSkillBySlot(3))
			{
				AddGuide(new GuideParam
				{
					type = 2006,
					param = "0"
				});
			}
			else if (cDReadyTriggerParams.skill == entity2.data.skillProperty.GetSkillBySlot(206))
			{
				AddGuide(new GuideParam
				{
					type = 2007,
					param = "0"
				});
			}
		}
	}

	private static void OnSystemUnlock(BaseDriveArgs obj)
	{
		if (!(obj is SystemUnlockDriveArgs { systemID: 100 }))
		{
			return;
		}
		foreach (EntityHandle allHero in EntityManager.GetAllHeroes())
		{
			HeroEntity entity = allHero.GetEntity<HeroEntity>();
			foreach (SkillProperty.Skill skill in entity.data.skillProperty.skills)
			{
				if (entity.data.skillProperty.GetSlotBySkillID(skill.id) == 4)
				{
					SkillCDManager.CastSkillCD(entity.data, skill.id);
					entity.data.skillProperty.NotifySkillCooldownChanged();
					entity.data.aliveProperty.SetSp(entity.data.aliveProperty.maxSp);
				}
			}
		}
	}

	private static void OnCanEnterWitchTime(BaseTriggerParams obj)
	{
		if (obj is TransmitTriggerParams transmitTriggerParams && transmitTriggerParams.entityID == EntityManager.ControllingHeroEntity.entity.data.entityId)
		{
			AliveSkillSystem system = EntityManager.ControllingHeroEntity.entity.GetSystem<AliveSkillSystem>();
			if (system != null && system.GetSkillCanRelease(101))
			{
				AddGuide(new GuideParam
				{
					type = 2008,
					param = "0"
				});
			}
		}
	}

	private static void OnEnterWitchTime(BaseTriggerParams obj)
	{
		AddGuide(new GuideParam
		{
			type = 2005,
			param = "0"
		});
	}

	private static void OnSkillStart(BaseTriggerParams obj)
	{
		if (obj is TransmitTriggerParams { args: OnSkillStartTransmitArgs args } transmitTriggerParams && transmitTriggerParams.entity.entity is HeroEntity heroEntity && heroEntity.data.skillProperty.GetSkill(args.skillId) == heroEntity.data.skillProperty.GetSkillBySlot(209))
		{
			AddGuide(new GuideParam
			{
				type = 2010,
				param = "0"
			});
		}
	}

	private void OnElementInjected(BaseTriggerParams obj)
	{
		if (!(obj is OnElementInjectedTriggerParams { element: var element } onElementInjectedTriggerParams))
		{
			return;
		}
		_ = element?.executor?.entity;
		IElement element2 = onElementInjectedTriggerParams.element;
		if (!(element2 is StackElement stackElement))
		{
			if (!(element2 is ImmuneElement immuneElement) || !immuneElement.tags.Contains(44))
			{
				return;
			}
			string param = null;
			if (immuneElement.realConfig != null)
			{
				ConfigArray<UObjectId> elementDataList = immuneElement.realConfig.elementDataList;
				if (elementDataList != null && elementDataList.Count > 0)
				{
					using ConfigInterfaceHandle configInterfaceHandle = ConfigUObjectTable.GetConfigObject(elementDataList[0]).ReadAsInterface();
					IConfigTElementParams configTElementParams = configInterfaceHandle.TryAs<IConfigTElementParams>();
					if (configTElementParams != null)
					{
						param = configTElementParams.elementConfigId.ToString();
					}
				}
			}
			AddGuide(new GuideParam
			{
				type = 2013,
				param = param
			});
		}
		else if (onElementInjectedTriggerParams.entity.entity.data.entityType == EEntityType.Monster)
		{
			AddGuide(new GuideParam
			{
				type = 2012,
				param = stackElement.elementConfigId.ToString()
			});
		}
	}

	private void OnDead(BaseTriggerParams obj)
	{
		if (obj is TransmitTriggerParams { entity: { } entity })
		{
			GuideParam guideParam = new GuideParam
			{
				type = 2015,
				param = StringTool.Concat((entity.entity.data.campType == ECampType.Blue) ? 1 : 2, entity.entity.data.configId)
			};
			AddGuide(guideParam);
		}
	}

	private void TriggerSuccessCatchKibo(EEventType type, BaseEventArgs args)
	{
		if (args is CommonIntEventArgs e)
		{
			AddGuideDirectly(new GuideParam
			{
				type = 2016,
				param = e.intArg.ToString()
			});
		}
	}

	public static void EnterBattle()
	{
		TimerMgr.instance.Stop(Singleton<BattleGuideManager>.p_instance.m_delayID);
		Singleton<BattleGuideManager>.p_instance.m_delayID = TimerMgr.instance.Once(EnterBattleDelay, 0.01f);
	}

	private static void EnterBattleDelay(float d)
	{
		Singleton<BattleGuideManager>.p_instance.m_enable = true;
		string text = string.Empty;
		List<MonsterGroupBattleInfo> nowBattleInfoList = BattleManager.battleNormalCenter.GetNowBattleInfoList();
		if (nowBattleInfoList != null)
		{
			TriggerGuideParamEventArgs e = ClassManager.Get<TriggerGuideParamEventArgs>();
			foreach (MonsterGroupBattleInfo item in nowBattleInfoList)
			{
				TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(item.enemyGroup.GroupID);
				e.guideParams.Add(new GuideParam
				{
					type = 2001,
					param = data.id.ToString()
				});
				text = text + data.id + "|";
				EnemyGroupUnit enemyGroup = item.enemyGroup;
				foreach (EnemyUnit enemyUnit in enemyGroup.GetEnemyUnitList())
				{
					int enemyPackId = enemyUnit.EnemyPackId;
					int objID = enemyUnit.ObjID;
					int objIndex = enemyUnit.ObjIndex;
					int belongTaskId = enemyGroup.belongTaskId;
					int playableCreateWorldmapId = EntityLevelUtility.GetPlayableCreateWorldmapId(enemyGroup);
					int enemyLevel = EntityLevelUtility.GetEnemyLevel(enemyPackId, objID, objIndex, belongTaskId, playableCreateWorldmapId);
					if (AzurWorld.HUDMgr.GetMonsterHubCol(enemyLevel, out var _, out var _, out var isRedLv))
					{
						AddGuide(new GuideParam
						{
							type = 2014,
							param = (isRedLv ? "2" : "1")
						});
					}
					List<int> kinsAtkPoint = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(enemyUnit.GetConfigId()).kinsAtkPoint;
					if (kinsAtkPoint != null && kinsAtkPoint.Count >= 1)
					{
						AddGuide(new GuideParam
						{
							type = 2017,
							param = "0"
						});
					}
					AddGuide(new GuideParam
					{
						type = 2018,
						param = enemyUnit.GetConfigId().ToString()
					});
				}
			}
			ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
			ClassManager.Free(e);
		}
		if (EntityManager.ControllingHeroEntity != null)
		{
			SkillProperty.Skill skillBySlot = EntityManager.ControllingHeroEntity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(4);
			if (skillBySlot != null && skillBySlot.CanReleaseState)
			{
				AddGuide(new GuideParam
				{
					type = 2004,
					param = "0"
				});
			}
		}
		foreach (TriggerGuideParamEventArgs bufferedGuideArg in Singleton<BattleGuideManager>.p_instance.m_bufferedGuideArgs)
		{
			ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, bufferedGuideArg);
			ClassManager.Free(bufferedGuideArg);
		}
		Singleton<BattleGuideManager>.p_instance.m_bufferedGuideArgs.Clear();
	}

	public static void AddGuide(int guideId, string param)
	{
		GuideParam guideParam = new GuideParam
		{
			type = guideId,
			param = param
		};
		AddGuide(guideParam);
	}

	private static void AddGuide(params GuideParam[] guideParams)
	{
		if (AzurWorld.KiBoDuelSceneMgr.IsInKiBoDuel())
		{
			return;
		}
		if (!Singleton<BattleGuideManager>.p_instance.m_enable)
		{
			TriggerGuideParamEventArgs e = ClassManager.Get<TriggerGuideParamEventArgs>();
			e.guideParams.AddRange(guideParams);
			Singleton<BattleGuideManager>.p_instance.m_bufferedGuideArgs.Add(e);
			return;
		}
		TriggerGuideParamEventArgs e2 = ClassManager.Get<TriggerGuideParamEventArgs>();
		e2.guideParams.AddRange(guideParams);
		ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e2);
		ClassManager.Free(e2);
		string text = string.Empty;
		for (int i = 0; i < guideParams.Length; i++)
		{
			GuideParam guideParam = guideParams[i];
			text += $"[type:{guideParam.type}_param:{guideParam.param}]";
		}
	}

	private static void AddGuideDirectly(params GuideParam[] guideParams)
	{
		if (!AzurWorld.KiBoDuelSceneMgr.IsInKiBoDuel())
		{
			TriggerGuideParamEventArgs e = ClassManager.Get<TriggerGuideParamEventArgs>();
			e.guideParams.AddRange(guideParams);
			ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
			ClassManager.Free(e);
			string text = string.Empty;
			for (int i = 0; i < guideParams.Length; i++)
			{
				GuideParam guideParam = guideParams[i];
				text += $"[type:{guideParam.type}_param:{guideParam.param}]";
			}
		}
	}
}
