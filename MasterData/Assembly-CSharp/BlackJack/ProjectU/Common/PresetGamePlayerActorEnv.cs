using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common;

public class PresetGamePlayerActorEnv : IGamePlayerActorEnv
{
	private static readonly string _0024iZA = "PresetGamePlayerActorEnv";

	public void _0024ENd(IGameEventPipeListener _1)
	{
	}

	public void _0024fNd(IGameEventPipeListener _1)
	{
	}

	public void _0024FNd(GameEvent _1)
	{
	}

	public int _0024gNd()
	{
		return ConfigDataPlayerLevelInfo.GetPlayerLevelMax();
	}

	public long _0024GNd(int _1, CharStatisticalDataType _1)
	{
		return 0L;
	}

	public long _0024hNd(int _1, CharStatisticalDataType _1, int _1)
	{
		return 0L;
	}

	public long _0024HNd(StatisticalDataType _1)
	{
		return 0L;
	}

	public long _0024iNd(StatisticalDataType _1, int _1)
	{
		return 0L;
	}

	public void _0024INd(StatisticalDataType _1, long _1)
	{
	}

	public void _0024jNd(StatisticalDataType _1, int _1, long _1)
	{
	}

	public void _0024JNd(int _1, CharStatisticalDataType _1, long _1)
	{
	}

	public void _0024kNd(int _1, CharStatisticalDataType _1, int _1, long _1)
	{
	}

	public void _0024KNd(int _1)
	{
	}

	public List<int> _0024BRb(int _1)
	{
		return new List<int>(0);
	}

	public bool _0024cRb(int _1)
	{
		return false;
	}

	public void _0024lNd(Action<int> _1)
	{
	}

	public IOperateLog _0024LNd()
	{
		return null;
	}

	public string _0024mNd()
	{
		return string.Empty;
	}

	public bool _0024MNd(int _1, int _1)
	{
		return false;
	}

	public void _0024nNd(string _1, params object[] _1)
	{
		DebugUtility._0024qdb("{0}:{1}", _0024iZA, string.Format(_1, _1));
	}

	public void _0024NNd(string _1, params object[] _1)
	{
		DebugUtility._0024Qdb("{0}:{1}", _0024iZA, string.Format(_1, _1));
	}

	public void _0024oNd(string _1, params object[] _1)
	{
		DebugUtility._0024rdb("{0}:{1}", _0024iZA, string.Format(_1, _1));
	}
}
