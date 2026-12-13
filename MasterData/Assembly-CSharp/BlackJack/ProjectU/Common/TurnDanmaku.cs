using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TurnDanmaku
{
	[CompilerGenerated]
	private int _0024keA;

	[CompilerGenerated]
	private LinkedList<DanmakuEntry> _0024KeA;

	public int Turn
	{
		[CompilerGenerated]
		get
		{
			return _0024keA;
		}
		[CompilerGenerated]
		set
		{
			_0024keA = value;
		}
	}

	public LinkedList<DanmakuEntry> Entries
	{
		[CompilerGenerated]
		get
		{
			return _0024KeA;
		}
		[CompilerGenerated]
		private set
		{
			_0024KeA = value;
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
