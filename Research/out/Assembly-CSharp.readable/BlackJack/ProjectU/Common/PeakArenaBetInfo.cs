using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaBetInfo
{
	[CompilerGenerated]
	private int _0024UMA;

	public List<PeakArenaMatchupBet> Bets = new List<PeakArenaMatchupBet>();

	public List<int> JettonRoundMaiList = new List<int>();

	[CompilerGenerated]
	private int _0024vMA;

	[CompilerGenerated]
	private int _0024VMA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024UMA;
		}
		[CompilerGenerated]
		set
		{
			_0024UMA = value;
		}
	}

	public int TodayBetJettonNums
	{
		[CompilerGenerated]
		get
		{
			return _0024vMA;
		}
		[CompilerGenerated]
		set
		{
			_0024vMA = value;
		}
	}

	public int TodayBuyJettonNums
	{
		[CompilerGenerated]
		get
		{
			return _0024VMA;
		}
		[CompilerGenerated]
		set
		{
			_0024VMA = value;
		}
	}

	public PeakArenaBetInfo()
	{
		SeasonId = 0;
		TodayBetJettonNums = 0;
		TodayBuyJettonNums = 0;
	}

	public bool _0024zkb()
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

	public void _0024Zkb()
	{
		TodayBetJettonNums = 0;
		TodayBuyJettonNums = 0;
	}

	public void _0024aKb()
	{
		SeasonId = 0;
		Bets.Clear();
		JettonRoundMaiList.Clear();
		TodayBetJettonNums = 0;
		TodayBuyJettonNums = 0;
	}

	public void _0024AKb(int p1, string p2, int p3)
	{
		PeakArenaMatchupBet peakArenaMatchupBet = Bets.Find((PeakArenaMatchupBet peakArenaMatchupBet2) => peakArenaMatchupBet2.MatchupId == p1 && peakArenaMatchupBet2.UserId == p2);
		if (peakArenaMatchupBet == null)
		{
			peakArenaMatchupBet = new PeakArenaMatchupBet();
			peakArenaMatchupBet.Settled = false;
			peakArenaMatchupBet.MatchupId = p1;
			peakArenaMatchupBet.UserId = p2;
			peakArenaMatchupBet.Jetton = 0;
			Bets.Add(peakArenaMatchupBet);
		}
		peakArenaMatchupBet.Jetton += p3;
		TodayBetJettonNums += p3;
	}

	public int _0024bKb(int p1, string p2)
	{
		return Bets.Find((PeakArenaMatchupBet peakArenaMatchupBet) => peakArenaMatchupBet.MatchupId == p1 && peakArenaMatchupBet.UserId == p2)?.Jetton ?? 0;
	}

	public bool _0024BKb(int p1)
	{
		PeakArenaMatchupBet peakArenaMatchupBet = Bets.Find((PeakArenaMatchupBet peakArenaMatchupBet2) => peakArenaMatchupBet2.MatchupId == p1);
		if (peakArenaMatchupBet != null && !peakArenaMatchupBet.Settled)
		{
			peakArenaMatchupBet.Settled = true;
			return true;
		}
		return false;
	}
}
