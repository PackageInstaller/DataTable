using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TurnDanmaku
{
	[CompilerGenerated]
	private int _0024heA;

	[CompilerGenerated]
	private LinkedList<DanmakuEntry> _0024HeA;

	public int Turn
	{
		[CompilerGenerated]
		get
		{
			return _0024heA;
		}
		[CompilerGenerated]
		set
		{
			_0024heA = value;
		}
	}

	public LinkedList<DanmakuEntry> Entries
	{
		[CompilerGenerated]
		get
		{
			return _0024HeA;
		}
		[CompilerGenerated]
		private set
		{
			_0024HeA = value;
		}
	}

	public TurnDanmaku()
	{
		Entries = new LinkedList<DanmakuEntry>();
	}

	public TurnDanmaku(DanmakuEntry _1)
		: this()
	{
		Entries.AddLast(_1);
	}
}
