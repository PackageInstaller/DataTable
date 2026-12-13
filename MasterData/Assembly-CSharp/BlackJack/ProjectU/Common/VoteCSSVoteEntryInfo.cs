using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class VoteCSSVoteEntryInfo
{
	[CompilerGenerated]
	private int _0024WVA;

	[CompilerGenerated]
	private DateTime _0024xVA;

	public HashSet<int> GMTFreezeItems = new HashSet<int>();

	public List<VoteCSSVoteRoundInfo> GMTRoundAddTickets = new List<VoteCSSVoteRoundInfo>();

	public Dictionary<int, int> VoteItemReal = new Dictionary<int, int>();

	public Dictionary<int, int> VoteItemTotal = new Dictionary<int, int>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024WVA;
		}
		[CompilerGenerated]
		set
		{
			_0024WVA = value;
		}
	}

	public DateTime NextFlashTime
	{
		[CompilerGenerated]
		get
		{
			return _0024xVA;
		}
		[CompilerGenerated]
		set
		{
			_0024xVA = value;
		}
	}
}
