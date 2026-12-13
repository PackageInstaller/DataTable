using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SixXuanXuBattleFinishResult
{
	[CompilerGenerated]
	private int _0024zrA;

	[CompilerGenerated]
	private int _0024ZrA;

	[CompilerGenerated]
	private int _0024aRA;

	[CompilerGenerated]
	private bool _0024ARA;

	[CompilerGenerated]
	private bool _0024bRA;

	[CompilerGenerated]
	private List<BagItem> _0024BRA;

	[CompilerGenerated]
	private List<int> _0024cRA;

	[CompilerGenerated]
	private List<int> _0024CRA;

	[CompilerGenerated]
	private int _0024dRA;

	[CompilerGenerated]
	private SixXuanXuLevelRecordInfo _0024DRA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024zrA;
		}
		[CompilerGenerated]
		set
		{
			_0024zrA = value;
		}
	}

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZrA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZrA = value;
		}
	}

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024aRA;
		}
		[CompilerGenerated]
		set
		{
			_0024aRA = value;
		}
	}

	public bool IsFirstComplete
	{
		[CompilerGenerated]
		get
		{
			return _0024ARA;
		}
		[CompilerGenerated]
		set
		{
			_0024ARA = value;
		}
	}

	public bool IsRecordUpdated
	{
		[CompilerGenerated]
		get
		{
			return _0024bRA;
		}
		[CompilerGenerated]
		set
		{
			_0024bRA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024BRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024BRA = value;
		}
	}

	public List<int> UnlockedTalismanIds
	{
		[CompilerGenerated]
		get
		{
			return _0024cRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024cRA = value;
		}
	}

	public List<int> ClaimedDamageRewardStageIds
	{
		[CompilerGenerated]
		get
		{
			return _0024CRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024CRA = value;
		}
	}

	public int RankScore
	{
		[CompilerGenerated]
		get
		{
			return _0024dRA;
		}
		[CompilerGenerated]
		set
		{
			_0024dRA = value;
		}
	}

	public SixXuanXuLevelRecordInfo UpdatedLevelRecord
	{
		[CompilerGenerated]
		get
		{
			return _0024DRA;
		}
		[CompilerGenerated]
		set
		{
			_0024DRA = value;
		}
	}

	public SixXuanXuBattleFinishResult()
	{
		Rewards = new List<BagItem>();
		UnlockedTalismanIds = new List<int>();
		ClaimedDamageRewardStageIds = new List<int>();
	}
}
