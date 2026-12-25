using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class JiuruTowerBattleFinishResult
{
	[CompilerGenerated]
	private int _0024xJA;

	[CompilerGenerated]
	private bool _0024XJA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024yJA;

	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024xJA;
		}
		[CompilerGenerated]
		set
		{
			_0024xJA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024XJA;
		}
		[CompilerGenerated]
		set
		{
			_0024XJA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024yJA;
		}
		[CompilerGenerated]
		set
		{
			_0024yJA = value;
		}
	}
}
