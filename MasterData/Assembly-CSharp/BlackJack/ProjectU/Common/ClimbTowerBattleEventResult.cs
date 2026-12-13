using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerBattleEventResult
{
	[CompilerGenerated]
	private bool _0024lDA;

	public List<BagItem> CompletedRewards = new List<BagItem>();

	[CompilerGenerated]
	private BattleRecord _0024LDA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024mDA;

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024lDA;
		}
		[CompilerGenerated]
		set
		{
			_0024lDA = value;
		}
	}

	public BattleRecord Record
	{
		[CompilerGenerated]
		get
		{
			return _0024LDA;
		}
		[CompilerGenerated]
		set
		{
			_0024LDA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024mDA;
		}
		[CompilerGenerated]
		set
		{
			_0024mDA = value;
		}
	}
}
