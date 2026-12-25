using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaPlayerInfo
{
	[CompilerGenerated]
	private bool _0024ZLA;

	[CompilerGenerated]
	private int _0024amA;

	[CompilerGenerated]
	private int _0024AmA;

	[CompilerGenerated]
	private int _0024bmA;

	[CompilerGenerated]
	private int _0024BmA;

	[CompilerGenerated]
	private int _0024cmA;

	[CompilerGenerated]
	private int _0024CmA;

	[CompilerGenerated]
	private DateTime _0024dmA;

	[CompilerGenerated]
	private DateTime _0024DmA;

	[CompilerGenerated]
	private DateTime _0024emA;

	[CompilerGenerated]
	private int _0024EmA;

	[CompilerGenerated]
	private DateTime _0024fmA;

	[CompilerGenerated]
	private int _0024FmA;

	[CompilerGenerated]
	private int _0024gmA;

	[CompilerGenerated]
	private int _0024GmA;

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
			return _0024ZLA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZLA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024amA;
		}
		[CompilerGenerated]
		set
		{
			_0024amA = value;
		}
	}

	public int PreRankingScore
	{
		[CompilerGenerated]
		get
		{
			return _0024AmA;
		}
		[CompilerGenerated]
		set
		{
			_0024AmA = value;
		}
	}

	public int Hot
	{
		[CompilerGenerated]
		get
		{
			return _0024bmA;
		}
		[CompilerGenerated]
		set
		{
			_0024bmA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024BmA;
		}
		[CompilerGenerated]
		set
		{
			_0024BmA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024cmA;
		}
		[CompilerGenerated]
		set
		{
			_0024cmA = value;
		}
	}

	public int TodaysQuickLeavingCount
	{
		[CompilerGenerated]
		get
		{
			return _0024CmA;
		}
		[CompilerGenerated]
		set
		{
			_0024CmA = value;
		}
	}

	public DateTime MatchmakingBannedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024dmA;
		}
		[CompilerGenerated]
		set
		{
			_0024dmA = value;
		}
	}

	public DateTime MatchmakingPunishCountTime
	{
		[CompilerGenerated]
		get
		{
			return _0024DmA;
		}
		[CompilerGenerated]
		set
		{
			_0024DmA = value;
		}
	}

	public DateTime MatchmakingPunishWatchTime
	{
		[CompilerGenerated]
		get
		{
			return _0024emA;
		}
		[CompilerGenerated]
		set
		{
			_0024emA = value;
		}
	}

	public int MatchmakingPunishIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024EmA;
		}
		[CompilerGenerated]
		set
		{
			_0024EmA = value;
		}
	}

	public DateTime GMTMatchmakingBannedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024fmA;
		}
		[CompilerGenerated]
		set
		{
			_0024fmA = value;
		}
	}

	public int SharedBattleRecordTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024FmA;
		}
		[CompilerGenerated]
		set
		{
			_0024FmA = value;
		}
	}

	public int UseProtectItemType
	{
		[CompilerGenerated]
		get
		{
			return _0024gmA;
		}
		[CompilerGenerated]
		set
		{
			_0024gmA = value;
		}
	}

	public int ActivityProtectItemCount
	{
		[CompilerGenerated]
		get
		{
			return _0024GmA;
		}
		[CompilerGenerated]
		set
		{
			_0024GmA = value;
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
