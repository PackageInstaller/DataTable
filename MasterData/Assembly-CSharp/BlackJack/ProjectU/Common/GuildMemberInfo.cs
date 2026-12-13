using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class GuildMemberInfo
{
	[CompilerGenerated]
	private string _0024TIA;

	[CompilerGenerated]
	private UserSummary _0024uIA;

	[CompilerGenerated]
	private int _0024UIA;

	[CompilerGenerated]
	private GuildTitle _0024vIA;

	[CompilerGenerated]
	private DateTime _0024VIA;

	[CompilerGenerated]
	private int _0024wIA;

	[CompilerGenerated]
	private int _0024WIA;

	[CompilerGenerated]
	private int _0024xIA;

	[CompilerGenerated]
	private int _0024XIA;

	[CompilerGenerated]
	private int _0024yIA;

	[CompilerGenerated]
	private int _0024YIA;

	[CompilerGenerated]
	private bool _0024zIA;

	[CompilerGenerated]
	private bool _0024ZIA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024TIA;
		}
		[CompilerGenerated]
		set
		{
			_0024TIA = value;
		}
	}

	public UserSummary Summary
	{
		[CompilerGenerated]
		get
		{
			return _0024uIA;
		}
		[CompilerGenerated]
		set
		{
			_0024uIA = value;
		}
	}

	public int EnergyConsume
	{
		[CompilerGenerated]
		get
		{
			return _0024UIA;
		}
		[CompilerGenerated]
		set
		{
			_0024UIA = value;
		}
	}

	public int ActivityPoint => EnergyConsume + GuildBattleWeekScore / ConfigDataLoader.Instance.GetGuildActivityExchangeRatio();

	public GuildTitle Title
	{
		[CompilerGenerated]
		get
		{
			return _0024vIA;
		}
		[CompilerGenerated]
		set
		{
			_0024vIA = value;
		}
	}

	public DateTime JoinTime
	{
		[CompilerGenerated]
		get
		{
			return _0024VIA;
		}
		[CompilerGenerated]
		set
		{
			_0024VIA = value;
		}
	}

	public int WeekDonationCrystal
	{
		[CompilerGenerated]
		get
		{
			return _0024wIA;
		}
		[CompilerGenerated]
		set
		{
			_0024wIA = value;
		}
	}

	public int WeekDonationItem
	{
		[CompilerGenerated]
		get
		{
			return _0024WIA;
		}
		[CompilerGenerated]
		set
		{
			_0024WIA = value;
		}
	}

	public int GuildBattleWeekScore
	{
		[CompilerGenerated]
		get
		{
			return _0024xIA;
		}
		[CompilerGenerated]
		set
		{
			_0024xIA = value;
		}
	}

	public int GuildBattleSeasonScore
	{
		[CompilerGenerated]
		get
		{
			return _0024XIA;
		}
		[CompilerGenerated]
		set
		{
			_0024XIA = value;
		}
	}

	public int GuildBattleStageBattleTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024yIA;
		}
		[CompilerGenerated]
		set
		{
			_0024yIA = value;
		}
	}

	public int GuildBattleSeasonBattleTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024YIA;
		}
		[CompilerGenerated]
		set
		{
			_0024YIA = value;
		}
	}

	public bool IsJoinCurrentStage
	{
		[CompilerGenerated]
		get
		{
			return _0024zIA;
		}
		[CompilerGenerated]
		set
		{
			_0024zIA = value;
		}
	}

	public bool IsUrgeAttack
	{
		[CompilerGenerated]
		get
		{
			return _0024ZIA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZIA = value;
		}
	}
}
