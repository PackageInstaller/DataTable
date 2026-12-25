using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TurnDanmaku
{
	[CompilerGenerated]
	private int _0024cEA;

	[CompilerGenerated]
	private LinkedList<DanmakuEntry> _0024CEA;

	public int Turn
	{
		[CompilerGenerated]
		get
		{
			return _0024cEA;
		}
		[CompilerGenerated]
		set
		{
			_0024cEA = value;
		}
	}

	public LinkedList<DanmakuEntry> Entries
	{
		[CompilerGenerated]
		get
		{
			return _0024CEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024CEA = value;
		}
	}

	public TurnDanmaku()
	{
		Entries = new LinkedList<DanmakuEntry>();
	}

	public TurnDanmaku(DanmakuEntry p1)
		: this()
	{
		Entries.AddLast(p1);
	}
}
