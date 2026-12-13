using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class JiuruTowerBattleFinishResult
{
	[CompilerGenerated]
	private int _0024cJA;

	[CompilerGenerated]
	private bool _0024CJA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024dJA;

	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024cJA;
		}
		[CompilerGenerated]
		set
		{
			_0024cJA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024CJA;
		}
		[CompilerGenerated]
		set
		{
			_0024CJA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024dJA;
		}
		[CompilerGenerated]
		set
		{
			_0024dJA = value;
		}
	}
}
