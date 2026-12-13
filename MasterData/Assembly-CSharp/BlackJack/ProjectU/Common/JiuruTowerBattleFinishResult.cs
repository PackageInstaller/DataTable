using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class JiuruTowerBattleFinishResult
{
	[CompilerGenerated]
	private int _0024fJA;

	[CompilerGenerated]
	private bool _0024FJA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024gJA;

	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024fJA;
		}
		[CompilerGenerated]
		set
		{
			_0024fJA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024FJA;
		}
		[CompilerGenerated]
		set
		{
			_0024FJA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024gJA;
		}
		[CompilerGenerated]
		set
		{
			_0024gJA = value;
		}
	}
}
