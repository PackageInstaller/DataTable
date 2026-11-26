using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Module;
using Lens.Gameplay.UI.worldExplore;
using Lens.Gameplay.UI.worldExplore.ServerData;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMapExplorationInfo : ModuleMapInfoBase
{
	protected const string M_TOP = "m_top";

	protected const string M_SECTIONS = "m_sections";

	protected const string M_MAP_CHOOSE = "m_mapChoose";

	protected const string M_REWARD = "m_reward";

	protected const string REWARD_DOT = "rewardDot";

	protected const string REWARDPROCESS = "rewardprocess";

	protected UIBindingBinderWrap<ModuleMapExplorationInfo_Top> m_mTop;

	protected UIBindingBinderWrap<ModuleMapExplorationInfo_Sections> m_mSections;

	protected UIBindingBinderWrap<ModuleMapExplorationInfo_MapChoose> m_mMapChoose;

	protected LButtonBinderWrap<UnityAction> m_mReward;

	protected GameObjectBinderWrapBool m_rewardDot;

	protected LImageBinderWrapFloat m_rewardprocess;

	private const int ExploreTypeBigTrans = 1;

	private const int ExploreTypeBuild = 2;

	private const int ExploreTypeBigBoss = 3;

	private const int ExploreTypePhoto = 4;

	private const int ExploreTypeCommonPet = 5;

	private const int ExploreTypeLittleTrans = 6;

	private const int ExploreTypeSummary = 7;

	private const int ExploreTypeEliteBoss = 8;

	private const int ExploreTypeBigPet = 9;

	private const int FillerSpawner = 101;

	private const int FillerSingleCount = 201;

	private const int FillerCollectionBuilding = 301;

	private const int CondTypeWorldKillMonster = 12002;

	private const int CondIndexTransferWorldmapId = 3;

	private const string BossShadowPathFormat = "UI/Atlas/Explore/tex_explore_icon_{0}_a.png";

	private int m_overlaySceneId;

	private MapExplorationInfoPageData m_pageData = new MapExplorationInfoPageData();

	private WorldExploreStore m_worldExploreStoreListen;

	private static readonly (int markType, int[] objectTypeIds)[] SummaryDefinitions = new (int, int[])[4]
	{
		(23, new int[3] { 161, 162, 18 }),
		(22, new int[1] { 101 }),
		(25, new int[1] { 163 }),
		(90, new int[1] { 37 })
	};

	private const string DEFAULT_AREA_NAME = "Default";

	private const string NAV_AREA_NAME = "AreaExplorationNav";

	private const string CHOOSE_MAP_AREA_NAME = "AreaExplorationChooseMap";

	public override void BindComponent()
	{
		base.BindComponent();
		m_mTop = new UIBindingBinderWrap<ModuleMapExplorationInfo_Top>("m_top", bind, this);
		m_mSections = new UIBindingBinderWrap<ModuleMapExplorationInfo_Sections>("m_sections", bind, this);
		m_mMapChoose = new UIBindingBinderWrap<ModuleMapExplorationInfo_MapChoose>("m_mapChoose", bind, this);
		m_mReward = new LButtonBinderWrap<UnityAction>("m_reward", bind);
		m_rewardDot = new GameObjectBinderWrapBool("rewardDot", bind);
		m_rewardprocess = new LImageBinderWrapFloat("rewardprocess", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_mTop.Dispose();
		m_mSections.Dispose();
		m_mMapChoose.Dispose();
	}

	public void SetMapExploreOverlayData(int sceneId)
	{
		m_overlaySceneId = ((sceneId > 0) ? sceneId : 0);
		m_mTop.Value?.InitAreaSwitch(OnSwitchPrevArea, OnSwitchNextArea);
		RefreshPageData();
		m_mMapChoose.Value?.Init(m_overlaySceneId, OnMapChooseAreaChanged);
	}

	public void RefreshPageData()
	{
		m_pageData = BuildPageData();
		PushToChildren();
		RefreshRewardDisplay();
	}

	public override void InitModule()
	{
		SetMapExploreOverlayData(0);
	}

	private void OnClickReward()
	{
		int contextId = ResolveSceneId();
		int sceneId = ResolveExploreMapId(contextId);
		UIManager.Open("pageExplorationRewards", new ExplorationRewardPageOptions
		{
			sceneId = sceneId
		});
	}

	private void RefreshRewardDisplay()
	{
		int mapId = ResolveExploreMapId(ResolveSceneId());
		RefreshRewardRedDot(mapId);
		m_rewardprocess.Value = 0f;
	}

	private void RefreshRewardRedDot(int mapId)
	{
		m_rewardDot.Value = HasUnclaimedExploreRewards(mapId);
	}

	private bool HasUnclaimedExploreRewards(int mapId)
	{
		if (mapId <= 0)
		{
			return false;
		}
		WorldExploreStore worldExploreStore = m_worldExploreStoreListen ?? StoreManager.GetStore<WorldExploreStore>();
		if (worldExploreStore == null)
		{
			return false;
		}
		int num = Mathf.Max(0, worldExploreStore.GetExploreInfo(mapId)?.lv ?? 0);
		List<TDExploreMapReward> rewardsByMapId = TDExploreMapRewardTable.GetRewardsByMapId(mapId);
		if (rewardsByMapId == null || rewardsByMapId.Count == 0)
		{
			return false;
		}
		List<int> list = new List<int>();
		foreach (TDExploreMapReward item in rewardsByMapId)
		{
			if (item.exploreLevel <= num)
			{
				list.Add(item.id);
			}
		}
		if (list.Count > 0)
		{
			return worldExploreStore.GetExploreHaveRewards(list, mapId);
		}
		return false;
	}

	private void OnMapChooseAreaChanged(int areaId)
	{
		ApplyExploreAreaChange(areaId);
	}

	private void OnSwitchPrevArea()
	{
		SwitchAdjacentArea(-1);
	}

	private void OnSwitchNextArea()
	{
		SwitchAdjacentArea(1);
	}

	private void SwitchAdjacentArea(int delta)
	{
		List<int> navigableAreaIds = GetNavigableAreaIds();
		if (navigableAreaIds != null && navigableAreaIds.Count > 1)
		{
			int num = ResolveSceneId();
			int num2 = navigableAreaIds.IndexOf(num);
			if (num2 < 0)
			{
				num2 = 0;
			}
			int index = (num2 + delta + navigableAreaIds.Count) % navigableAreaIds.Count;
			int num3 = navigableAreaIds.get_Item(index);
			if (num3 != num)
			{
				ApplyExploreAreaChange(num3);
			}
		}
	}

	public void SelectExploreArea(int areaId)
	{
		ApplyExploreAreaChange(areaId);
	}

	private void ApplyExploreAreaChange(int areaId)
	{
		if (areaId > 0 && TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId, showErrorTips: false).rowOffset != 0)
		{
			m_overlaySceneId = areaId;
			pageBigMap?.SwitchExploreOverlayArea(areaId);
			m_mMapChoose.Value?.RefreshCurrent(areaId);
			RefreshPageData();
		}
	}

	private List<int> GetNavigableAreaIds()
	{
		int contextId = ResolveSceneId();
		return CollectExploreSubAreaIds(ResolveExploreMapId(contextId));
	}

	internal static List<int> CollectExploreSubAreaIds(int sceneId)
	{
		if (sceneId <= 0)
		{
			return null;
		}
		List<int> allArea = TDWorldAreaTable.GetAllArea(sceneId);
		if (allArea == null || allArea.Count == 0)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int item in allArea)
		{
			if (ResolveAreaIdStatic(item, sceneId) > 0 && MapExplorationProgressUtil.HasExploreConfig(item))
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		list.Sort();
		return list;
	}

	internal static int GetDefaultExploreSubAreaId(int sceneId, int preferredAreaId = 0)
	{
		List<int> list = CollectExploreSubAreaIds(sceneId);
		if (list == null || list.Count == 0)
		{
			return 0;
		}
		if (preferredAreaId > 0 && list.Contains(preferredAreaId))
		{
			return preferredAreaId;
		}
		return list.get_Item(0);
	}

	internal static bool IsExploreSubAreaId(int contextId)
	{
		if (contextId <= 0)
		{
			return false;
		}
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(contextId, showErrorTips: false);
		int mapId = ((data.rowOffset != 0 && data.sceneId > 0) ? data.sceneId : contextId);
		return ResolveAreaIdStatic(contextId, mapId) > 0;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_mReward.Add = OnClickReward;
		PageBottomGamepadCuts.SetContentForceHidden(this, isHidden: true);
		RefreshWorldExploreListener(listen: true);
	}

	public override void OnClose()
	{
		m_mReward.Remove = OnClickReward;
		PageBottomGamepadCuts.SetContentForceHidden(this, isHidden: false);
		RefreshWorldExploreListener(listen: false);
		base.OnClose();
	}

	public override void Destroy()
	{
		m_mReward.Remove = OnClickReward;
		PageBottomGamepadCuts.SetContentForceHidden(this, isHidden: false);
		RefreshWorldExploreListener(listen: false);
		GamepadDestroy();
		base.Destroy();
	}

	private void RefreshWorldExploreListener(bool listen)
	{
		if (m_worldExploreStoreListen == null)
		{
			m_worldExploreStoreListen = StoreManager.GetStore<WorldExploreStore>();
		}
		if (m_worldExploreStoreListen != null)
		{
			m_worldExploreStoreListen.UnListen(EWorldExploreStoreEvent.ExplorationSync, OnWorldExploreDataChanged);
			m_worldExploreStoreListen.UnListen(EWorldExploreStoreEvent.MapExploreReward, OnWorldExploreDataChanged);
			if (listen)
			{
				m_worldExploreStoreListen.Listen(EWorldExploreStoreEvent.ExplorationSync, OnWorldExploreDataChanged);
				m_worldExploreStoreListen.Listen(EWorldExploreStoreEvent.MapExploreReward, OnWorldExploreDataChanged);
			}
		}
	}

	private void OnWorldExploreDataChanged(EWorldExploreStoreEvent eventId, VarList args)
	{
		if (eventId == EWorldExploreStoreEvent.MapExploreReward)
		{
			RefreshRewardDisplay();
		}
		else
		{
			RefreshPageData();
		}
	}

	private MapExplorationInfoPageData BuildPageData()
	{
		int num = ResolveSceneId();
		int mapId = ResolveExploreMapId(num);
		int num2 = ResolveAreaId(num, mapId);
		MapExplorationInfoPageData mapExplorationInfoPageData = MapExplorationInfoDataFactory.CreateEmpty(num);
		List<TDExplore> exploreRows = GetExploreRows(mapId, num2);
		mapExplorationInfoPageData.Title = ResolveAreaTitle(num, mapId);
		if (num2 > 0 && MapExplorationProgressUtil.TryGetAreaProgress(num2, out var fill, out var percent))
		{
			mapExplorationInfoPageData.ProgressFill = fill;
			mapExplorationInfoPageData.ProgressPercentText = $"{percent}%";
		}
		BuildSummaryAndSections(mapExplorationInfoPageData, mapId, num2, exploreRows);
		return mapExplorationInfoPageData;
	}

	private int ResolveSceneId()
	{
		if (m_overlaySceneId > 0)
		{
			return m_overlaySceneId;
		}
		if (Node == null || Node.sceneId == 0)
		{
			return 0;
		}
		return Node.sceneId;
	}

	private int ResolveExploreMapId(int contextId)
	{
		if (contextId <= 0)
		{
			return 0;
		}
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(contextId, showErrorTips: false);
		if (data.rowOffset != 0 && data.sceneId > 0)
		{
			return data.sceneId;
		}
		return contextId;
	}

	private int ResolveAreaId(int contextId, int mapId)
	{
		return ResolveAreaIdStatic(contextId, mapId);
	}

	private static int ResolveAreaIdStatic(int contextId, int mapId)
	{
		if (contextId <= 0)
		{
			return 0;
		}
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(contextId, showErrorTips: false);
		if (data.rowOffset == 0 || data.mainArea == 0)
		{
			return 0;
		}
		TDWorldArea data2 = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(data.mainArea, showErrorTips: false);
		if (data2.rowOffset == 0 || data2.mainArea != 0)
		{
			return 0;
		}
		return contextId;
	}

	private List<TDExplore> GetExploreRows(int mapId, int areaId)
	{
		List<TDExplore> dataByMapId = TDExploreTable.GetDataByMapId(mapId);
		if (areaId <= 0)
		{
			return dataByMapId;
		}
		List<TDExplore> list = new List<TDExplore>();
		foreach (TDExplore item in dataByMapId)
		{
			if (item.areaid == areaId)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private string ResolveAreaTitle(int contextId, int mapId)
	{
		if (contextId > 0 && contextId != mapId)
		{
			TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(contextId, showErrorTips: false);
			if (data.rowOffset != 0 && data.name != null)
			{
				return data.name.value;
			}
		}
		TDExploreMapGroup firstGroupByMapId = TDExploreMapGroupTable.GetFirstGroupByMapId(mapId);
		if (firstGroupByMapId.rowOffset != 0 && firstGroupByMapId.exploreGroupName != null)
		{
			return firstGroupByMapId.exploreGroupName.value;
		}
		List<int> allArea = TDWorldAreaTable.GetAllArea(mapId);
		if (allArea != null)
		{
			foreach (int item in allArea)
			{
				TDWorldArea data2 = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(item, showErrorTips: false);
				if (data2.rowOffset != 0 && data2.mainArea == 0 && data2.name != null)
				{
					return data2.name.value;
				}
			}
		}
		return string.Empty;
	}

	private void BuildSummaryAndSections(MapExplorationInfoPageData data, int mapId, int areaId, List<TDExplore> exploreRows)
	{
		if (data == null)
		{
			return;
		}
		BuildSummaryItems(data, mapId, exploreRows);
		List<TDExplore> list = new List<TDExplore>();
		List<TDExplore> list2 = new List<TDExplore>();
		List<TDExplore> list3 = new List<TDExplore>();
		List<TDExplore> list4 = new List<TDExplore>();
		List<TDExplore> list5 = new List<TDExplore>();
		foreach (TDExplore exploreRow in exploreRows)
		{
			switch (exploreRow.exploreType)
			{
			case 1:
			case 6:
				list.Add(exploreRow);
				break;
			case 2:
				list2.Add(exploreRow);
				break;
			case 5:
			case 9:
				list3.Add(exploreRow);
				break;
			case 3:
			case 8:
				list4.Add(exploreRow);
				break;
			case 4:
				list5.Add(exploreRow);
				break;
			}
		}
		AddSection(data, BuildSection(mapId, MapExplorationSectionBodyKind.Pet, 5, list3), !InputManager.IsEnableGamePad);
		AddSection(data, BuildStarTransSection(mapId, areaId, list));
		AddSection(data, BuildSection(mapId, MapExplorationSectionBodyKind.Build, 2, list2));
		AddSection(data, BuildSection(mapId, MapExplorationSectionBodyKind.Boss, 3, list4));
		AddSection(data, BuildSection(mapId, MapExplorationSectionBodyKind.Photo, 4, list5));
	}

	private void BuildSummaryItems(MapExplorationInfoPageData data, int mapId, List<TDExplore> exploreRows)
	{
		if (mapId <= 0 || exploreRows == null || exploreRows.Count == 0)
		{
			return;
		}
		(int, int[])[] summaryDefinitions = SummaryDefinitions;
		for (int i = 0; i < summaryDefinitions.Length; i++)
		{
			(int, int[]) tuple = summaryDefinitions[i];
			int item = tuple.Item1;
			int[] item2 = tuple.Item2;
			int num = 0;
			int num2 = 0;
			foreach (TDExplore exploreRow in exploreRows)
			{
				if (IsSummaryExploreRow(exploreRow, item2))
				{
					int num3 = CalculateTargetNum(mapId, exploreRow, exploreRow.areaid);
					if (num3 > 0)
					{
						TryGetMissionInfo(exploreRow.id, out var _, out var num4);
						num += num3;
						num2 += Mathf.Clamp(num4, 0, num3);
					}
				}
			}
			if (num > 0)
			{
				num2 = Mathf.Clamp(num2, 0, num);
				TDWorldFilterMark? templateByMarkType = TDWorldFilterMarkTable.GetTemplateByMarkType(item);
				string name = ((templateByMarkType.HasValue && templateByMarkType.Value.name != null) ? templateByMarkType.Value.name.value : string.Empty);
				string iconPath = string.Empty;
				if (templateByMarkType.HasValue && templateByMarkType.Value.icon != null && templateByMarkType.Value.icon.Length != 0)
				{
					iconPath = templateByMarkType.Value.icon[0] ?? string.Empty;
				}
				data.SummaryItems.Add(new MapExplorationSummaryCellData
				{
					IconPath = iconPath,
					Name = name,
					ProgressText = $"{num2}/{num}"
				});
			}
		}
	}

	private bool IsSummaryExploreRow(TDExplore explore, IReadOnlyList<int> objectTypeIds)
	{
		if (explore.exploreType != 7 || explore.filler != 101)
		{
			return false;
		}
		return IsObjectTypeSubset(explore.fillerspawner, objectTypeIds);
	}

	private static bool IsObjectTypeSubset(IReadOnlyList<int> fillerspawner, IReadOnlyList<int> definition)
	{
		if (fillerspawner == null || definition == null || fillerspawner.Count == 0 || definition.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < fillerspawner.Count; i++)
		{
			bool flag = false;
			for (int j = 0; j < definition.Count; j++)
			{
				if (fillerspawner.get_Item(i) == definition.get_Item(j))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	private void AddSection(MapExplorationInfoPageData data, MapExplorationSectionCellData section, bool expand = false)
	{
		if (section != null)
		{
			section.Expanded = expand && data.SectionItems.Count == 0;
			data.SectionItems.Add(section);
		}
	}

	private MapExplorationSectionCellData BuildSection(int mapId, MapExplorationSectionBodyKind kind, int defaultExploreType, List<TDExplore> rows)
	{
		if (rows == null || rows.Count == 0)
		{
			return null;
		}
		MapExplorationSectionBodyData mapExplorationSectionBodyData = new MapExplorationSectionBodyData();
		FillTypeSummary(mapExplorationSectionBodyData, defaultExploreType);
		int current = 0;
		int total = 0;
		foreach (TDExplore row in rows)
		{
			MapExplorationCommonItemData item = BuildExploreItem(mapId, row);
			AccumulateSectionHeaderProgress(row, item, ref current, ref total);
			AddExploreItem(mapExplorationSectionBodyData, kind, row.exploreType, item);
		}
		return new MapExplorationSectionCellData
		{
			HeaderText = BuildHeaderText(mapExplorationSectionBodyData.SummaryName, current, total),
			BodyKind = kind,
			BodyData = mapExplorationSectionBodyData
		};
	}

	private MapExplorationSectionCellData BuildStarTransSection(int mapId, int areaId, List<TDExplore> rows)
	{
		if (rows == null || rows.Count == 0)
		{
			return null;
		}
		MapExplorationSectionBodyData mapExplorationSectionBodyData = new MapExplorationSectionBodyData();
		FillTypeSummary(mapExplorationSectionBodyData, 1);
		int current = 0;
		int total = 0;
		AppendTransferRows(rows, mapExplorationSectionBodyData.BigTransferItems, mapExplorationSectionBodyData.LittleTransferItems, ref current, ref total);
		return new MapExplorationSectionCellData
		{
			HeaderText = BuildHeaderText(mapExplorationSectionBodyData.SummaryName, current, total),
			BodyKind = MapExplorationSectionBodyKind.StarTrans,
			BodyData = mapExplorationSectionBodyData
		};
	}

	private void AppendTransferRows(List<TDExplore> rows, List<MapExplorationTransferItemData> bigTarget, List<MapExplorationTransferItemData> littleTarget, ref int current, ref int total)
	{
		if (rows == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (TDExplore row in rows)
		{
			if (row.exploreType != 1 && row.exploreType != 6)
			{
				continue;
			}
			List<MapExplorationTransferItemData> list = ((row.exploreType == 1) ? bigTarget : littleTarget);
			if (list == null)
			{
				continue;
			}
			bool flag = row.exploreType == 1;
			int index = (flag ? num : num2);
			if (TryBuildTransferExploreItem(row, ref index, out var item))
			{
				if (flag)
				{
					num = index;
				}
				else
				{
					num2 = index;
				}
				total++;
				if (item.Unlocked)
				{
					current++;
				}
				list.Add(item);
			}
		}
	}

	private bool TryBuildTransferExploreItem(TDExplore explore, ref int index, out MapExplorationTransferItemData item)
	{
		item = null;
		TryGetMissionInfo(explore.id, out var complete, out var num);
		bool flag = complete || num > 0;
		item = new MapExplorationTransferItemData
		{
			Id = (TryGetExploreConditionWorldmapId(explore, out var worldmapId) ? worldmapId : explore.id),
			Index = ++index,
			Name = (explore.exploreName?.value ?? string.Empty),
			Unlocked = flag,
			LockText = (flag ? string.Empty : (explore.unlocktext?.value ?? string.Empty))
		};
		return true;
	}

	private static bool TryGetExploreConditionWorldmapId(TDExplore explore, out int worldmapId)
	{
		worldmapId = 0;
		List<int> list = ParseExploreCondition(explore.condition);
		if (list.Count <= 3)
		{
			return false;
		}
		worldmapId = list.get_Item(3);
		return worldmapId > 0;
	}

	private MapExplorationCommonItemData BuildExploreItem(int mapId, TDExplore explore)
	{
		int exploreItemTotal = GetExploreItemTotal(mapId, explore);
		TryGetMissionInfo(explore.id, out var complete, out var num);
		num = Mathf.Clamp(num, 0, exploreItemTotal);
		bool finished = complete || num >= exploreItemTotal;
		bool flag = complete || num > 0;
		string text = explore.exploreName?.value ?? string.Empty;
		string text2 = ResolveExploreIconPath(explore);
		bool flag2 = false;
		if (explore.exploreType == 8 && TryGetPetPixelIconFromExploreCondition(explore, out var icon, out var _, out var _))
		{
			text2 = icon;
			flag2 = true;
		}
		string iconOff = text2;
		if (explore.exploreType == 3 && !flag2)
		{
			string iconShadowToken = GetIconShadowToken(text2);
			if (!string.IsNullOrEmpty(iconShadowToken))
			{
				iconOff = $"UI/Atlas/Explore/tex_explore_icon_{iconShadowToken}_a.png";
			}
		}
		string lockText = (flag ? string.Empty : (explore.unlocktext?.value ?? string.Empty));
		int num2 = ResolveExploreItemDisplayId(explore);
		bool seen = false;
		string tipsText = explore.introducetext?.value ?? string.Empty;
		if (explore.exploreType == 5 || explore.exploreType == 9)
		{
			seen = LuaShitManager.L_CatalogStore.DoFunc<int, bool>("isUnlockPet", num2);
			tipsText = GetPetExploreNotice(num2);
		}
		return new MapExplorationCommonItemData
		{
			Id = num2,
			Current = num,
			Total = exploreItemTotal,
			Finished = finished,
			Seen = seen,
			Unlocked = flag,
			Name = text,
			Desc = text,
			ProgressText = $"{num}/{exploreItemTotal}",
			IconPath = text2,
			IconOn = text2,
			IconOff = iconOff,
			LockText = lockText,
			TipsText = tipsText,
			ExploreData = explore
		};
	}

	private int GetExploreItemTotal(int mapId, TDExplore explore)
	{
		if (explore.exploreType == 2 || explore.exploreType == 5 || explore.exploreType == 9 || explore.exploreType == 3 || explore.exploreType == 8)
		{
			return Mathf.Max(1, explore.fillercount);
		}
		return GetSafeTargetNum(mapId, explore, explore.areaid);
	}

	private static string GetPetExploreNotice(int petId)
	{
		if (petId <= 0)
		{
			return string.Empty;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return string.Empty;
		}
		return data.exploreNotice?.value ?? string.Empty;
	}

	private static int ResolveExploreItemDisplayId(TDExplore explore)
	{
		if (explore.exploreType != 5 && explore.exploreType != 9)
		{
			return explore.id;
		}
		if (TryGetExploreConditionPetId(explore, out var petId))
		{
			return petId;
		}
		if (explore.kibo == null || explore.kibo.Count <= 0)
		{
			return explore.id;
		}
		return explore.kibo.get_Item(0);
	}

	private static bool TryGetExploreConditionPetId(TDExplore explore, out int petId)
	{
		petId = 0;
		List<int> list = ParseExploreCondition(explore.condition);
		if (list.Count < 3)
		{
			return false;
		}
		petId = list.get_Item(2);
		return petId > 0;
	}

	private bool TryGetMissionInfo(int exploreId, out bool complete, out int num)
	{
		complete = false;
		num = 0;
		ExplorationMissionInfoData explorationMissionInfoData = StoreManager.GetStore<WorldExploreStore>()?.GetMissionInfoById(exploreId);
		if (explorationMissionInfoData == null)
		{
			return false;
		}
		complete = explorationMissionInfoData.complete;
		num = explorationMissionInfoData.num;
		return true;
	}

	private int GetSafeTargetNum(int mapId, TDExplore explore, int areaId = 0)
	{
		int num = CalculateTargetNum(mapId, explore, areaId);
		if (num > 0)
		{
			return num;
		}
		return Mathf.Max(1, explore.fillercount);
	}

	private int CalculateTargetNum(int mapId, TDExplore explore, int areaId = 0)
	{
		return explore.filler switch
		{
			101 => CalculateSpawnerTargetNum(mapId, explore.fillerspawner, areaId), 
			301 => CalculateCollectionBuildingTargetNum(mapId, explore.fillerspawner), 
			_ => explore.fillercount, 
		};
	}

	private int CalculateSpawnerTargetNum(int mapId, List<int> objectTypeIds, int areaId = 0)
	{
		return MapExplorationProgressUtil.CountSpawnerTargetNum(mapId, objectTypeIds, areaId);
	}

	private int CalculateCollectionBuildingTargetNum(int mapId, List<int> filterData)
	{
		if (filterData == null || filterData.Count == 0)
		{
			return 0;
		}
		int num = filterData.get_Item(0);
		int num2 = 0;
		foreach (KeyValuePair<int, TDHomeCollectionWorld> item in TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance())
		{
			TDHomeCollectionWorld value = item.Value;
			if (value.collectionType == num)
			{
				TDDomain data = TDBaseTable<TDDomainTable, TDDomain, int>.GetData(value.domainId);
				if (data.rowOffset != 0 && data.sceneId == mapId)
				{
					num2++;
				}
			}
		}
		return num2;
	}

	private void AddExploreItem(MapExplorationSectionBodyData bodyData, MapExplorationSectionBodyKind kind, int exploreType, MapExplorationCommonItemData item)
	{
		switch (kind)
		{
		case MapExplorationSectionBodyKind.Build:
			bodyData.BuildItems.Add(item);
			break;
		case MapExplorationSectionBodyKind.Pet:
			AddPetItem(bodyData, exploreType, item);
			break;
		case MapExplorationSectionBodyKind.Boss:
			if (exploreType == 3)
			{
				bodyData.BigBossItems.Add(item);
			}
			else
			{
				bodyData.EliteBossItems.Add(item);
			}
			break;
		case MapExplorationSectionBodyKind.Photo:
			bodyData.PhotoItems.Add(item);
			break;
		}
	}

	private void AddPetItem(MapExplorationSectionBodyData bodyData, int exploreType, MapExplorationCommonItemData item)
	{
		if (exploreType == 9)
		{
			bodyData.BigPetItems.Add(item);
		}
		else
		{
			bodyData.CommonPetItems.Add(item);
		}
	}

	private void FillTypeSummary(MapExplorationSectionBodyData bodyData, int exploreType)
	{
		TDExploreType data = TDBaseTable<TDExploreTypeTable, TDExploreType, int>.GetData(exploreType, showErrorTips: false);
		if (data.rowOffset != 0)
		{
			bodyData.SummaryName = data.introducetext?.value ?? string.Empty;
			bodyData.SummaryIconPath = data.exploreIcon ?? string.Empty;
		}
	}

	private static void AccumulateSectionHeaderProgress(TDExplore explore, MapExplorationCommonItemData item, ref int current, ref int total)
	{
		if (explore.filler == 301)
		{
			total++;
			if (item.Finished)
			{
				current++;
			}
		}
		else
		{
			current += item.Current;
			total += item.Total;
		}
	}

	private string BuildHeaderText(string title, int current, int total)
	{
		int num = Mathf.Max(0, total);
		int num2 = Mathf.Clamp(current, 0, num);
		return $"{title}【{num2}/{num}】";
	}

	private static bool TryGetPetPixelIconFromExploreCondition(TDExplore explore, out string icon, out int enemyPackId, out int petId)
	{
		icon = string.Empty;
		enemyPackId = 0;
		petId = 0;
		string condition = explore.condition;
		if (string.IsNullOrEmpty(condition))
		{
			return false;
		}
		List<int> list = ParseExploreCondition(condition);
		if (list.Count < 6 || list.get_Item(0) != 12002)
		{
			return false;
		}
		enemyPackId = list.get_Item(4);
		return TryGetPetPixelIconFromEnemyPack(enemyPackId, out icon, out petId);
	}

	private static List<int> ParseExploreCondition(string conditionStr)
	{
		List<int> list = new List<int>();
		if (string.IsNullOrEmpty(conditionStr))
		{
			return list;
		}
		char separator = ((conditionStr.IndexOf('#') > 0) ? '#' : '|');
		string[] array = conditionStr.Split(separator);
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				list.Add(result);
			}
		}
		return list;
	}

	private static bool TryGetPetPixelIconFromEnemyPack(int enemyPackId, out string icon, out int petId)
	{
		icon = string.Empty;
		petId = 0;
		if (enemyPackId <= 0)
		{
			return false;
		}
		TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyPackId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return false;
		}
		int enemyId = data.enemyId;
		if (enemyId <= 0)
		{
			return false;
		}
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(enemyId, showErrorTips: false);
		if (data2.rowOffset == 0)
		{
			return false;
		}
		petId = data2.GetBasePetId();
		if (petId <= 0)
		{
			return false;
		}
		TDPet data3 = TDBaseTable<TDPetTable, TDPet, int>.GetData(petId, showErrorTips: false);
		if (data3.rowOffset == 0 || data3.petPixelIcon == null || data3.petPixelIcon.Length == 0)
		{
			return false;
		}
		icon = data3.petPixelIcon[0] ?? string.Empty;
		return !string.IsNullOrEmpty(icon);
	}

	private string GetFirstResource(IReadOnlyList<string> values)
	{
		if (values == null || values.Count <= 0 || string.IsNullOrEmpty(values.get_Item(0)))
		{
			return string.Empty;
		}
		return values.get_Item(0);
	}

	private string ResolveExploreIconPath(TDExplore explore)
	{
		if (explore.exploreType == 2)
		{
			string resourceAt = GetResourceAt(explore.exploreIcon, 1);
			if (!string.IsNullOrEmpty(resourceAt))
			{
				return resourceAt;
			}
		}
		return GetFirstResource(explore.exploreIcon);
	}

	private string GetResourceAt(IReadOnlyList<string> values, int index)
	{
		if (values == null || index < 0 || index >= values.Count || string.IsNullOrEmpty(values.get_Item(index)))
		{
			return string.Empty;
		}
		return values.get_Item(index);
	}

	private string GetIconShadowToken(string iconPath)
	{
		if (string.IsNullOrEmpty(iconPath))
		{
			return string.Empty;
		}
		int num = iconPath.LastIndexOf('.');
		int num2 = iconPath.LastIndexOf('_', (num > 0) ? (num - 1) : (iconPath.Length - 1));
		if (num2 < 0 || num <= num2)
		{
			return string.Empty;
		}
		int num3 = iconPath.LastIndexOf('_', num2 - 1);
		if (num3 < 0)
		{
			return string.Empty;
		}
		return iconPath.Substring(num3 + 1, num - num3 - 1);
	}

	private void PushToChildren()
	{
		m_mTop.Value?.SetPageData(m_pageData);
		m_mSections.Value?.SetPageData(m_pageData);
	}

	public override void Created()
	{
		base.Created();
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_Square, OnChooseMap);
	}

	private void GamepadDestroy()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_Square, OnChooseMap);
	}

	protected override void OnPageShowed(EUIStatus id, VarList args)
	{
	}

	protected override void OnPageHide(EUIStatus id, VarList args)
	{
	}

	protected override void OnShowItemDetail(bool isPress)
	{
		if (isPress && m_isShown && gameObject.activeInHierarchy && parent is PageBigMap pageBigMap && UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "Default" } && CanSwitchNavArea())
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(pageBigMap.name, "AreaExplorationNav");
		}
	}

	protected override bool OnDetailModuleGamepadEscCallback()
	{
		if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "AreaExplorationChooseMap" })
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(GetParentPageName(), "Default", isReplace: true);
			m_mMapChoose.Value?.OnClickCurMapScene();
			return true;
		}
		return false;
	}

	private bool CanSwitchNavArea()
	{
		foreach (MapExplorationSectionCellData sectionItem in m_pageData.SectionItems)
		{
			if (sectionItem.Expanded)
			{
				MapExplorationSectionBodyKind bodyKind = sectionItem.BodyKind;
				if (bodyKind == MapExplorationSectionBodyKind.Boss || bodyKind == MapExplorationSectionBodyKind.Photo || bodyKind == MapExplorationSectionBodyKind.Pet)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OnChooseMap(bool isPressed)
	{
		if (m_isShown && gameObject.activeInHierarchy && UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "Default" })
		{
			m_mMapChoose.Value?.RequireSwitchToChoose();
		}
	}
}
