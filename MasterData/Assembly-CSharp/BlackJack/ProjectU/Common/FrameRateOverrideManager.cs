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

	private static readonly Dictionary<int, OverrideInfo> _0024bwA = new Dictionary<int, OverrideInfo>();

	private static int _0024BwA;

	private static int _0024cwA;

	private static int _0024CwA = 1;

	private static bool _0024dwA;

	public static void _0024JOb(int _1, int _1)
	{
		_0024mOb();
		_0024BwA = _1;
		_0024cwA = _1;
		_0024nOb();
	}

	public static void _0024kOb(int _1)
	{
		_0024mOb();
		_0024BwA = _1;
		_0024nOb();
	}

	public static void _0024KOb(int _1)
	{
		_0024mOb();
		_0024cwA = _1;
		_0024nOb();
	}

	public static int _0024lOb(int _1, int _1, int _1 = 0)
	{
		if (!_0024MOb(_1, _1))
		{
			return -1;
		}
		_0024mOb();
		int num = _0024CwA++;
		_0024bwA.Add(num, new OverrideInfo
		{
			m_targetFrameRate = _1,
			m_vSyncCount = _1,
			m_priority = _1
		});
		_0024nOb();
		return num;
	}

	public static void _0024LOb(int _1)
	{
		if (_1 != -1 && _0024bwA.Remove(_1))
		{
			_0024nOb();
		}
	}

	private static void _0024mOb()
	{
		if (!_0024dwA)
		{
			_0024BwA = Application.targetFrameRate;
			_0024cwA = QualitySettings.vSyncCount;
			_0024dwA = true;
		}
	}

	private static bool _0024MOb(int _1, int _1)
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

	private static void _0024nOb()
	{
		OverrideInfo overrideInfo = null;
		int num = -1;
		foreach (KeyValuePair<int, OverrideInfo> item in _0024bwA)
		{
			OverrideInfo value = item.Value;
			if (overrideInfo == null || _0024NOb(value, item.Key, overrideInfo, num))
			{
				overrideInfo = value;
				num = item.Key;
			}
		}
		int num2 = overrideInfo?.m_targetFrameRate ?? _0024BwA;
		int num3 = overrideInfo?.m_vSyncCount ?? _0024cwA;
		if (QualitySettings.vSyncCount != num3)
		{
			QualitySettings.vSyncCount = num3;
		}
		if (Application.targetFrameRate != num2)
		{
			Application.targetFrameRate = num2;
		}
	}

	private static bool _0024NOb(OverrideInfo _1, int _1, OverrideInfo _1, int _1)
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
