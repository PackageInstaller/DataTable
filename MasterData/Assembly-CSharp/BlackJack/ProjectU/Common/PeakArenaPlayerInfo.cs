using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaPlayerInfo
{
	[CompilerGenerated]
	private bool _0024wKA;

	[CompilerGenerated]
	private int _0024WKA;

	[CompilerGenerated]
	private int _0024xKA;

	[CompilerGenerated]
	private int _0024XKA;

	[CompilerGenerated]
	private int _0024yKA;

	[CompilerGenerated]
	private int _0024YKA;

	[CompilerGenerated]
	private int _0024zKA;

	[CompilerGenerated]
	private DateTime _0024ZKA;

	[CompilerGenerated]
	private DateTime _0024alA;

	[CompilerGenerated]
	private DateTime _0024AlA;

	[CompilerGenerated]
	private int _0024blA;

	[CompilerGenerated]
	private DateTime _0024BlA;

	[CompilerGenerated]
	private int _0024clA;

	[CompilerGenerated]
	private int _0024ClA;

	[CompilerGenerated]
	private int _0024dlA;

	public List<int> SelectedPublicBoxCharInfos = new List<int>();

	public List<int> SelectedSelfBoxCharInfos = new List<int>();

	public List<int> SelfPreparedCharInfos = new List<int>();

	public List<int> SelectedReInforceIds = new List<int>();

	public List<PeakArenaSelectedPublicBoxCharacterInfo> PublicBoxCharInfos = new List<PeakArenaSelectedPublicBoxCharacterInfo>();

	public Dictionary<int, PeakArenaPublicBoxCharacterCustomInfo> PublicBoxCharCustomInfos = new Dictionary<int, PeakArenaPublicBoxCharacterCustomInfo>();

	public List<int> SelectedSelfBoxCharInfosOfPlus = new List<int>();

	public List<int> SelectedReInforceIdsOfPlus = new List<int>();

	public List<int> SelectedSelfBoxCharInfosOfOldWorld = new List<int>();

	public bool IsInherit
	{
		[CompilerGenerated]
		get
		{
			return _0024wKA;
		}
		[CompilerGenerated]
		set
		{
			_0024wKA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024WKA;
		}
		[CompilerGenerated]
		set
		{
			_0024WKA = value;
		}
	}

	public int PreRankingScore
	{
		[CompilerGenerated]
		get
		{
			return _0024xKA;
		}
		[CompilerGenerated]
		set
		{
			_0024xKA = value;
		}
	}

	public int Hot
	{
		[CompilerGenerated]
		get
		{
			return _0024XKA;
		}
		[CompilerGenerated]
		set
		{
			_0024XKA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024yKA;
		}
		[CompilerGenerated]
		set
		{
			_0024yKA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024YKA;
		}
		[CompilerGenerated]
		set
		{
			_0024YKA = value;
		}
	}

	public int TodaysQuickLeavingCount
	{
		[CompilerGenerated]
		get
		{
			return _0024zKA;
		}
		[CompilerGenerated]
		set
		{
			_0024zKA = value;
		}
	}

	public DateTime MatchmakingBannedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ZKA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZKA = value;
		}
	}

	public DateTime MatchmakingPunishCountTime
	{
		[CompilerGenerated]
		get
		{
			return _0024alA;
		}
		[CompilerGenerated]
		set
		{
			_0024alA = value;
		}
	}

	public DateTime MatchmakingPunishWatchTime
	{
		[CompilerGenerated]
		get
		{
			return _0024AlA;
		}
		[CompilerGenerated]
		set
		{
			_0024AlA = value;
		}
	}

	public int MatchmakingPunishIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024blA;
		}
		[CompilerGenerated]
		set
		{
			_0024blA = value;
		}
	}

	public DateTime GMTMatchmakingBannedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024BlA;
		}
		[CompilerGenerated]
		set
		{
			_0024BlA = value;
		}
	}

	public int SharedBattleRecordTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024clA;
		}
		[CompilerGenerated]
		set
		{
			_0024clA = value;
		}
	}

	public int UseProtectItemType
	{
		[CompilerGenerated]
		get
		{
			return _0024ClA;
		}
		[CompilerGenerated]
		set
		{
			_0024ClA = value;
		}
	}

	public int ActivityProtectItemCount
	{
		[CompilerGenerated]
		get
		{
			return _0024dlA;
		}
		[CompilerGenerated]
		set
		{
			_0024dlA = value;
		}
	}

	public PeakArenaPlayerInfo()
	{
		MatchmakingBannedTime = DateTime.MinValue;
		MatchmakingPunishCountTime = DateTime.MinValue;
		MatchmakingPunishWatchTime = DateTime.MinValue;
		GMTMatchmakingBannedTime = DateTime.MinValue;
	}

	public override string ToString()
	{
		return $"Score:{Score}, PreRankingScore:{PreRankingScore}, Hot:{Hot}, Star:{Star}, Grade:{Grade}, TodaysQuickLeavingCount:{TodaysQuickLeavingCount}, MatchmakingBannedTime:{MatchmakingBannedTime}, SharedBattleRecordTimes:{SharedBattleRecordTimes}";
	}
}
