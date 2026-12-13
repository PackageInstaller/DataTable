using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgBotGameSeasonReward : PersistentMsgBase
{
	[CompilerGenerated]
	private int _0024zMA;

	[CompilerGenerated]
	private int _0024ZMA;

	[CompilerGenerated]
	private int _0024anA;

	[CompilerGenerated]
	private int _0024AnA;

	[CompilerGenerated]
	private int _0024bnA;

	[CompilerGenerated]
	private int _0024BnA;

	[CompilerGenerated]
	private DateTime _0024cnA;

	[CompilerGenerated]
	private DateTime _0024CnA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024zMA;
		}
		[CompilerGenerated]
		set
		{
			_0024zMA = value;
		}
	}

	public int BattleRank
	{
		[CompilerGenerated]
		get
		{
			return _0024ZMA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZMA = value;
		}
	}

	public int BattleScore
	{
		[CompilerGenerated]
		get
		{
			return _0024anA;
		}
		[CompilerGenerated]
		set
		{
			_0024anA = value;
		}
	}

	public int BotRank
	{
		[CompilerGenerated]
		get
		{
			return _0024AnA;
		}
		[CompilerGenerated]
		set
		{
			_0024AnA = value;
		}
	}

	public int BotPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024bnA;
		}
		[CompilerGenerated]
		set
		{
			_0024bnA = value;
		}
	}

	public int MailId
	{
		[CompilerGenerated]
		get
		{
			return _0024BnA;
		}
		[CompilerGenerated]
		set
		{
			_0024BnA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024cnA;
		}
		[CompilerGenerated]
		set
		{
			_0024cnA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024CnA;
		}
		[CompilerGenerated]
		set
		{
			_0024CnA = value;
		}
	}

	public PersistentMsgBotGameSeasonReward()
	{
		m_type = PersistentMsgType.BotGameSeasonReward;
	}
}
