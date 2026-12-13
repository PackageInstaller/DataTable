using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaBetInfo
{
	[CompilerGenerated]
	private int _0024rLA;

	public List<PeakArenaMatchupBet> Bets = new List<PeakArenaMatchupBet>();

	public List<int> JettonRoundMaiList = new List<int>();

	[CompilerGenerated]
	private int _0024RLA;

	[CompilerGenerated]
	private int _0024sLA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024rLA;
		}
		[CompilerGenerated]
		set
		{
			_0024rLA = value;
		}
	}

	public int TodayBetJettonNums
	{
		[CompilerGenerated]
		get
		{
			return _0024RLA;
		}
		[CompilerGenerated]
		set
		{
			_0024RLA = value;
		}
	}

	public int TodayBuyJettonNums
	{
		[CompilerGenerated]
		get
		{
			return _0024sLA;
		}
		[CompilerGenerated]
		set
		{
			_0024sLA = value;
		}
	}

	public PeakArenaBetInfo()
	{
		SeasonId = 0;
		TodayBetJettonNums = 0;
		TodayBuyJettonNums = 0;
	}

	public bool _0024PJb()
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

	public void _0024qJb()
	{
		TodayBetJettonNums = 0;
		TodayBuyJettonNums = 0;
	}

	public void _0024QJb()
	{
		SeasonId = 0;
		Bets.Clear();
		JettonRoundMaiList.Clear();
		TodayBetJettonNums = 0;
		TodayBuyJettonNums = 0;
	}

	public void _0024rJb(int _1, string _1, int _1)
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

	public int _0024RJb(int _1, string _1)
	{
		return Bets.Find((PeakArenaMatchupBet peakArenaMatchupBet) => peakArenaMatchupBet.MatchupId == _1 && peakArenaMatchupBet.UserId == _1)?.Jetton ?? 0;
	}

	public bool _0024sJb(int _1)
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
