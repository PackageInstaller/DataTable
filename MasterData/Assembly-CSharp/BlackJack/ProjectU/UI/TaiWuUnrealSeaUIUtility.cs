using System.Diagnostics;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class TaiWuUnrealSeaUIUtility
{
	public static Transform FindChildByPath(Transform _1, string _1)
	{
		if (_1 == null || string.IsNullOrEmpty(_1))
		{
			return null;
		}
		return _1.Find(_1);
	}

	public static RectTransform FindRectTransform(Transform _1, string _1)
	{
		Transform transform = FindChildByPath(_1, _1);
		if (!(transform != null))
		{
			return null;
		}
		return transform as RectTransform;
	}

	public static void SetState(CommonUIStateController _1, string _1, bool _1 = false)
	{
		if (!(_1 == null) && !string.IsNullOrEmpty(_1) && _1.GetUIStateDescByName(_1) != null)
		{
			_1.SetToUIStateExtra(_1, _1);
		}
	}

	public static bool TryGetProgressNoticeTargetMapName(TaiWuUnrealSeaViewData _1, int _1, out string _1)
	{
		_1 = string.Empty;
		if (_1 == null || _1 <= 0)
		{
			return false;
		}
		if (FindFirstPlayableBattleNode(_1, _1) != null)
		{
			return false;
		}
		TaiWuUnrealSeaNodeViewData taiWuUnrealSeaNodeViewData = FindFirstPlayableBattleNode(_1, 0);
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
		_1 = configDataTaiWuLinkageMapClientInfo.Name;
		if (string.IsNullOrEmpty(_1))
		{
			DebugLogError("[TaiWuUnrealSea] missing TaiWuLinkageMapClientInfo.Name for notice, mapId:" + taiWuUnrealSeaNodeViewData.MapId);
			return false;
		}
		return true;
	}

	private static TaiWuUnrealSeaNodeViewData FindFirstPlayableBattleNode(TaiWuUnrealSeaViewData _1, int _1)
	{
		if (_1 == null)
		{
			return null;
		}
		for (int i = 0; i < _1.Nodes.Count; i++)
		{
			TaiWuUnrealSeaNodeViewData taiWuUnrealSeaNodeViewData = _1.Nodes.get_Item(i);
			if (taiWuUnrealSeaNodeViewData != null && taiWuUnrealSeaNodeViewData.IsBattle && (_1 <= 0 || taiWuUnrealSeaNodeViewData.MapId == _1) && taiWuUnrealSeaNodeViewData.IsOpen && !taiWuUnrealSeaNodeViewData.IsComplete)
			{
				return taiWuUnrealSeaNodeViewData;
			}
		}
		return null;
	}

	[Conditional("UNITY_EDITOR")]
	public static void DebugLog(string _1)
	{
		UnityEngine.Debug.Log(_1);
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void DebugLogWarning(string _1)
	{
		UnityEngine.Debug.LogWarning(_1);
	}

	public static void DebugLogError(string _1)
	{
		UnityEngine.Debug.LogError(_1);
	}

	public static Vector3 GetRectWorldCenter(RectTransform _1)
	{
		if (_1 == null)
		{
			return Vector3.zero;
		}
		return _1.TransformPoint(_1.rect.center);
	}
}
