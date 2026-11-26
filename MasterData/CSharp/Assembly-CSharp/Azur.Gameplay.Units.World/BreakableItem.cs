using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.BRG;
using Azur.Gameplay.World.Service.Map;
using Azur.Gameplay.World.WorldInteract;
using Azur.Gameplay.WorldElapse;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class BreakableItem : WorldUnit, IBreakableItem, IInteractModel
{
	public static readonly string kDynamicRendererEndFix = "_dynamic";

	protected EntityHandle m_BreakItemEntityHandle;

	private int m_BreakitemEntityId;

	private List<BreakItemRenderer> m_BreakItemBRGRendererList = new List<BreakItemRenderer>();

	protected BreakItemComponent m_BreakComponent;

	private bool m_IsShowBreakHud;

	protected Action m_OnAttack;

	private bool m_IsHideBreakItemByStory;

	private List<DynamicAssetHandle> m_DynamicAssetHandles = new List<DynamicAssetHandle>();

	private List<Renderer> m_InteractRenderers = new List<Renderer>();

	private float _lastTipTime;

	public override string ClassName => "BreakableItem";

	public bool HasBreakItemBRGRenderer => m_BreakItemBRGRendererList.Count > 0;

	public bool HasStepBreakItemBRGRenderer => m_BreakItemBRGRendererList.Count > 1;

	public float3 center => BornPos;

	public Transform transform => m_BreakItemEntityHandle?.entity?.data.transform?.GetRawTransform();

	public EntityHandle GetBreakItemEntityHandle()
	{
		return m_BreakItemEntityHandle;
	}

	protected override void OnDispose(VarList varlist = null)
	{
		if (m_BreakItemEntityHandle != null)
		{
			OnRemoveBreakAble();
			m_BreakItemEntityHandle = null;
		}
		foreach (DynamicAssetHandle dynamicAssetHandle in m_DynamicAssetHandles)
		{
			dynamicAssetHandle.Dispose();
		}
		m_DynamicAssetHandles.Clear();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnStoryStart, OnStoryStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnStoryEnd, OnStoryEnd);
		m_IsHideBreakItemByStory = false;
		isCanRef = false;
		OnRefresh?.Invoke(this);
		OnRefresh = null;
		m_InteractRenderers.Clear();
		base.OnDispose(varlist);
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
		if (worldInstance is WorldItemEntity worldItemEntity)
		{
			m_BreakItemEntityHandle = EntityManager.GetEntity(worldItemEntity.data.entityId);
			OnInitBreakAble();
			GetComponent<InteractionComponent>()?.RefreshInteract();
			WorldUnitStateComponent component = GetComponent<WorldUnitStateComponent>();
			if (component != null)
			{
				component.EventOnStateCompleteChange -= OnStateCompleteChange;
				component.EventOnStateCompleteChange += OnStateCompleteChange;
			}
			m_BreakItemEntityHandle.entity.handler.customElementExecuteRuleHandler = CustomElementExecuteRule;
			if (ShouldHideByStory())
			{
				SetHideBreakItemByStory(isHide: true);
			}
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnStoryStart, OnStoryStart);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnStoryEnd, OnStoryEnd);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnStoryStart, OnStoryStart);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnStoryEnd, OnStoryEnd);
		}
	}

	protected override void OnAOIEntityCreated(IAOIItem aoiItem)
	{
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldUnitActiveStateChange, VarList.Get() < id < WorldMapId < value: true);
		if (m_BreakItemEntityHandle != null && m_BreakitemEntityId == 0 && m_BreakComponent == null)
		{
			OnInitBreakAble();
		}
		base.OnAOIEntityCreated(aoiItem);
	}

	protected override void OnAOIItemGoOutOfRange(IAOIItem aoiItem)
	{
		if (m_BreakitemEntityId != 0 && m_BreakComponent != null)
		{
			OnRemoveBreakAble();
		}
		base.OnAOIItemGoOutOfRange(aoiItem);
	}

	private void OnStoryStart(EWorldEvent id, VarList args)
	{
		if (ShouldHideByStory())
		{
			SetHideBreakItemByStory(isHide: true);
		}
	}

	private bool ShouldHideByStory()
	{
		if (m_BreakItemEntityHandle == null)
		{
			return false;
		}
		StoryManager storyMgr = AzurWorld.StoryMgr;
		if (storyMgr == null || !storyMgr.IsPlaying || storyMgr.storyType != StoryType.NormalStory)
		{
			return false;
		}
		StorySection section = storyMgr.Section;
		if (section == null)
		{
			return false;
		}
		WorldItemEntity entity = m_BreakItemEntityHandle.GetEntity<WorldItemEntity>();
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		TDWorldmap data = TDWorldmapTable.GetData(WorldMapId, AzurWorld.Instance.CurWorldId);
		return !(data != null) || !data.GetCommonTagList.Contains(StoryConst.StoryAlwaysShowTag) || section.IsInHideArea(entity.transform.position);
	}

	private void OnStoryEnd(EWorldEvent id, VarList args)
	{
		if (m_IsHideBreakItemByStory && m_BreakItemEntityHandle != null)
		{
			SetHideBreakItemByStory(isHide: false);
		}
	}

	private void SetHideBreakItemByStory(bool isHide)
	{
		m_IsHideBreakItemByStory = isHide;
		EntityManager.SetEntityHide(m_BreakItemEntityHandle, EEntityHideSource.PlayStory, isHide);
		HandleBreakableState(isHide);
		HandleBreakItemBrgVisible(!isHide);
	}

	private void OnEntityRemove(EntityHandle entity)
	{
		if (m_BreakitemEntityId != 0 && m_BreakitemEntityId == entity.entity.data.entityId)
		{
			OnRemoveBreakAble();
		}
	}

	public virtual void OnInitBreakAble()
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
		if (data == null)
		{
			return;
		}
		TDWorldItem data2 = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(data.resourceId);
		if (data2 == null || (data2.overwriteId <= 0 && data2.templateId <= 0))
		{
			return;
		}
		WorldItemEntity entity = m_BreakItemEntityHandle.GetEntity<WorldItemEntity>();
		if (entity == null || !entity.IsValid())
		{
			return;
		}
		m_BreakitemEntityId = entity.data.entityId;
		EntityManager.entityOnRemoveHandler.Add(OnEntityRemove);
		GameObject gameObject = entity.model.gameObject;
		m_BreakComponent = gameObject.GetComponent<BreakItemComponent>();
		if (m_BreakComponent == null)
		{
			return;
		}
		if ((bool)entity.worldData.WorldItemContrl)
		{
			m_BreakItemBRGRendererList.Clear();
			m_BreakItemBRGRendererList.AddRange(entity.worldData.WorldItemContrl.m_BreakItemRendererList);
			int num = 0;
			if (m_BreakItemBRGRendererList.Count > 1)
			{
				WorldUnitStateComponent component = GetComponent<WorldUnitStateComponent>();
				if (component != null && component.StateStep > 0)
				{
					num = component.StateStep;
				}
			}
			for (int i = 0; i < m_BreakItemBRGRendererList.Count; i++)
			{
				BreakItemRenderer breakItemRenderer = m_BreakItemBRGRendererList.get_Item(i);
				if (!(breakItemRenderer == null))
				{
					breakItemRenderer.gameObject.SetActive(i == num);
					breakItemRenderer.UsingBRGRenderer(AzurShell.openBRG, id, i == num);
				}
			}
		}
		entity.SetUpdatePriority(enable: false);
		int collisionType = TDGameTable.QueryInt(ConstType.BREAKABLE_DEFAULT_ATTACKTYPE, 64);
		entity.data.SetCollisionType(collisionType);
		m_BreakComponent.Init(m_BreakItemEntityHandle, this, data2.templateId, data2.overwriteId, data.scale);
		m_OnAttack = SetRefresh;
		if (WithoutToolAttackable())
		{
			entity.handler.onCommonDamageRecordHandler.Add(OnEntityTakenDamage);
		}
		else
		{
			entity.handler.onCommonDamageRecordHandler.Add(ShowCantAttackTip);
		}
		entity.SetOnActiveObjCallback(SetObjActive);
		entity.SetOnUpdate(OnUpdateBreakable);
		entity.SetOnUpdateEveryFrame(OnUpdateEveryFrameBreakable);
		entity.SetOnUpdateItemEffect(OnUpdateBreakableItemEffect);
		SetDynamicScanLightMeshInfo(isRemove: false);
	}

	public virtual void OnRemoveBreakAble()
	{
		EntityManager.entityOnRemoveHandler.Remove(OnEntityRemove);
		if (m_BreakComponent != null)
		{
			if (m_BreakComponent.GetCurBreakItemHp() > 0 && m_BreakComponent.GetCurBreakItemStep() > 0)
			{
				m_BreakItemEntityHandle?.entity?.Transmit(ETransmitType.CollectionBreak, null);
			}
			m_BreakComponent.Dispose();
			m_BreakComponent = null;
		}
		if (m_BreakItemBRGRendererList != null)
		{
			for (int i = 0; i < m_BreakItemBRGRendererList.Count; i++)
			{
				BreakItemRenderer breakItemRenderer = m_BreakItemBRGRendererList.get_Item(i);
				if (!(breakItemRenderer == null))
				{
					breakItemRenderer.TrySingleRemoveBRGData();
				}
			}
			m_BreakItemBRGRendererList.Clear();
		}
		m_OnAttack = null;
		SetDynamicScanLightMeshInfo(isRemove: true);
		WorldItemEntity worldItemEntity = m_BreakItemEntityHandle?.GetEntity<WorldItemEntity>();
		if (worldItemEntity == null || !worldItemEntity.IsValid())
		{
			m_BreakitemEntityId = 0;
			return;
		}
		worldItemEntity.SetOnActiveObjCallback(null);
		worldItemEntity.SetOnUpdate(null);
		worldItemEntity.SetOnUpdateEveryFrame(null);
		if (WithoutToolAttackable())
		{
			worldItemEntity.handler.onCommonDamageRecordHandler.Remove(OnEntityTakenDamage);
		}
		else
		{
			worldItemEntity.handler.onCommonDamageRecordHandler.Remove(ShowCantAttackTip);
		}
		m_BreakitemEntityId = 0;
	}

	public virtual bool CustomElementExecuteRule(IElement element)
	{
		if (element == null || m_BreakItemEntityHandle == null || m_BreakItemEntityHandle.entity.data == null)
		{
			return false;
		}
		if (element is DamageElement { iConfig: { } iConfig })
		{
			if (iConfig.damageType == EDamageType.Heal)
			{
				return false;
			}
			if (iConfig.damageType == EDamageType.Dot)
			{
				return false;
			}
			if (element.affectedEntityType != EEntityTypeFilter.NONE && !EntityUtility.CheckAffectedEntityType(m_BreakItemEntityHandle.entity.data.entityType, element.affectedEntityType))
			{
				return false;
			}
			return true;
		}
		if (element is ConsumePackElement)
		{
			if (element.affectedEntityType != EEntityTypeFilter.NONE && !EntityUtility.CheckAffectedEntityType(m_BreakItemEntityHandle.entity.data.entityType, element.affectedEntityType))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	protected virtual void SetRefresh()
	{
		isCanRef = true;
		OnRefresh?.Invoke(this);
	}

	protected virtual void SetDynamicScanLightMeshInfo(bool isRemove)
	{
		if (isRemove)
		{
			foreach (DynamicAssetHandle dynamicAssetHandle in m_DynamicAssetHandles)
			{
				dynamicAssetHandle.Dispose();
			}
			m_DynamicAssetHandles.Clear();
			return;
		}
		foreach (BreakItemRenderer breakItemBRGRenderer in m_BreakItemBRGRendererList)
		{
			List<BRGConvertionInfo> scanLightMeshInfoList = breakItemBRGRenderer.m_ScanLightMeshInfoList;
			if (scanLightMeshInfoList == null)
			{
				continue;
			}
			foreach (BRGConvertionInfo item in scanLightMeshInfoList)
			{
				if (!item.Valid)
				{
					TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
				}
				else
				{
					m_DynamicAssetHandles.Add(item.Prepare());
				}
			}
		}
	}

	public void OnStateCompleteChange(bool complete, int blood, int step)
	{
		if (complete || m_BreakComponent == null || IsTriggerBreak())
		{
			return;
		}
		int step2 = GetStep();
		if (step != step2)
		{
			m_BreakComponent.ResetCurrentStepFromSync();
			if (HasStepBreakItemBRGRenderer)
			{
				RefreshBreakItemBrgRendererFromSync(step2);
			}
		}
		if (blood == 0)
		{
			m_BreakComponent.ResetCurrentBloodFromSync();
		}
		else if (blood != GetHp())
		{
			m_BreakComponent.ResetCurrentBloodFromSync();
		}
	}

	public void PlayRemoteHitPresentation()
	{
		if (!(m_BreakComponent == null) && !IsTriggerBreak())
		{
			m_BreakComponent.PlayRemoteHitEffect();
		}
	}

	public virtual void SyncBreakableState(int step, WorldObjInteractType interactType, int toolTypeId, int toolCfgId, bool isBreak, ulong enemyBossUUid = 0uL)
	{
		if (Dynamic)
		{
			return;
		}
		WorldUnitStateComponent component = GetComponent<WorldUnitStateComponent>();
		if (isBreak)
		{
			component.SetStep(step + 1);
		}
		else
		{
			component.SetStep(step);
		}
		Vector3 zero = Vector3.zero;
		zero = ((m_BreakItemEntityHandle != null) ? m_BreakItemEntityHandle.entity.data.transform.position : BornPos);
		Azur.Gameplay.World.Service.Map.CommonState.StateData stateData = Azur.Gameplay.World.Service.Map.CommonState.ParseFormBinder(component);
		stateData.curHp = ((m_BreakItemEntityHandle != null) ? ((uint)GetHp()) : 0u);
		stateData.interactType = interactType;
		stateData.toolInteractType = toolTypeId;
		stateData.toolInteractCfgId = toolCfgId;
		if (interactType != WorldObjInteractType.InteractCollectTool || stateData.curHp != 0 || stateData.complete)
		{
			DestructibleAttack destructibleAttack = null;
			if (enemyBossUUid != 0)
			{
				destructibleAttack = ProtoFactory.Get<DestructibleAttack>();
				destructibleAttack.bossUuid = enemyBossUUid;
			}
			AzurWorld.service.map.TryInteractState(WorldMapId, stateData, zero, destructibleAttack);
		}
	}

	protected void ShowCantAttackTip(DamageRecord record)
	{
		if (Time.time - _lastTipTime > 2f)
		{
			_lastTipTime = Time.time;
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_no_collection_condition"));
		}
	}

	protected virtual void OnEntityTakenDamage(DamageRecord record)
	{
		OpenEntityUpdate();
		AzurWorld.ScanMgr.ScanAction(m_BreakItemEntityHandle.entity.data.entityId);
		m_OnAttack?.Invoke();
		m_BreakComponent.SetDamageRecord(record);
	}

	public void SetDamageRecord(Vector3 hitPoint, int damage, int toolTypeId, int toolCfgId, WorldObjInteractType interactType = WorldObjInteractType.InteractCollectTool)
	{
		OpenEntityUpdate();
		m_OnAttack?.Invoke();
		m_BreakComponent.SetDamageRecord(hitPoint, damage, toolTypeId, toolCfgId, interactType);
	}

	public void OnDamageToDestroy(Vector3 hitPoint)
	{
		OpenEntityUpdate();
		m_OnAttack?.Invoke();
		int damage = m_BreakComponent.GetCurBreakItemHp() + 100;
		m_BreakComponent.SetDamageRecord(hitPoint, damage, 0, 0, WorldObjInteractType.InteractAttacked);
	}

	public void HandleBreakableState(bool isHide)
	{
		if (m_BreakComponent == null)
		{
			return;
		}
		if (isHide)
		{
			m_IsShowBreakHud = m_BreakComponent.GetBreakableHudShowState();
			m_BreakComponent.SendItemBreakAttackEvent(0, isShow: false);
			m_BreakComponent.SetBreakEffect(show: false);
			m_BreakComponent.StopShake();
		}
		else
		{
			if (m_IsShowBreakHud)
			{
				m_BreakComponent.SendItemBreakAttackEvent(0);
			}
			m_BreakComponent.SetBreakEffect(show: true);
		}
		AzurWorld.InteractMgr.TrySetWorldInteractComponentActive(m_BreakItemEntityHandle, !isHide);
		m_BreakComponent.SetColliderEnable(!isHide);
	}

	public int GetInitStateStep()
	{
		return GetComponent<WorldUnitStateComponent>().StateStep;
	}

	public virtual int GetInitBlood()
	{
		return GetComponent<WorldUnitStateComponent>().WorldBlood;
	}

	public override bool CheckScan()
	{
		if (!base.CheckScan())
		{
			return false;
		}
		WorldUnitStateComponent component = GetComponent<WorldUnitStateComponent>();
		if (component != null && component.StateComplete)
		{
			return false;
		}
		if (!(m_BreakComponent == null))
		{
			return IsAlive();
		}
		return true;
	}

	public bool GetStateComplete()
	{
		return GetComponent<WorldUnitStateComponent>()?.StateComplete ?? false;
	}

	public bool IsAlive()
	{
		return GetHp() > 0;
	}

	public bool IsBreakItemFullHp()
	{
		if (null == m_BreakComponent)
		{
			return false;
		}
		return m_BreakComponent.IsBreakItemFullHp();
	}

	public int GetEatHpCost()
	{
		if (null == m_BreakComponent)
		{
			return 0;
		}
		return m_BreakComponent.GetEatHpCost();
	}

	public int GetAllStep()
	{
		if (m_BreakComponent == null)
		{
			return 0;
		}
		return m_BreakComponent.propertyData.allStep;
	}

	public int GetStep()
	{
		if (m_BreakComponent == null)
		{
			return 0;
		}
		return m_BreakComponent.propertyData.nowStep;
	}

	public int GetHp()
	{
		if (m_BreakComponent == null)
		{
			return 0;
		}
		return m_BreakComponent.propertyData.nowBlood;
	}

	public int GetFullHp()
	{
		if (m_BreakComponent == null)
		{
			return 0;
		}
		return m_BreakComponent.propertyData.fullBlood;
	}

	public bool WithoutToolAttackable()
	{
		if (null == m_BreakComponent)
		{
			return true;
		}
		TDWorldItem data = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId).resourceId);
		TDWorldBreakableOverwrite data2 = TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetData(data.overwriteId);
		TDWorldBreakableTemplate data3 = TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetData(data.templateId);
		int num = 0;
		if (data2.toolTypeID != 0)
		{
			num = data2.toolTypeID;
		}
		else if (data3.toolTypeID != 0)
		{
			num = data3.toolTypeID;
		}
		if (num == 0)
		{
			return true;
		}
		return TDBaseTable<TDCollectionToolTypeTable, TDCollectionToolType, int>.GetData(num).typegroup.Contains(DataConst.CollectionNoneToolType);
	}

	protected virtual bool IsTriggerBreak()
	{
		if (m_BreakComponent == null)
		{
			return false;
		}
		return m_BreakComponent.IsTriggerBreak();
	}

	public void OpenEntityUpdate()
	{
		WorldItemEntity worldItemEntity = m_BreakItemEntityHandle?.GetEntity<WorldItemEntity>();
		if (worldItemEntity != null && !worldItemEntity.IsStartUpdate)
		{
			worldItemEntity.SetUpdatePriority(enable: true);
		}
	}

	protected virtual void OnUpdateBreakable(float deltaTime)
	{
		if (!(m_BreakComponent == null) && !AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
		{
			m_BreakComponent.OnUpdate(deltaTime);
		}
	}

	protected virtual void OnUpdateEveryFrameBreakable(float deltaTime)
	{
		if (!(m_BreakComponent == null) && !AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
		{
			m_BreakComponent.OnUpdate(deltaTime);
		}
	}

	protected virtual void OnUpdateBreakableItemEffect(float deltaTime)
	{
		for (int i = 0; i < m_DynamicAssetHandles.Count; i++)
		{
			m_DynamicAssetHandles.get_Item(i).Tick(deltaTime);
		}
		if (!(m_BreakComponent == null) && !AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
		{
			m_BreakComponent.OnUpdateLoopEffect(deltaTime);
		}
	}

	public void ChangeStepreakItemBrgRenderer(int curStepIndex)
	{
		HandleBreakItemBrgVisible(show: true);
		int num = curStepIndex - 1;
		if (num < 0)
		{
			return;
		}
		BreakItemRenderer breakItemBrgRenderer = GetBreakItemBrgRenderer(num);
		BreakItemRenderer breakItemBrgRenderer2 = GetBreakItemBrgRenderer(curStepIndex);
		if (!(breakItemBrgRenderer == null) && !(breakItemBrgRenderer == breakItemBrgRenderer2))
		{
			if (m_BreakComponent != null)
			{
				m_BreakComponent.DeferRemoveStepBrgData(breakItemBrgRenderer, breakItemBrgRenderer2);
				OpenEntityUpdate();
			}
			else
			{
				breakItemBrgRenderer.TrySingleRemoveBRGData();
				breakItemBrgRenderer.gameObject.SetActive(value: false);
			}
		}
	}

	private void RefreshBreakItemBrgRendererFromSync(int previousStepIndex)
	{
		BreakItemRenderer breakItemBrgRenderer = GetBreakItemBrgRenderer(previousStepIndex);
		HandleBreakItemBrgVisible(show: true);
		BreakItemRenderer breakItemBrgRenderer2 = GetBreakItemBrgRenderer();
		if (!(breakItemBrgRenderer == null) && !(breakItemBrgRenderer == breakItemBrgRenderer2))
		{
			if (m_BreakComponent != null)
			{
				m_BreakComponent.DeferRemoveStepBrgData(breakItemBrgRenderer, breakItemBrgRenderer2);
				OpenEntityUpdate();
			}
			else
			{
				breakItemBrgRenderer.TrySingleRemoveBRGData();
				breakItemBrgRenderer.gameObject.SetActive(value: false);
			}
		}
	}

	public BreakItemRenderer GetBreakItemBrgRenderer(int stepIndex = -1)
	{
		if (!HasBreakItemBRGRenderer)
		{
			return null;
		}
		int num = ((stepIndex != -1) ? stepIndex : GetStep());
		num = ((num >= m_BreakItemBRGRendererList.Count) ? (m_BreakItemBRGRendererList.Count - 1) : num);
		return m_BreakItemBRGRendererList.get_Item(num);
	}

	public void HandleBreakItemBrgVisible(bool show)
	{
		if (!HasBreakItemBRGRenderer)
		{
			return;
		}
		BreakItemRenderer breakItemBrgRenderer = GetBreakItemBrgRenderer();
		if (!(breakItemBrgRenderer == null))
		{
			breakItemBrgRenderer.gameObject.SetActive(show);
			if (show)
			{
				breakItemBrgRenderer.TrySingleAddBRGData();
			}
			else
			{
				breakItemBrgRenderer.TrySingleRemoveBRGData();
			}
		}
	}

	public void SetObjActive(bool active, bool immediately = false)
	{
		if (!HasBreakItemBRGRenderer)
		{
			return;
		}
		BreakItemRenderer breakItemBrgRenderer = GetBreakItemBrgRenderer();
		if (active)
		{
			if (immediately)
			{
				breakItemBrgRenderer.TrySingleAddBRGData();
			}
			else
			{
				breakItemBrgRenderer?.TryBatchAddBRGFromVisibleControl(id);
			}
		}
		else if (immediately)
		{
			breakItemBrgRenderer.TrySingleRemoveBRGData();
		}
		else
		{
			breakItemBrgRenderer?.TryBatchRemoveBRGFromVisibleControl();
		}
		HandleBreakableState(!active);
	}

	public List<Renderer> GetInteractRenderers()
	{
		m_InteractRenderers.Clear();
		foreach (DynamicAssetHandle dynamicAssetHandle in m_DynamicAssetHandles)
		{
			if (dynamicAssetHandle.IsDone)
			{
				m_InteractRenderers.Add(dynamicAssetHandle.renderer);
			}
		}
		return m_InteractRenderers;
	}
}
