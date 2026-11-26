using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

internal sealed class MiniMapSelfMarkFeature
{
	private const float SelfMarkIconSize = 60f;

	private readonly MiniMapFeatureContext _context;

	public MiniMapSelfMarkFeature(MiniMapFeatureContext context)
	{
		_context = context;
	}

	public void BindEvents()
	{
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.setMapMark, OnEventSetMapMark);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshTracing, OnEventRefreshTracing);
	}

	public void UnbindEvents()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.setMapMark, OnEventSetMapMark);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshTracing, OnEventRefreshTracing);
	}

	public void InitSelfMarkNode()
	{
		Dictionary<int, ModuleMainMiniMap.MapMarkAndTaskData> mapMarkNodes = _context.MapMarkNodes;
		ClearSelfMarkNodes(mapMarkNodes);
		int curAreaId = _context.CurAreaId;
		if (curAreaId <= 0)
		{
			return;
		}
		MapBuilderData mapData = _context.MapData;
		if (mapData == null)
		{
			return;
		}
		Dictionary<uint, MapPointItem> markByMapAreaId = StoreManager.GetStore<MapStore>().GetMarkByMapAreaId(curAreaId);
		if (markByMapAreaId == null)
		{
			return;
		}
		MapStore store = StoreManager.GetStore<MapStore>();
		foreach (KeyValuePair<uint, MapPointItem> item in markByMapAreaId)
		{
			MapPointItem value = item.Value;
			string path = TDBaseTable<TDMapNodeTable, TDMapNode, int>.GetData((int)value.markId).icon[0];
			GameObject gameObject = PrefabManager.Instance.Instantiate("UI/Pages/Map/BigMap/cellMiniMapNode.prefab", EAssetOperationModule.UI);
			gameObject.transform.Reset(_context.NoMaskNode.transform);
			RectTransform component = gameObject.GetComponent<RectTransform>();
			component.sizeDelta = new Vector2(60f, 60f);
			float num = 1f / mapData.imgScale;
			gameObject.transform.SetScale(num, num, num);
			gameObject.transform.localPosition = Vector3.zero;
			GameObject gameObject2 = gameObject.transform.Find("aniRoot/nodeIcon").gameObject;
			LButton component2 = gameObject.GetComponent<LButton>();
			gameObject.transform.Find("aniRoot/nodeIconBg").gameObject.ActiveTrans(isActive: false);
			component2.enabled = false;
			float num2 = (_context.HalfMapMaskSize - 60f) / mapData.imgScale / mapData.scale;
			ModuleMainMiniMap.MapMarkAndTaskData markNode = new ModuleMainMiniMap.MapMarkAndTaskData();
			markNode.Obj = gameObject.transform.gameObject;
			markNode.Trans = component;
			markNode.IsShow = true;
			markNode.ImgNode = gameObject2.GetComponent<LImage>();
			markNode.Location = gameObject2.transform.Find("location").gameObject;
			markNode.LocationTrans = markNode.Location.GetComponent<RectTransform>();
			markNode.PosX = value.posX;
			markNode.PosY = value.posY;
			markNode.PosZ = value.posZ;
			markNode.l2wPos = mapData.WorldToLocal(new Vector3(value.posX, value.posY, value.posZ));
			ApplyMarkWorldPos(markNode, value, mapData);
			markNode.Guid = (int)value.guid;
			markNode.MarkId = (int)value.markId;
			markNode.ActiveNode = store.GetTracing(value.guid);
			markNode.OutDistanceSqr = num2 * num2;
			markNode.HalfIconSize = 30f;
			markNode.EffectTimer = "selfMarkTraceEffect_" + value.guid;
			GameObject gameObject3 = PrefabManager.Instance.Instantiate("UI/Pages/Map/BigMap/pre_ui_guide.prefab", EAssetOperationModule.UI);
			gameObject3.transform.Reset(markNode.Trans);
			gameObject3.transform.localPosition = Vector3.zero;
			gameObject3.transform.localScale = new Vector3(90f, 90f, 1f);
			markNode.EffectControlNode = gameObject3.GetComponent<UIEffectControl>();
			_context.Timer.AddTimer(markNode.EffectTimer, (float _) =>
			{
				markNode.EffectControlNode?.Play();
			}, 1.1f);
			_context.Timer.PauseTimer(markNode.EffectTimer);
			markNode.Resume = false;
			markNode.ImgNode.LoadSprite(path);
			mapMarkNodes.Add((int)value.guid, markNode);
			_context.InsertMapNodeAtDisplayOrder(_context.NoMaskNode.transform, markNode.Trans, 500);
		}
		_context.InvalidateNodeRotation();
	}

	private void ClearSelfMarkNodes(Dictionary<int, ModuleMainMiniMap.MapMarkAndTaskData> mapMarkNodes)
	{
		if (mapMarkNodes.Count > 0)
		{
			foreach (KeyValuePair<int, ModuleMainMiniMap.MapMarkAndTaskData> mapMarkNode in mapMarkNodes)
			{
				_context.RemoveDisplayOrder(mapMarkNode.Value.Trans);
				if (mapMarkNode.Value.EffectTimer != null && _context.Timer.FindTimer(mapMarkNode.Value.EffectTimer))
				{
					_context.Timer.RemoveTimer(mapMarkNode.Value.EffectTimer);
					mapMarkNode.Value.EffectTimer = null;
				}
				if (mapMarkNode.Value.Obj != null)
				{
					Object.Destroy(mapMarkNode.Value.Obj);
				}
			}
		}
		mapMarkNodes.Clear();
	}

	public void Update(Vector3 playerUIPos, Vector3 playerPos)
	{
		Dictionary<int, ModuleMainMiniMap.MapMarkAndTaskData> mapMarkNodes = _context.MapMarkNodes;
		if (mapMarkNodes.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, ModuleMainMiniMap.MapMarkAndTaskData> item in mapMarkNodes)
		{
			ModuleMainMiniMap.MapMarkAndTaskData value = item.Value;
			Vector3 entityPos = new Vector3(value.PosX, value.PosY, value.PosZ);
			Vector3 l2wPos = value.l2wPos;
			MiniMapEdgeGuideFeature.Refresh(_context, value, entityPos, l2wPos, playerPos, playerUIPos, value.ActiveNode, hideWhenInside: false);
		}
	}

	private void OnEventSetMapMark(EMapStoreEvent id, VarList args)
	{
		InitSelfMarkNode();
	}

	private void OnEventRefreshTracing(EMapStoreEvent id, VarList args)
	{
		Dictionary<int, ModuleMainMiniMap.MapMarkAndTaskData> mapMarkNodes = _context.MapMarkNodes;
		if (mapMarkNodes.Count == 0)
		{
			InitSelfMarkNode();
			return;
		}
		MapStore store = StoreManager.GetStore<MapStore>();
		MapBuilderData mapData = _context.MapData;
		int curAreaId = _context.CurAreaId;
		foreach (KeyValuePair<int, ModuleMainMiniMap.MapMarkAndTaskData> item in mapMarkNodes)
		{
			item.Value.ActiveNode = store.GetTracing((uint)item.Value.Guid);
			if (mapData != null)
			{
				MapPointItem markByMapAreaInfo = store.GetMarkByMapAreaInfo(curAreaId, (uint)item.Value.Guid);
				if (markByMapAreaInfo != null)
				{
					ApplyMarkWorldPos(item.Value, markByMapAreaInfo, mapData);
				}
			}
		}
	}

	private static void ApplyMarkWorldPos(ModuleMainMiniMap.MapMarkAndTaskData node, MapPointItem item, MapBuilderData mapData)
	{
		if (node != null && item != null && mapData != null)
		{
			if (!MarkMapGuidePointItem.TryGetMarkGuideEntityPos(item, out var worldPos))
			{
				worldPos = new Vector3(item.posX, item.posY, item.posZ);
			}
			node.PosX = item.posX;
			node.PosY = Mathf.RoundToInt(worldPos.y);
			node.PosZ = item.posZ;
			node.l2wPos = mapData.WorldToLocal(worldPos);
		}
	}
}
