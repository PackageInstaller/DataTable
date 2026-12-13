using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameBattleResult
{
	[CompilerGenerated]
	private int _0024LAA;

	[CompilerGenerated]
	private bool _0024mAA;

	[CompilerGenerated]
	private int _0024MAA;

	[CompilerGenerated]
	private int _0024nAA;

	[CompilerGenerated]
	private List<int> _0024NAA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024oAA;

	[CompilerGenerated]
	private BattleRecord _0024OAA;

	[CompilerGenerated]
	private ulong _0024pAA;

	[CompilerGenerated]
	private BotGameBattleDisplayInfo _0024PAA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024LAA;
		}
		[CompilerGenerated]
		set
		{
			_0024LAA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024mAA;
		}
		[CompilerGenerated]
		set
		{
			_0024mAA = value;
		}
	}

	public int HisBattleScore
	{
		[CompilerGenerated]
		get
		{
			return _0024MAA;
		}
		[CompilerGenerated]
		set
		{
			_0024MAA = value;
		}
	}

	public int CurScore
	{
		[CompilerGenerated]
		get
		{
			return _0024nAA;
		}
		[CompilerGenerated]
		set
		{
			_0024nAA = value;
		}
	}

	public List<int> BattleMissionIds
	{
		[CompilerGenerated]
		get
		{
			return _0024NAA;
		}
		[CompilerGenerated]
		set
		{
			_0024NAA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024oAA;
		}
		[CompilerGenerated]
		set
		{
			_0024oAA = value;
		}
	}

	public BattleRecord Record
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

	public ulong ReportId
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

	public BotGameBattleDisplayInfo BattleDisplayInfo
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

	public BotGameBattleResult()
	{
		ReportId = 0uL;
		BattleMissionIds = new List<int>();
	}

	public bool _0024Qfb()
	{
		if (!_0024rfb())
		{
			return BattleMissionIds.Count > 0;
		}
		return true;
	}

	public bool _0024rfb()
	{
		if (CurScore > HisBattleScore)
		{
			return CurScore > 0;
		}
		return false;
	}
}
