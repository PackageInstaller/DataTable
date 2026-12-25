using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerBattleEventResult
{
	[CompilerGenerated]
	private bool _0024deA;

	public List<BagItem> CompletedRewards = new List<BagItem>();

	[CompilerGenerated]
	private BattleRecord _0024DeA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024eeA;

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024deA;
		}
		[CompilerGenerated]
		set
		{
			_0024deA = value;
		}
	}

	public BattleRecord Record
	{
		[CompilerGenerated]
		get
		{
			return _0024DeA;
		}
		[CompilerGenerated]
		set
		{
			_0024DeA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024eeA;
		}
		[CompilerGenerated]
		set
		{
			_0024eeA = value;
		}
	}
}
