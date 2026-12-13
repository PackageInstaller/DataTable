using System;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class Chapter : IChapter
{
	private WorldChapterState _0024mTb;

	[CompilerGenerated]
	private Action<int, WorldChapterState, WorldChapterState> _0024MTb;

	private IChapterEnv _0024nTb;

	private ConfigDataWayPointChapterInfo _0024NTb;

	private IChapterDataContainer _0024oTb;

	private event Action<int, WorldChapterState, WorldChapterState> _0024a
	{
		[CompilerGenerated]
		add
		{
			Action<int, WorldChapterState, WorldChapterState> action = _0024MTb;
			Action<int, WorldChapterState, WorldChapterState> action2;
			do
			{
				action2 = action;
				Action<int, WorldChapterState, WorldChapterState> value2 = (Action<int, WorldChapterState, WorldChapterState>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024MTb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, WorldChapterState, WorldChapterState> action = _0024MTb;
			Action<int, WorldChapterState, WorldChapterState> action2;
			do
			{
				action2 = action;
				Action<int, WorldChapterState, WorldChapterState> value2 = (Action<int, WorldChapterState, WorldChapterState>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024MTb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public Chapter(int _1, IChapterDataContainer _1, IChapterEnv _1)
	{
		_0024NTb = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(_1);
		_0024oTb = _1;
		_0024nTb = _1;
	}

	public void _0024gME()
	{
		WorldChapterState worldChapterState = _0024fME();
		if (worldChapterState != _0024mTb)
		{
			if (_0024MTb != null)
			{
				_0024MTb(_0024NTb.ID, _0024mTb, worldChapterState);
			}
			_0024mTb = worldChapterState;
			if (_0024mTb >= WorldChapterState.Unlock)
			{
				_0024oTb._0024zAE(_0024NTb.ID);
			}
			if (_0024mTb >= WorldChapterState.Completed)
			{
				_0024oTb._0024YAE(_0024NTb.ID);
			}
		}
	}

	public void _0024EME()
	{
		_0024mTb = _0024fME();
		if (_0024mTb >= WorldChapterState.Completed)
		{
			_0024oTb._0024YAE(_0024NTb.ID);
		}
	}

	public WorldChapterState _0024fME()
	{
		WorldChapterState worldChapterState = WorldChapterState.Completed;
		if (_0024NTb.PreChapter != null)
		{
			worldChapterState = _0024nTb._0024gWD(_0024NTb.PreChapter.ID)._0024fME();
		}
		if (worldChapterState == WorldChapterState.Completed)
		{
			if (_0024nTb._0024hqe(_0024NTb.CompleteCondition, out var ) && _0024nTb._0024hqe(_0024NTb.OpenCondition, out ))
			{
				return WorldChapterState.Completed;
			}
			if (_0024nTb._0024hqe(_0024NTb.OpenCondition, out ))
			{
				return WorldChapterState.Unlock;
			}
			if (_0024oTb._0024yAE(_0024NTb.ID))
			{
				return WorldChapterState.OnceCompleted;
			}
			if (_0024oTb._0024uKE(_0024NTb.ID))
			{
				return WorldChapterState.OnceUnlocked;
			}
			return WorldChapterState.Locked;
		}
		if (_0024oTb._0024yAE(_0024NTb.ID))
		{
			return WorldChapterState.OnceCompleted;
		}
		if (_0024oTb._0024uKE(_0024NTb.ID))
		{
			return WorldChapterState.OnceUnlocked;
		}
		return WorldChapterState.Locked;
	}

	public void _0024FME()
	{
		_0024oTb._0024abE(_0024NTb.ID);
	}

	public void _0024GME(Action<int, WorldChapterState, WorldChapterState> _1)
	{
		_0024a += _1;
	}

	public void _0024hME(Action<int, WorldChapterState, WorldChapterState> _1)
	{
		_0024a -= _1;
	}
}
