using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Journey;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

internal sealed class BigMapTraceEdgeOverlayFeature
{
	private sealed class TraceEdgeTarget
	{
		public string Key;

		public MapNodeBase MapNode;

		public RectTransform SourceTrans;

		public string IconPath;

		public string IconBg;

		public string PrefabPath;

		public Vector3 FocusWorldPos;

		public bool IsBattleExplore;
	}

	private sealed class OverlayItem
	{
		public string Key;

		public GameObject Go;

		public RectTransform Trans;

		public GameObject NodeGo;

		public RectTransform NodeTrans;

		public RectTransform Arrow;

		public LImage ImgNode;

		public LImage ImgNodeBg;

		public GameObject CollectionLock;

		public LButton Btn;

		public Vector3 FocusWorldPos;

		public UnityAction ClickHandler;
	}

	private const string OverlayPrefabPath = "UI/Pages/Map/BigMap/cellMapNode.prefab";

	private const string OverlayBgPath = "UI/Pages/Map/BigMap/MapNodeOverlayBg.prefab";

	private const string OverlayNodeSlotName = "node";

	private const string OverlayArrowName = "arrow";

	private const string OverlayRootName = "TraceEdgeRoot";

	private const float ScreenEdgeOffset = 100f;

	private const float OverlaySize = 100f;

	private readonly PageBigMap.BigMapFeatureContext m_Context;

	private readonly List<TraceEdgeTarget> m_Targets = new List<TraceEdgeTarget>();

	private readonly Dictionary<string, OverlayItem> m_Overlays = new Dictionary<string, OverlayItem>();

	private readonly HashSet<string> m_AliveKeys = new HashSet<string>();

	private readonly List<string> m_StaleKeys = new List<string>();

	private RectTransform m_OverlayRoot;

	private bool m_HasBattleExploreTarget;

	public BigMapTraceEdgeOverlayFeature(PageBigMap.BigMapFeatureContext context)
	{
		m_Context = context;
	}

	public void BindEvents()
	{
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshTracing, OnTraceChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.setMapMark, OnTraceChanged);
		AzurWorld.JourneyMgr?.RegisterEvent(EJourneyEvent.UpdateJourneyTraceTask, OnJourneyTraceChanged);
	}

	public void UnbindEvents()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshTracing, OnTraceChanged);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.setMapMark, OnTraceChanged);
		AzurWorld.JourneyMgr?.UnregisterEvent(EJourneyEvent.UpdateJourneyTraceTask, OnJourneyTraceChanged);
	}

	public void Rebuild()
	{
		CollectTargets();
		SyncOverlays();
		Refresh();
	}

	public void Refresh()
	{
		if (m_Overlays.Count == 0)
		{
			return;
		}
		RectTransform overlayRoot = GetOverlayRoot();
		Camera uiCamera = CameraManager.uiCamera;
		if (overlayRoot == null || uiCamera == null)
		{
			return;
		}
		bool flag = m_HasBattleExploreTarget && StoreManager.GetStore<MapStore>().IsBattleExploreTraceBlockedByFlightChase();
		for (int i = 0; i < m_Targets.Count; i++)
		{
			TraceEdgeTarget traceEdgeTarget = m_Targets.get_Item(i);
			if (!m_Overlays.TryGetValue(traceEdgeTarget.Key, out var value))
			{
				continue;
			}
			value.FocusWorldPos = traceEdgeTarget.FocusWorldPos;
			if (flag && traceEdgeTarget.IsBattleExplore)
			{
				SetOverlayVisible(value, visible: false);
				continue;
			}
			if (traceEdgeTarget.MapNode != null)
			{
				if (!traceEdgeTarget.MapNode.isShow)
				{
					SetOverlayVisible(value, visible: false);
					continue;
				}
			}
			else if (!m_Context.MapPointModule.MarkPointVisible)
			{
				SetOverlayVisible(value, visible: false);
				continue;
			}
			RectTransform rectTransform = ResolveSourceTrans(traceEdgeTarget);
			if (rectTransform == null)
			{
				SetOverlayVisible(value, visible: false);
				continue;
			}
			Vector3 vector = uiCamera.WorldToScreenPoint(rectTransform.position);
			if (!TryClampToScreenEdge(new Vector2(vector.x, vector.y), out var clamped))
			{
				SetOverlayVisible(value, visible: false);
				continue;
			}
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(overlayRoot, clamped, uiCamera, out var localPoint))
			{
				SetOverlayVisible(value, visible: false);
				continue;
			}
			if (!value.Go.activeSelf && traceEdgeTarget.MapNode is MapCollectionNode mapCollectionNode)
			{
				value.CollectionLock?.ActiveTrans(!mapCollectionNode.isUnLock);
			}
			SetOverlayVisible(value, visible: true);
			RefreshArrow(value, new Vector2(vector.x, vector.y));
			if (value.Trans.anchoredPosition != localPoint)
			{
				value.Trans.anchoredPosition = localPoint;
			}
		}
	}

	public void Dispose()
	{
		foreach (OverlayItem value in m_Overlays.Values)
		{
			DestroyOverlay(value);
		}
		m_Overlays.Clear();
		m_Targets.Clear();
		m_AliveKeys.Clear();
		m_StaleKeys.Clear();
		m_OverlayRoot = null;
		m_HasBattleExploreTarget = false;
	}

	private void OnTraceChanged(EMapStoreEvent id, VarList args)
	{
		Rebuild();
	}

	private void OnJourneyTraceChanged(EJourneyEvent evt, VarList args)
	{
		Rebuild();
	}

	private RectTransform GetOverlayRoot()
	{
		if (m_OverlayRoot != null)
		{
			return m_OverlayRoot;
		}
		RectTransform layer = m_Context.Layer3;
		if (layer == null)
		{
			return null;
		}
		RectTransform rectTransform = layer.Find("TraceEdgeRoot") as RectTransform;
		if (rectTransform != null)
		{
			m_OverlayRoot = rectTransform;
			return m_OverlayRoot;
		}
		GameObject gameObject = new GameObject("TraceEdgeRoot", typeof(RectTransform));
		m_OverlayRoot = gameObject.GetComponent<RectTransform>();
		m_OverlayRoot.SetParent(layer, worldPositionStays: false);
		m_OverlayRoot.anchorMin = Vector2.zero;
		m_OverlayRoot.anchorMax = Vector2.one;
		m_OverlayRoot.offsetMin = Vector2.zero;
		m_OverlayRoot.offsetMax = Vector2.zero;
		m_OverlayRoot.pivot = new Vector2(0.5f, 0.5f);
		m_OverlayRoot.SetAsLastSibling();
		return m_OverlayRoot;
	}

	private void CollectTargets()
	{
		m_Targets.Clear();
		m_AliveKeys.Clear();
		m_HasBattleExploreTarget = false;
		if (m_Context.MapData == null || m_Context.NodeDic == null)
		{
			return;
		}
		MapStore store = StoreManager.GetStore<MapStore>();
		TryAddNodeTarget(store.GetCurNodeTargetTracing(), "nt_");
		IReadOnlyList<NodeTargetInfo> exploreNodeTargetTracings = store.GetExploreNodeTargetTracings();
		for (int i = 0; i < exploreNodeTargetTracings.Count; i++)
		{
			NodeTargetInfo nodeTargetInfo = exploreNodeTargetTracings.get_Item(i);
			if (nodeTargetInfo != null && nodeTargetInfo.isTracing)
			{
				TryAddNodeTarget(nodeTargetInfo, "ex_");
			}
		}
		IReadOnlyList<NodeTargetInfo> battleExploreTraceInfos = store.GetBattleExploreTraceInfos();
		if (battleExploreTraceInfos != null)
		{
			for (int j = 0; j < battleExploreTraceInfos.Count; j++)
			{
				TryAddNodeTarget(battleExploreTraceInfos.get_Item(j), "be_");
			}
		}
		CollectTaskTargets();
		CollectJourneyTargets();
		CollectCustomMarkTargets(store);
	}

	private void TryAddNodeTarget(NodeTargetInfo info, string keyPrefix)
	{
		if (info != null && info.id > 0)
		{
			MapNodeBase mapNodeBase = FindMapNode(info.id, info.nodeType);
			if (mapNodeBase != null)
			{
				AddMapNodeTarget(keyPrefix + info.nodeType + "_" + info.id, mapNodeBase);
			}
		}
	}

	private void CollectTaskTargets()
	{
		List<int> traceTaskList = AzurWorld.TaskMgr.GetTraceTaskList();
		if (traceTaskList == null || traceTaskList.Count == 0 || !m_Context.NodeDic.TryGetValue(mapSievingType.task, out var value) || value == null)
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			MapNodeBase mapNodeBase = value.get_Item(i);
			if (mapNodeBase != null && traceTaskList.Contains(mapNodeBase.id))
			{
				AddMapNodeTarget("task_" + mapNodeBase.id, mapNodeBase);
			}
		}
	}

	private void CollectJourneyTargets()
	{
		if (AzurWorld.JourneyMgr == null || !AzurWorld.JourneyMgr.TryGetCurrentTraceInfo(out var traceInfo) || traceInfo == null || !traceInfo.canTrace || !m_Context.NodeDic.TryGetValue(mapSievingType.journey, out var value) || value == null)
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			MapNodeBase mapNodeBase = value.get_Item(i);
			if (mapNodeBase != null && mapNodeBase.id == traceInfo.journeyTaskId)
			{
				AddMapNodeTarget("journey_" + mapNodeBase.id, mapNodeBase);
				break;
			}
		}
	}

	private void CollectCustomMarkTargets(MapStore mapStore)
	{
		if (mapStore.m_dicTracing == null || m_Context.MapPointModule == null)
		{
			return;
		}
		int areaId = m_Context.MapData.m_areaId;
		foreach (KeyValuePair<uint, bool> item in mapStore.m_dicTracing)
		{
			if (!item.Value)
			{
				continue;
			}
			uint key = item.Key;
			MapPointItem markByMapAreaInfo = mapStore.GetMarkByMapAreaInfo(areaId, key);
			if (markByMapAreaInfo != null && markByMapAreaInfo.markId != 99999 && m_Context.MapPointModule.TryGetTracedMarkScreenTrans(key, out var trans, out var icon))
			{
				string text = "mark_" + key;
				if (m_AliveKeys.Add(text))
				{
					m_Targets.Add(new TraceEdgeTarget
					{
						Key = text,
						SourceTrans = trans,
						IconPath = icon,
						PrefabPath = "UI/Pages/Map/BigMap/cellMapNode.prefab",
						FocusWorldPos = new Vector3(markByMapAreaInfo.posX, markByMapAreaInfo.posY, markByMapAreaInfo.posZ)
					});
				}
			}
		}
	}

	private void AddMapNodeTarget(string key, MapNodeBase node)
	{
		if (m_AliveKeys.Add(key))
		{
			MapNode mapNode = node as MapNode;
			string prefabPath = "UI/Pages/Map/BigMap/cellMapNode.prefab";
			if (mapNode != null)
			{
				prefabPath = (string.IsNullOrEmpty(mapNode.PATH_MAPNODE) ? mapNode.PATH_BIGMAPNODE : mapNode.PATH_MAPNODE);
			}
			bool flag = key.StartsWith("be_");
			m_HasBattleExploreTarget |= flag;
			m_Targets.Add(new TraceEdgeTarget
			{
				Key = key,
				MapNode = node,
				SourceTrans = node.trans,
				IconPath = node.iconPath,
				IconBg = node.iconBg,
				PrefabPath = prefabPath,
				FocusWorldPos = node.configPos,
				IsBattleExplore = flag
			});
		}
	}

	private MapNodeBase FindMapNode(int id, int type)
	{
		mapSievingType filterRealType = m_Context.GetFilterRealType((mapSievingType)type);
		if (!m_Context.NodeDic.TryGetValue(filterRealType, out var value) || value == null)
		{
			return null;
		}
		for (int i = 0; i < value.Count; i++)
		{
			MapNodeBase mapNodeBase = value.get_Item(i);
			if (mapNodeBase != null && mapNodeBase.id == id && mapNodeBase.type == type)
			{
				return mapNodeBase;
			}
		}
		return null;
	}

	private static RectTransform ResolveSourceTrans(TraceEdgeTarget target)
	{
		if (target.MapNode != null)
		{
			return target.MapNode.trans;
		}
		return target.SourceTrans;
	}

	private void SyncOverlays()
	{
		m_StaleKeys.Clear();
		foreach (KeyValuePair<string, OverlayItem> overlay in m_Overlays)
		{
			if (!m_AliveKeys.Contains(overlay.Key))
			{
				m_StaleKeys.Add(overlay.Key);
			}
		}
		for (int i = 0; i < m_StaleKeys.Count; i++)
		{
			DestroyOverlay(m_Overlays.get_Item(m_StaleKeys.get_Item(i)));
			m_Overlays.Remove(m_StaleKeys.get_Item(i));
		}
		RectTransform overlayRoot = GetOverlayRoot();
		if (overlayRoot == null)
		{
			return;
		}
		for (int j = 0; j < m_Targets.Count; j++)
		{
			TraceEdgeTarget traceEdgeTarget = m_Targets.get_Item(j);
			if (m_Overlays.TryGetValue(traceEdgeTarget.Key, out var value))
			{
				value.FocusWorldPos = traceEdgeTarget.FocusWorldPos;
				ApplyOverlayVisual(value, traceEdgeTarget);
			}
			else
			{
				OverlayItem value2 = CreateOverlay(traceEdgeTarget, overlayRoot);
				m_Overlays.set_Item(traceEdgeTarget.Key, value2);
			}
		}
	}

	private OverlayItem CreateOverlay(TraceEdgeTarget target, RectTransform root)
	{
		GameObject gameObject = PrefabManager.Instance.Instantiate("UI/Pages/Map/BigMap/MapNodeOverlayBg.prefab", EAssetOperationModule.UI, root);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.anchorMin = new Vector2(0.5f, 0.5f);
		component.anchorMax = new Vector2(0.5f, 0.5f);
		component.pivot = new Vector2(0.5f, 0.5f);
		component.localScale = Vector3.one;
		component.localEulerAngles = Vector3.zero;
		RectTransform rectTransform = component.Find("node") as RectTransform;
		rectTransform.localEulerAngles = Vector3.zero;
		rectTransform.anchoredPosition = Vector2.zero;
		rectTransform.localScale = Vector3.one;
		string address = (string.IsNullOrEmpty(target.PrefabPath) ? "UI/Pages/Map/BigMap/cellMapNode.prefab" : target.PrefabPath);
		GameObject gameObject2 = PrefabManager.Instance.Instantiate(address, EAssetOperationModule.UI, rectTransform);
		RectTransform component2 = gameObject2.GetComponent<RectTransform>();
		component2.anchorMin = new Vector2(0.5f, 0.5f);
		component2.anchorMax = new Vector2(0.5f, 0.5f);
		component2.pivot = new Vector2(0.5f, 0.5f);
		component2.localScale = Vector3.one;
		component2.localEulerAngles = Vector3.zero;
		component2.anchoredPosition = Vector2.zero;
		component2.SetUISize(100f, 100f);
		Transform transform = component2.Find("aniRoot");
		if (transform != null)
		{
			transform.localScale = Vector3.one;
		}
		component2.Find("aniRoot/IsChoose")?.gameObject.ActiveTrans(isActive: false);
		component2.Find("aniRoot/areaGuide")?.gameObject.ActiveTrans(isActive: false);
		component2.Find("aniRoot/nodeIcon/location")?.gameObject.ActiveTrans(isActive: false);
		LImage imgNode = component2.Find("aniRoot/nodeIcon")?.GetComponent<LImage>();
		LImage imgNodeBg = component2.Find("aniRoot/nodeIconBg")?.GetComponent<LImage>();
		DisableNodeButtons(component2);
		LButton component3 = gameObject.GetComponent<LButton>();
		OverlayItem overlay = new OverlayItem
		{
			Key = target.Key,
			Go = gameObject,
			Trans = component,
			NodeGo = gameObject2,
			NodeTrans = component2,
			Arrow = (component.Find("arrow") as RectTransform),
			ImgNode = imgNode,
			ImgNodeBg = imgNodeBg,
			CollectionLock = ((!(target.MapNode is MapCollectionNode)) ? null : component2.Find("aniRoot/img_collect/imgLock")?.gameObject),
			Btn = component3,
			FocusWorldPos = target.FocusWorldPos
		};
		if (component3 != null)
		{
			component3.enabled = true;
			overlay.ClickHandler = () =>
			{
				m_Context.FocusTargetPoint(overlay.FocusWorldPos);
			};
			component3.onClick.RemoveAllListeners();
			component3.onClick.AddListener(overlay.ClickHandler);
		}
		LImage component4 = gameObject.GetComponent<LImage>();
		if (component4 != null)
		{
			component4.raycastTarget = true;
		}
		ApplyOverlayVisual(overlay, target);
		gameObject.ActiveTrans(isActive: false);
		return overlay;
	}

	private static void DisableNodeButtons(Transform root)
	{
		LButton component = root.GetComponent<LButton>();
		if (component != null)
		{
			component.enabled = false;
		}
		for (int i = 0; i < root.childCount; i++)
		{
			DisableNodeButtons(root.GetChild(i));
		}
	}

	private static void ApplyOverlayVisual(OverlayItem overlay, TraceEdgeTarget target)
	{
		if (target.MapNode != null && target.MapNode.trans != null)
		{
			CopyNodeVisual(target.MapNode.trans, overlay.NodeTrans);
			overlay.NodeTrans.Find("aniRoot")?.gameObject.SetActive(value: true);
			overlay.NodeTrans.Find("aniRoot/IsChoose")?.gameObject.ActiveTrans(isActive: false);
			overlay.NodeTrans.Find("aniRoot/areaGuide")?.gameObject.ActiveTrans(isActive: false);
			overlay.NodeTrans.Find("aniRoot/nodeIcon/location")?.gameObject.ActiveTrans(isActive: false);
		}
		if (overlay.ImgNode != null && !string.IsNullOrEmpty(target.IconPath))
		{
			overlay.ImgNode.LoadSprite(target.IconPath, isAtlas: true, ELImageLoadType.ForceSync);
			overlay.ImgNode.enabled = true;
		}
		if (!string.IsNullOrEmpty(target.IconPath))
		{
			LoadSpriteByNodeName(overlay.NodeTrans, "nodeIcon", target.IconPath);
		}
		ApplyCollectionOverlayIcon(overlay, target);
		if (target.MapNode is MapCollectionItemNode)
		{
			ApplyCollectionItemOverlayIcon(overlay);
		}
		else if (!(overlay.ImgNodeBg == null))
		{
			bool flag = !string.IsNullOrEmpty(target.IconBg);
			overlay.ImgNodeBg.gameObject.ActiveTrans(flag);
			if (flag)
			{
				overlay.ImgNodeBg.LoadSprite(target.IconBg, isAtlas: true, ELImageLoadType.ForceSync);
				LoadSpriteByNodeName(overlay.NodeTrans, "nodeIconBg", target.IconBg);
			}
		}
	}

	private static void ApplyCollectionOverlayIcon(OverlayItem overlay, TraceEdgeTarget target)
	{
		if (target.MapNode is MapCollectionNode && !string.IsNullOrEmpty(target.IconBg))
		{
			LImage lImage = overlay.NodeTrans.Find("aniRoot/img_collect/imgUnlock")?.GetComponent<LImage>();
			LImage lImage2 = overlay.NodeTrans.Find("aniRoot/img_collect/imgLock")?.GetComponent<LImage>();
			lImage?.LoadSprite(target.IconBg, isAtlas: true, ELImageLoadType.ForceSync);
			lImage2?.LoadSprite(target.IconBg, isAtlas: true, ELImageLoadType.ForceSync);
			overlay.NodeTrans.Find("aniRoot/img_collect")?.gameObject.SetActive(value: true);
		}
	}

	private static void ApplyCollectionItemOverlayIcon(OverlayItem overlay)
	{
		if (overlay.ImgNodeBg != null)
		{
			overlay.ImgNodeBg.gameObject.ActiveTrans(isActive: true);
		}
		overlay.NodeTrans.Find("aniRoot/nodeIconBg/nodeIcon/location")?.gameObject.ActiveTrans(isActive: false);
	}

	private static void CopyNodeVisual(Transform srcRoot, Transform dstRoot)
	{
		Transform transform = srcRoot.Find("aniRoot");
		Transform transform2 = dstRoot.Find("aniRoot");
		if (!(transform == null) && !(transform2 == null))
		{
			CopyVisualRecursive(transform, transform2);
		}
	}

	private static void CopyVisualRecursive(Transform src, Transform dst)
	{
		LImage component = src.GetComponent<LImage>();
		LImage component2 = dst.GetComponent<LImage>();
		if (component != null && component2 != null)
		{
			component2.enabled = component.enabled;
			component2.color = component.color;
		}
		LTextMeshProUGUI component3 = src.GetComponent<LTextMeshProUGUI>();
		LTextMeshProUGUI component4 = dst.GetComponent<LTextMeshProUGUI>();
		if (component3 != null && component4 != null)
		{
			component4.text = component3.text;
			component4.color = component3.color;
			component4.enabled = component3.enabled;
		}
		dst.gameObject.SetActive(src.gameObject.activeSelf);
		for (int i = 0; i < src.childCount; i++)
		{
			Transform child = src.GetChild(i);
			Transform transform = FindDirectChild(dst, child.name);
			if (transform != null)
			{
				CopyVisualRecursive(child, transform);
			}
		}
	}

	private static Transform FindDirectChild(Transform parent, string childName)
	{
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i);
			if (child.name == childName)
			{
				return child;
			}
		}
		return null;
	}

	private static void LoadSpriteByNodeName(Transform root, string nodeName, string spritePath)
	{
		if (root.name == nodeName)
		{
			LImage component = root.GetComponent<LImage>();
			if (component != null)
			{
				component.LoadSprite(spritePath, isAtlas: true, ELImageLoadType.ForceSync);
				component.enabled = true;
			}
		}
		for (int i = 0; i < root.childCount; i++)
		{
			LoadSpriteByNodeName(root.GetChild(i), nodeName, spritePath);
		}
	}

	private void SetOverlayVisible(OverlayItem overlay, bool visible)
	{
		if (!(overlay.Go == null) && overlay.Go.activeSelf != visible)
		{
			overlay.Go.ActiveTrans(visible);
		}
	}

	private static void RefreshArrow(OverlayItem overlay, Vector2 screenPos)
	{
		Vector2 vector = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		Vector2 normalized = (screenPos - vector).normalized;
		Vector2 up = Vector2.up;
		float num = Mathf.Acos(Mathf.Clamp(Vector2.Dot(normalized, up), -1f, 1f)) * 57.29578f;
		if (up.x * normalized.y - up.y * normalized.x < 0f)
		{
			num = 0f - num;
		}
		overlay.Arrow.localEulerAngles = new Vector3(0f, 0f, num);
	}

	private bool TryClampToScreenEdge(Vector2 target, out Vector2 clamped)
	{
		float num = Screen.width;
		float num2 = Screen.height;
		Vector3 vector = new Vector3(num * 0.5f, num2 * 0.5f, 0f);
		if (target.x >= 0f && target.x <= num && target.y >= 0f && target.y <= num2)
		{
			clamped = target;
			return false;
		}
		Vector2 vector2 = new Vector2(100f, 100f);
		Vector2 vector3 = new Vector2(num - 100f, num2 - 100f);
		float num3 = target.x - vector.x;
		float num4 = target.y - vector.y;
		if (Mathf.Approximately(num3, 0f))
		{
			clamped = new Vector2(vector.x, (num4 > 0f) ? vector3.y : vector2.y);
			return true;
		}
		if (Mathf.Approximately(num4, 0f))
		{
			clamped = new Vector2((num3 > 0f) ? vector3.x : vector2.x, vector.y);
			return true;
		}
		float num5 = num4 / num3;
		clamped = target;
		if (clamped.y > vector3.y)
		{
			clamped.y = vector3.y;
			clamped.x = vector.x + (clamped.y - vector.y) / num5;
		}
		else if (clamped.y < vector2.y)
		{
			clamped.y = vector2.y;
			clamped.x = vector.x + (clamped.y - vector.y) / num5;
		}
		if (clamped.x > vector3.x)
		{
			clamped.x = vector3.x;
			clamped.y = vector.y + (clamped.x - vector.x) * num5;
		}
		else if (clamped.x < vector2.x)
		{
			clamped.x = vector2.x;
			clamped.y = vector.y + (clamped.x - vector.x) * num5;
		}
		return true;
	}

	private void DestroyOverlay(OverlayItem overlay)
	{
		if (overlay != null)
		{
			if (overlay.Btn != null && overlay.ClickHandler != null)
			{
				overlay.Btn.onClick.RemoveListener(overlay.ClickHandler);
			}
			if (overlay.NodeGo != null)
			{
				PrefabManager.Instance.Destroy(overlay.NodeGo);
			}
			if (overlay.Go != null)
			{
				PrefabManager.Instance.Destroy(overlay.Go);
			}
		}
	}
}
