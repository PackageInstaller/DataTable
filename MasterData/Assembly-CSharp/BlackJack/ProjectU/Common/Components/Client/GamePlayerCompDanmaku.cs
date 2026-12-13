using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompDanmaku : GamePlayerCompDanmakuBase, IGamePlayerCompDanmaku, IGamePlayerCompDanmakuBase, IGamePlayerComp, IGamePlayerDanmakuBase, IGamePlayerDanmaku
{
	private IGamePlayerCompBasicCtx _0024fdb;

	private LevelDanmaku _0024Fdb;

	public GamePlayerCompDanmaku(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024fdb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtx>("BasicCtx");
		return true;
	}

	public LevelDanmaku _0024Rvd()
	{
		if (_0024Fdb == null)
		{
			_0024Fdb = new LevelDanmaku();
		}
		return _0024Fdb;
	}

	public void _0024svd(LevelDanmaku _1)
	{
		_0024Fdb = _1;
		_0024Fdb._0024QGb();
	}

	public void _0024Svd(PostDanmakuEntry _1)
	{
		_0024niB(_1);
		_0024Fdb._0024QGb();
	}

	public void _0024tvd()
	{
		_0024Fdb = null;
	}

	private void _0024niB(PostDanmakuEntry _1)
	{
		if (_0024Fdb != null)
		{
			TurnDanmaku turnDanmaku = _0024Fdb.TurnDanmakus.Find((TurnDanmaku turnDanmaku2) => turnDanmaku2.Turn == _1.Turn);
			if (turnDanmaku == null)
			{
				_0024NiB(_1);
				return;
			}
			LinkedList<DanmakuEntry> entries = turnDanmaku.Entries;
			DanmakuEntry danmakuEntry = null;
			foreach (DanmakuEntry item in entries)
			{
				if (item.UserId == _0024fdb._0024ojD())
				{
					danmakuEntry = item;
				}
			}
			if (danmakuEntry != null)
			{
				danmakuEntry.Content = _1.Content;
				return;
			}
			DanmakuEntry value = _0024oiB(_1);
			entries.AddLast(value);
		}
		else
		{
			_0024Fdb = new LevelDanmaku();
			_0024NiB(_1);
		}
	}

	private void _0024NiB(PostDanmakuEntry _1)
	{
		TurnDanmaku turnDanmaku = new TurnDanmaku
		{
			Turn = _1.Turn
		};
		DanmakuEntry value = _0024oiB(_1);
		turnDanmaku.Entries.AddLast(value);
		_0024Fdb.TurnDanmakus.Add(turnDanmaku);
	}

	private DanmakuEntry _0024oiB(PostDanmakuEntry _1)
	{
		return new DanmakuEntry
		{
			Content = _1.Content,
			UserId = _0024fdb._0024ojD()
		};
	}
}
