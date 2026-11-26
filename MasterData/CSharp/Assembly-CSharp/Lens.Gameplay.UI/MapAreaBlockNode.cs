using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class MapAreaBlockNode : MapNode
{
	public int order;

	public new string name;

	public bool controlByUnlockEffect;

	public new int cityId;

	public new int worldMapId;

	public const string PATH_AREABLOCKNODE = "UI/Pages/Map/BigMap/cellAreaBlockNode.prefab";

	private AssetOperation m_assetOperation;

	private GameObject areaNameGo;

	private LTextMeshProUGUI txtNode;

	private GameObject go_exploration;

	private LButton onclick_exploration;

	private LTextMeshProUGUI txt_exploration;

	private CanvasGroup canvasGroup;

	private LImage imgNode_outline_1;

	private LImage imgNode_outline_2;

	private LImage imgNode_outline_3;

	private LMaskImage imgNode_mask;

	private LuaTable m_SceneStore = LuaShitManager.GetTable("L_SceneStore");

	private PageBigMap m_pageBigMap;

	private bool m_exploreOverlayShown;

	private bool m_explorationDisplayReady;

	private bool m_explorationDisplayEnabled;

	private Animation _animation;

	public MapAreaBlockNode()
	{
	}

	public MapAreaBlockNode(int type)
		: base(type)
	{
		base.type = type;
	}

	public void SetCityId(int cityId)
	{
		this.cityId = cityId;
	}

	public new void SetWorldMapId(int worldMapId)
	{
		this.worldMapId = worldMapId;
	}

	public void SetData(LuaTable data)
	{
		if (data != null)
		{
			order = data.Get<int>("order");
			name = data.Get<string>("name");
			if (!string.IsNullOrEmpty(name))
			{
				name = name;
			}
		}
	}

	public override void SetName(string name)
	{
		this.name = name;
	}

	public override string GetName()
	{
		return name;
	}

	public override int GetType()
	{
		return type;
	}

	public override void SetShow(bool canShow)
	{
		if (!controlByUnlockEffect && go != null && canvasGroup != null)
		{
			if (!canShow && _animation != null)
			{
				_animation.Stop();
			}
			canvasGroup.alpha = (canShow ? 1 : 0);
			isShow = canShow;
			canvasGroup.blocksRaycasts = canShow;
		}
	}

	public override void SetIsUnlock(bool isUnlock)
	{
		base.isUnlock = isUnlock;
	}

	public override void Generate(Transform parent, bool isMiniMap)
	{
		GenerateNode(parent, isMiniMap);
	}

	private void GenerateNode(Transform parent, bool isMiniMap = false)
	{
		controlByUnlockEffect = false;
		go = loader.Spawn("UI/Pages/Map/BigMap/cellAreaBlockNode.prefab");
		if (go == null)
		{
			MJLog.LogError("[MapNode] GenerateNode failed! go is null. PATH={0}, type={1}, id={2}, loader={3}", PATH_MAPNODE, type, id, (loader != null) ? "valid" : "null");
		}
		else if (go != null)
		{
			trans = go.GetComponent<RectTransform>();
			Transform transform = trans.Find("aniRoot/areaName");
			if (transform != null)
			{
				areaNameGo = transform.gameObject;
				txtNode = areaNameGo.GetComponent<LTextMeshProUGUI>();
			}
			canvasGroup = go.GetComponent<CanvasGroup>();
			_animation = go.GetComponent<Animation>();
			_animation.playAutomatically = false;
			_animation.Stop();
			Transform transform2 = trans.Find("aniRoot/exploration");
			if (transform2 != null)
			{
				go_exploration = transform2.gameObject;
				go_exploration.SetActive(value: false);
				txt_exploration = transform2.Find("txt_exploration")?.GetComponent<LTextMeshProUGUI>();
			}
			onclick_exploration = trans.GetComponent<LButton>();
			if (onclick_exploration != null)
			{
				onclick_exploration.onClick.RemoveListener(OnClickExploration);
				onclick_exploration.onClick.AddListener(OnClickExploration);
				onclick_exploration.enabled = false;
			}
			if (txtNode != null)
			{
				txtNode.text = name;
			}
			trans.Reset(parent);
			trans.offsetMax = Vector2.zero;
			trans.offsetMin = Vector2.zero;
			trans.SetScale(1f, 1f, 1f);
			trans.localPosition = Vector3.zero;
			go.name = id.ToString();
			SetShow(false);
		}
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		bool result = true;
		if (filterMarkId > 0 && !WorldAdapter.CheckConditionIsComplete(TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMarkId).unlockCondition, isGroup: true))
		{
			return false;
		}
		if (mapData.isBigMap)
		{
			result = mapData.GetPercent() <= 0.33f;
		}
		return result;
	}

	public override void RefreshLockState()
	{
		if (id != 0)
		{
			bool show = m_SceneStore.DoFunc<int, bool>("getPointIsUnlock", id);
			SetShow(show);
		}
	}

	public void SetEffectStatus(bool show)
	{
		controlByUnlockEffect = show;
		if (go != null)
		{
			go.transform.ActiveTrans(show);
		}
	}

	public override void RefreshState(MapBuilderData mapData)
	{
		if (!(go == null))
		{
			bool flag = mapData.GetPercent() <= 0.33f;
			SetShow(flag);
			if (flag && m_explorationDisplayEnabled && !m_explorationDisplayReady)
			{
				RefreshExplorationDisplay();
			}
		}
	}

	public void SetExplorationDisplayEnabled(bool enabled)
	{
		m_explorationDisplayEnabled = enabled;
	}

	public void RefreshExplorationDisplay(bool exploreOverlayShown = false)
	{
		m_exploreOverlayShown = exploreOverlayShown;
		if (!m_explorationDisplayEnabled)
		{
			if (go_exploration != null)
			{
				go_exploration.SetActive(value: false);
			}
			RefreshExplorationButton();
			return;
		}
		m_explorationDisplayReady = true;
		if (go_exploration == null)
		{
			RefreshExplorationButton();
			return;
		}
		if (MapExplorationProgressUtil.TryGetAreaPercentText(id, out var percentText))
		{
			go_exploration.SetActive(value: true);
			if (txt_exploration != null)
			{
				txt_exploration.text = percentText;
			}
		}
		else
		{
			go_exploration.SetActive(value: false);
		}
		RefreshExplorationButton();
	}

	private void RefreshExplorationButton()
	{
		if (!(onclick_exploration == null))
		{
			bool enabled = m_explorationDisplayEnabled && id > 0 && ModuleMapExplorationInfo.IsExploreSubAreaId(id) && MapExplorationProgressUtil.HasExploreConfig(id);
			onclick_exploration.enabled = enabled;
		}
	}

	private void OnClickExploration()
	{
		if (id > 0)
		{
			if (m_pageBigMap == null)
			{
				m_pageBigMap = UIManager.GetPage<PageBigMap>("pageBigMap");
			}
			m_pageBigMap?.SelectExploreOverlayArea(id);
		}
	}

	private string GetAreaDisplayName()
	{
		if (!string.IsNullOrEmpty(name))
		{
			return name;
		}
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(id, showErrorTips: false);
		if (data.rowOffset != 0 && data.name != null)
		{
			return data.name.value;
		}
		return string.Empty;
	}

	public override void ResetBigMip()
	{
	}

	public override void RefreshRelativeHeightPos(bool canShow, int index)
	{
	}

	public override void SetSize(Vector2 size)
	{
	}

	public override void RefreshPosByMapData(MapBuilderData mapData)
	{
		if (trans != null && mapData != null)
		{
			Vector3 vector = mapData.WorldToLocal(configPos);
			trans.SetAnchoredPosition(vector.x, vector.y);
			trans.SetScale(1f / mapData.imgScale, 1f / mapData.imgScale, 1f / mapData.imgScale);
		}
	}

	public override void OnReset()
	{
		if (onclick_exploration != null)
		{
			onclick_exploration.onClick.RemoveListener(OnClickExploration);
		}
		m_pageBigMap = null;
		m_exploreOverlayShown = false;
		m_explorationDisplayReady = false;
		m_explorationDisplayEnabled = false;
		base.OnReset();
		m_assetOperation.Dispose();
	}

	public override void OnDestroy()
	{
		if (onclick_exploration != null)
		{
			onclick_exploration.onClick.RemoveListener(OnClickExploration);
		}
		base.OnDestroy();
		m_Loader?.Recycle(go);
		m_assetOperation.Dispose();
	}
}
