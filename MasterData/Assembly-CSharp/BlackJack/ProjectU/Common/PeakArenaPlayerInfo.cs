using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaPlayerInfo
{
	[CompilerGenerated]
	private bool _0024GLA;

	[CompilerGenerated]
	private int _0024hLA;

	[CompilerGenerated]
	private int _0024HLA;

	[CompilerGenerated]
	private int _0024iLA;

	[CompilerGenerated]
	private int _0024ILA;

	[CompilerGenerated]
	private int _0024jLA;

	[CompilerGenerated]
	private int _0024JLA;

	[CompilerGenerated]
	private DateTime _0024kLA;

	[CompilerGenerated]
	private DateTime _0024KLA;

	[CompilerGenerated]
	private DateTime _0024lLA;

	[CompilerGenerated]
	private int _0024LLA;

	[CompilerGenerated]
	private DateTime _0024mLA;

	[CompilerGenerated]
	private int _0024MLA;

	[CompilerGenerated]
	private int _0024nLA;

	[CompilerGenerated]
	private int _0024NLA;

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
			return _0024GLA;
		}
		[CompilerGenerated]
		set
		{
			_0024GLA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024hLA;
		}
		[CompilerGenerated]
		set
		{
			_0024hLA = value;
		}
	}

	public int PreRankingScore
	{
		[CompilerGenerated]
		get
		{
			return _0024HLA;
		}
		[CompilerGenerated]
		set
		{
			_0024HLA = value;
		}
	}

	public int Hot
	{
		[CompilerGenerated]
		get
		{
			return _0024iLA;
		}
		[CompilerGenerated]
		set
		{
			_0024iLA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024ILA;
		}
		[CompilerGenerated]
		set
		{
			_0024ILA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024jLA;
		}
		[CompilerGenerated]
		set
		{
			_0024jLA = value;
		}
	}

	public int TodaysQuickLeavingCount
	{
		[CompilerGenerated]
		get
		{
			return _0024JLA;
		}
		[CompilerGenerated]
		set
		{
			_0024JLA = value;
		}
	}

	public DateTime MatchmakingBannedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024kLA;
		}
		[CompilerGenerated]
		set
		{
			_0024kLA = value;
		}
	}

	public DateTime MatchmakingPunishCountTime
	{
		[CompilerGenerated]
		get
		{
			return _0024KLA;
		}
		[CompilerGenerated]
		set
		{
			_0024KLA = value;
		}
	}

	public DateTime MatchmakingPunishWatchTime
	{
		[CompilerGenerated]
		get
		{
			return _0024lLA;
		}
		[CompilerGenerated]
		set
		{
			_0024lLA = value;
		}
	}

	public int MatchmakingPunishIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024LLA;
		}
		[CompilerGenerated]
		set
		{
			_0024LLA = value;
		}
	}

	public DateTime GMTMatchmakingBannedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024mLA;
		}
		[CompilerGenerated]
		set
		{
			_0024mLA = value;
		}
	}

	public int SharedBattleRecordTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024MLA;
		}
		[CompilerGenerated]
		set
		{
			_0024MLA = value;
		}
	}

	public int UseProtectItemType
	{
		[CompilerGenerated]
		get
		{
			return _0024nLA;
		}
		[CompilerGenerated]
		set
		{
			_0024nLA = value;
		}
	}

	public int ActivityProtectItemCount
	{
		[CompilerGenerated]
		get
		{
			return _0024NLA;
		}
		[CompilerGenerated]
		set
		{
			_0024NLA = value;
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
