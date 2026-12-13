using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaBetInfo
{
	[CompilerGenerated]
	private int _0024BMA;

	public List<PeakArenaMatchupBet> Bets = new List<PeakArenaMatchupBet>();

	public List<int> JettonRoundMaiList = new List<int>();

	[CompilerGenerated]
	private int _0024cMA;

	[CompilerGenerated]
	private int _0024CMA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024BMA;
		}
		[CompilerGenerated]
		set
		{
			_0024BMA = value;
		}
	}

	public int TodayBetJettonNums
	{
		[CompilerGenerated]
		get
		{
			return _0024cMA;
		}
		[CompilerGenerated]
		set
		{
			_0024cMA = value;
		}
	}

	public int TodayBuyJettonNums
	{
		[CompilerGenerated]
		get
		{
			return _0024CMA;
		}
		[CompilerGenerated]
		set
		{
			_0024CMA = value;
		}
	}

	public PeakArenaBetInfo()
	{
		SeasonId = 0;
		TodayBetJettonNums = 0;
		TodayBuyJettonNums = 0;
	}

	public bool _0024tJb()
	{
		foreach (PeakArenaMatchupBet bet in Bets)
		{
			if (!bet.Settled)
			{
				return true;
			}
		}
		return false;
	}

	public void _0024TJb()
	{
		TodayBetJettonNums = 0;
		TodayBuyJettonNums = 0;
	}

	public void _0024uJb()
	{
		SeasonId = 0;
		Bets.Clear();
		JettonRoundMaiList.Clear();
		TodayBetJettonNums = 0;
		TodayBuyJettonNums = 0;
	}

	public void _0024UJb(int _1, string _1, int _1)
	{
		PeakArenaMatchupBet peakArenaMatchupBet = Bets.Find((PeakArenaMatchupBet peakArenaMatchupBet2) => peakArenaMatchupBet2.MatchupId == _1 && peakArenaMatchupBet2.UserId == _1);
		if (peakArenaMatchupBet == null)
		{
			peakArenaMatchupBet = new PeakArenaMatchupBet();
			peakArenaMatchupBet.Settled = false;
			peakArenaMatchupBet.MatchupId = _1;
			peakArenaMatchupBet.UserId = _1;
			peakArenaMatchupBet.Jetton = 0;
			Bets.Add(peakArenaMatchupBet);
		}
		peakArenaMatchupBet.Jetton += _1;
		TodayBetJettonNums += _1;
	}

	public int _0024vJb(int _1, string _1)
	{
		return Bets.Find((PeakArenaMatchupBet peakArenaMatchupBet) => peakArenaMatchupBet.MatchupId == _1 && peakArenaMatchupBet.UserId == _1)?.Jetton ?? 0;
	}

	public bool _0024VJb(int _1)
	{
		PeakArenaMatchupBet peakArenaMatchupBet = Bets.Find((PeakArenaMatchupBet peakArenaMatchupBet2) => peakArenaMatchupBet2.MatchupId == _1);
		if (peakArenaMatchupBet != null && !peakArenaMatchupBet.Settled)
		{
			peakArenaMatchupBet.Settled = true;
			return true;
		}
		return false;
	}
}
