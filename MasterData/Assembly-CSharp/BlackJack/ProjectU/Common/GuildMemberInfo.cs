using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class GuildMemberInfo
{
	[CompilerGenerated]
	private string _0024LjA;

	[CompilerGenerated]
	private UserSummary _0024mjA;

	[CompilerGenerated]
	private int _0024MjA;

	[CompilerGenerated]
	private GuildTitle _0024njA;

	[CompilerGenerated]
	private DateTime _0024NjA;

	[CompilerGenerated]
	private int _0024ojA;

	[CompilerGenerated]
	private int _0024OjA;

	[CompilerGenerated]
	private int _0024pjA;

	[CompilerGenerated]
	private int _0024PjA;

	[CompilerGenerated]
	private int _0024qjA;

	[CompilerGenerated]
	private int _0024QjA;

	[CompilerGenerated]
	private bool _0024rjA;

	[CompilerGenerated]
	private bool _0024RjA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024LjA;
		}
		[CompilerGenerated]
		set
		{
			_0024LjA = value;
		}
	}

	public UserSummary Summary
	{
		[CompilerGenerated]
		get
		{
			return _0024mjA;
		}
		[CompilerGenerated]
		set
		{
			_0024mjA = value;
		}
	}

	public int EnergyConsume
	{
		[CompilerGenerated]
		get
		{
			return _0024MjA;
		}
		[CompilerGenerated]
		set
		{
			_0024MjA = value;
		}
	}

	public int ActivityPoint => EnergyConsume + GuildBattleWeekScore / ConfigDataLoader.Instance.GetGuildActivityExchangeRatio();

	public GuildTitle Title
	{
		[CompilerGenerated]
		get
		{
			return _0024njA;
		}
		[CompilerGenerated]
		set
		{
			_0024njA = value;
		}
	}

	public DateTime JoinTime
	{
		[CompilerGenerated]
		get
		{
			return _0024NjA;
		}
		[CompilerGenerated]
		set
		{
			_0024NjA = value;
		}
	}

	public int WeekDonationCrystal
	{
		[CompilerGenerated]
		get
		{
			return _0024ojA;
		}
		[CompilerGenerated]
		set
		{
			_0024ojA = value;
		}
	}

	public int WeekDonationItem
	{
		[CompilerGenerated]
		get
		{
			return _0024OjA;
		}
		[CompilerGenerated]
		set
		{
			_0024OjA = value;
		}
	}

	public int GuildBattleWeekScore
	{
		[CompilerGenerated]
		get
		{
			return _0024pjA;
		}
		[CompilerGenerated]
		set
		{
			_0024pjA = value;
		}
	}

	public int GuildBattleSeasonScore
	{
		[CompilerGenerated]
		get
		{
			return _0024PjA;
		}
		[CompilerGenerated]
		set
		{
			_0024PjA = value;
		}
	}

	public int GuildBattleStageBattleTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024qjA;
		}
		[CompilerGenerated]
		set
		{
			_0024qjA = value;
		}
	}

	public int GuildBattleSeasonBattleTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024QjA;
		}
		[CompilerGenerated]
		set
		{
			_0024QjA = value;
		}
	}

	public bool IsJoinCurrentStage
	{
		[CompilerGenerated]
		get
		{
			return _0024rjA;
		}
		[CompilerGenerated]
		set
		{
			_0024rjA = value;
		}
	}

	public bool IsUrgeAttack
	{
		[CompilerGenerated]
		get
		{
			return _0024RjA;
		}
		[CompilerGenerated]
		set
		{
			_0024RjA = value;
		}
	}
}
