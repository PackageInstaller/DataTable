using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LevelDanmaku
{
	[CompilerGenerated]
	private List<TurnDanmaku> _0024JeA;

	public List<TurnDanmaku> TurnDanmakus
	{
		[CompilerGenerated]
		get
		{
			return _0024JeA;
		}
		[CompilerGenerated]
		private set
		{
			_0024JeA = value;
		}
	}

	public LevelDanmaku()
	{
		TurnDanmakus = new List<TurnDanmaku>();
	}

	public void _0024QGb()
	{
		TurnDanmakus.Sort((TurnDanmaku turnDanmaku, TurnDanmaku turnDanmaku2) => turnDanmaku.Turn - turnDanmaku2.Turn);
	}

	public void _0024rGb(string _1, PostDanmakuEntry _1, int _1)
	{
		int turn = _1.Turn;
		DanmakuEntry danmakuEntry = new DanmakuEntry
		{
			UserId = _1,
			Content = _1.Content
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
			DanmakuEntry danmakuEntry2 = turnDanmaku.Entries.ToList().Find((DanmakuEntry danmakuEntry3) => danmakuEntry3.UserId == _1);
			if (danmakuEntry2 != null)
			{
				danmakuEntry2.Content = danmakuEntry.Content;
			}
			else
			{
				_0024RGb(turnDanmaku, danmakuEntry, _1);
			}
		}
		_0024QGb();
	}

	private void _0024RGb(TurnDanmaku _1, DanmakuEntry _1, int _1)
	{
		if (_1.Entries.Count == _1)
		{
			_1.Entries.RemoveFirst();
		}
		_1.Entries.AddLast(_1);
	}
}
