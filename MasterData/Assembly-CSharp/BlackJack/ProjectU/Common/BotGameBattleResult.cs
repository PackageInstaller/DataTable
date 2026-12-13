using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameBattleResult
{
	[CompilerGenerated]
	private int _0024OAA;

	[CompilerGenerated]
	private bool _0024pAA;

	[CompilerGenerated]
	private int _0024PAA;

	[CompilerGenerated]
	private int _0024qAA;

	[CompilerGenerated]
	private List<int> _0024QAA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024rAA;

	[CompilerGenerated]
	private BattleRecord _0024RAA;

	[CompilerGenerated]
	private ulong _0024sAA;

	[CompilerGenerated]
	private BotGameBattleDisplayInfo _0024SAA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024OAA;
		}
		[CompilerGenerated]
		set
		{
			_0024OAA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024pAA;
		}
		[CompilerGenerated]
		set
		{
			_0024pAA = value;
		}
	}

	public int HisBattleScore
	{
		[CompilerGenerated]
		get
		{
			return _0024PAA;
		}
		[CompilerGenerated]
		set
		{
			_0024PAA = value;
		}
	}

	public int CurScore
	{
		[CompilerGenerated]
		get
		{
			return _0024qAA;
		}
		[CompilerGenerated]
		set
		{
			_0024qAA = value;
		}
	}

	public List<int> BattleMissionIds
	{
		[CompilerGenerated]
		get
		{
			return _0024QAA;
		}
		[CompilerGenerated]
		set
		{
			_0024QAA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024rAA;
		}
		[CompilerGenerated]
		set
		{
			_0024rAA = value;
		}
	}

	public BattleRecord Record
	{
		[CompilerGenerated]
		get
		{
			return _0024RAA;
		}
		[CompilerGenerated]
		set
		{
			_0024RAA = value;
		}
	}

	public ulong ReportId
	{
		[CompilerGenerated]
		get
		{
			return _0024sAA;
		}
		[CompilerGenerated]
		set
		{
			_0024sAA = value;
		}
	}

	public BotGameBattleDisplayInfo BattleDisplayInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024SAA;
		}
		[CompilerGenerated]
		set
		{
			_0024SAA = value;
		}
	}

	public BotGameBattleResult()
	{
		ReportId = 0uL;
		BattleMissionIds = new List<int>();
	}

	public bool _0024sfb()
	{
		if (!_0024Sfb())
		{
			return BattleMissionIds.Count > 0;
		}
		return true;
	}

	public bool _0024Sfb()
	{
		if (CurScore > HisBattleScore)
		{
			return CurScore > 0;
		}
		return false;
	}
}
