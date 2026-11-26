using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.BRG;
using AzurEngine.Events;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using YooAsset;

namespace Lens.Gameplay.Home;

public class HomeModule_Scene : BaseHomeModule
{
	private const string ShowHomeLevelShadow = "SHOW_HOME_LEVEL_SHADOW";

	private const string ShowHomeTreeShadow = "SHOW_HOME_TREE_SHADOW";

	private Dictionary<uint, string> m_HadPathList = new Dictionary<uint, string>(4);

	private HashSet<string> m_OpenShadowList = new HashSet<string>();

	private Dictionary<int, List<Rect>> m_HomeLevelBuildAreaRect = new Dictionary<int, List<Rect>>(2);

	private Dictionary<int, int> m_CacheBreakableItemBlockLevel = new Dictionary<int, int>(100);

	private int m_HomeLevel;

	private int m_BuildingSceneLevel;

	private int m_LandTreeSceneLevel;

	private bool m_IsLoadDynaRes;

	protected override string MODULE_NAME => "Scene";

	protected override void OnInitialize()
	{
		foreach (var (_, tDHomeBlock2) in TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance())
		{
			if (tDHomeBlock2.blockType == 0)
			{
				if (!m_HomeLevelBuildAreaRect.TryGetValue(tDHomeBlock2.level, out var value))
				{
					value = new List<Rect>();
					m_HomeLevelBuildAreaRect.set_Item(tDHomeBlock2.level, value);
				}
				Vector2 vector = new Vector2(tDHomeBlock2.blockStartPos.get_Item(0), tDHomeBlock2.blockStartPos.get_Item(1));
				Vector2 vector2 = new Vector2(tDHomeBlock2.blockEndPos.get_Item(0), tDHomeBlock2.blockEndPos.get_Item(1));
				Rect item = new Rect(vector, vector2 - vector);
				value.Add(item);
			}
		}
	}

	protected override int OnGetInitSceneResourceNumber()
	{
		if (m_IsLoadDynaRes)
		{
			return 1;
		}
		return 0;
	}

	protected override int OnGetLoadSceneResourceNumber()
	{
		if (m_IsLoadDynaRes)
		{
			return 0;
		}
		return 1;
	}

	protected override void OnInitHomeScene()
	{
		OnChangeHomeStage();
	}

	protected override void OnEnterHomeScene()
	{
		m_CacheBreakableItemBlockLevel.Clear();
	}

	protected override void OnExitHomeScene()
	{
		ClearHomeSceneBreakableVisibleState();
		OnClearOtherResource();
		m_BuildingSceneLevel = 0;
		m_LandTreeSceneLevel = 0;
		m_IsLoadDynaRes = false;
	}

	protected override void OnUpdate(float deltaTime)
	{
		_ = InHomeScene;
	}

	protected override void OnDispose()
	{
		m_BuildingSceneLevel = 0;
		m_LandTreeSceneLevel = 0;
		m_HomeLevel = 0;
	}

	protected override void OnRegisterSceneEvents()
	{
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeLandTreeStateChange, OnEventMessageLandTreeStateChange);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldBreakableReady, OnHomeBreakableWorldUnitChange);
	}

	protected override void OnUnregisterSceneEvents()
	{
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeLandTreeStateChange, OnEventMessageLandTreeStateChange);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldBreakableReady, OnHomeBreakableWorldUnitChange);
	}

	protected override void OnRegisterEvents()
	{
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneComplete, OnTransferSceneComplete);
	}

	protected override void OnUnregisterEvents()
	{
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, OnTransferSceneComplete);
	}

	private void OnTransferSceneComplete(EGameFlowEvent id, VarList args)
	{
		if (InHomeScene && AzurWorld.HomeMgr.isInHome && OnGetHomeLevel() > 0)
		{
			EFlowType curRunningFlow = GameFlow.CurRunningFlow;
			if (curRunningFlow == EFlowType.SameSceneTransfer || curRunningFlow == EFlowType.SameSceneTransfer_Near)
			{
				OnChangeBuildSceneInfo(forceRefresh: true);
				OnChangeLandscapeTreeSceneInfo(forceRefresh: true);
			}
		}
	}

	private void OnEventMessageLandTreeStateChange(EHomeStoreEvent id, VarList args)
	{
		if (AzurWorld.HomeMgr.isInHome)
		{
			HomeTreeData homeTreeData = StoreManager.GetStore<HomeStore>().HomeTreeModule.OnGetLandTreeStage();
			if (homeTreeData != null && homeTreeData.Stage != 1 && homeTreeData.IsShowEffect)
			{
				OnChangeLandTreeStage(needStory: true);
			}
		}
	}

	private void OnHomeBreakableWorldUnitChange(EWorldObjectEvent id, VarList args)
	{
		if (args == null || !InHomeScene)
		{
			return;
		}
		for (int i = 0; i < args.count; i++)
		{
			ulong num = args.GetUlong(i);
			if (num != 0L)
			{
				if (!(AzurWorld.worldUnitMgr.GetWorldUnit(num) is BreakableItem unit))
				{
					break;
				}
				RefreshHomeSceneBreakableVisible(unit);
			}
		}
	}

	public int OnGetMaxHomeLevel()
	{
		return TDHomeStageTable.OnGetHomeMaxLv();
	}

	public int OnGetMaxHomeLandTreeLevel()
	{
		return TDHomeLandscapeTreeTable.OnGetLandscapeTreeMaxLv();
	}

	public int OnGetHomeLevel()
	{
		return m_HomeLevel;
	}

	public void OnSetHomeLevel(int homeLv)
	{
		if (homeLv <= 0)
		{
			return;
		}
		int homeLevel = m_HomeLevel;
		m_HomeLevel = homeLv;
		if (homeLevel > 0 && homeLv != homeLevel)
		{
			if (AzurWorld.HomeMgr.isInHome)
			{
				OnChangeHomeStage();
			}
			OnDispatchEvent(EHomeEvents.HomeLevelChange);
		}
	}

	public int OnGetLandTreeStage()
	{
		return StoreManager.GetStore<HomeStore>().HomeTreeModule.OnGetLandTreeStage()?.Stage ?? 1;
	}

	private void OnChangeHomeStage()
	{
		if (InHomeSceneLoading || InHomeScene)
		{
			OnChangeBuildSceneInfo();
			OnChangeLandscapeTreeSceneInfo();
			OnLoadCurSceneResource();
			RefreshAllHomeSceneBreakableVisible();
		}
	}

	private void OnChangeLandTreeStage(bool needStory = false)
	{
		if (AzurWorld.HomeMgr.isInHome)
		{
			if (needStory)
			{
				int storyId = TDBaseTable<TDHomeLandscapeTreeTable, TDHomeLandscapeTree, int>.GetData(OnGetLandTreeStage()).storyId;
				AzurWorld.StoryMgr.PlayStory(storyId);
			}
			OnChangeLandscapeTreeSceneInfo();
			OnLoadCurSceneResource();
		}
	}

	private void OnChangeBuildSceneInfo(bool forceRefresh = false)
	{
		int num = OnGetHomeLevel();
		if (forceRefresh || m_BuildingSceneLevel != num)
		{
			int num2 = OnGetMaxHomeLevel();
			for (int i = 1; i <= num2; i++)
			{
				OnShowBrgHomeLevel(i, i == num);
			}
			m_BuildingSceneLevel = num;
		}
	}

	private void OnChangeLandscapeTreeSceneInfo(bool forceRefresh = false)
	{
		int num = OnGetLandTreeStage();
		if (forceRefresh || m_LandTreeSceneLevel != num)
		{
			int num2 = TDHomeLandscapeTreeTable.OnGetLandscapeTreeMaxLv();
			for (int i = 1; i <= num2; i++)
			{
				OnShowBrgHomeLandscapeTreeLevel(i, i == num);
			}
			m_LandTreeSceneLevel = num;
		}
	}

	private void OnLoadCurSceneResource()
	{
		m_IsLoadDynaRes = true;
		List<string> list = AzurCollectionPool<List<string>, string>.Get();
		List<uint> list2 = AzurCollectionPool<List<uint>, uint>.Get();
		list.Clear();
		list2.Clear();
		int homeLv = OnGetHomeLevel();
		string stagePath = TDHomeStageTable.OnGetHomeStagePath(homeLv);
		if (!string.IsNullOrEmpty(stagePath))
		{
			list.Add(stagePath);
		}
		string text = TDHomeLandscapeTreeTable.OnGeLandscapeTreeLvResource(OnGetLandTreeStage());
		if (!string.IsNullOrEmpty(text))
		{
			list.Add(text);
		}
		foreach (KeyValuePair<uint, string> hadPath in m_HadPathList)
		{
			if (!list.Contains(hadPath.Value))
			{
				list2.Add(hadPath.Key);
			}
			else
			{
				list.Remove(hadPath.Value);
			}
		}
		foreach (uint item in list2)
		{
			m_HadPathList.Remove(item);
			PrefabManager.Instance.Destroy(item);
		}
		int targetCount = list.Count;
		if (targetCount == 0)
		{
			OnRefreshResetPlayerPos();
		}
		bool isHadStageLv = false;
		foreach (string item2 in list)
		{
			string loadPath = item2;
			LoadPriority priority = AssetLoadPriority.GetPriority("Home_Upgrade");
			uint key = PrefabManager.Instance.InstantiateAsync(loadPath, EAssetOperationModule.None, (uint instanceId, GameObject obj) =>
			{
				if (!m_HadPathList.ContainsKey(instanceId))
				{
					PrefabManager.Instance.Destroy(obj);
				}
				else
				{
					if (stagePath == loadPath)
					{
						OnRefreshAllNPCEntity();
						isHadStageLv = true;
					}
					int num = targetCount;
					targetCount = num - 1;
					if (targetCount == 0)
					{
						OnRefreshResetPlayerPos(isHadStageLv);
					}
				}
			}, AzurWorld.HomeMgr.DynaNode, priority);
			m_HadPathList.Add(key, loadPath);
		}
		AzurCollectionPool<List<string>, string>.Release(list);
		AzurCollectionPool<List<uint>, uint>.Release(list2);
	}

	private void OnRefreshResetPlayerPos(bool isForce = false)
	{
		if (!InHomeSceneLoading && !isForce)
		{
			m_IsLoadDynaRes = false;
			return;
		}
		float lastValue = CameraManager.GetTactics().GetCameraDis();
		CameraManager.GetTactics().SetCameraDis(lastValue + 3f);
		TimerMgr.instance.Once((float d) =>
		{
			CameraManager.GetTactics().SetCameraDis(lastValue);
			m_IsLoadDynaRes = false;
		}, 0.6f, "RefreshResetPlayerPos");
	}

	private void OnClearOtherResource()
	{
		if (m_HadPathList == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, string> hadPath in m_HadPathList)
		{
			PrefabManager.Instance.Destroy(hadPath.Key);
		}
		m_HadPathList.Clear();
	}

	private void OnRefreshAllNPCEntity()
	{
		IReadOnlyList<int> worldMapsByCityId = TDWorldmapTable.GetWorldMapsByCityId(AzurWorld.Instance.CurWorldId);
		if (worldMapsByCityId == null || worldMapsByCityId.Count == 0)
		{
			return;
		}
		int count = worldMapsByCityId.Count;
		for (int i = 0; i < count; i++)
		{
			int num = worldMapsByCityId.get_Item(i);
			if (AzurWorld.worldNpcMgr.TryGetEntity(num, out var entityHandle) && AzurWorld.service.map.IsObjectActive(num))
			{
				entityHandle.GetEntity<AliveEntity>()?.AsyncGroundCheck();
			}
		}
		AzurWorld.HomeMgr.DormModule.OnRefreshAllNPCEntity();
	}

	private void RefreshAllHomeSceneBreakableVisible()
	{
		List<AzurUnit> allUnits = AzurWorld.worldUnitMgr.GetAllUnits();
		if (allUnits == null || allUnits.Count == 0)
		{
			return;
		}
		foreach (AzurUnit item in allUnits)
		{
			if (item is BreakableItem unit)
			{
				RefreshHomeSceneBreakableVisible(unit);
			}
		}
	}

	private void RefreshHomeSceneBreakableVisible(BreakableItem unit)
	{
		bool flag = ShouldShowHomeSceneBreakable(unit) && !unit.GetStateComplete();
		BreakItemRenderer breakItemBrgRenderer = unit.GetBreakItemBrgRenderer();
		if (!(breakItemBrgRenderer == null))
		{
			if (breakItemBrgRenderer.ArtAdded)
			{
				breakItemBrgRenderer.OnSetBrgVisible(flag);
			}
			unit.SetObjActive(flag, immediately: true);
		}
	}

	private void ClearHomeSceneBreakableVisibleState()
	{
		List<AzurUnit> allUnits = AzurWorld.worldUnitMgr.GetAllUnits();
		if (allUnits == null || allUnits.Count == 0)
		{
			return;
		}
		foreach (AzurUnit item in allUnits)
		{
			if (!(item is BreakableItem breakableItem))
			{
				continue;
			}
			bool flag = !breakableItem.GetStateComplete();
			BreakItemRenderer breakItemBrgRenderer = breakableItem.GetBreakItemBrgRenderer();
			if (!(breakItemBrgRenderer == null))
			{
				if (breakItemBrgRenderer.ArtAdded)
				{
					breakItemBrgRenderer.OnSetBrgVisible(flag);
				}
				breakableItem.SetObjActive(flag, immediately: true);
			}
		}
	}

	public bool ShouldShowHomeSceneBreakable(WorldUnit unit)
	{
		return GetBlockLevel(unit) <= m_HomeLevel;
	}

	private int GetBlockLevel(WorldUnit unit)
	{
		if (m_CacheBreakableItemBlockLevel.TryGetValue((int)unit.id, out var value))
		{
			return value;
		}
		int num = int.MaxValue;
		Vector3 currentPos = unit.GetCurrentPos();
		Vector2 point = new Vector2(currentPos.x, currentPos.z);
		foreach (var (val, list2) in m_HomeLevelBuildAreaRect)
		{
			for (int i = 0; i < list2.Count; i++)
			{
				if (list2.get_Item(i).Contains(point))
				{
					num = Math.Min(num, val);
					m_CacheBreakableItemBlockLevel.set_Item((int)unit.id, num);
				}
			}
		}
		if (num == int.MaxValue)
		{
			num = 0;
		}
		m_CacheBreakableItemBlockLevel.set_Item((int)unit.id, num);
		return num;
	}

	private void OnShowBrgHomeLevel(int level, bool visible)
	{
		OnEnableShadowUpdate(isOpenShadow: true);
		m_OpenShadowList.Add("SHOW_HOME_LEVEL_SHADOW");
		TimerMgr.instance.Once((float d) =>
		{
			m_OpenShadowList.Remove("SHOW_HOME_LEVEL_SHADOW");
			OnEnableShadowUpdate(isOpenShadow: false);
		}, 1f, "SHOW_HOME_LEVEL_SHADOW");
		EngineEventManager.Trigger(new EngineEvents.EnableHomeLevel
		{
			lv = level,
			enable = visible,
			landscape = false
		});
	}

	private void OnShowBrgHomeLandscapeTreeLevel(int level, bool visible)
	{
		OnEnableShadowUpdate(isOpenShadow: true);
		m_OpenShadowList.Add("SHOW_HOME_TREE_SHADOW");
		TimerMgr.instance.Once((float d) =>
		{
			m_OpenShadowList.Remove("SHOW_HOME_TREE_SHADOW");
			OnEnableShadowUpdate(isOpenShadow: false);
		}, 1f, "SHOW_HOME_TREE_SHADOW");
		EngineEventManager.Trigger(new EngineEvents.EnableHomeLevel
		{
			lv = level,
			enable = visible,
			landscape = true
		});
	}

	private void OnEnableShadowUpdate(bool isOpenShadow)
	{
		if ((isOpenShadow || m_OpenShadowList.Count <= 0) && AppConfigManager.IsMobilePlatform)
		{
			AzurPipelineQualityIDs.ShadowCasterSetting?.OverrideValue("shadowCacheAlwaysRefresh0", isOpenShadow);
		}
	}
}
