using System.Diagnostics;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class TaiWuUnrealSeaUIUtility
{
	public static Transform FindChildByPath(Transform p1, string p2)
	{
		if (p1 == null || string.IsNullOrEmpty(p2))
		{
			return null;
		}
		return p1.Find(p2);
	}

	public static RectTransform FindRectTransform(Transform p1, string p2)
	{
		Transform transform = FindChildByPath(p1, p2);
		if (!(transform != null))
		{
			return null;
		}
		return transform as RectTransform;
	}

	public static void SetState(CommonUIStateController p1, string p2, bool p3 = false)
	{
		if (!(p1 == null) && !string.IsNullOrEmpty(p2) && p1.GetUIStateDescByName(p2) != null)
		{
			p1.SetToUIStateExtra(p2, p3);
		}
	}

	public static bool TryGetProgressNoticeTargetMapName(TaiWuUnrealSeaViewData p1, int p2, out string p3)
	{
		p3 = string.Empty;
		if (p1 == null || p2 <= 0)
		{
			return false;
		}
		if (FindFirstPlayableBattleNode(p1, p2) != null)
		{
			return false;
		}
		TaiWuUnrealSeaNodeViewData taiWuUnrealSeaNodeViewData = FindFirstPlayableBattleNode(p1, 0);
		if (taiWuUnrealSeaNodeViewData == null || taiWuUnrealSeaNodeViewData.MapId <= 0)
		{
			return false;
		}
		ConfigDataTaiWuLinkageMapClientInfo configDataTaiWuLinkageMapClientInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuLinkageMapClientInfo(taiWuUnrealSeaNodeViewData.MapId);
		if (configDataTaiWuLinkageMapClientInfo == null)
		{
			DebugLogError("[TaiWuUnrealSea] missing TaiWuLinkageMapClientInfo for notice, mapId:" + taiWuUnrealSeaNodeViewData.MapId);
			return false;
		}
		p3 = configDataTaiWuLinkageMapClientInfo.Name;
		if (string.IsNullOrEmpty(p3))
		{
			DebugLogError("[TaiWuUnrealSea] missing TaiWuLinkageMapClientInfo.Name for notice, mapId:" + taiWuUnrealSeaNodeViewData.MapId);
			return false;
		}
		return true;
	}

	private static TaiWuUnrealSeaNodeViewData FindFirstPlayableBattleNode(TaiWuUnrealSeaViewData p1, int p2)
	{
		if (p1 == null)
		{
			return null;
		}
		for (int i = 0; i < p1.Nodes.Count; i++)
		{
			TaiWuUnrealSeaNodeViewData taiWuUnrealSeaNodeViewData = p1.Nodes.get_Item(i);
			if (taiWuUnrealSeaNodeViewData != null && taiWuUnrealSeaNodeViewData.IsBattle && (p2 <= 0 || taiWuUnrealSeaNodeViewData.MapId == p2) && taiWuUnrealSeaNodeViewData.IsOpen && !taiWuUnrealSeaNodeViewData.IsComplete)
			{
				return taiWuUnrealSeaNodeViewData;
			}
		}
		return null;
	}

	[Conditional("UNITY_EDITOR")]
	public static void DebugLog(string p1)
	{
		UnityEngine.Debug.Log(p1);
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void DebugLogWarning(string p1)
	{
		UnityEngine.Debug.LogWarning(p1);
	}

	public static void DebugLogError(string p1)
	{
		UnityEngine.Debug.LogError(p1);
	}

	public static Vector3 GetRectWorldCenter(RectTransform p1)
	{
		if (p1 == null)
		{
			return Vector3.zero;
		}
		return p1.TransformPoint(p1.rect.center);
	}
}
