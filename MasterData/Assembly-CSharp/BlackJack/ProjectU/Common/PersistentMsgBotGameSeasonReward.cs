using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgBotGameSeasonReward : PersistentMsgBase
{
	[CompilerGenerated]
	private int _0024JNA;

	[CompilerGenerated]
	private int _0024kNA;

	[CompilerGenerated]
	private int _0024KNA;

	[CompilerGenerated]
	private int _0024lNA;

	[CompilerGenerated]
	private int _0024LNA;

	[CompilerGenerated]
	private int _0024mNA;

	[CompilerGenerated]
	private DateTime _0024MNA;

	[CompilerGenerated]
	private DateTime _0024nNA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024JNA;
		}
		[CompilerGenerated]
		set
		{
			_0024JNA = value;
		}
	}

	public int BattleRank
	{
		[CompilerGenerated]
		get
		{
			return _0024kNA;
		}
		[CompilerGenerated]
		set
		{
			_0024kNA = value;
		}
	}

	public int BattleScore
	{
		[CompilerGenerated]
		get
		{
			return _0024KNA;
		}
		[CompilerGenerated]
		set
		{
			_0024KNA = value;
		}
	}

	public int BotRank
	{
		[CompilerGenerated]
		get
		{
			return _0024lNA;
		}
		[CompilerGenerated]
		set
		{
			_0024lNA = value;
		}
	}

	public int BotPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024LNA;
		}
		[CompilerGenerated]
		set
		{
			_0024LNA = value;
		}
	}

	public int MailId
	{
		[CompilerGenerated]
		get
		{
			return _0024mNA;
		}
		[CompilerGenerated]
		set
		{
			_0024mNA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024MNA;
		}
		[CompilerGenerated]
		set
		{
			_0024MNA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024nNA;
		}
		[CompilerGenerated]
		set
		{
			_0024nNA = value;
		}
	}

	public PersistentMsgBotGameSeasonReward()
	{
		m_type = PersistentMsgType.BotGameSeasonReward;
	}
}
