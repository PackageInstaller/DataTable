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

	private static readonly Dictionary<int, OverrideInfo> _0024sXA = new Dictionary<int, OverrideInfo>();

	private static int _0024SXA;

	private static int _0024tXA;

	private static int _0024TXA = 1;

	private static bool _0024uXA;

	public static void _0024nOb(int _1, int _1)
	{
		_0024POb();
		_0024SXA = _1;
		_0024tXA = _1;
		_0024QOb();
	}

	public static void _0024NOb(int _1)
	{
		_0024POb();
		_0024SXA = _1;
		_0024QOb();
	}

	public static void _0024oOb(int _1)
	{
		_0024POb();
		_0024tXA = _1;
		_0024QOb();
	}

	public static int _0024OOb(int _1, int _1, int _1 = 0)
	{
		if (!_0024qOb(_1, _1))
		{
			return -1;
		}
		_0024POb();
		int num = _0024TXA++;
		_0024sXA.Add(num, new OverrideInfo
		{
			m_targetFrameRate = _1,
			m_vSyncCount = _1,
			m_priority = _1
		});
		_0024QOb();
		return num;
	}

	public static void _0024pOb(int _1)
	{
		if (_1 != -1 && _0024sXA.Remove(_1))
		{
			_0024QOb();
		}
	}

	private static void _0024POb()
	{
		if (!_0024uXA)
		{
			_0024SXA = Application.targetFrameRate;
			_0024tXA = QualitySettings.vSyncCount;
			_0024uXA = true;
		}
	}

	private static bool _0024qOb(int _1, int _1)
	{
		if (_1 == 0 || _1 < -1)
		{
			Debug.LogErrorFormat("FrameRateOverrideManager invalid targetFrameRate: {0}", _1);
			return false;
		}
		if (_1 < 0 || _1 > 4)
		{
			Debug.LogErrorFormat("FrameRateOverrideManager invalid vSyncCount: {0}", _1);
			return false;
		}
		return true;
	}

	private static void _0024QOb()
	{
		OverrideInfo overrideInfo = null;
		int num = -1;
		foreach (KeyValuePair<int, OverrideInfo> item in _0024sXA)
		{
			OverrideInfo value = item.Value;
			if (overrideInfo == null || _0024rOb(value, item.Key, overrideInfo, num))
			{
				overrideInfo = value;
				num = item.Key;
			}
		}
		int num2 = overrideInfo?.m_targetFrameRate ?? _0024SXA;
		int num3 = overrideInfo?.m_vSyncCount ?? _0024tXA;
		if (QualitySettings.vSyncCount != num3)
		{
			QualitySettings.vSyncCount = num3;
		}
		if (Application.targetFrameRate != num2)
		{
			Application.targetFrameRate = num2;
		}
	}

	private static bool _0024rOb(OverrideInfo _1, int _1, OverrideInfo _1, int _1)
	{
		if (_1.m_priority != _1.m_priority)
		{
			return _1.m_priority > _1.m_priority;
		}
		int num = ((_1.m_targetFrameRate < 0) ? int.MaxValue : _1.m_targetFrameRate);
		int num2 = ((_1.m_targetFrameRate < 0) ? int.MaxValue : _1.m_targetFrameRate);
		if (num != num2)
		{
			return num < num2;
		}
		return _1 > _1;
	}
}
