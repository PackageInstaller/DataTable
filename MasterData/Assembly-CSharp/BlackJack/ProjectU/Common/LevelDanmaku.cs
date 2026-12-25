using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LevelDanmaku
{
	[CompilerGenerated]
	private List<TurnDanmaku> _0024BEA;

	public List<TurnDanmaku> TurnDanmakus
	{
		[CompilerGenerated]
		get
		{
			return _0024BEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024BEA = value;
		}
	}

	public LevelDanmaku()
	{
		TurnDanmakus = new List<TurnDanmaku>();
	}

	public void _0024Whb()
	{
		TurnDanmakus.Sort((TurnDanmaku p1, TurnDanmaku p2) => p1.Turn - p2.Turn);
	}

	public void _0024xhb(string p1, PostDanmakuEntry p2, int p3)
	{
		int turn = p2.Turn;
		DanmakuEntry danmakuEntry = new DanmakuEntry
		{
			UserId = p1,
			Content = p2.Content
		};
		TurnDanmaku turnDanmaku = TurnDanmakus.Find((TurnDanmaku turnDanmaku2) => turnDanmaku2.Turn == turn);
		if (turnDanmaku == null)
		{
			turnDanmaku = new TurnDanmaku(danmakuEntry)
			{
				Turn = turn
			};
			TurnDanmakus.Add(turnDanmaku);
		}
		else
		{
			DanmakuEntry danmakuEntry2 = turnDanmaku.Entries.ToList().Find((DanmakuEntry danmakuEntry3) => danmakuEntry3.UserId == p1);
			if (danmakuEntry2 != null)
			{
				danmakuEntry2.Content = danmakuEntry.Content;
			}
			else
			{
				_0024Xhb(turnDanmaku, danmakuEntry, p3);
			}
		}
		_0024Whb();
	}

	private void _0024Xhb(TurnDanmaku p1, DanmakuEntry p2, int p3)
	{
		if (p1.Entries.Count == p3)
		{
			p1.Entries.RemoveFirst();
		}
		p1.Entries.AddLast(p2);
	}
}
