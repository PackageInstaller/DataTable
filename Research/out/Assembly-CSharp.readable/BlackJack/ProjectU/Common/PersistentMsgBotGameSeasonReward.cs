using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgBotGameSeasonReward : PersistentMsgBase
{
	[CompilerGenerated]
	private int _0024CoA;

	[CompilerGenerated]
	private int _0024doA;

	[CompilerGenerated]
	private int _0024DoA;

	[CompilerGenerated]
	private int _0024eoA;

	[CompilerGenerated]
	private int _0024EoA;

	[CompilerGenerated]
	private int _0024foA;

	[CompilerGenerated]
	private DateTime _0024FoA;

	[CompilerGenerated]
	private DateTime _0024goA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024CoA;
		}
		[CompilerGenerated]
		set
		{
			_0024CoA = value;
		}
	}

	public int BattleRank
	{
		[CompilerGenerated]
		get
		{
			return _0024doA;
		}
		[CompilerGenerated]
		set
		{
			_0024doA = value;
		}
	}

	public int BattleScore
	{
		[CompilerGenerated]
		get
		{
			return _0024DoA;
		}
		[CompilerGenerated]
		set
		{
			_0024DoA = value;
		}
	}

	public int BotRank
	{
		[CompilerGenerated]
		get
		{
			return _0024eoA;
		}
		[CompilerGenerated]
		set
		{
			_0024eoA = value;
		}
	}

	public int BotPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024EoA;
		}
		[CompilerGenerated]
		set
		{
			_0024EoA = value;
		}
	}

	public int MailId
	{
		[CompilerGenerated]
		get
		{
			return _0024foA;
		}
		[CompilerGenerated]
		set
		{
			_0024foA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024FoA;
		}
		[CompilerGenerated]
		set
		{
			_0024FoA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024goA;
		}
		[CompilerGenerated]
		set
		{
			_0024goA = value;
		}
	}

	public PersistentMsgBotGameSeasonReward()
	{
		m_type = PersistentMsgType.BotGameSeasonReward;
	}
}
