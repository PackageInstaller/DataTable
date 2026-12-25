using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameBattleResult
{
	[CompilerGenerated]
	private int _0024GbA;

	[CompilerGenerated]
	private bool _0024hbA;

	[CompilerGenerated]
	private int _0024HbA;

	[CompilerGenerated]
	private int _0024ibA;

	[CompilerGenerated]
	private List<int> _0024IbA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024jbA;

	[CompilerGenerated]
	private BattleRecord _0024JbA;

	[CompilerGenerated]
	private ulong _0024kbA;

	[CompilerGenerated]
	private BotGameBattleDisplayInfo _0024KbA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024GbA;
		}
		[CompilerGenerated]
		set
		{
			_0024GbA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024hbA;
		}
		[CompilerGenerated]
		set
		{
			_0024hbA = value;
		}
	}

	public int HisBattleScore
	{
		[CompilerGenerated]
		get
		{
			return _0024HbA;
		}
		[CompilerGenerated]
		set
		{
			_0024HbA = value;
		}
	}

	public int CurScore
	{
		[CompilerGenerated]
		get
		{
			return _0024ibA;
		}
		[CompilerGenerated]
		set
		{
			_0024ibA = value;
		}
	}

	public List<int> BattleMissionIds
	{
		[CompilerGenerated]
		get
		{
			return _0024IbA;
		}
		[CompilerGenerated]
		set
		{
			_0024IbA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024jbA;
		}
		[CompilerGenerated]
		set
		{
			_0024jbA = value;
		}
	}

	public BattleRecord Record
	{
		[CompilerGenerated]
		get
		{
			return _0024JbA;
		}
		[CompilerGenerated]
		set
		{
			_0024JbA = value;
		}
	}

	public ulong ReportId
	{
		[CompilerGenerated]
		get
		{
			return _0024kbA;
		}
		[CompilerGenerated]
		set
		{
			_0024kbA = value;
		}
	}

	public BotGameBattleDisplayInfo BattleDisplayInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024KbA;
		}
		[CompilerGenerated]
		set
		{
			_0024KbA = value;
		}
	}

	public BotGameBattleResult()
	{
		ReportId = 0uL;
		BattleMissionIds = new List<int>();
	}

	public bool _0024yFb()
	{
		if (!_0024YFb())
		{
			return BattleMissionIds.Count > 0;
		}
		return true;
	}

	public bool _0024YFb()
	{
		if (CurScore > HisBattleScore)
		{
			return CurScore > 0;
		}
		return false;
	}
}
