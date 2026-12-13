using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class GuildMemberInfo
{
	[CompilerGenerated]
	private string _0024QIA;

	[CompilerGenerated]
	private UserSummary _0024rIA;

	[CompilerGenerated]
	private int _0024RIA;

	[CompilerGenerated]
	private GuildTitle _0024sIA;

	[CompilerGenerated]
	private DateTime _0024SIA;

	[CompilerGenerated]
	private int _0024tIA;

	[CompilerGenerated]
	private int _0024TIA;

	[CompilerGenerated]
	private int _0024uIA;

	[CompilerGenerated]
	private int _0024UIA;

	[CompilerGenerated]
	private int _0024vIA;

	[CompilerGenerated]
	private int _0024VIA;

	[CompilerGenerated]
	private bool _0024wIA;

	[CompilerGenerated]
	private bool _0024WIA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024QIA;
		}
		[CompilerGenerated]
		set
		{
			_0024QIA = value;
		}
	}

	public UserSummary Summary
	{
		[CompilerGenerated]
		get
		{
			return _0024rIA;
		}
		[CompilerGenerated]
		set
		{
			_0024rIA = value;
		}
	}

	public int EnergyConsume
	{
		[CompilerGenerated]
		get
		{
			return _0024RIA;
		}
		[CompilerGenerated]
		set
		{
			_0024RIA = value;
		}
	}

	public int ActivityPoint => EnergyConsume + GuildBattleWeekScore / ConfigDataLoader.Instance.GetGuildActivityExchangeRatio();

	public GuildTitle Title
	{
		[CompilerGenerated]
		get
		{
			return _0024sIA;
		}
		[CompilerGenerated]
		set
		{
			_0024sIA = value;
		}
	}

	public DateTime JoinTime
	{
		[CompilerGenerated]
		get
		{
			return _0024SIA;
		}
		[CompilerGenerated]
		set
		{
			_0024SIA = value;
		}
	}

	public int WeekDonationCrystal
	{
		[CompilerGenerated]
		get
		{
			return _0024tIA;
		}
		[CompilerGenerated]
		set
		{
			_0024tIA = value;
		}
	}

	public int WeekDonationItem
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

	public int GuildBattleWeekScore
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

	public int GuildBattleSeasonScore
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

	public int GuildBattleStageBattleTimes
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

	public int GuildBattleSeasonBattleTimes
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

	public bool IsJoinCurrentStage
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

	public bool IsUrgeAttack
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
}
