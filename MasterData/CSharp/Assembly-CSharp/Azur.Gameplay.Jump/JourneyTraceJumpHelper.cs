using System.Collections.Generic;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.Jump;

public static class JourneyTraceJumpHelper
{
	private const string PageBigMapName = "pageBigMap";

	public static bool TryOpenBigMapFromJourneyTrace(TDJourneyTaskTarget targetTpl)
	{
		if (targetTpl == null || !IsPageBigMapJump(targetTpl.jumpId))
		{
			return false;
		}
		if (AzurWorld.JourneyMgr == null || !AzurWorld.JourneyMgr.TryGetTraceInfo(targetTpl.id, out var traceInfo) || traceInfo == null || !traceInfo.canTrace)
		{
			return false;
		}
		int num = ResolveJourneyTraceAreaId(traceInfo);
		if (num <= 0)
		{
			return false;
		}
		PageBigMapOptions pageBigMapOptions = ClassManager.Get<PageBigMapOptions>();
		pageBigMapOptions.areaId = num;
		pageBigMapOptions.targetParam = new List<int[]> { new int[2] { 43, traceInfo.journeyTaskId } };
		UIManager.Open("pageBigMap", pageBigMapOptions);
		return true;
	}

	private static bool IsPageBigMapJump(int jumpId)
	{
		TDCommonJump data = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(jumpId);
		if (data.id != 0 && data.type == 1)
		{
			return data.page == "pageBigMap";
		}
		return false;
	}

	private static int ResolveJourneyTraceAreaId(JourneyTraceInfo traceInfo)
	{
		if (traceInfo.sceneId <= 0)
		{
			return 0;
		}
		int num = 0;
		if (traceInfo.targetType == EJourneyTraceTargetType.WorldPosition && traceInfo.traceParam != null && traceInfo.traceParam.Count >= 2)
		{
			num = AzurWorld.WorldMapMgr.GetItemAreaId(traceInfo.sceneId, traceInfo.traceParam.get_Item(1));
		}
		if (num <= 0 && traceInfo.position != Vector3.zero)
		{
			num = TDWorldAreaTable.CalculateBelongAreaIgnoreMultiPlayerCity(traceInfo.sceneId, traceInfo.position);
		}
		if (num <= 0)
		{
			num = TDWorldAreaTable.GetCurSceneAreaListFirstId(traceInfo.sceneId);
		}
		return num;
	}
}
