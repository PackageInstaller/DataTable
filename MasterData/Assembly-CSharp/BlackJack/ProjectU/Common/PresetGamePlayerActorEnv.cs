using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common;

public class PresetGamePlayerActorEnv : IGamePlayerActorEnv
{
	private static readonly string _0024rXA = "PresetGamePlayerActorEnv";

	public void _0024Bjd(IGameEventPipeListener _1)
	{
	}

	public void _0024cjd(IGameEventPipeListener _1)
	{
	}

	public void _0024Cjd(GameEvent _1)
	{
	}

	public int _0024djd()
	{
		return ConfigDataPlayerLevelInfo.GetPlayerLevelMax();
	}

	public long _0024Djd(int _1, CharStatisticalDataType _1)
	{
		return 0L;
	}

	public long _0024ejd(int _1, CharStatisticalDataType _1, int _1)
	{
		return 0L;
	}

	public long _0024Ejd(StatisticalDataType _1)
	{
		return 0L;
	}

	public long _0024fjd(StatisticalDataType _1, int _1)
	{
		return 0L;
	}

	public void _0024Fjd(StatisticalDataType _1, long _1)
	{
	}

	public void _0024gjd(StatisticalDataType _1, int _1, long _1)
	{
	}

	public void _0024Gjd(int _1, CharStatisticalDataType _1, long _1)
	{
	}

	public void _0024hjd(int _1, CharStatisticalDataType _1, int _1, long _1)
	{
	}

	public void _0024Hjd(int _1)
	{
	}

	public List<int> _0024Yrb(int _1)
	{
		return new List<int>(0);
	}

	public bool _0024zrb(int _1)
	{
		return false;
	}

	public void _0024ijd(Action<int> _1)
	{
	}

	public IOperateLog _0024Ijd()
	{
		return null;
	}

	public string _0024jjd()
	{
		return string.Empty;
	}

	public bool _0024Jjd(int _1, int _1)
	{
		return false;
	}

	public void _0024kjd(string _1, params object[] _1)
	{
		DebugUtility._0024Odb("{0}:{1}", _0024rXA, string.Format(_1, _1));
	}

	public void _0024Kjd(string _1, params object[] _1)
	{
		DebugUtility._0024pdb("{0}:{1}", _0024rXA, string.Format(_1, _1));
	}

	public void _0024ljd(string _1, params object[] _1)
	{
		DebugUtility._0024Pdb("{0}:{1}", _0024rXA, string.Format(_1, _1));
	}
}
