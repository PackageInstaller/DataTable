using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompDanmaku : GamePlayerCompDanmakuBase, IGamePlayerCompDanmaku, IGamePlayerCompDanmakuBase, IGamePlayerComp, IGamePlayerDanmakuBase, IGamePlayerDanmaku
{
	private IGamePlayerCompBasicCtx _0024Jbb;

	private LevelDanmaku _0024kbb;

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
		_0024Jbb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		return true;
	}

	public LevelDanmaku _0024NQd()
	{
		if (_0024kbb == null)
		{
			_0024kbb = new LevelDanmaku();
		}
		return _0024kbb;
	}

	public void _0024oQd(LevelDanmaku _1)
	{
		_0024kbb = _1;
		_0024kbb._0024oGb();
	}

	public void _0024OQd(PostDanmakuEntry _1)
	{
		_0024BHB(_1);
		_0024kbb._0024oGb();
	}

	public void _0024pQd()
	{
		_0024kbb = null;
	}

	private void _0024BHB(PostDanmakuEntry _1)
	{
		if (_0024kbb != null)
		{
			TurnDanmaku turnDanmaku = _0024kbb.TurnDanmakus.Find((TurnDanmaku turnDanmaku2) => turnDanmaku2.Turn == _1.Turn);
			if (turnDanmaku == null)
			{
				_0024cHB(_1);
				return;
			}
			LinkedList<DanmakuEntry> entries = turnDanmaku.Entries;
			DanmakuEntry danmakuEntry = null;
			foreach (DanmakuEntry item in entries)
			{
				if (item.UserId == _0024Jbb._0024PeD())
				{
					danmakuEntry = item;
				}
			}
			if (danmakuEntry != null)
			{
				danmakuEntry.Content = _1.Content;
				return;
			}
			DanmakuEntry value = _0024CHB(_1);
			entries.AddLast(value);
		}
		else
		{
			_0024kbb = new LevelDanmaku();
			_0024cHB(_1);
		}
	}

	private void _0024cHB(PostDanmakuEntry _1)
	{
		TurnDanmaku turnDanmaku = new TurnDanmaku
		{
			Turn = _1.Turn
		};
		DanmakuEntry value = _0024CHB(_1);
		turnDanmaku.Entries.AddLast(value);
		_0024kbb.TurnDanmakus.Add(turnDanmaku);
	}

	private DanmakuEntry _0024CHB(PostDanmakuEntry _1)
	{
		return new DanmakuEntry
		{
			Content = _1.Content,
			UserId = _0024Jbb._0024PeD()
		};
	}
}
