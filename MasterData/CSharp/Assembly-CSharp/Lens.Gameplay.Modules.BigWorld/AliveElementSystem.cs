using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core.CostProfiler;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldElapse;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Pool;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveElementSystem : ISystem, IClass, ITransmit, IUpdate, IInject, IDeading, IBorn
{
	protected EntityHandle m_entity;

	protected AliveData m_aliveData;

	private int m_entityId;

	private List<ImmuneElement> m_filterElement = new List<ImmuneElement>(10);

	private TypeMask m_tempMask = new TypeMask();

	private List<IElement> m_prefsList = new List<IElement>(20);

	private List<IElement> m_tempList = new List<IElement>(20);

	private List<IElement> m_elementList = new List<IElement>(50);

	private List<IElement> m_toRemoveElement = new List<IElement>(15);

	private Stack<int> m_currentFrameElementStack = new Stack<int>(20);

	public List<int> m_currentFrameElementList = new List<int>(20);

	private static readonly ProfilerMarker s_updateProfilerMarker = new ProfilerMarker("AliveElementSystem.update");

	private ETimePauseFlag pauseFlag = ETimePauseFlag.AzurWorld;

	private int m_lastFrameElementCount;

	private Queue<int> m_tempElementList = new Queue<int>();

	private List<int> m_tempEleList = new List<int>();

	public List<IElement> elementList => m_elementList;

	public bool staticLateUpdateCondition { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "AliveElementSystem";

	public bool isUpdateFrameAble { get; } = true;

	async UniTask ISystem.Initialize(EntityHandle unit)
	{
		m_entity = unit;
		m_entityId = m_entity.entity.data.entityId;
		m_aliveData = m_entity.entity.data as AliveData;
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld) || AzurWorld.WorldElapseMgr.IsPaused(pauseFlag))
		{
			return;
		}
		using (new ProfilerScopeName("AliveElementSystem::OnUpdate"))
		{
			bool? flag = null;
			for (int i = 0; i < m_elementList.Count; i++)
			{
				IElement element = m_elementList.get_Item(i);
				if (element is BuffElement { pauseWhenExecutorLeave: not false } buffElement)
				{
					if (!flag.HasValue)
					{
						flag = IsExecutorPresent();
					}
					buffElement.SetPause("ExecutorLeaveScene", (!flag.Value) ? MixBool.ETriState.True : MixBool.ETriState.None);
				}
				if (!element.isPause)
				{
					element.Update(deltaTime, TimeManager.localTimeScale);
				}
			}
			for (int num = m_elementList.Count - 1; num >= 0; num--)
			{
				IElement element2 = m_elementList.get_Item(num);
				if (element2.isLasting)
				{
					bool flag2 = false;
					if (element2.free)
					{
						m_toRemoveElement.Add(element2);
						m_elementList.RemoveAt(num);
						flag2 = true;
					}
					else if (!element2.forever && element2.duration >= element2.totalTime)
					{
						element2.free = true;
						m_toRemoveElement.Add(element2);
						m_elementList.RemoveAt(num);
						flag2 = true;
					}
					if (flag2)
					{
						SkillUtility.InvokeTriggerElement_ElementHandle(null, (element2 as BaseElement)?.GetExecutor(), (element2 as BaseElement)?.GetAttacker(), EElementTriggerEventType.BeforeLostElement, element2.elementConfigId);
					}
				}
			}
		}
	}

	void IUpdate.OnLateUpdate()
	{
		for (int num = m_elementList.Count - 1; num >= 0; num--)
		{
			IElement element = m_elementList.get_Item(num);
			if (!element.isLasting)
			{
				m_elementList.RemoveAt(num);
				ClassManager.Free(element);
			}
		}
		for (int num2 = m_toRemoveElement.Count - 1; num2 >= 0; num2--)
		{
			IElement element2 = m_toRemoveElement.get_Item(num2);
			EntityHandle self = (element2 as BaseElement)?.GetExecutor();
			EntityHandle target = (element2 as BaseElement)?.GetAttacker();
			if (element2.isLasting && !element2.isRemote)
			{
				SkillUtility.InvokeTriggerElement_ElementHandle(null, self, target, EElementTriggerEventType.AfterLostElement, element2.elementConfigId);
			}
			ClassManager.Free(m_toRemoveElement.get_Item(num2));
		}
		m_toRemoveElement.Clear();
		m_currentFrameElementList.Clear();
		m_lastFrameElementCount = m_elementList.Count;
	}

	void IClass.OnReset()
	{
		Clear();
	}

	public virtual void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.SyncWeatherControlState:
			if (m_aliveData.entityType == EEntityType.WeatherEntity)
			{
				SwitchControlState();
			}
			return;
		case ETransmitType.LoadInitialElements:
			LoadInitialElements();
			break;
		}
		switch (type)
		{
		case ETransmitType.PrefsElementInject:
		{
			PrefsElementInjectTranmitArgs prefsElementInjectTranmitArgs = args as PrefsElementInjectTranmitArgs;
			switch (prefsElementInjectTranmitArgs.status)
			{
			case PrefsElementInjectTranmitArgs.EStatus.Inject:
				m_prefsList.Add(prefsElementInjectTranmitArgs.element);
				break;
			case PrefsElementInjectTranmitArgs.EStatus.CancelInject:
				m_prefsList.Remove(prefsElementInjectTranmitArgs.element);
				ClassManager.Free(prefsElementInjectTranmitArgs.element);
				break;
			}
			break;
		}
		case ETransmitType.TempElementInject:
		{
			TempElementInjectTranmitArgs tempElementInjectTranmitArgs = args as TempElementInjectTranmitArgs;
			m_tempList.Add(tempElementInjectTranmitArgs.element);
			break;
		}
		case ETransmitType.FilterElement:
		{
			FilterElementTransmitArgs filterElementTransmitArgs6 = args as FilterElementTransmitArgs;
			switch (filterElementTransmitArgs6.status)
			{
			case FilterElementTransmitArgs.EFilterStatus.Add:
				if (!(filterElementTransmitArgs6.element is ImmuneElement immuneElement2) || immuneElement2.realConfig == null)
				{
					break;
				}
				switch (immuneElement2.realConfig.immuneType)
				{
				case TImmuneElementParams.EImmuneType.ImmuneNew:
					m_filterElement.Add(immuneElement2);
					break;
				case TImmuneElementParams.EImmuneType.DispelExist:
					immuneElement2.DispelExistElements(m_elementList);
					break;
				case TImmuneElementParams.EImmuneType.DispelExistAndImmuneNew:
					if (m_entity.entity.data.entityType == EEntityType.Player)
					{
						DispelPlayerExistElements(immuneElement2);
					}
					immuneElement2.DispelExistElements(m_elementList);
					if (!immuneElement2.free)
					{
						m_filterElement.Add(immuneElement2);
					}
					break;
				}
				break;
			case FilterElementTransmitArgs.EFilterStatus.Remove:
			{
				for (int k = 0; k < m_filterElement.Count; k++)
				{
					if (m_filterElement.get_Item(k).uniqueId == filterElementTransmitArgs6.uniqueId)
					{
						m_filterElement.RemoveAt(k);
						break;
					}
				}
				SyncTeamElement();
				break;
			}
			case FilterElementTransmitArgs.EFilterStatus.Once:
			{
				if (filterElementTransmitArgs6.element == null)
				{
					break;
				}
				for (int j = 0; j < m_filterElement.Count; j++)
				{
					ImmuneElement immuneElement = m_filterElement.get_Item(j);
					if (!immuneElement.free && immuneElement.FilterOnce(filterElementTransmitArgs6.element))
					{
						filterElementTransmitArgs6.isFiltered = true;
						if (immuneElement.triggerTips)
						{
							m_aliveData.damageRecordProperty.Immune(m_aliveData);
						}
						break;
					}
				}
				break;
			}
			}
			break;
		}
		case ETransmitType.FreeElement:
		{
			FilterElementTransmitArgs filterElementTransmitArgs4 = args as FilterElementTransmitArgs;
			for (int i = 0; i < m_elementList.Count; i++)
			{
				IElement element4 = m_elementList.get_Item(i);
				if (element4.uniqueId == filterElementTransmitArgs4.uniqueId)
				{
					m_elementList.RemoveAt(i);
					ClearTeamElement(element4);
					ClassManager.Free(element4);
					break;
				}
			}
			break;
		}
		case ETransmitType.FreeElementByConfigId:
		{
			FilterElementTransmitArgs filterElementTransmitArgs2 = args as FilterElementTransmitArgs;
			for (int num = m_elementList.Count - 1; num >= 0; num--)
			{
				IElement element = m_elementList.get_Item(num);
				if (element.elementConfigId == filterElementTransmitArgs2.configId)
				{
					if (filterElementTransmitArgs2.layers > 0 && filterElementTransmitArgs2.layers < element.numberLayers)
					{
						element.DecreaseLayer(filterElementTransmitArgs2.layers);
					}
					else
					{
						m_elementList.RemoveAt(num);
						ClearTeamElement(element);
						ClassManager.Free(element);
					}
				}
			}
			break;
		}
		case ETransmitType.FreeElementByUnqueID:
		{
			FilterElementTransmitArgs filterElementTransmitArgs = args as FilterElementTransmitArgs;
			List<IElement> list = CollectionPool<List<IElement>, IElement>.Get();
			list.AddRange(m_elementList);
			foreach (IElement item in list)
			{
				if (item.uniqueId == filterElementTransmitArgs.uniqueId)
				{
					if (filterElementTransmitArgs.layers > 0 && filterElementTransmitArgs.layers < item.numberLayers)
					{
						item.DecreaseLayer(filterElementTransmitArgs.layers);
						continue;
					}
					m_elementList.Remove(item);
					ClearTeamElement(item);
					ClassManager.Free(item);
				}
			}
			CollectionPool<List<IElement>, IElement>.Release(list);
			if (m_entity.entity is MountEntity { data: { rider: { entity: { } entity2 } } })
			{
				entity2.Transmit(ETransmitType.FreeElementByUnqueID, args);
			}
			break;
		}
		case ETransmitType.FreeElementByPlayerElementID:
		{
			FilterElementTransmitArgs filterElementTransmitArgs5 = args as FilterElementTransmitArgs;
			for (int num4 = m_elementList.Count - 1; num4 >= 0; num4--)
			{
				IElement element5 = m_elementList.get_Item(num4);
				if (element5.fromPlayerUniqueId == filterElementTransmitArgs5.uniqueId)
				{
					m_elementList.RemoveAt(num4);
					ClassManager.Free(element5);
				}
			}
			break;
		}
		case ETransmitType.FreeAllElement:
			ClearElement(isForceRemove: true);
			break;
		case ETransmitType.FreeElementByTag:
		{
			FilterElementTransmitArgs filterElementTransmitArgs3 = args as FilterElementTransmitArgs;
			for (int num3 = m_elementList.Count - 1; num3 >= 0; num3--)
			{
				IElement element3 = m_elementList.get_Item(num3);
				if (element3.tags.Contains(filterElementTransmitArgs3.tag))
				{
					m_elementList.RemoveAt(num3);
					ClassManager.Free(element3);
				}
			}
			break;
		}
		case ETransmitType.FreeHeroElement:
		{
			int configId = m_aliveData.configId;
			for (int num2 = m_elementList.Count - 1; num2 >= 0; num2--)
			{
				IElement element2 = m_elementList.get_Item(num2);
				if (Mathf.Approximately(Mathf.Floor((float)element2.elementConfigId / 1000f), configId))
				{
					m_elementList.RemoveAt(num2);
					ClassManager.Free(element2);
				}
			}
			break;
		}
		case ETransmitType.SyncWorldBuffElement:
			SyncWorldBuff();
			break;
		case ETransmitType.EnterWeakState:
			DispelAllFrozenElements();
			break;
		case ETransmitType.MonsterChangeSceneState:
		{
			MonsterChangeSceneStateTransmitArgs monsterChangeSceneStateTransmitArgs = args as MonsterChangeSceneStateTransmitArgs;
			if (monsterChangeSceneStateTransmitArgs.from == EEntityScene.Battle)
			{
				DispelBattleMonsterElement();
			}
			else if (monsterChangeSceneStateTransmitArgs.to == EEntityScene.Battle)
			{
				SyncBattleMonsterElement();
			}
			break;
		}
		case ETransmitType.SkillUpdatePause:
			pauseFlag = (ETimePauseFlag)(AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.BattleSkill) ? 256 : 1);
			break;
		case ETransmitType.SwitchTeamShield:
			SwitchTeamShield();
			break;
		case ETransmitType.SyncTeamElement:
			SyncTeamElement();
			break;
		case ETransmitType.BackToKiBoCard:
			ElementBackToKiBoCard();
			break;
		case ETransmitType.KiBoCardToBattle:
			ElementKiBoCardToBattle();
			break;
		case ETransmitType.EntityInitDone:
			InitHeroGradeElement();
			break;
		case ETransmitType.SwitchHeroFinish:
		{
			Entity entity = m_entity.entity;
			if (entity != null && entity.data?.entityType == EEntityType.Hero && args is SwitchHeroFinishArgs switchHeroFinishArgs)
			{
				EEventType type2 = (switchHeroFinishArgs.isEnter ? EEventType.TriggerElementHeroEnter : EEventType.TriggerElementHeroLeave);
				using TriggerElementTargetUpdateArgs triggerElementTargetUpdateArgs = ClassManager.Get<TriggerElementTargetUpdateArgs>();
				triggerElementTargetUpdateArgs.heroEntityId = m_entity.entity.data.entityId;
				EventManager.Dispatch(type2, triggerElementTargetUpdateArgs);
				break;
			}
			break;
		}
		}
	}

	private void ElementBackToKiBoCard()
	{
		for (int i = 0; i < m_elementList.Count; i++)
		{
			IElement element = m_elementList.get_Item(i);
			if (!element.free && element is BaseElement baseElement)
			{
				baseElement.OnProcessKiBoCard();
			}
		}
	}

	private void ElementKiBoCardToBattle()
	{
		for (int i = 0; i < m_elementList.Count; i++)
		{
			IElement element = m_elementList.get_Item(i);
			if (!element.free && element is BaseElement baseElement)
			{
				baseElement.OnProcessKiBoCard();
			}
		}
	}

	private bool IsExecutorPresent()
	{
		BaseData baseData = m_entity.entity?.data;
		if (baseData == null)
		{
			return false;
		}
		switch (baseData.entityType)
		{
		case EEntityType.Hero:
			return (baseData as HeroData)?.controlProperty.show ?? false;
		case EEntityType.Pet:
			return (baseData as PetData)?.IsPresent() ?? false;
		case EEntityType.KiBo:
		{
			AliveData obj = baseData as AliveData;
			if (obj == null)
			{
				return false;
			}
			return obj.kiBoCardProperty?.state == KiBoCardProperty.State.Battle;
		}
		default:
			return true;
		}
	}

	private void DispelPlayerExistElements(ImmuneElement immuneElement)
	{
		if (immuneElement.immuneType != TImmuneElementParams.EElementImmuneType.Tag)
		{
			return;
		}
		AliveEntity obj = m_entity.entity as AliveEntity;
		if (obj == null || obj.data.playerNetworkState != EPlayerNetworkState.LocalControlled)
		{
			return;
		}
		bool flag = immuneElement.immuneTags.Contains(1000) || immuneElement.tags.Contains(1001);
		bool flag2 = immuneElement.immuneTags.Contains(1000) || immuneElement.tags.Contains(1002);
		foreach (IElement element in m_elementList)
		{
			bool num = element.types.Contains(1000) || element.types.Contains(1001);
			bool flag3 = element.types.Contains(1000) || element.types.Contains(1002);
			if (num & flag)
			{
				foreach (EntityHandle allLocalHero in EntityManager.GetAllLocalHeroes())
				{
					using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
					filterElementTransmitArgs.uniqueId = element.fromPlayerUniqueId;
					allLocalHero.entity.Transmit(ETransmitType.FreeElementByPlayerElementID, filterElementTransmitArgs);
					filterElementTransmitArgs.Free();
				}
			}
			if (!(flag3 & flag2))
			{
				continue;
			}
			if (EntityManager.ControllingEntity.entity.state.GetCurrentStateType() == EFsmStateType.Ride)
			{
				EntityHandle mountEntity = EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.mountEntity;
				using FilterElementTransmitArgs filterElementTransmitArgs2 = ClassManager.Get<FilterElementTransmitArgs>();
				filterElementTransmitArgs2.uniqueId = element.fromPlayerUniqueId;
				mountEntity.entity.Transmit(ETransmitType.FreeElementByPlayerElementID, filterElementTransmitArgs2);
				filterElementTransmitArgs2.Free();
			}
			foreach (EntityHandle allLocalPet in EntityManager.GetAllLocalPets())
			{
				using FilterElementTransmitArgs filterElementTransmitArgs3 = ClassManager.Get<FilterElementTransmitArgs>();
				filterElementTransmitArgs3.uniqueId = element.fromPlayerUniqueId;
				allLocalPet.entity.Transmit(ETransmitType.FreeElementByPlayerElementID, filterElementTransmitArgs3);
				filterElementTransmitArgs3.Free();
			}
			foreach (EntityHandle item in EntityManager.GetAllPlayerKibo(m_entity))
			{
				using FilterElementTransmitArgs filterElementTransmitArgs4 = ClassManager.Get<FilterElementTransmitArgs>();
				filterElementTransmitArgs4.uniqueId = element.fromPlayerUniqueId;
				item.entity.Transmit(ETransmitType.FreeElementByPlayerElementID, filterElementTransmitArgs4);
				filterElementTransmitArgs4.Free();
			}
		}
	}

	void IInject.OnInject(IElement element)
	{
		m_tempList.Add(element);
	}

	protected bool CanFilter(IElement element)
	{
		for (int i = 0; i < m_filterElement.Count; i++)
		{
			ImmuneElement immuneElement = m_filterElement.get_Item(i);
			if (!immuneElement.free && immuneElement.CanFilter(element))
			{
				return true;
			}
		}
		return false;
	}

	public virtual void OnExecuteDamageElement(DamageElementBase damageElement)
	{
		if (AzurWorld.NestCoopKiboDuelMgr.IsInKiboDuel() || AzurWorld.KiboDuelArenaMgr.IsInKiBoDuel())
		{
			AliveEntity aliveEntity = damageElement.GetExecutor()?.GetEntity<AliveEntity>();
			if (aliveEntity != null && (aliveEntity.data.entityType == EEntityType.Hero || aliveEntity.data.entityType == EEntityType.KiBoNpcEntity))
			{
				ClassManager.Free(damageElement);
				return;
			}
		}
		if (!AzurWorld.Instance.IsMulitPlayerOnlineMode && EntityManager.GetMountIgnoreHit(damageElement.GetExecutor()))
		{
			ClassManager.Free(damageElement);
			return;
		}
		IConfigTDamageElementParams iConfig = damageElement.iConfig;
		_ = damageElement.config;
		EntityHandle attacker = damageElement.GetAttacker();
		EntityHandle executor = damageElement.GetExecutor();
		EntityHandle source = damageElement.GetSource();
		AliveEntity entity = attacker.GetEntity<AliveEntity>();
		AliveEntity entity2 = executor.GetEntity<AliveEntity>();
		if (entity2.data.aliveState != EEntityAliveState.Alive)
		{
			return;
		}
		if (entity2.data.isMainControl && entity2.data.gameplayTagContainer.HasTagReverse("Forbid.InjectElement"))
		{
			ClassManager.Free(damageElement);
			return;
		}
		if (!Macro.IsBattleSimulator && !m_aliveData.isMainControl && !damageElement.isRemote)
		{
			if (!damageElement.BeforeExecute())
			{
				if (entity.data.entityId != entity2.data.entityId)
				{
					entity2.handler.OnDodgeElementHandler?.Invoke(executor);
				}
				ClassManager.Free(damageElement);
				return;
			}
			if (!CanFilter(damageElement))
			{
				DamageEventTriggerUtility.OnBeforeAttack(damageElement, attacker, executor);
				DamageEventTriggerUtility.OnBeforeHeal(damageElement, attacker, executor);
			}
			entity.handler.beforeAttackHandler?.Invoke();
			BuffService.AddRemoteElement(damageElement);
			damageElement.RecoverSP();
			if (!entity2.data.elementProperty.CanCounterDamage(iConfig))
			{
				DamageEventTriggerUtility.OnAfterAttack(damageElement, source, attacker, executor);
				DamageEventTriggerUtility.OnAfterHeal(damageElement, source, attacker, executor);
			}
			ServiceProxy.Instance.Get<HitService>().PreHit(damageElement);
			return;
		}
		SkillUtility.InvokeTriggerElement_ElementHandle(source, executor, attacker, EElementTriggerEventType.BeforeGetElement, damageElement.elementConfigId);
		using (OnElementInjectedTriggerParams onElementInjectedTriggerParams = ClassManager.Get<OnElementInjectedTriggerParams>())
		{
			onElementInjectedTriggerParams.entity = m_entity;
			onElementInjectedTriggerParams.element = damageElement;
			SmartTriggerManager.Trigger(ETriggerType.OnElementInjected, onElementInjectedTriggerParams);
		}
		if (FilterElement(damageElement))
		{
			return;
		}
		if (entity.data.isMainControl && !damageElement.BeforeExecute())
		{
			if (entity.data.entityId != entity2.data.entityId)
			{
				entity2.handler.OnDodgeElementHandler?.Invoke(executor);
			}
			damageElement.free = true;
			return;
		}
		if (entity.data.isMainControl)
		{
			DamageEventTriggerUtility.OnBeforeAttack(damageElement, attacker, executor);
			DamageEventTriggerUtility.OnBeforeHeal(damageElement, attacker, executor);
		}
		else
		{
			damageElement.SetFunctionParams();
		}
		if (entity2.data.isMainControl)
		{
			DamageEventTriggerUtility.OnBeforeReceiveAttack(damageElement, attacker, executor);
			DamageEventTriggerUtility.OnBeforeBeHeal(damageElement, attacker, executor);
		}
		if (FilterElement(damageElement))
		{
			return;
		}
		if (damageElement.isLasting)
		{
			if (damageElement.combineType == ECombineType.Coexist)
			{
				if (damageElement.combineNumber > 0)
				{
					int num = -1;
					int num2 = 0;
					for (int i = 0; i < m_elementList.Count; i++)
					{
						if (m_elementList.get_Item(i).elementId == damageElement.elementId)
						{
							if (num < 0)
							{
								num = i;
							}
							num2++;
						}
					}
					if (num >= 0 && num2 >= damageElement.combineNumber)
					{
						IElement obj = m_elementList.get_Item(num);
						m_elementList.RemoveAt(num);
						ClassManager.Free(obj);
					}
				}
			}
			else if (damageElement.combineType == ECombineType.Cover)
			{
				IElement element = null;
				for (int j = 0; j < m_elementList.Count; j++)
				{
					if (IsSameElement(m_elementList.get_Item(j).config, damageElement.config))
					{
						element = m_elementList.get_Item(j);
					}
				}
				m_elementList.Remove(element);
				ClassManager.Free(element);
			}
			else if (damageElement.combineType == ECombineType.Overlying)
			{
				IElement element2 = null;
				for (int k = 0; k < m_elementList.Count; k++)
				{
					if (IsSameElement(m_elementList.get_Item(k).config, damageElement.config))
					{
						element2 = m_elementList.get_Item(k);
						break;
					}
				}
				if (element2 != null)
				{
					BuffService.MultipleSyncElement(7, damageElement);
					element2.Combine(damageElement);
					if (element2 is BaseElement baseElement)
					{
						SkillUtility.InvokeTriggerElement_ElementHandle(baseElement.GetSource(), baseElement.GetExecutor(), baseElement.GetAttacker(), EElementTriggerEventType.AfterGetElement, baseElement.elementConfigId, baseElement.config);
					}
					ClassManager.Free(damageElement);
					return;
				}
			}
			else if (damageElement.combineType == ECombineType.Block)
			{
				for (int l = 0; l < m_elementList.Count; l++)
				{
					if (IsSameElement(m_elementList.get_Item(l).config, damageElement.config))
					{
						ClassManager.Free(damageElement);
						return;
					}
				}
			}
		}
		m_elementList.Add(damageElement);
		FormulaUtility.OutputDamageData outputDamageData = ExecuteDamageElement(damageElement);
		if (entity.data.isMainControl)
		{
			DamageEventTriggerUtility.OnAfterAttack(damageElement, source, attacker, executor, outputDamageData);
			DamageEventTriggerUtility.OnAfterHeal(damageElement, source, attacker, executor);
		}
		if (entity2.data.isMainControl)
		{
			DamageEventTriggerUtility.OnAfterReceiveAttack(outputDamageData, damageElement, attacker, source, executor);
			DamageEventTriggerUtility.OnAfterReceiveHeal(damageElement, source, attacker, executor);
			entity2.Transmit(ETransmitType.AfterBeAttacked, null);
			if (entity2 is HeroEntity)
			{
				EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.SetIsInBattleState(_isInBattleState: true);
			}
		}
		if (entity.data.isMainControl && entity2.data.isMainControl)
		{
			damageElement.RecoverSP();
		}
	}

	private bool FilterElement(IElement element)
	{
		for (int i = 0; i < m_filterElement.Count; i++)
		{
			ImmuneElement immuneElement = m_filterElement.get_Item(i);
			if (!immuneElement.free && immuneElement.Filter(element) && element.numberLayers <= 0)
			{
				element.Filtered();
				if (immuneElement.triggerTips)
				{
					m_aliveData.damageRecordProperty.Immune(m_aliveData);
				}
				ClassManager.Free(element);
				return true;
			}
		}
		return false;
	}

	private FormulaUtility.OutputDamageData ExecuteDamageElement(DamageElementBase element)
	{
		FormulaUtility.OutputDamageData result = FormulaUtility.OutputDamageData.s_null;
		if (element.isRemote)
		{
			element.RemoteExecute();
		}
		else
		{
			element.elementVerifyInfo = new CustomBattleVerifyInfo
			{
				battleIndex = BattleVerifyService.GetBattleIndex(),
				relatedIndex = element.elementVerifyInfo.relatedIndex,
				skillVerifyType = element.elementVerifyInfo.skillVerifyType,
				source_id = element.elementVerifyInfo.source_id,
				opTime = element.elementVerifyInfo.opTime
			};
			float value = CombatNumericalCalculationUtility.GetValue(CombatNumericalCalculationUtility.CRI, element, element.GetAttacker().GetEntity<AliveEntity>(), CombatNumericalCalculationUtility.SourceDataType.Self);
			float aliveValue = CombatNumericalCalculationUtility.GetAliveValue(CombatNumericalCalculationUtility.CRI_DEFENSE, element.GetExecutor().GetEntity<AliveEntity>(), element);
			if ((float)element.criticalRandom < value - aliveValue && element.iConfig.damageType != (EDamageType)CombatNumericalCalculationUtility.DamageType_StackOverLimit)
			{
				SkillUtility.InvokeTriggerElement_DamageHandle(element.GetAttacker(), element.GetAttacker(), element.GetExecutor(), EElementTriggerEventType.BeforeCriticalDamage, element);
			}
			BuffService.MultipleSyncElement(1, element);
			element.Execute();
			result = element.outputDamageData;
		}
		SkillUtility.InvokeTriggerElement_ElementHandle(element.GetSource(), element.GetExecutor(), element.GetAttacker(), EElementTriggerEventType.AfterGetElement, element.elementConfigId, element.config);
		element.ExecuteEnd();
		return result;
	}

	public virtual void OnExecute(IElement element)
	{
		using (new ProfilerScopeName("AliveElementSystem.OnExecute"))
		{
			if (element.customReboundId != 0)
			{
				HeroEntity entity = m_entity.GetEntity<HeroEntity>();
				if (entity != null && entity.IsValid() && entity.data.isMainControl)
				{
					if (m_aliveData.skillSyncInfo.isReboundTime)
					{
						using TriggerReboundSkillEventArgs e = ClassManager.Get<TriggerReboundSkillEventArgs>();
						e.customReboundId = element.customReboundId;
						BulletEntity bulletEntity = element.creator?.GetEntity<BulletEntity>();
						e.attacker = ((bulletEntity != null) ? element.creator : element.attacker);
						e.reboundType = (HeroReboundBehaviorData.ReboundType)element.customReboundType;
						e.collisionInfo = element.GetCurrentCollisionInfo();
						m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.TriggerRebound, e);
					}
					if (m_aliveData.skillSyncInfo.customReboundId == element.customReboundId)
					{
						ClassManager.Free(element);
						return;
					}
				}
			}
			if (element is DamageElementBase damageElement)
			{
				OnExecuteDamageElement(damageElement);
			}
			else if (element is PartyStateElement element2)
			{
				OnExecutePartyStateElement(element2);
			}
			else
			{
				OnExecuteNormalElement(element);
			}
		}
	}

	public virtual void OnExecuteNormalElement(IElement element)
	{
		if ((AzurWorld.NestCoopKiboDuelMgr.IsInKiboDuel() || AzurWorld.KiboDuelArenaMgr.IsInKiBoDuel()) && element is DisplacementElement displacementElement)
		{
			AliveEntity aliveEntity = displacementElement.GetExecutor()?.GetEntity<AliveEntity>();
			if (aliveEntity != null && (aliveEntity.data.entityType == EEntityType.Hero || aliveEntity.data.entityType == EEntityType.KiBoNpcEntity))
			{
				ClassManager.Free(displacementElement);
				return;
			}
		}
		if (!CheckTeamElement(element) || !CheckShareElement(element))
		{
			return;
		}
		if (!Macro.IsBattleSimulator && m_aliveData.playerNetworkState == EPlayerNetworkState.RemoteControlled && !element.isRemote)
		{
			BuffService.AddRemoteElement(element);
			if (element.elementType == EElementType.FxElement || element.elementType == EElementType.FreezeFrameElement)
			{
				element.BeforeExecute();
				(element as BaseElement)?.PreRemoteExecute();
			}
			ClassManager.Free(element);
			return;
		}
		if (element.isRemote)
		{
			element.BeforeExecute();
			if (element is WeatherControlElement incoming)
			{
				ClearCoveredWeatherElements(incoming);
			}
			ExcuteElement(element);
			return;
		}
		if (m_entity.entity.data.gameplayTagContainer.HasTagReverse("Forbid.InjectElement"))
		{
			ClassManager.Free(element);
			return;
		}
		if (m_entity.entity.data.entityType == EEntityType.NPC)
		{
			if (element.config != null && element.elementType != EElementType.DamageElement && element.elementType != EElementType.ConsumePackElement)
			{
				ClassManager.Free(element);
				return;
			}
		}
		else if (m_entity.entity.data.entityType == EEntityType.Hero)
		{
			if (m_entity.entity.data is HeroData heroData && (heroData.isPhotoHero || RiderOnExecuteOption(element)))
			{
				return;
			}
		}
		else if (m_entity.entity.data.entityType == EEntityType.Mount && MountOnExecuteOption(element))
		{
			return;
		}
		SkillUtility.InvokeTriggerElement_ElementHandle(null, (element as BaseElement)?.GetExecutor(), (element as BaseElement)?.GetAttacker(), EElementTriggerEventType.BeforeGetElement, element.elementConfigId);
		bool flag = false;
		using (new ProfilerScopeName("AliveElementSystem.BeforeExecute"))
		{
			flag = element.BeforeExecute();
		}
		if (!flag)
		{
			ClassManager.Free(element);
			return;
		}
		element.Register();
		using (OnElementInjectedTriggerParams onElementInjectedTriggerParams = ClassManager.Get<OnElementInjectedTriggerParams>())
		{
			onElementInjectedTriggerParams.entity = m_entity;
			onElementInjectedTriggerParams.element = element;
			SmartTriggerManager.Trigger(ETriggerType.OnElementInjected, onElementInjectedTriggerParams);
		}
		for (int i = 0; i < m_filterElement.Count; i++)
		{
			ImmuneElement immuneElement = m_filterElement.get_Item(i);
			if (!immuneElement.free && immuneElement.Filter(element) && element.numberLayers <= 0)
			{
				element.Filtered();
				if (immuneElement.triggerTips)
				{
					m_aliveData.damageRecordProperty.Immune(m_aliveData);
				}
				ClassManager.Free(element);
				return;
			}
		}
		if (element.isLasting)
		{
			if (element.combineType == ECombineType.Coexist)
			{
				if (element.combineNumber > 0)
				{
					int num = -1;
					int num2 = 0;
					for (int j = 0; j < m_elementList.Count; j++)
					{
						if (m_elementList.get_Item(j).elementId == element.elementId)
						{
							if (num < 0)
							{
								num = j;
							}
							num2++;
						}
					}
					if (num >= 0 && num2 >= element.combineNumber)
					{
						IElement obj = m_elementList.get_Item(num);
						m_elementList.RemoveAt(num);
						ClassManager.Free(obj);
					}
				}
				ExcuteElement(element);
			}
			else if (element is WeatherControlElement incoming2 && element.combineType == ECombineType.Cover)
			{
				ClearCoveredWeatherElements(incoming2);
				ExcuteElement(element);
			}
			else if (element.combineType == ECombineType.MutuallyExclusive || element.combineType == ECombineType.Cover)
			{
				IElement element2 = null;
				for (int k = 0; k < m_elementList.Count; k++)
				{
					if (IsSameElement(m_elementList.get_Item(k).config, element.config) || IsMutuallyExclusiveElement(m_elementList.get_Item(k), element))
					{
						element2 = m_elementList.get_Item(k);
					}
				}
				if (element.combineType == ECombineType.Cover)
				{
					m_elementList.Remove(element2);
					ClassManager.Free(element2);
					ExcuteElement(element);
				}
				else if (element2 != null)
				{
					if (element2.endTime < element.endTime)
					{
						m_elementList.Remove(element2);
						ClassManager.Free(element2);
						ExcuteElement(element);
					}
					else
					{
						ClassManager.Free(element);
					}
				}
				else
				{
					ExcuteElement(element);
				}
			}
			else if (element.combineType == ECombineType.Block)
			{
				for (int l = 0; l < m_elementList.Count; l++)
				{
					if (IsSameElement(m_elementList.get_Item(l).config, element.config))
					{
						ClassManager.Free(element);
						break;
					}
				}
				if (!element.free)
				{
					ExcuteElement(element);
				}
			}
			else if (element.combineType == ECombineType.Overlying)
			{
				IElement element3 = null;
				for (int m = 0; m < m_elementList.Count; m++)
				{
					if (IsSameElement(m_elementList.get_Item(m).config, element.config))
					{
						element3 = m_elementList.get_Item(m);
						break;
					}
				}
				if (element3 != null)
				{
					ulong uniqueId = element3.uniqueId;
					if (m_entity.entity is PlayerEntity && (element.types.Contains(1000) || element.types.Contains(1001) || element.types.Contains(1002)))
					{
						element3.fromPlayerUniqueId = uniqueId;
						element.fromPlayerUniqueId = uniqueId;
					}
					element.elementVerifyInfo = new CustomBattleVerifyInfo
					{
						battleIndex = BattleVerifyService.GetBattleIndex(),
						relatedIndex = element.elementVerifyInfo.relatedIndex,
						skillVerifyType = element.elementVerifyInfo.skillVerifyType,
						source_id = element.elementVerifyInfo.source_id,
						opTime = element.elementVerifyInfo.opTime
					};
					BuffService.MultipleSyncElement(7, element);
					element3.Combine(element);
					if (element3 is BaseElement baseElement)
					{
						SkillUtility.InvokeTriggerElement_ElementHandle(baseElement.GetSource(), baseElement.GetExecutor(), baseElement.GetAttacker(), EElementTriggerEventType.AfterGetElement, baseElement.elementConfigId, baseElement.config);
					}
					AfterTeamElement(element, uniqueId);
					ClassManager.Free(element);
					return;
				}
				ExcuteElement(element);
			}
			else
			{
				ClassManager.Free(element);
			}
		}
		else
		{
			ExcuteElement(element);
		}
		if (!element.free)
		{
			AfterTeamElement(element, 0uL);
		}
	}

	private bool RiderOnExecuteOption(IElement element)
	{
		Fsm state = m_entity.entity.state;
		if (state == null || state.GetCurrentStateType() != EFsmStateType.Ride)
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity == null || controllingEntity.entity?.data.entityType != EEntityType.Mount)
			{
				goto IL_016d;
			}
		}
		BaseElement baseElement = element as BaseElement;
		EntityHandle entityHandle = ((((m_entity.entity as AliveEntity)?.GetPlayer())?.GetEntity<PlayerEntity>())?.data)?.mountEntity;
		if (entityHandle == null)
		{
			return element.executeTargetType == EExecuteTargetType.Mount;
		}
		if (element.executeTargetType == EExecuteTargetType.Mount)
		{
			baseElement?.SetExecutor(baseElement.GetAttacker(), entityHandle, baseElement.GetSource());
			entityHandle.entity?.Execute(element);
			return true;
		}
		if (element.executeTargetType == EExecuteTargetType.All)
		{
			IElement element2 = ClassManager.Get(baseElement?.GetType()) as IElement;
			baseElement?.CopyTo(ref element2);
			element2?.SetExecutor(baseElement?.GetAttacker(), entityHandle, baseElement?.GetSource());
			element2.executeTargetType = EExecuteTargetType.Mount;
			entityHandle.entity?.Execute(element2);
		}
		goto IL_016d;
		IL_016d:
		return false;
	}

	private bool MountOnExecuteOption(IElement element)
	{
		EntityHandle rider = m_entity.GetEntity<MountEntity>().data.rider;
		if (rider == null)
		{
			return element.executeTargetType == EExecuteTargetType.Rider;
		}
		BaseElement baseElement = element as BaseElement;
		if (element.executeTargetType == EExecuteTargetType.Rider)
		{
			baseElement?.SetExecutor(baseElement.GetAttacker(), rider, baseElement.GetSource());
			rider.entity?.Execute(element);
			return true;
		}
		if (element.executeTargetType == EExecuteTargetType.All)
		{
			IElement element2 = ClassManager.Get(baseElement?.GetType()) as IElement;
			baseElement?.CopyTo(ref element2);
			element2.SetExecutor(baseElement?.GetAttacker(), rider, baseElement?.GetSource());
			element2.executeTargetType = EExecuteTargetType.Rider;
			rider.entity?.Execute(element2);
		}
		return false;
	}

	private void OnExecutePartyStateElement(PartyStateElement element)
	{
		if (m_entity.entity.data.entityType != EEntityType.Hero)
		{
			return;
		}
		if (!Macro.IsBattleSimulator && !m_aliveData.isMainControl && !element.isRemote)
		{
			BuffService.AddRemoteElement(element);
			return;
		}
		for (int i = 0; i < m_elementList.Count; i++)
		{
			if (m_elementList.get_Item(i) is PartyStateElement partyStateElement && IsBlock(partyStateElement.realConfig, element.realConfig))
			{
				return;
			}
		}
		for (int num = m_elementList.Count - 1; num >= 0; num--)
		{
			if (m_elementList.get_Item(num) is PartyStateElement partyStateElement2 && IsCover(partyStateElement2.realConfig, element.realConfig))
			{
				m_elementList.RemoveAt(num);
				ClassManager.Free(partyStateElement2);
			}
		}
		for (int num2 = m_elementList.Count - 1; num2 >= 0; num2--)
		{
			if (m_elementList.get_Item(num2) is PartyStateElement partyStateElement3 && IsUpdateTime(partyStateElement3.realConfig, element.realConfig))
			{
				ClassManager.Free(element);
				partyStateElement3.BeforeExecute();
			}
		}
		element.BeforeExecute();
		ExcuteElement(element);
	}

	public bool IsBlock(ConfigTPartyStateElementParams alreadyHaveElement, ConfigTPartyStateElementParams newElement)
	{
		return false;
	}

	public bool IsCoexist(TPartyStateElementParams alreadyHaveElement, TPartyStateElementParams newElement)
	{
		return false;
	}

	public bool IsCover(ConfigTPartyStateElementParams alreadyHaveElement, ConfigTPartyStateElementParams newElement)
	{
		return false;
	}

	public bool IsUpdateTime(ConfigTPartyStateElementParams alreadyHaveElement, ConfigTPartyStateElementParams newElement)
	{
		return false;
	}

	private void SyncBattleMonsterElement()
	{
		AliveEntity obj = m_entity.entity as AliveEntity;
		if (obj == null || obj.data.playerNetworkState != EPlayerNetworkState.LocalControlled || m_entity.entity.data.entityType != EEntityType.Monster || m_entity.entity.data.campType == ECampType.Player || BattleManager.battleFieldEntity == null || !BattleManager.IsInBattle(m_entity))
		{
			return;
		}
		List<IElement> list = new List<IElement>();
		foreach (IElement item in BattleManager.battleFieldEntity?.entity.GetSystem<AliveElementSystem>().elementList)
		{
			if (!item.types.Contains(1003) || item.fromPlayerUniqueId == 0)
			{
				continue;
			}
			bool flag = true;
			foreach (IElement element2 in m_elementList)
			{
				if (element2.fromPlayerUniqueId == item.fromPlayerUniqueId)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				BaseElement baseElement = item as BaseElement;
				IElement element = ClassManager.Get(baseElement?.GetType()) as IElement;
				baseElement?.CopyAllDataTo(ref element);
				element?.SetExecutor(baseElement, m_entity);
				list.Add(element);
			}
		}
		foreach (IElement item2 in list)
		{
			m_entity.entity?.Execute(item2);
		}
	}

	private void DispelBattleMonsterElement()
	{
		AliveEntity obj = m_entity.entity as AliveEntity;
		if (obj == null || obj.data.playerNetworkState != EPlayerNetworkState.LocalControlled || m_entity.entity.data.entityType != EEntityType.Monster || m_entity.entity.data.campType == ECampType.Player)
		{
			return;
		}
		List<IElement> list = new List<IElement>();
		foreach (IElement element in m_elementList)
		{
			if (element.types.Contains(1003))
			{
				list.Add(element);
			}
		}
		foreach (IElement item in list)
		{
			ClearElement(item);
		}
	}

	private void SyncTeamElement()
	{
		if (EntityManager.MainPlayer?.entity == null)
		{
			return;
		}
		AliveEntity obj = m_entity.entity as AliveEntity;
		if (obj == null || obj.data.playerNetworkState != EPlayerNetworkState.LocalControlled)
		{
			return;
		}
		List<IElement> list = AzurCollectionPool<List<IElement>, IElement>.Get();
		if (m_entity.entity.data.entityType == EEntityType.Pet || m_entity.entity.data.entityType == EEntityType.Mount || m_entity.entity.data.entityType == EEntityType.Hero || (m_entity.entity.data.entityType == EEntityType.KiBo && m_entity.entity.data.campType == KiboDuelDefine.SelfCamp))
		{
			foreach (IElement element2 in EntityManager.MainPlayer.entity.GetSystem<AliveElementSystem>().elementList)
			{
				bool num = (element2.types.Contains(1000) || element2.types.Contains(1001)) && m_entity.entity.data.entityType == EEntityType.Hero;
				bool flag = (element2.types.Contains(1000) || element2.types.Contains(1002)) && (m_entity.entity.data.entityType == EEntityType.Pet || m_entity.entity.data.entityType == EEntityType.Mount || (m_entity.entity.data.entityType == EEntityType.KiBo && m_entity.entity.data.campType == KiboDuelDefine.SelfCamp));
				if ((!num && !flag) || element2.fromPlayerUniqueId == 0)
				{
					continue;
				}
				bool flag2 = true;
				foreach (IElement element3 in m_elementList)
				{
					if (element3.fromPlayerUniqueId == element2.fromPlayerUniqueId)
					{
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					BaseElement baseElement = element2 as BaseElement;
					IElement element = ClassManager.Get(baseElement?.GetType()) as IElement;
					baseElement?.CopyAllDataTo(ref element);
					element?.SetExecutor(baseElement, m_entity);
					list.Add(element);
				}
			}
		}
		foreach (IElement item in list)
		{
			if (!item.free)
			{
				m_entity.entity?.Execute(item);
			}
		}
		AzurCollectionPool<List<IElement>, IElement>.Release(list);
	}

	private bool CheckTeamElement(IElement element)
	{
		AliveEntity obj = m_entity.entity as AliveEntity;
		if (obj == null || obj.data.playerNetworkState != EPlayerNetworkState.LocalControlled)
		{
			return true;
		}
		if (element.types.Contains(1004) && (m_entity.entity is HeroEntity || m_entity.entity is PetEntity || m_entity.entity is MountEntity))
		{
			element.SetExecutor(element.attacker, EntityManager.MainPlayer, element.source);
			EntityManager.MainPlayer.entity?.Execute(element);
			return false;
		}
		bool num = m_entity.entity is HeroEntity && (element.types.Contains(1000) || element.types.Contains(1001));
		bool flag = (m_entity.entity is PetEntity || m_entity.entity is MountEntity || (m_entity.entity is KiBoEntity && m_entity.entity.data.campType == KiboDuelDefine.SelfCamp)) && (element.types.Contains(1000) || element.types.Contains(1002));
		if (!num && !flag)
		{
			return true;
		}
		if (element.fromPlayerUniqueId == 0L && !element.isRemote)
		{
			element.SetExecutor(element.attacker, EntityManager.MainPlayer, element.source);
			EntityManager.MainPlayer.entity?.Execute(element);
			return false;
		}
		return true;
	}

	private bool CheckShareElement(IElement element)
	{
		AliveEntity obj = m_entity.entity as AliveEntity;
		if (obj == null || obj.data.playerNetworkState != EPlayerNetworkState.LocalControlled)
		{
			return true;
		}
		if (m_entity.GetEntity<PlayerEntity>() == null && element is ShieldElement { isTeamShield: not false })
		{
			element.SetExecutor(element.attacker, EntityManager.MainPlayer, element.source);
			EntityManager.MainPlayer.entity.Execute(element);
			return false;
		}
		return true;
	}

	private void AfterTeamElement(IElement element, ulong teamSourceUniqueId = 0uL)
	{
		AliveEntity obj = m_entity.entity as AliveEntity;
		if (obj == null || obj.data.playerNetworkState != EPlayerNetworkState.LocalControlled)
		{
			return;
		}
		bool flag = element.types.Contains(1000) || element.types.Contains(1001);
		bool flag2 = element.types.Contains(1000) || element.types.Contains(1002);
		bool flag3 = element.types.Contains(1003);
		if (!flag && !flag2 && !flag3)
		{
			return;
		}
		if (m_entity.entity.data.entityType == EEntityType.Player)
		{
			element.fromPlayerUniqueId = ((teamSourceUniqueId != 0L) ? teamSourceUniqueId : element.uniqueId);
			if (flag)
			{
				foreach (EntityHandle allLocalHero in EntityManager.GetAllLocalHeroes())
				{
					BaseElement baseElement = element as BaseElement;
					IElement element2 = ClassManager.Get(baseElement?.GetType()) as IElement;
					baseElement?.CopyAllDataTo(ref element2);
					element2?.SetExecutor(baseElement, allLocalHero);
					allLocalHero.entity?.Execute(element2);
				}
			}
			if (!flag2)
			{
				return;
			}
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null && controllingEntity.entity.state.GetCurrentStateType() == EFsmStateType.Ride)
			{
				EntityHandle entityHandle = (m_entity.entity as PlayerEntity)?.data.mountEntity;
				BaseElement baseElement2 = element as BaseElement;
				IElement element3 = ClassManager.Get(baseElement2?.GetType()) as IElement;
				baseElement2?.CopyAllDataTo(ref element3);
				element3?.SetExecutor(baseElement2, entityHandle);
				entityHandle.entity?.Execute(element3);
			}
			foreach (EntityHandle allLocalPet in EntityManager.GetAllLocalPets())
			{
				BaseElement baseElement3 = element as BaseElement;
				IElement element4 = ClassManager.Get(baseElement3?.GetType()) as IElement;
				baseElement3?.CopyAllDataTo(ref element4);
				element4?.SetExecutor(baseElement3, allLocalPet);
				allLocalPet.entity?.Execute(element4);
			}
			{
				foreach (EntityHandle item in EntityManager.GetAllPlayerKibo(m_entity))
				{
					BaseElement baseElement4 = element as BaseElement;
					IElement element5 = ClassManager.Get(baseElement4?.GetType()) as IElement;
					baseElement4?.CopyAllDataTo(ref element5);
					element5?.SetExecutor(baseElement4, item);
					item.entity?.Execute(element5);
				}
				return;
			}
		}
		if (m_entity.entity.data.entityType != EEntityType.BattleField)
		{
			return;
		}
		element.fromPlayerUniqueId = ((teamSourceUniqueId != 0L) ? teamSourceUniqueId : element.uniqueId);
		if (!flag3)
		{
			return;
		}
		foreach (EntityHandle allMonster in EntityManager.GetAllMonsters())
		{
			if (allMonster.GetEntity<MonsterEntity>().IsInBattle && m_entity.entity.data.campType != ECampType.Player)
			{
				BaseElement baseElement5 = element as BaseElement;
				IElement element6 = ClassManager.Get(baseElement5?.GetType()) as IElement;
				baseElement5?.CopyAllDataTo(ref element6);
				element6?.SetExecutor(baseElement5, allMonster);
				allMonster.entity?.Execute(element6);
			}
		}
	}

	private bool IsSameElement(TElementParams ele1, TElementParams ele2)
	{
		if (ele1.elementConfigId == ele2.elementConfigId)
		{
			return true;
		}
		return false;
	}

	private bool IsSameElement(ConfigObject ele1, ConfigObject ele2)
	{
		return ele1 == ele2;
	}

	private bool IsMutuallyExclusiveElement(IElement target, IElement self)
	{
		if (self.mutuallyExclusiveId == 0 || target.tags.Contains(501))
		{
			return false;
		}
		return target.mutuallyExclusiveId == self.mutuallyExclusiveId;
	}

	void IInject.OnInjectClear()
	{
		for (int i = 0; i < m_tempList.Count; i++)
		{
			ClassManager.Free(m_tempList.get_Item(i));
		}
		m_tempList.Clear();
	}

	private void ExcuteElement(IElement element)
	{
		m_currentFrameElementList.Add(element.elementId);
		m_currentFrameElementStack.Clear();
		for (int i = 0; i < m_currentFrameElementList.Count; i++)
		{
			m_currentFrameElementStack.Push(m_currentFrameElementList.get_Item(i));
		}
		if (CheckShouldContinue(20))
		{
			string text = "";
			for (int j = 0; j < m_currentFrameElementList.Count; j++)
			{
				text = text + m_currentFrameElementList.get_Item(j) + "|";
			}
			return;
		}
		if (element.isLasting && element.cancelWithTags.Count > 0)
		{
			List<IElement> list = AzurCollectionPool<List<IElement>, IElement>.Get();
			list.AddRange(m_elementList);
			foreach (IElement item in list)
			{
				if (item.free || !item.isLasting)
				{
					continue;
				}
				bool flag = true;
				foreach (int cancelWithTag in element.cancelWithTags)
				{
					if (!item.tags.Contains(cancelWithTag))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					ClearElement(item);
				}
			}
			AzurCollectionPool<List<IElement>, IElement>.Release(list);
		}
		m_elementList.Add(element);
		element.elementVerifyInfo = new CustomBattleVerifyInfo
		{
			battleIndex = BattleVerifyService.GetBattleIndex(),
			relatedIndex = element.elementVerifyInfo.relatedIndex,
			skillVerifyType = element.elementVerifyInfo.skillVerifyType,
			source_id = element.elementVerifyInfo.source_id,
			opTime = element.elementVerifyInfo.opTime
		};
		if (!Macro.IsBattleSimulator && element.isRemote)
		{
			(element as BaseElement).RemoteExecute();
		}
		else
		{
			element.CollectExecuteParams();
			BuffService.MultipleSyncElement(1, element);
			element.Execute();
			(element as BaseElement)?.ExecuteElementEvent();
			if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
			{
				BuffService.MultipleSyncElement(3, element);
			}
		}
		if (element is BaseElement { free: false } baseElement)
		{
			SkillUtility.InvokeTriggerElement_ElementHandle(baseElement.GetSource(), baseElement.GetExecutor(), baseElement.GetAttacker(), EElementTriggerEventType.AfterGetElement, baseElement.elementConfigId, baseElement.config);
		}
	}

	private bool CheckShouldContinue(int nums)
	{
		if (m_currentFrameElementStack.Count < nums)
		{
			return false;
		}
		m_tempElementList.Clear();
		m_tempEleList.Clear();
		int num = m_currentFrameElementStack.Pop();
		m_tempElementList.Enqueue(num);
		m_tempEleList.Add(num);
		while (m_currentFrameElementStack.Count > 0 && m_currentFrameElementStack.Peek() != num)
		{
			int num2 = m_currentFrameElementStack.Pop();
			m_tempElementList.Enqueue(num2);
			m_tempEleList.Add(num2);
		}
		if (m_tempEleList.Count * (nums - 1) > m_currentFrameElementStack.Count)
		{
			return false;
		}
		for (int i = 0; i < nums - 2; i++)
		{
			for (int j = 0; j < m_tempEleList.Count; j++)
			{
				m_tempElementList.Enqueue(m_tempEleList.get_Item(j));
			}
		}
		while (m_tempElementList.Count > 0)
		{
			if (m_currentFrameElementStack.Pop() != m_tempElementList.Dequeue())
			{
				return false;
			}
		}
		return true;
	}

	public void ClearElement(bool isForceRemove = false)
	{
		for (int num = m_elementList.Count - 1; num >= 0; num--)
		{
			IElement element = m_elementList.get_Item(num);
			if (!element.tags.Contains(11) && !element.tags.Contains(501) && (element.IsOwnDeadRemove | isForceRemove))
			{
				ClearTeamElement(element);
				m_elementList.RemoveAt(num);
				ClassManager.Free(element);
			}
		}
	}

	private void ClearCoveredWeatherElements(WeatherControlElement incoming)
	{
		if (!incoming.isLasting || incoming.combineType != ECombineType.Cover)
		{
			return;
		}
		List<(WeatherControlElement, ulong, int)> list = AzurCollectionPool<List<(WeatherControlElement, ulong, int)>, (WeatherControlElement, ulong, int)>.Get();
		try
		{
			for (int i = 0; i < m_elementList.Count; i++)
			{
				if (m_elementList.get_Item(i) is WeatherControlElement weatherControlElement && weatherControlElement != incoming && (incoming.uniqueId == 0L || weatherControlElement.uniqueId != incoming.uniqueId) && (IsSameElement(weatherControlElement.config, incoming.config) || IsMutuallyExclusiveElement(weatherControlElement, incoming)))
				{
					list.Add((weatherControlElement, weatherControlElement.uniqueId, weatherControlElement.version));
				}
			}
			foreach (var (weatherControlElement2, num, num2) in list)
			{
				if (weatherControlElement2.uniqueId == num && weatherControlElement2.version == num2 && m_elementList.Contains(weatherControlElement2))
				{
					if (incoming.isRemote)
					{
						weatherControlElement2.PrepareMirrorRemoval();
					}
					ClearElement(weatherControlElement2);
				}
			}
		}
		finally
		{
			AzurCollectionPool<List<(WeatherControlElement, ulong, int)>, (WeatherControlElement, ulong, int)>.Release(list);
		}
	}

	public void ClearElement(IElement element)
	{
		m_elementList.Remove(element);
		ClearTeamElement(element);
		ClassManager.Free(element);
	}

	private void ClearTeamElement(IElement element)
	{
		AliveEntity obj = m_entity.entity as AliveEntity;
		if (obj == null || obj.data.playerNetworkState != EPlayerNetworkState.LocalControlled)
		{
			return;
		}
		if (m_entity.entity.data.entityType == EEntityType.Player)
		{
			bool num = element.types.Contains(1000) || element.types.Contains(1001);
			bool flag = element.types.Contains(1000) || element.types.Contains(1002);
			if (num)
			{
				foreach (EntityHandle allLocalHero in EntityManager.GetAllLocalHeroes())
				{
					using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
					filterElementTransmitArgs.uniqueId = element.fromPlayerUniqueId;
					allLocalHero.entity.Transmit(ETransmitType.FreeElementByPlayerElementID, filterElementTransmitArgs);
					filterElementTransmitArgs.Free();
				}
			}
			if (!flag)
			{
				return;
			}
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null && controllingEntity.entity?.state.GetCurrentStateType() == EFsmStateType.Ride)
			{
				EntityHandle entityHandle = (m_entity.entity as PlayerEntity)?.data.mountEntity;
				using FilterElementTransmitArgs filterElementTransmitArgs2 = ClassManager.Get<FilterElementTransmitArgs>();
				filterElementTransmitArgs2.uniqueId = element.fromPlayerUniqueId;
				entityHandle.entity.Transmit(ETransmitType.FreeElementByPlayerElementID, filterElementTransmitArgs2);
				filterElementTransmitArgs2.Free();
			}
			foreach (EntityHandle allLocalPet in EntityManager.GetAllLocalPets())
			{
				using FilterElementTransmitArgs filterElementTransmitArgs3 = ClassManager.Get<FilterElementTransmitArgs>();
				filterElementTransmitArgs3.uniqueId = element.fromPlayerUniqueId;
				allLocalPet.entity.Transmit(ETransmitType.FreeElementByPlayerElementID, filterElementTransmitArgs3);
				filterElementTransmitArgs3.Free();
			}
			{
				foreach (EntityHandle item in EntityManager.GetAllPlayerKibo(m_entity))
				{
					using FilterElementTransmitArgs filterElementTransmitArgs4 = ClassManager.Get<FilterElementTransmitArgs>();
					filterElementTransmitArgs4.uniqueId = element.fromPlayerUniqueId;
					item.entity.Transmit(ETransmitType.FreeElementByPlayerElementID, filterElementTransmitArgs4);
					filterElementTransmitArgs4.Free();
				}
				return;
			}
		}
		if (m_entity.entity.data.entityType != EEntityType.BattleField || !element.types.Contains(1003))
		{
			return;
		}
		foreach (EntityHandle allMonster in EntityManager.GetAllMonsters())
		{
			if (m_entity.entity.data.campType != ECampType.Player)
			{
				using FilterElementTransmitArgs filterElementTransmitArgs5 = ClassManager.Get<FilterElementTransmitArgs>();
				filterElementTransmitArgs5.uniqueId = element.fromPlayerUniqueId;
				allMonster.entity.Transmit(ETransmitType.FreeElementByPlayerElementID, filterElementTransmitArgs5);
				filterElementTransmitArgs5.Free();
			}
		}
	}

	private void Clear()
	{
		for (int i = 0; i < m_tempList.Count; i++)
		{
			ClassManager.Free(m_tempList.get_Item(i));
		}
		for (int j = 0; j < m_prefsList.Count; j++)
		{
			ClassManager.Free(m_prefsList.get_Item(j));
		}
		m_prefsList.Clear();
		m_tempList.Clear();
		for (int num = m_elementList.Count - 1; num >= 0; num--)
		{
			IElement element = m_elementList.get_Item(num);
			ClearTeamElement(element);
			m_elementList.RemoveAt(num);
			ClassManager.Free(element);
		}
		for (int num2 = m_elementList.Count - 1; num2 >= 0; num2--)
		{
			IElement element2 = m_elementList.get_Item(num2);
			ClearTeamElement(element2);
			m_elementList.RemoveAt(num2);
			ClassManager.Free(element2);
		}
		for (int k = 0; k < m_toRemoveElement.Count; k++)
		{
			ClassManager.Free(m_toRemoveElement.get_Item(k));
		}
		m_toRemoveElement.Clear();
		m_elementList.Clear();
		m_filterElement.Clear();
		m_aliveData = null;
		m_entity = null;
	}

	public void OnDeading()
	{
		ClearElement(isForceRemove: true);
	}

	void IBorn.OnBorn()
	{
		LoadInitialElements();
	}

	public bool TryGetElement(int elementID, out IElement element)
	{
		element = null;
		foreach (IElement element2 in m_elementList)
		{
			if (element2.elementId == elementID)
			{
				element = element2;
				return true;
			}
		}
		return false;
	}

	private void LoadInitialElements()
	{
		switch (m_entity.entity.data.entityType)
		{
		case EEntityType.Player:
			SyncWorldBuff();
			break;
		case EEntityType.Hero:
			SyncTeamElement();
			SyncPersonalBuff();
			SyncMapElement(WorldBuffManager.MapHeroElements);
			break;
		case EEntityType.Pet:
			SyncTeamElement();
			SyncPersonalBuff();
			SyncMapElement(WorldBuffManager.MapPetElements);
			break;
		case EEntityType.Mount:
			SyncTeamElement();
			SyncPersonalBuff();
			SyncMapElement(WorldBuffManager.MapPetElements);
			break;
		case EEntityType.KiBo:
			SyncTeamElement();
			break;
		case EEntityType.KiBoMonster:
			SyncTeamElement();
			break;
		case EEntityType.Monster:
			SyncMapElement(WorldBuffManager.MapMonsterElements);
			SyncMonsterElements();
			break;
		}
	}

	private void SyncMonsterElements()
	{
		MonsterData monsterData = m_aliveData as MonsterData;
		if (AzurWorld.abyssMgr.isInAbyss)
		{
			CostProfiler.BeginRecord(m_aliveData.entityId, "AzurWorld.abyssMgr.isInAbyss", CostType.None, null, "SyncMonsterElements");
			foreach (uint buff in AzurWorld.abyssMgr.buffs)
			{
				InjectElement((int)buff, 0, m_aliveData.entityId, m_aliveData.entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
				{
					skillVerifyType = SkillVerifyType.SkillVerifyTypeNone,
					source_id = (uint)m_aliveData.configId,
					opTime = (ulong)TimeUtility.NowMillisecond
				}, null, 0, null, 0, 0uL);
			}
			CostProfiler.EndRecord(m_aliveData.entityId, "AzurWorld.abyssMgr.isInAbyss", CostType.None, ",初始化深渊buff", null, "SyncMonsterElements");
		}
		TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(monsterData.EnemyPackId);
		if (Macro.IsBattleSimulator)
		{
			CostProfiler.BeginRecord(m_aliveData.entityId, "EnemyPropertyskill", CostType.None, null, "SyncMonsterElements");
			foreach (int item in data.bornElement)
			{
				if (monsterData.elementProperty.GetExistElement(item) == null)
				{
					InjectElement(item, 0, m_aliveData.entityId, m_aliveData.entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
					{
						skillVerifyType = SkillVerifyType.SkillVerifyTypeSMonster,
						source_id = (uint)m_aliveData.configId,
						opTime = (ulong)TimeUtility.NowMillisecond
					}, null, 0, null, 0, 0uL);
				}
			}
			CostProfiler.EndRecord(monsterData.entityId, "EnemyPropertyskill", CostType.None, ",怪物出身自带元素", null, "SyncMonsterElements");
		}
		if (!AzurWorld.service.entity.TryGetEntitySyncBlock(monsterData.UUID, out var syncBlock) || syncBlock.bornElementConfigIds == null)
		{
			return;
		}
		foreach (int bornElementConfigId in syncBlock.bornElementConfigIds)
		{
			if (monsterData.elementProperty.GetExistElement(bornElementConfigId) == null)
			{
				InjectElement(bornElementConfigId, 0, monsterData.entityId, monsterData.entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
				{
					skillVerifyType = SkillVerifyType.SkillVerifyTypeSMonster,
					source_id = (uint)monsterData.configId,
					opTime = (ulong)TimeUtility.NowMillisecond
				}, null, 0, null, 0, 0uL);
			}
		}
	}

	private void SyncWorldBuff()
	{
		foreach (WorldBuffManager.WorldBuff worldBuff in WorldBuffManager.WorldBuffs)
		{
			if (m_elementList.Find((IElement i) => i.elementId == worldBuff.elementConfigID) != null)
			{
				continue;
			}
			ConfigObject element = SkillConfigManager.GetElement(worldBuff.elementConfigID);
			if (element == null)
			{
				continue;
			}
			using ConfigInterfaceHandle configInterfaceHandle = element.ReadAsInterface();
			IConfigTElementParams configTElementParams = configInterfaceHandle.TryAs<IConfigTElementParams>();
			if (configTElementParams != null && (m_entity.entity.data.entityType != EEntityType.Hero || configTElementParams.types.Contains(1000) || configTElementParams.types.Contains(1001)) && ((m_entity.entity.data.entityType != EEntityType.Pet && m_entity.entity.data.entityType != EEntityType.Mount) || configTElementParams.types.Contains(1000) || configTElementParams.types.Contains(1002)))
			{
				CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
				{
					skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
					source_id = 6L,
					opTime = (ulong)TimeUtility.NowMillisecond
				};
				IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
				element2?.SetExecutor(m_entity, m_entity, m_entity);
				element2?.Parse(element, SkillSourceStruct.s_default, verifyInfo);
				m_entity.entity.Execute(element2);
			}
		}
	}

	private void SyncPersonalBuff()
	{
		foreach (WorldBuffManager.PersonalBuff personalBuff in WorldBuffManager.PersonalBuffs)
		{
			if (personalBuff.targetId == m_aliveData.UUID && m_elementList.Find((IElement i) => i.elementId == personalBuff.elementConfigID) == null)
			{
				ConfigObject element = SkillConfigManager.GetElement(personalBuff.elementConfigID);
				if (!(element == null))
				{
					CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
					{
						skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
						source_id = 6L,
						opTime = (ulong)TimeUtility.NowMillisecond
					};
					IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
					element2?.SetExecutor(m_entity, m_entity, m_entity);
					element2?.Parse(element, SkillSourceStruct.s_default, verifyInfo);
					m_entity.entity.Execute(element2);
				}
			}
		}
	}

	private void SyncMapElement(IReadOnlyList<int> mapElements)
	{
		foreach (int elementConfigID in mapElements)
		{
			if (m_elementList.Find((IElement i) => i.elementId == elementConfigID) == null)
			{
				ConfigObject element = SkillConfigManager.GetElement(elementConfigID);
				if (!(element == null))
				{
					CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
					{
						skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
						source_id = 6L,
						opTime = (ulong)TimeUtility.NowMillisecond
					};
					IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
					element2?.SetExecutor(m_entity, m_entity, m_entity);
					element2?.Parse(element, SkillSourceStruct.s_default, verifyInfo);
					m_entity.entity.Execute(element2);
				}
			}
		}
	}

	public void MoveTo(EntityHandle entity, bool containGene = false)
	{
		foreach (IElement element2 in m_elementList)
		{
			if (!containGene && element2.tags.Contains(60) && !element2.tags.Contains(9999))
			{
				IElement element = ClassManager.Get(element2.GetType()) as IElement;
				element2.CopyTo(ref element);
				EntityHandle attacker = ((element2.attacker == element2.executor) ? entity : element2.attacker);
				EntityHandle source = ((element2.source == element2.executor) ? entity : element2.source);
				EntityHandle creator = ((element2.creator == element2.executor) ? entity : element2.creator);
				element.SetExecutor(attacker, entity, source, creator);
				entity.entity.Execute(element);
			}
		}
	}

	public void SwitchControlState()
	{
		if (m_aliveData.isMainControl)
		{
			foreach (IElement element in m_elementList)
			{
				if (element.isRemote)
				{
					element.isRemote = false;
					element.Register();
					element.SwitchToLocal();
				}
			}
			return;
		}
		foreach (IElement element2 in m_elementList)
		{
			if (!element2.isRemote)
			{
				if (m_aliveData.entityType == EEntityType.WeatherEntity)
				{
					element2.Unregister();
				}
				element2.isRemote = true;
				if (m_aliveData.entityType != EEntityType.WeatherEntity)
				{
					element2.Unregister();
				}
				element2.SwitchToRemote();
			}
		}
	}

	public static void InjectElement(int elementConfigID, int skillID, int attackerID, int executorID, AddElementStruct addElementStruct, CustomBattleVerifyInfo verifyInfo, List<AttributeEntry> attributeEntries = null, int creatorId = 0, List<BattleLinkNode> linkNodes = null, int link_id = 0, ulong sourceParam = 0uL, int skillIndex = 0)
	{
		EntityHandle entity = EntityManager.GetEntity(executorID);
		if (entity == null)
		{
			return;
		}
		ConfigObject element = SkillConfigManager.GetElement(elementConfigID);
		if (element == null)
		{
			return;
		}
		if (addElementStruct.isRemote && addElementStruct.uniqueID != 0L)
		{
			AliveEntity entity2 = entity.GetEntity<AliveEntity>();
			if (entity2 != null)
			{
				List<BaseElement> existElements = entity2.data.elementProperty.existElements;
				for (int i = 0; i < existElements.Count; i++)
				{
					BaseElement baseElement = existElements.get_Item(i);
					if (!baseElement.free && baseElement.uniqueId == addElementStruct.uniqueID)
					{
						return;
					}
				}
			}
		}
		IElement element2 = ClassManager.Get(ElementRuntimeTypeMap.GetElementRuntimeType(element.type)) as IElement;
		element2.isRemote = addElementStruct.isRemote;
		element2.RemoveWhenSwitchClient = addElementStruct.removeOnSwitchClient;
		element2.uniqueId = addElementStruct.uniqueID;
		element2.parentUniqueId = addElementStruct.parentUniqueID;
		EntityHandle entity3 = EntityManager.GetEntity(creatorId);
		EntityHandle entity4 = EntityManager.GetEntity(attackerID);
		element2.SetExecutor(entity4, entity, entity4, entity3);
		if (sourceParam == 0L)
		{
			sourceParam = BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeNone, (int)verifyInfo.source_id);
		}
		element2.Parse(element, new SkillSourceStruct(skillID, skillIndex, sourceParam), verifyInfo);
		element2.numberLayers = addElementStruct.layer;
		element2.SetCurrentCollisionInfo(addElementStruct.collisionInfo);
		element2.SetCustomReboundId(addElementStruct.customReboundId);
		element2.SetCustomReboundType(addElementStruct.customReboundType);
		if (element2 is DamageElement damageElement && addElementStruct.attackPointInfo.attackPoint != Vector3.zero)
		{
			damageElement.SetAttackerCacheInfo(addElementStruct.attackPointInfo.attackPoint, addElementStruct.attackPointInfo.attackDir);
		}
		if (attributeEntries != null)
		{
			element2.OverrideAttributeEntries(attributeEntries);
		}
		if (element2 is LinkElement linkElement && linkNodes != null)
		{
			linkElement.SyncSetLinkNodes(linkNodes, link_id);
		}
		entity.entity.Execute(element2);
		if (!element2.free && element2.isLasting && addElementStruct.duration > 0f)
		{
			((BaseElement)element2).RefreshDuration(addElementStruct.duration);
		}
	}

	public static bool HasElement(EntityHandle entity, int elementId, out ulong uniqueId)
	{
		uniqueId = 0uL;
		if (entity == null)
		{
			return false;
		}
		foreach (BaseElement existElement in entity.GetEntity<AliveEntity>().data.elementProperty.existElements)
		{
			if (existElement.elementId == elementId)
			{
				uniqueId = existElement.uniqueId;
				return true;
			}
		}
		return false;
	}

	public static void FreeElement(ulong uniqueId, int executorID)
	{
		EntityHandle entity = EntityManager.GetEntity(executorID);
		if (entity != null)
		{
			using (FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>())
			{
				filterElementTransmitArgs.uniqueId = uniqueId;
				entity.entity.Transmit(ETransmitType.FreeElement, filterElementTransmitArgs);
				filterElementTransmitArgs.Free();
			}
		}
	}

	public static void FreeElementByConfigID(int elementID, int executorID)
	{
		EntityHandle entity = EntityManager.GetEntity(executorID);
		if (entity != null)
		{
			using (FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>())
			{
				filterElementTransmitArgs.configId = elementID;
				entity.entity.Transmit(ETransmitType.FreeElementByConfigId, filterElementTransmitArgs);
				filterElementTransmitArgs.Free();
			}
		}
	}

	public static void FreeElementByUniqueID(ulong uniqueId, int executorID, int layer = 0)
	{
		EntityHandle entity = EntityManager.GetEntity(executorID);
		if (entity != null)
		{
			using (FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>())
			{
				filterElementTransmitArgs.uniqueId = uniqueId;
				filterElementTransmitArgs.layers = layer;
				entity.entity.Transmit(ETransmitType.FreeElementByUnqueID, filterElementTransmitArgs);
				filterElementTransmitArgs.Free();
			}
		}
	}

	public static void FreeChildElementByUniqueID(ulong uniqueId, int executorID, ulong executorUUID)
	{
		if (uniqueId == 0L)
		{
			return;
		}
		EntityHandle entity = EntityManager.GetEntity(executorID);
		object obj;
		if (entity != null)
		{
			AliveEntity entity2 = entity.GetEntity<AliveEntity>();
			if (entity2 != null)
			{
				obj = entity2.data.elementProperty.GetExistByUniqueId(uniqueId);
				goto IL_002c;
			}
		}
		obj = null;
		goto IL_002c;
		IL_002c:
		BaseElement baseElement = (BaseElement)obj;
		if (baseElement == null)
		{
			BuffService.BroadcastBuffOpeDel(uniqueId, executorUUID);
			return;
		}
		bool isRemote = baseElement.isRemote;
		FreeElementByUniqueID(uniqueId, executorID);
		if (isRemote)
		{
			BuffService.BroadcastBuffOpeDel(uniqueId, executorUUID);
		}
	}

	public static void FreeElementByTag(int tag, int executorID, int layer = 0)
	{
		EntityHandle entity = EntityManager.GetEntity(executorID);
		if (entity == null)
		{
			return;
		}
		using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
		filterElementTransmitArgs.tag = tag;
		filterElementTransmitArgs.layers = layer;
		entity.entity.Transmit(ETransmitType.FreeElementByTag, filterElementTransmitArgs);
		filterElementTransmitArgs.Free();
	}

	public static void ChangeElementNumberLayers(EntityHandle executor, ulong uniqueId, int numberLayers, List<AttributeEntry> attributeEntries = null)
	{
		BaseElement existByUniqueId = executor.GetEntity<AliveEntity>().data.elementProperty.GetExistByUniqueId(uniqueId);
		if (existByUniqueId != null)
		{
			existByUniqueId.numberLayers = numberLayers;
			if (attributeEntries != null)
			{
				existByUniqueId.OverrideAttributeEntries(attributeEntries);
			}
		}
	}

	public static void ChangeElementTotalTime(EntityHandle executor, ulong uniqueId, ulong totalTime)
	{
		BaseElement existByUniqueId = executor.GetEntity<AliveEntity>().data.elementProperty.GetExistByUniqueId(uniqueId);
		if (existByUniqueId != null && totalTime != 0)
		{
			existByUniqueId.RefreshTotalTime((float)totalTime / 1000f);
		}
	}

	public static void ExecuteRemoteDotDamage(EntityHandle executor, ulong uniqueId, ulong executeCount)
	{
		BaseElement existByUniqueId = executor.GetEntity<AliveEntity>().data.elementProperty.GetExistByUniqueId(uniqueId);
		if (existByUniqueId != null && existByUniqueId is DotDamageElement dotDamageElement)
		{
			dotDamageElement.SetExecuteCount((uint)executeCount);
			dotDamageElement.ExecuteDotEffect();
		}
	}

	public static void ExecuteRemoteDotDamage(EntityHandle executor, ulong uniqueId)
	{
		BaseElement existByUniqueId = executor.GetEntity<AliveEntity>().data.elementProperty.GetExistByUniqueId(uniqueId);
		if (existByUniqueId != null && existByUniqueId is DotDamageElement dotDamageElement)
		{
			dotDamageElement.ExecuteDotEffect();
		}
	}

	public void DispelAllFrozenElements()
	{
		for (int num = m_elementList.Count - 1; num >= 0; num--)
		{
			IElement element = m_elementList.get_Item(num);
			if (element is ControlElement { controlPreset: EControlPreset.Frozen })
			{
				m_elementList.RemoveAt(num);
				ClassManager.Free(element);
			}
		}
	}

	private void SwitchTeamShield()
	{
		for (int num = m_elementList.Count - 1; num >= 0; num--)
		{
			if (m_elementList.get_Item(num) is ShieldElement { isTeamShield: not false } shieldElement)
			{
				shieldElement.SwitchShield();
			}
		}
	}

	private void InitHeroGradeElement()
	{
		if (m_aliveData.entityType != EEntityType.Hero || !Macro.IsBattleSimulator || !(m_aliveData is HeroData heroData))
		{
			return;
		}
		TDHeroGrade dataByHero = TDHeroGradeTable.GetDataByHero(heroData.configId, heroData.star);
		if (dataByHero == null)
		{
			return;
		}
		foreach (int item in dataByHero.mainSkill)
		{
			TDHeroGradeEffect data = TDBaseTable<TDHeroGradeEffectTable, TDHeroGradeEffect, int>.GetData(item);
			if (data == null || data.gradeSkill.Count == 0)
			{
				continue;
			}
			foreach (int item2 in data.gradeSkill)
			{
				ConfigObject element = SkillConfigManager.GetElement(item2);
				if (!(element == null))
				{
					CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
					{
						skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
						source_id = 6L,
						opTime = (ulong)TimeUtility.NowMillisecond
					};
					IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
					element2?.SetExecutor(m_entity, m_entity, m_entity);
					element2?.Parse(element, SkillSourceStruct.s_default, verifyInfo);
					m_entity.entity.Execute(element2);
				}
			}
		}
	}
}
