using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Journey;
using Azur.Gameplay.MapManager;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

internal sealed class BigMapJourneyTraceFeature
{
	private readonly PageBigMap.BigMapFeatureContext m_Context;

	public BigMapJourneyTraceFeature(PageBigMap.BigMapFeatureContext context)
	{
		m_Context = context;
	}

	public void BindEvents()
	{
		AzurWorld.JourneyMgr?.RegisterEvent(EJourneyEvent.UpdateJourneyTraceTask, OnJourneyTraceTaskChanged);
	}

	public void UnbindEvents()
	{
		AzurWorld.JourneyMgr?.UnregisterEvent(EJourneyEvent.UpdateJourneyTraceTask, OnJourneyTraceTaskChanged);
	}

	public void AddNodesFromCurrentTraceInfo()
	{
		AddJourneyNodeDataFromCurrentTraceInfo();
	}

	private void OnJourneyTraceTaskChanged(EJourneyEvent evt, VarList args)
	{
		if (m_Context.MapData != null && m_Context.InitAllFinished)
		{
			RefreshJourneyTraceMapNode();
		}
	}

	private void RefreshJourneyTraceMapNode()
	{
		m_Context.ClearNode(mapSievingType.journey);
		AddJourneyNodeDataFromCurrentTraceInfo();
		if (!m_Context.NodeDic.TryGetValue(mapSievingType.journey, out var value) || value == null)
		{
			return;
		}
		foreach (MapNodeBase item in value)
		{
			m_Context.GenerateMapNode(item);
		}
		m_Context.RefreshAllMapNodeState();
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

	private void AddJourneyNodeDataFromCurrentTraceInfo()
	{
		if (m_Context.MapData != null && AzurWorld.JourneyMgr != null && AzurWorld.JourneyMgr.TryGetCurrentTraceInfo(out var traceInfo) && traceInfo != null && traceInfo.canTrace && CanShowJourneyTraceNodeOnMap(traceInfo, m_Context.MapData.sceneId))
		{
			if (!m_Context.NodeDic.ContainsKey(mapSievingType.journey))
			{
				m_Context.NodeDic.set_Item(mapSievingType.journey, new List<MapNodeBase>());
			}
			if (AzurWorld.MapMgr.CreateMapNode(mapSievingType.journey) is MapJourneyNode mapJourneyNode)
			{
				mapJourneyNode.InitTraceInfo(traceInfo);
				m_Context.NodeDic.get_Item(mapSievingType.journey).Add(mapJourneyNode);
			}
		}
	}
}
