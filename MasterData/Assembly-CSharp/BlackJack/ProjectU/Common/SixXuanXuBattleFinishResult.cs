using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SixXuanXuBattleFinishResult
{
	[CompilerGenerated]
	private int _0024sRA;

	[CompilerGenerated]
	private int _0024SRA;

	[CompilerGenerated]
	private int _0024tRA;

	[CompilerGenerated]
	private bool _0024TRA;

	[CompilerGenerated]
	private bool _0024uRA;

	[CompilerGenerated]
	private List<BagItem> _0024URA;

	[CompilerGenerated]
	private List<int> _0024vRA;

	[CompilerGenerated]
	private List<int> _0024VRA;

	[CompilerGenerated]
	private int _0024wRA;

	[CompilerGenerated]
	private SixXuanXuLevelRecordInfo _0024WRA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024sRA;
		}
		[CompilerGenerated]
		set
		{
			_0024sRA = value;
		}
	}

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024SRA;
		}
		[CompilerGenerated]
		set
		{
			_0024SRA = value;
		}
	}

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024tRA;
		}
		[CompilerGenerated]
		set
		{
			_0024tRA = value;
		}
	}

	public bool IsFirstComplete
	{
		[CompilerGenerated]
		get
		{
			return _0024TRA;
		}
		[CompilerGenerated]
		set
		{
			_0024TRA = value;
		}
	}

	public bool IsRecordUpdated
	{
		[CompilerGenerated]
		get
		{
			return _0024uRA;
		}
		[CompilerGenerated]
		set
		{
			_0024uRA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024URA;
		}
		[CompilerGenerated]
		private set
		{
			_0024URA = value;
		}
	}

	public List<int> UnlockedTalismanIds
	{
		[CompilerGenerated]
		get
		{
			return _0024vRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024vRA = value;
		}
	}

	public List<int> ClaimedDamageRewardStageIds
	{
		[CompilerGenerated]
		get
		{
			return _0024VRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024VRA = value;
		}
	}

	public int RankScore
	{
		[CompilerGenerated]
		get
		{
			return _0024wRA;
		}
		[CompilerGenerated]
		set
		{
			_0024wRA = value;
		}
	}

	public SixXuanXuLevelRecordInfo UpdatedLevelRecord
	{
		[CompilerGenerated]
		get
		{
			return _0024WRA;
		}
		[CompilerGenerated]
		set
		{
			_0024WRA = value;
		}
	}

	public SixXuanXuBattleFinishResult()
	{
		Rewards = new List<BagItem>();
		UnlockedTalismanIds = new List<int>();
		ClaimedDamageRewardStageIds = new List<int>();
	}
}
