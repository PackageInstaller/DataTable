using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public static class FrameRateOverrideManager
{
	private class OverrideInfo
	{
		public int m_targetFrameRate;

		public int m_vSyncCount;

		public int m_priority;
	}

	public const int InvalidHandle = -1;

	private static readonly Dictionary<int, OverrideInfo> _0024PyA = new Dictionary<int, OverrideInfo>();

	private static int _0024qyA;

	private static int _0024QyA;

	private static int _0024ryA = 1;

	private static bool _0024RyA;

	public static void _0024Upb(int p1, int p2)
	{
		_0024xpb();
		_0024qyA = p1;
		_0024QyA = p2;
		_0024ypb();
	}

	public static void _0024vpb(int p1)
	{
		_0024xpb();
		_0024qyA = p1;
		_0024ypb();
	}

	public static void _0024Vpb(int p1)
	{
		_0024xpb();
		_0024QyA = p1;
		_0024ypb();
	}

	public static int _0024wpb(int p1, int p2, int p3 = 0)
	{
		if (!_0024Xpb(p1, p2))
		{
			return -1;
		}
		_0024xpb();
		int num = _0024ryA++;
		_0024PyA.Add(num, new OverrideInfo
		{
			m_targetFrameRate = p1,
			m_vSyncCount = p2,
			m_priority = p3
		});
		_0024ypb();
		return num;
	}

	public static void _0024Wpb(int p1)
	{
		if (p1 != -1 && _0024PyA.Remove(p1))
		{
			_0024ypb();
		}
	}

	private static void _0024xpb()
	{
		if (!_0024RyA)
		{
			_0024qyA = Application.targetFrameRate;
			_0024QyA = QualitySettings.vSyncCount;
			_0024RyA = true;
		}
	}

	private static bool _0024Xpb(int p1, int p2)
	{
		if (p1 == 0 || p1 < -1)
		{
			Debug.LogErrorFormat("FrameRateOverrideManager invalid targetFrameRate: {0}", p1);
			return false;
		}
		if (p2 < 0 || p2 > 4)
		{
			Debug.LogErrorFormat("FrameRateOverrideManager invalid vSyncCount: {0}", p2);
			return false;
		}
		return true;
	}

	private static void _0024ypb()
	{
		OverrideInfo overrideInfo = null;
		int p = -1;
		foreach (KeyValuePair<int, OverrideInfo> item in _0024PyA)
		{
			OverrideInfo value = item.Value;
			if (overrideInfo == null || _0024Ypb(value, item.Key, overrideInfo, p))
			{
				overrideInfo = value;
				p = item.Key;
			}
		}
		int num = overrideInfo?.m_targetFrameRate ?? _0024qyA;
		int num2 = overrideInfo?.m_vSyncCount ?? _0024QyA;
		if (QualitySettings.vSyncCount != num2)
		{
			QualitySettings.vSyncCount = num2;
		}
		if (Application.targetFrameRate != num)
		{
			Application.targetFrameRate = num;
		}
	}

	private static bool _0024Ypb(OverrideInfo p1, int p2, OverrideInfo p3, int p4)
	{
		if (p1.m_priority != p3.m_priority)
		{
			return p1.m_priority > p3.m_priority;
		}
		int num = ((p1.m_targetFrameRate < 0) ? int.MaxValue : p1.m_targetFrameRate);
		int num2 = ((p3.m_targetFrameRate < 0) ? int.MaxValue : p3.m_targetFrameRate);
		if (num != num2)
		{
			return num < num2;
		}
		return p2 > p4;
	}
}
