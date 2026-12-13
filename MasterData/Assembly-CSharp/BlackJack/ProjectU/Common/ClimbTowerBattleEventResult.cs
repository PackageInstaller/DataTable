using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerBattleEventResult
{
	[CompilerGenerated]
	private bool _0024iDA;

	public List<BagItem> CompletedRewards = new List<BagItem>();

	[CompilerGenerated]
	private BattleRecord _0024IDA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024jDA;

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024iDA;
		}
		[CompilerGenerated]
		set
		{
			_0024iDA = value;
		}
	}

	public BattleRecord Record
	{
		[CompilerGenerated]
		get
		{
			return _0024IDA;
		}
		[CompilerGenerated]
		set
		{
			_0024IDA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024jDA;
		}
		[CompilerGenerated]
		set
		{
			_0024jDA = value;
		}
	}
}
