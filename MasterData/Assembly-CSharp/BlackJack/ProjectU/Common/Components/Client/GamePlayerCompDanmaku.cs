using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompDanmaku : GamePlayerCompDanmakuBase, IGamePlayerCompDanmaku, IGamePlayerCompDanmakuBase, IGamePlayerComp, IGamePlayerDanmakuBase, IGamePlayerDanmaku
{
	private IGamePlayerCompBasicCtx _0024CDb;

	private LevelDanmaku _0024dDb;

	public GamePlayerCompDanmaku(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024CDb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		return true;
	}

	public LevelDanmaku _0024Twd()
	{
		if (_0024dDb == null)
		{
			_0024dDb = new LevelDanmaku();
		}
		return _0024dDb;
	}

	public void _0024uwd(LevelDanmaku p1)
	{
		_0024dDb = p1;
		_0024dDb._0024Whb();
	}

	public void _0024Uwd(PostDanmakuEntry p1)
	{
		_0024VIB(p1);
		_0024dDb._0024Whb();
	}

	public void _0024vwd()
	{
		_0024dDb = null;
	}

	private void _0024VIB(PostDanmakuEntry p1)
	{
		if (_0024dDb != null)
		{
			TurnDanmaku turnDanmaku = _0024dDb.TurnDanmakus.Find((TurnDanmaku turnDanmaku2) => turnDanmaku2.Turn == p1.Turn);
			if (turnDanmaku == null)
			{
				_0024wIB(p1);
				return;
			}
			LinkedList<DanmakuEntry> entries = turnDanmaku.Entries;
			DanmakuEntry danmakuEntry = null;
			foreach (DanmakuEntry item in entries)
			{
				if (item.UserId == _0024CDb._0024qkD())
				{
					danmakuEntry = item;
				}
			}
			if (danmakuEntry != null)
			{
				danmakuEntry.Content = p1.Content;
				return;
			}
			DanmakuEntry value = _0024WIB(p1);
			entries.AddLast(value);
		}
		else
		{
			_0024dDb = new LevelDanmaku();
			_0024wIB(p1);
		}
	}

	private void _0024wIB(PostDanmakuEntry p1)
	{
		TurnDanmaku turnDanmaku = new TurnDanmaku
		{
			Turn = p1.Turn
		};
		DanmakuEntry value = _0024WIB(p1);
		turnDanmaku.Entries.AddLast(value);
		_0024dDb.TurnDanmakus.Add(turnDanmaku);
	}

	private DanmakuEntry _0024WIB(PostDanmakuEntry p1)
	{
		return new DanmakuEntry
		{
			Content = p1.Content,
			UserId = _0024CDb._0024qkD()
		};
	}
}
