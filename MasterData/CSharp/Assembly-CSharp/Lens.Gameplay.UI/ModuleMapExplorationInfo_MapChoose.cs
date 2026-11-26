using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.worldExplore;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMapExplorationInfo_MapChoose : UIModule
{
	private sealed class MapChooseAreaData
	{
		public int AreaId;

		public int WorldAreaId;

		public int SceneId;

		public string Name;

		public string Icon;

		public int SortId;
	}

	protected const string M_MAP_LIST = "m_mapList";

	protected const string M_CUR_MAP_SCENE = "m_curMapScene";

	protected const string MAP_LIST_GO = "MapListGo";

	protected const string M_BG = "m_bg";

	protected const string M_SCROLL = "m_scroll";

	protected LListBinderModuleWrap<cell_mapScene> m_mMapList;

	protected UIBindingBinderWrap<cell_curMapScene> m_mCurMapScene;

	protected GameObjectBinderWrapBool m_mapListGo;

	protected RectTransformBinderWrapVector2 m_mBg;

	protected RectTransformBinderWrapVector2 m_mScroll;

	protected const string MAP_LIST_ANIMATION = "mapListAnimation";

	protected const string CONTENT = "Content";

	protected Animation m_mapListAnimation;

	protected RectTransform m_content;

	private const float MapListBgBaseWidth = 240f;

	private const float MapListCellWidth = 200f;

	private const float MapListCellSpacing = 30f;

	private const float MapListHeight = 200f;

	private readonly List<MapChooseAreaData> m_areaList = new List<MapChooseAreaData>();

	private int m_currentAreaIndex = -1;

	private bool m_listVisible;

	private Action<int> m_onAreaChanged;

	private const string CHOOSE_MAP_AREA_NAME = "AreaExplorationChooseMap";

	private bool m_requireSwitchToChoose;

	public override void BindComponent()
	{
		base.BindComponent();
		m_mapListAnimation = bind.GetComponent<Animation>("mapListAnimation");
		m_content = bind.GetComponent<RectTransform>("Content");
		m_mMapList = new LListBinderModuleWrap<cell_mapScene>("m_mapList", bind, this);
		m_mCurMapScene = new UIBindingBinderWrap<cell_curMapScene>("m_curMapScene", bind, this);
		m_mapListGo = new GameObjectBinderWrapBool("MapListGo", bind);
		m_mBg = new RectTransformBinderWrapVector2("m_bg", bind);
		m_mScroll = new RectTransformBinderWrapVector2("m_scroll", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_mMapList.Dispose();
		m_mCurMapScene.Dispose();
	}

	public override void Created()
	{
		m_mMapList.SetOnAddAction(OnAddMapCell);
	}

	public void Init(int worldAreaId, Action<int> onAreaChanged)
	{
		m_onAreaChanged = onAreaChanged;
		m_listVisible = false;
		m_mapListGo.Value = false;
		BuildAreaList();
		m_currentAreaIndex = ResolveCurrentAreaIndex(worldAreaId);
		RefreshCurrent();
		m_mMapList.Count = m_areaList.Count;
		RefreshMapListBgWidth();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RefreshCurrent();
		m_mMapList.Count = m_areaList.Count;
		RefreshMapListBgWidth();
	}

	public void RefreshCurrent(int worldAreaId)
	{
		m_currentAreaIndex = ResolveCurrentAreaIndex(worldAreaId);
		RefreshCurrent();
	}

	private int ResolveCurrentAreaIndex(int worldAreaId)
	{
		if (m_areaList.Count == 0)
		{
			return -1;
		}
		if (worldAreaId <= 0)
		{
			return 0;
		}
		TDWorldArea worldArea = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(worldAreaId, showErrorTips: false);
		if (worldArea.rowOffset != 0)
		{
			int regionWorldAreaId = ((worldArea.mainArea > 0) ? worldArea.mainArea : worldAreaId);
			int num = m_areaList.FindIndex((MapChooseAreaData d) => d.WorldAreaId == regionWorldAreaId);
			if (num >= 0)
			{
				return num;
			}
			int num2 = m_areaList.FindIndex((MapChooseAreaData d) => d.SceneId == worldArea.sceneId);
			if (num2 >= 0)
			{
				return num2;
			}
		}
		int num3 = m_areaList.FindIndex((MapChooseAreaData d) => d.WorldAreaId == worldAreaId);
		if (num3 >= 0)
		{
			return num3;
		}
		return 0;
	}

	private void RefreshCurrent()
	{
		cell_curMapScene value = m_mCurMapScene.Value;
		if (value != null && m_areaList.Count != 0)
		{
			int num = m_currentAreaIndex;
			if (num < 0 || num >= m_areaList.Count)
			{
				num = (m_currentAreaIndex = 0);
			}
			MapChooseAreaData mapChooseAreaData = m_areaList.get_Item(num);
			int num2 = Mathf.Max(0, (StoreManager.GetStore<WorldExploreStore>()?.GetExploreInfo(mapChooseAreaData.SceneId))?.lv ?? 0);
			value.SetData(mapChooseAreaData.Name, $"Lv.{num2}", mapChooseAreaData.Icon, OnClickCurMapScene);
		}
	}

	public void OnClickCurMapScene()
	{
		if (m_areaList.Count > 1)
		{
			m_listVisible = !m_listVisible;
			m_mapListGo.Value = m_listVisible;
			if (m_listVisible)
			{
				PlayMapListExpandAnimation();
				ScrollToCurrentArea();
			}
			if (m_listVisible && m_requireSwitchToChoose)
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea(GetParentPageName(), "AreaExplorationChooseMap", isReplace: true);
				m_requireSwitchToChoose = false;
			}
		}
	}

	private void PlayMapListExpandAnimation()
	{
		m_mapListAnimation.Stop();
		m_mapListAnimation.Play();
	}

	private void BuildAreaList()
	{
		m_areaList.Clear();
		foreach (KeyValuePair<int, TDArea> item in TDBaseTable<TDAreaTable, TDArea, int>.GetInstance())
		{
			TDArea value = item.Value;
			if (value.rowOffset != 0 && value.exploreMap == 1 && IsAreaUnlocked(value))
			{
				m_areaList.Add(new MapChooseAreaData
				{
					AreaId = value.areaId,
					WorldAreaId = value.worldAreaId,
					SceneId = value.sceneId,
					Name = (value.areaName?.value ?? string.Empty),
					Icon = ((value.icon != null && value.icon.Length != 0) ? (value.icon[0] ?? string.Empty) : string.Empty),
					SortId = value.sortID
				});
			}
		}
		m_areaList.Sort((MapChooseAreaData a, MapChooseAreaData b) => a.SortId.CompareTo(b.SortId));
	}

	private static bool IsAreaUnlocked(TDArea area)
	{
		if (!string.IsNullOrEmpty(area.unlockCondition))
		{
			return WorldAdapter.CheckConditionIsComplete(area.unlockCondition, isGroup: true);
		}
		return true;
	}

	private void OnAddMapCell(GameObject go, int index, bool isReload, cell_mapScene cell)
	{
		if (cell != null && index >= 0 && index < m_areaList.Count)
		{
			MapChooseAreaData mapChooseAreaData = m_areaList.get_Item(index);
			int num = Mathf.Max(0, (StoreManager.GetStore<WorldExploreStore>()?.GetExploreInfo(mapChooseAreaData.SceneId))?.lv ?? 0);
			bool showLine = index != 0;
			int capturedIndex = index;
			cell.SetData(mapChooseAreaData.Name, $"Lv.{num}", mapChooseAreaData.Icon, showLine, () =>
			{
				OnSelectArea(capturedIndex);
			});
		}
	}

	private void OnSelectArea(int index)
	{
		if (index == m_currentAreaIndex)
		{
			m_listVisible = false;
			m_mapListGo.Value = false;
			return;
		}
		m_currentAreaIndex = index;
		m_listVisible = false;
		m_mapListGo.Value = false;
		RefreshCurrent();
		int num = ResolveTargetWorldAreaId(m_areaList.get_Item(index));
		if (num > 0)
		{
			m_onAreaChanged?.Invoke(num);
		}
	}

	private static int ResolveTargetWorldAreaId(MapChooseAreaData data)
	{
		int defaultExploreSubAreaId = ModuleMapExplorationInfo.GetDefaultExploreSubAreaId(data.SceneId);
		if (defaultExploreSubAreaId > 0)
		{
			return defaultExploreSubAreaId;
		}
		return data.WorldAreaId;
	}

	private void RefreshMapListBgWidth()
	{
		float num = CalcMapListContentWidth(m_areaList.Count);
		float x = 240f + num;
		m_mBg.Value = new Vector2(x, 200f);
		m_mScroll.Value = new Vector2(num, 200f);
	}

	private static float CalcMapListContentWidth(int cellCount)
	{
		if (cellCount <= 0)
		{
			return 0f;
		}
		return (float)cellCount * 200f + (float)(cellCount - 1) * 30f;
	}

	private void ScrollToCurrentArea()
	{
		if (m_currentAreaIndex < 0)
		{
			return;
		}
		RectTransform content = m_content;
		if (!(content == null) && content.childCount != 0)
		{
			float num = (content.GetChild(0) as RectTransform)?.rect.height ?? 0f;
			if (!(num <= 0f))
			{
				float y = Mathf.Max(0f, (float)(m_currentAreaIndex - 1) * num);
				content.anchoredPosition = new Vector2(content.anchoredPosition.x, y);
			}
		}
	}

	public bool IsExpanded()
	{
		return m_mapListGo.Value;
	}

	public void RequireSwitchToChoose()
	{
		m_requireSwitchToChoose = true;
	}
}
