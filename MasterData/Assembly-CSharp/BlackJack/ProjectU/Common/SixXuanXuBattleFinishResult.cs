using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SixXuanXuBattleFinishResult
{
	[CompilerGenerated]
	private int _0024OQA;

	[CompilerGenerated]
	private int _0024pQA;

	[CompilerGenerated]
	private int _0024PQA;

	[CompilerGenerated]
	private bool _0024qQA;

	[CompilerGenerated]
	private bool _0024QQA;

	[CompilerGenerated]
	private List<BagItem> _0024rQA;

	[CompilerGenerated]
	private List<int> _0024RQA;

	[CompilerGenerated]
	private List<int> _0024sQA;

	[CompilerGenerated]
	private int _0024SQA;

	[CompilerGenerated]
	private SixXuanXuLevelRecordInfo _0024tQA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024OQA;
		}
		[CompilerGenerated]
		set
		{
			_0024OQA = value;
		}
	}

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024pQA;
		}
		[CompilerGenerated]
		set
		{
			_0024pQA = value;
		}
	}

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024PQA;
		}
		[CompilerGenerated]
		set
		{
			_0024PQA = value;
		}
	}

	public bool IsFirstComplete
	{
		[CompilerGenerated]
		get
		{
			return _0024qQA;
		}
		[CompilerGenerated]
		set
		{
			_0024qQA = value;
		}
	}

	public bool IsRecordUpdated
	{
		[CompilerGenerated]
		get
		{
			return _0024QQA;
		}
		[CompilerGenerated]
		set
		{
			_0024QQA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024rQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024rQA = value;
		}
	}

	public List<int> UnlockedTalismanIds
	{
		[CompilerGenerated]
		get
		{
			return _0024RQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024RQA = value;
		}
	}

	public List<int> ClaimedDamageRewardStageIds
	{
		[CompilerGenerated]
		get
		{
			return _0024sQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024sQA = value;
		}
	}

	public int RankScore
	{
		[CompilerGenerated]
		get
		{
			return _0024SQA;
		}
		[CompilerGenerated]
		set
		{
			_0024SQA = value;
		}
	}

	public SixXuanXuLevelRecordInfo UpdatedLevelRecord
	{
		[CompilerGenerated]
		get
		{
			return _0024tQA;
		}
		[CompilerGenerated]
		set
		{
			_0024tQA = value;
		}
	}

	public SixXuanXuBattleFinishResult()
	{
		Rewards = new List<BagItem>();
		UnlockedTalismanIds = new List<int>();
		ClaimedDamageRewardStageIds = new List<int>();
	}
}
