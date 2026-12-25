using System;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class Chapter : IChapter
{
	private WorldChapterState _0024Iub;

	[CompilerGenerated]
	private Action<int, WorldChapterState, WorldChapterState> _0024jub;

	private IChapterEnv _0024Jub;

	private ConfigDataWayPointChapterInfo _0024kub;

	private IChapterDataContainer _0024Kub;

	private event Action<int, WorldChapterState, WorldChapterState> _0024a
	{
		[CompilerGenerated]
		add
		{
			Action<int, WorldChapterState, WorldChapterState> action = _0024jub;
			Action<int, WorldChapterState, WorldChapterState> action2;
			do
			{
				action2 = action;
				Action<int, WorldChapterState, WorldChapterState> value2 = (Action<int, WorldChapterState, WorldChapterState>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024jub, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, WorldChapterState, WorldChapterState> action = _0024jub;
			Action<int, WorldChapterState, WorldChapterState> action2;
			do
			{
				action2 = action;
				Action<int, WorldChapterState, WorldChapterState> value2 = (Action<int, WorldChapterState, WorldChapterState>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024jub, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public Chapter(int p1, IChapterDataContainer p2, IChapterEnv p3)
	{
		_0024kub = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(p1);
		_0024Kub = p2;
		_0024Jub = p3;
	}

	public void _0024XNE()
	{
		WorldChapterState worldChapterState = _0024WNE();
		if (worldChapterState != _0024Iub)
		{
			if (_0024jub != null)
			{
				_0024jub(_0024kub.ID, _0024Iub, worldChapterState);
			}
			_0024Iub = worldChapterState;
			if (_0024Iub >= WorldChapterState.Unlock)
			{
				_0024Kub._0024ocE(_0024kub.ID);
			}
			if (_0024Iub >= WorldChapterState.Completed)
			{
				_0024Kub._0024NcE(_0024kub.ID);
			}
		}
	}

	public void _0024wNE()
	{
		_0024Iub = _0024WNE();
		if (_0024Iub >= WorldChapterState.Completed)
		{
			_0024Kub._0024NcE(_0024kub.ID);
		}
	}

	public WorldChapterState _0024WNE()
	{
		WorldChapterState worldChapterState = WorldChapterState.Completed;
		if (_0024kub.PreChapter != null)
		{
			worldChapterState = _0024Jub._0024iXD(_0024kub.PreChapter.ID)._0024WNE();
		}
		if (worldChapterState == WorldChapterState.Completed)
		{
			if (_0024Jub._0024wre(_0024kub.CompleteCondition, out var p) && _0024Jub._0024wre(_0024kub.OpenCondition, out p))
			{
				return WorldChapterState.Completed;
			}
			if (_0024Jub._0024wre(_0024kub.OpenCondition, out p))
			{
				return WorldChapterState.Unlock;
			}
			if (_0024Kub._0024ncE(_0024kub.ID))
			{
				return WorldChapterState.OnceCompleted;
			}
			if (_0024Kub._0024LmE(_0024kub.ID))
			{
				return WorldChapterState.OnceUnlocked;
			}
			return WorldChapterState.Locked;
		}
		if (_0024Kub._0024ncE(_0024kub.ID))
		{
			return WorldChapterState.OnceCompleted;
		}
		if (_0024Kub._0024LmE(_0024kub.ID))
		{
			return WorldChapterState.OnceUnlocked;
		}
		return WorldChapterState.Locked;
	}

	public void _0024xNE()
	{
		_0024Kub._0024pcE(_0024kub.ID);
	}

	public void _0024yNE(Action<int, WorldChapterState, WorldChapterState> p1)
	{
		_0024a += p1;
	}

	public void _0024YNE(Action<int, WorldChapterState, WorldChapterState> p1)
	{
		_0024a -= p1;
	}
}
