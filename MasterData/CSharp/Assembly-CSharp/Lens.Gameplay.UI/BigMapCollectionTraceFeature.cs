using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

internal sealed class BigMapCollectionTraceFeature
{
	private sealed class CollectionNodeRequest
	{
		public BigMapCollectionTraceFeature feature;

		public int version;

		public bool beforeRefresh;

		public void OnNodes(List<MapNodeBase> datas)
		{
			feature.ApplyGenerateMapCollectionItem(version, beforeRefresh, datas);
		}
	}

	private const string COLLECTION_TRACE_TIP_ROOT = "CollectionTraceTipRoot";

	private const string ON_CLICK_CANCEL_MAP_COLLECTION_TRACE = "onClick_cancelMapCollectionTrace";

	private readonly PageBigMap.BigMapFeatureContext m_Context;

	private RectTransform m_CollectionTraceTipRoot;

	private LButtonBinderWrap<UnityAction> m_OnClickCancelMapCollectionTrace;

	private int m_CollectionQueryVersion;

	private GameObject m_CollectionTraceTipObj;

	private LButton m_CancelCollectionTraceBtn;

	private LTextMeshProUGUI m_CollectionTraceTipTxt;

	public BigMapCollectionTraceFeature(PageBigMap.BigMapFeatureContext context)
	{
		m_Context = context;
	}

	public void BindComponents()
	{
		m_CollectionTraceTipRoot = m_Context.GetRectTransform("CollectionTraceTipRoot");
		m_OnClickCancelMapCollectionTrace = m_Context.CreateLButtonBinderWrap("onClick_cancelMapCollectionTrace");
	}

	public void BindEvents()
	{
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshCollectionTrace, OnEventRefreshCollectionTrace);
	}

	public void UnbindEvents()
	{
		m_CollectionQueryVersion++;
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshCollectionTrace, OnEventRefreshCollectionTrace);
	}

	private void OnEventRefreshCollectionTrace(EMapStoreEvent id, VarList args)
	{
		RefreshCollectionTrace();
	}

	public void RefreshCollectionTrace(bool beforeRefresh = false)
	{
		m_CollectionQueryVersion++;
		if (m_Context.MapData == null)
		{
			return;
		}
		int curTraceCollectionId = StoreManager.GetStore<MapStore>().GetCurTraceCollectionId();
		if (curTraceCollectionId <= 0 || m_Context.MapData.sceneId != AzurWorld.Instance.CurWorldId)
		{
			m_Context.ClearNode(mapSievingType.mapCollectionItem);
			ShowCollectionTraceTip(isOn: false);
			return;
		}
		int sceneId = m_Context.MapData.sceneId;
		List<MapNodeBase> nodeList = m_Context.GetNodeList(mapSievingType.mapCollectionItem);
		if (nodeList != null && nodeList.Count > 0 && nodeList.get_Item(0) is MapCollectionItemNode mapCollectionItemNode && (mapCollectionItemNode.worldCollectionId != curTraceCollectionId || mapCollectionItemNode.sceneId != sceneId))
		{
			m_Context.ClearNode(mapSievingType.mapCollectionItem);
		}
		CollectionNodeRequest collectionNodeRequest = new CollectionNodeRequest
		{
			feature = this,
			version = m_CollectionQueryVersion,
			beforeRefresh = beforeRefresh
		};
		AzurWorld.MapMgr.QueryCurMapCollectionItemNode(sceneId, curTraceCollectionId, collectionNodeRequest.OnNodes);
	}

	private void ApplyGenerateMapCollectionItem(int version, bool beforeRefresh, List<MapNodeBase> datas)
	{
		if (version != m_CollectionQueryVersion || m_Context.MapData == null || m_Context.MapData.sceneId != AzurWorld.Instance.CurWorldId)
		{
			MapManager.ReleaseMapNodeList(datas);
			return;
		}
		if (datas == null)
		{
			m_Context.RebuildTraceEdgeOverlay();
			return;
		}
		m_Context.ClearNode(mapSievingType.mapCollectionItem);
		bool flag = false;
		foreach (MapNodeBase v in datas)
		{
			v.mapAreaName = m_Context.Title.Value;
			Transform parent = (AzurWorld.MapMgr.CheckIsNoMaskNode(mapSievingType.mapCollectionItem) ? m_Context.NoMaskNode.transform : m_Context.EntityNode.transform);
			v.Generate(parent);
			m_Context.InsertMapNodeAtDisplayOrder(parent, v.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(v));
			if (v.id == m_Context.SelectedData.id && v.type == (int)m_Context.SelectedData.nodeType)
			{
				m_Context.ShowChooseOnNode(v);
			}
			v.AddClick(() =>
			{
				m_Context.CheckSurroundingNodes(v, fromClick: false);
			});
			v.RefreshPosByMapData(m_Context.MapData);
			v.RefreshLockState();
			if (AzurWorld.service.map.IsObjectComplete(v.id))
			{
				v.hideNode = true;
			}
			else
			{
				v.hideNode = false;
				if (!flag && m_Context.InitAllFinished)
				{
					m_Context.FocusTargetPoint(v.configPos);
					flag = true;
				}
			}
			v.RefreshState(m_Context.MapData);
		}
		if (!m_Context.NodeDic.ContainsKey(mapSievingType.mapCollectionItem))
		{
			m_Context.NodeDic.set_Item(mapSievingType.mapCollectionItem, new List<MapNodeBase>());
		}
		m_Context.NodeDic.set_Item(mapSievingType.mapCollectionItem, datas);
		m_Context.RefreshOverlapMarkIconSuppression();
		if (datas.Count > 0)
		{
			MapNodeBase mapNode = datas.get_Item(0);
			SetMapCollectionTraceTip(isShowTip: true, mapNode);
			if (!beforeRefresh)
			{
				m_Context.ShowNodeDetail(datas.get_Item(0));
			}
		}
		m_Context.RebuildTraceEdgeOverlay();
	}

	private void SetMapCollectionTraceTip(bool isShowTip, MapNodeBase mapNode)
	{
		if (isShowTip)
		{
			string text = TDWordsTable.Get("ui_world_collecting", mapNode.name);
			ShowCollectionTraceTip(isOn: true, text + "..");
			return;
		}
		ShowCollectionTraceTip(isOn: false);
		string value = TDWordsTable.GetValue("ui_world_collect_cance_track_tips");
		value = string.Format(value, mapNode.name);
		AzurWorld.FlymsgManager.ShowNormalMsg(value);
		StoreManager.GetStore<MapStore>().SetMapCollectionTrace();
		StoreManager.GetStore<MapStore>().DisposeCollectionTrace();
	}

	private void OnClickCancelMapCollectionTrace()
	{
		List<MapNodeBase> nodeList = m_Context.GetNodeList(mapSievingType.mapCollectionItem);
		if (nodeList != null && nodeList.Count != 0)
		{
			MapNodeBase nodeInfo = nodeList.get_Item(0);
			string value = TDWordsTable.GetValue("residual_code_pagebigmap_01");
			string txtContent = TDWordsTable.Get("ui_world_collect_cance_track", nodeInfo.name);
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtTitle = value;
			pageCommonTipParams.txtContent = txtContent;
			pageCommonTipParams.confirmCallback = () =>
			{
				SetMapCollectionTraceTip(isShowTip: false, nodeInfo);
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
	}

	private void ShowCollectionTraceTip(bool isOn, string txt = "")
	{
		if (isOn)
		{
			if (m_CollectionTraceTipObj == null)
			{
				m_CollectionTraceTipObj = PrefabManager.Instance.Instantiate("UI/Pages/Map/BigMap/moduleMapCollectionTraceTip.prefab", m_CollectionTraceTipRoot);
				if (m_CollectionTraceTipObj != null)
				{
					Transform transform = m_CollectionTraceTipObj.transform.Find("root/animroot/btn_cancelTrace");
					if (transform != null)
					{
						m_CancelCollectionTraceBtn = transform.GetComponent<LButton>();
						if (m_CancelCollectionTraceBtn != null)
						{
							m_CancelCollectionTraceBtn.onClick.AddListener(() =>
							{
								OnClickCancelMapCollectionTrace();
							});
						}
					}
					Transform transform2 = m_CollectionTraceTipObj.transform.Find("root/animroot/txt_tip");
					if (transform2 != null)
					{
						m_CollectionTraceTipTxt = transform2.GetComponent<LTextMeshProUGUI>();
					}
					m_CollectionTraceTipObj.InitBindingScript(m_Context.Owner.name);
				}
			}
			if (m_CollectionTraceTipTxt != null)
			{
				m_CollectionTraceTipTxt.text = txt;
			}
		}
		else if (m_CollectionTraceTipObj != null)
		{
			if (m_CancelCollectionTraceBtn != null)
			{
				m_CancelCollectionTraceBtn.onClick.RemoveAllListeners();
			}
			m_CollectionTraceTipObj.ClearBindingScript();
			PrefabManager.Instance.Destroy(m_CollectionTraceTipObj);
			m_CollectionTraceTipObj = null;
			m_CancelCollectionTraceBtn = null;
			m_CollectionTraceTipTxt = null;
		}
		m_Context.Owner.SetIsCollectionTraceShown(isOn);
	}
}
