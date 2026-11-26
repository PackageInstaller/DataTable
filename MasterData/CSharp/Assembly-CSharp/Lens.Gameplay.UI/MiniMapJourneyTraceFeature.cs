using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Journey;
using Azur.Gameplay.MapManager;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

internal sealed class MiniMapJourneyTraceFeature
{
	private const float JourneyIconSize = 60f;

	private readonly MiniMapFeatureContext _context;

	private ModuleMainMiniMap.MapMarkAndTaskData _overlayNode;

	private int _overlayEffectUid;

	public MiniMapJourneyTraceFeature(MiniMapFeatureContext context)
	{
		_context = context;
	}

	public void BindEvents()
	{
		AzurWorld.JourneyMgr?.RegisterEvent(EJourneyEvent.UpdateJourneyTraceTask, OnJourneyTraceTaskChanged);
	}

	public void UnbindEvents()
	{
		AzurWorld.JourneyMgr?.UnregisterEvent(EJourneyEvent.UpdateJourneyTraceTask, OnJourneyTraceTaskChanged);
	}

	public void Dispose(bool isRelease = false)
	{
		DestroyJourneyTraceMapNodeList(isRelease);
	}

	public void InitJourneyTraceMarkNode()
	{
		DestroyJourneyTraceMapNodeList();
		if (_context.MapData != null && AzurWorld.JourneyMgr != null && AzurWorld.JourneyMgr.TryGetCurrentTraceInfo(out var traceInfo) && traceInfo != null && traceInfo.canTrace && CanShowJourneyTraceNodeOnMap(traceInfo, _context.MapData.sceneId) && AzurWorld.MapMgr.CreateMapNode(mapSievingType.journey) is MapJourneyNode mapJourneyNode)
		{
			mapJourneyNode.InitTraceInfo(traceInfo);
			List<MapNodeBase> journeyTraceNodes = _context.JourneyTraceNodes;
			MapBuilderData mapData = _context.MapData;
			journeyTraceNodes.Add(mapJourneyNode);
			Transform transform = (AzurWorld.MapMgr.CheckIsNoMaskNode(mapSievingType.journey) ? _context.NoMaskNode : _context.EntityNode);
			mapJourneyNode.Generate(transform, bIsMiniMap: true);
			_context.InsertMapNodeAtDisplayOrder(transform, mapJourneyNode.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(mapJourneyNode));
			mapJourneyNode.RefreshLockState();
			mapJourneyNode.RefreshState(mapData);
			mapJourneyNode.SetSize(new Vector2(60f, 60f));
			float num = 1f / mapData.imgScale;
			mapJourneyNode.trans.SetScale(num, num, num);
			mapJourneyNode.HideBtn();
			_overlayNode = CreateJourneyOverlay(mapJourneyNode, traceInfo, mapData);
			_context.SetAllImageMat();
		}
	}

	public void Update(Vector3 playerUIPos, Vector3 playerPos)
	{
		if (_context.MapData != null && !(_overlayNode?.Obj == null) && !(_overlayNode.Trans == null))
		{
			MiniMapEdgeGuideFeature.Refresh(entityPos: new Vector3(_overlayNode.PosX, _overlayNode.PosY, _overlayNode.PosZ), context: _context, node: _overlayNode, localPos: _overlayNode.l2wPos, playerPos: playerPos, playerUIPos: playerUIPos, enableEdgeGuide: true, hideWhenInside: false);
		}
	}

	public void RefreshJourneyTraceNodeListPos()
	{
		if (_context.MapData == null)
		{
			return;
		}
		MapBuilderData mapData = _context.MapData;
		foreach (MapNodeBase journeyTraceNode in _context.JourneyTraceNodes)
		{
			journeyTraceNode.RefreshState(mapData);
			if (_overlayNode != null && journeyTraceNode is MapJourneyNode journeyNode)
			{
				SyncOverlayPosition(journeyNode, mapData);
			}
		}
	}

	private void OnJourneyTraceTaskChanged(EJourneyEvent evt, VarList args)
	{
		if (_context.MapData != null)
		{
			InitJourneyTraceMarkNode();
		}
	}

	private ModuleMainMiniMap.MapMarkAndTaskData CreateJourneyOverlay(MapJourneyNode journeyNode, JourneyTraceInfo traceInfo, MapBuilderData mapData)
	{
		journeyNode.ClearTraceEffectForRadarOverlay();
		journeyNode.GetTraceMiniMapUiRefs(out var imgNodeOut, out var locationOut, out var transOut);
		ModuleMainMiniMap.MapMarkAndTaskData overlay = new ModuleMainMiniMap.MapMarkAndTaskData
		{
			TraceMapNodeRef = journeyNode,
			Obj = journeyNode.go,
			Trans = transOut,
			IsShow = true,
			ImgNode = imgNodeOut,
			ActiveNode = true
		};
		if (locationOut != null)
		{
			overlay.Location = locationOut;
			overlay.LocationTrans = locationOut.GetComponent<RectTransform>();
		}
		else
		{
			GameObject gameObject = new GameObject("journeyTraceHeightLoc");
			gameObject.transform.SetParent(overlay.Trans, worldPositionStays: false);
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			Vector2 anchorMin = (rectTransform.anchorMax = new Vector2(0.5f, 0.5f));
			rectTransform.anchorMin = anchorMin;
			rectTransform.sizeDelta = Vector2.zero;
			gameObject.SetActive(value: false);
			overlay.Location = gameObject;
			overlay.LocationTrans = rectTransform;
		}
		SyncOverlayPosition(journeyNode, mapData, overlay);
		overlay.Trans.SetUISize(60f, 60f);
		overlay.HalfIconSize = 30f;
		GameObject gameObject2 = PrefabManager.Instance.Instantiate("UI/Pages/Map/BigMap/pre_ui_guide.prefab", EAssetOperationModule.UI);
		gameObject2.transform.Reset(overlay.Trans);
		gameObject2.transform.localPosition = Vector3.zero;
		gameObject2.transform.localScale = new Vector3(90f, 90f, 1f);
		overlay.EffectControlNode = gameObject2.GetComponent<UIEffectControl>();
		overlay.EffectTimer = "journeyTraceEffect_" + _overlayEffectUid++;
		_context.Timer.AddTimer(overlay.EffectTimer, (float _) =>
		{
			overlay.EffectControlNode?.Play();
		}, 1.1f);
		_context.Timer.PauseTimer(overlay.EffectTimer);
		overlay.Resume = false;
		return overlay;
	}

	private void SyncOverlayPosition(MapJourneyNode journeyNode, MapBuilderData mapData, ModuleMainMiniMap.MapMarkAndTaskData overlay = null)
	{
		if (overlay == null)
		{
			overlay = _overlayNode;
		}
		if (overlay != null && journeyNode != null && mapData != null)
		{
			Vector3 configPos = journeyNode.configPos;
			overlay.PosX = configPos.x;
			overlay.PosY = configPos.y;
			overlay.PosZ = configPos.z;
			overlay.l2wPos = mapData.WorldToLocal(configPos);
		}
	}

	private static bool CanShowJourneyTraceNodeOnMap(JourneyTraceInfo traceInfo, int mapSceneId)
	{
		if (traceInfo == null || traceInfo.sceneId != mapSceneId)
		{
			return false;
		}
		return traceInfo.targetType switch
		{
			EJourneyTraceTargetType.WorldPosition => true, 
			EJourneyTraceTargetType.HomeManufacture => traceInfo.position != Vector3.zero, 
			_ => false, 
		};
	}

	private void DestroyJourneyOverlay()
	{
		if (_overlayNode != null)
		{
			if (_overlayNode.EffectTimer != null && _context.Timer.FindTimer(_overlayNode.EffectTimer))
			{
				_context.Timer.RemoveTimer(_overlayNode.EffectTimer);
			}
			if (_overlayNode.EffectControlNode != null && _overlayNode.EffectControlNode.gameObject != null)
			{
				Object.Destroy(_overlayNode.EffectControlNode.gameObject);
			}
			_overlayNode = null;
		}
	}

	private void DestroyJourneyTraceMapNodeList(bool isRelease = false)
	{
		DestroyJourneyOverlay();
		List<MapNodeBase> journeyTraceNodes = _context.JourneyTraceNodes;
		foreach (MapNodeBase item in journeyTraceNodes)
		{
			_context.RemoveDisplayOrder(item.trans);
			if (isRelease)
			{
				item.OnDestroy();
			}
			ClassManager.Free(item);
		}
		journeyTraceNodes.Clear();
	}
}
