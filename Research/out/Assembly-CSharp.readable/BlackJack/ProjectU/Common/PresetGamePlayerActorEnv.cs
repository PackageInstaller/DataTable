using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common;

public class PresetGamePlayerActorEnv : IGamePlayerActorEnv
{
	private static readonly string _0024Fab = "PresetGamePlayerActorEnv";

	public void _0024GOd(IGameEventPipeListener p1)
	{
	}

	public void _0024hOd(IGameEventPipeListener p1)
	{
	}

	public void _0024HOd(GameEvent p1)
	{
	}

	public int _0024iOd()
	{
		return ConfigDataPlayerLevelInfo.GetPlayerLevelMax();
	}

	public long _0024IOd(int p1, CharStatisticalDataType p2)
	{
		return 0L;
	}

	public long _0024jOd(int p1, CharStatisticalDataType p2, int p3)
	{
		return 0L;
	}

	public long _0024JOd(StatisticalDataType p1)
	{
		return 0L;
	}

	public long _0024kOd(StatisticalDataType p1, int p2)
	{
		return 0L;
	}

	public void _0024KOd(StatisticalDataType p1, long p2)
	{
	}

	public void _0024lOd(StatisticalDataType p1, int p2, long p3)
	{
	}

	public void _0024LOd(int p1, CharStatisticalDataType p2, long p3)
	{
	}

	public void _0024mOd(int p1, CharStatisticalDataType p2, int p3, long p4)
	{
	}

	public void _0024MOd(int p1)
	{
	}

	public List<int> _0024jsb(int p1)
	{
		return new List<int>(0);
	}

	public bool _0024Jsb(int p1)
	{
		return false;
	}

	public void _0024nOd(Action<int> p1)
	{
	}

	public IOperateLog _0024NOd()
	{
		return null;
	}

	public string _0024oOd()
	{
		return string.Empty;
	}

	public bool _0024OOd(int p1, int p2)
	{
		return false;
	}

	public void _0024pOd(string p1, params object[] p2)
	{
		DebugUtility._0024VDb("{0}:{1}", _0024Fab, string.Format(p1, p2));
	}

	public void _0024POd(string p1, params object[] p2)
	{
		DebugUtility._0024wDb("{0}:{1}", _0024Fab, string.Format(p1, p2));
	}

	public void _0024qOd(string p1, params object[] p2)
	{
		DebugUtility._0024WDb("{0}:{1}", _0024Fab, string.Format(p1, p2));
	}
}
