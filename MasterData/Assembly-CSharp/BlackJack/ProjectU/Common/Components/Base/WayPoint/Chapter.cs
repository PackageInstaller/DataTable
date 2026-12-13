using System;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class Chapter : IChapter
{
	private WorldChapterState _0024pQb;

	[CompilerGenerated]
	private Action<int, WorldChapterState, WorldChapterState> _0024PQb;

	private IChapterEnv _0024qQb;

	private ConfigDataWayPointChapterInfo _0024QQb;

	private IChapterDataContainer _0024rQb;

	private event Action<int, WorldChapterState, WorldChapterState> _0024a
	{
		[CompilerGenerated]
		add
		{
			Action<int, WorldChapterState, WorldChapterState> action = _0024PQb;
			Action<int, WorldChapterState, WorldChapterState> action2;
			do
			{
				action2 = action;
				Action<int, WorldChapterState, WorldChapterState> value2 = (Action<int, WorldChapterState, WorldChapterState>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024PQb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, WorldChapterState, WorldChapterState> action = _0024PQb;
			Action<int, WorldChapterState, WorldChapterState> action2;
			do
			{
				action2 = action;
				Action<int, WorldChapterState, WorldChapterState> value2 = (Action<int, WorldChapterState, WorldChapterState>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024PQb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public Chapter(int _1, IChapterDataContainer _1, IChapterEnv _1)
	{
		_0024QQb = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(_1);
		_0024rQb = _1;
		_0024qQb = _1;
	}

	public void _0024PfE()
	{
		WorldChapterState worldChapterState = _0024OfE();
		if (worldChapterState != _0024pQb)
		{
			if (_0024PQb != null)
			{
				_0024PQb(_0024QQb.ID, _0024pQb, worldChapterState);
			}
			_0024pQb = worldChapterState;
			if (_0024pQb >= WorldChapterState.Unlock)
			{
				_0024rQb._0024fUe(_0024QQb.ID);
			}
			if (_0024pQb >= WorldChapterState.Completed)
			{
				_0024rQb._0024EUe(_0024QQb.ID);
			}
		}
	}

	public void _0024ofE()
	{
		_0024pQb = _0024OfE();
		if (_0024pQb >= WorldChapterState.Completed)
		{
			_0024rQb._0024EUe(_0024QQb.ID);
		}
	}

	public WorldChapterState _0024OfE()
	{
		WorldChapterState worldChapterState = WorldChapterState.Completed;
		if (_0024QQb.PreChapter != null)
		{
			worldChapterState = _0024qQb._0024OrD(_0024QQb.PreChapter.ID)._0024OfE();
		}
		if (worldChapterState == WorldChapterState.Completed)
		{
			if (_0024qQb._0024nJe(_0024QQb.CompleteCondition, out var ) && _0024qQb._0024nJe(_0024QQb.OpenCondition, out ))
			{
				return WorldChapterState.Completed;
			}
			if (_0024qQb._0024nJe(_0024QQb.OpenCondition, out ))
			{
				return WorldChapterState.Unlock;
			}
			if (_0024rQb._0024eUe(_0024QQb.ID))
			{
				return WorldChapterState.OnceCompleted;
			}
			if (_0024rQb._0024DDE(_0024QQb.ID))
			{
				return WorldChapterState.OnceUnlocked;
			}
			return WorldChapterState.Locked;
		}
		if (_0024rQb._0024eUe(_0024QQb.ID))
		{
			return WorldChapterState.OnceCompleted;
		}
		if (_0024rQb._0024DDE(_0024QQb.ID))
		{
			return WorldChapterState.OnceUnlocked;
		}
		return WorldChapterState.Locked;
	}

	public void _0024pfE()
	{
		_0024rQb._0024gUe(_0024QQb.ID);
	}

	public void _0024qfE(Action<int, WorldChapterState, WorldChapterState> _1)
	{
		_0024a += _1;
	}

	public void _0024QfE(Action<int, WorldChapterState, WorldChapterState> _1)
	{
		_0024a -= _1;
	}
}
