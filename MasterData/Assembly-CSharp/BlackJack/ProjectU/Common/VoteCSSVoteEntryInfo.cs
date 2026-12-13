using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class VoteCSSVoteEntryInfo
{
	[CompilerGenerated]
	private int _0024FuA;

	[CompilerGenerated]
	private DateTime _0024guA;

	public HashSet<int> GMTFreezeItems = new HashSet<int>();

	public List<VoteCSSVoteRoundInfo> GMTRoundAddTickets = new List<VoteCSSVoteRoundInfo>();

	public Dictionary<int, int> VoteItemReal = new Dictionary<int, int>();

	public Dictionary<int, int> VoteItemTotal = new Dictionary<int, int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024FuA;
		}
		[CompilerGenerated]
		set
		{
			_0024FuA = value;
		}
	}

	public DateTime NextFlashTime
	{
		[CompilerGenerated]
		get
		{
			return _0024guA;
		}
		[CompilerGenerated]
		set
		{
			_0024guA = value;
		}
	}
}
