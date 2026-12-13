using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SixXuanXuEntryInfo
{
	[CompilerGenerated]
	private int _0024gQA;

	[CompilerGenerated]
	private HashSet<int> _0024GQA;

	[CompilerGenerated]
	private Dictionary<int, SixXuanXuLevelRecordInfo> _0024hQA;

	[CompilerGenerated]
	private HashSet<int> _0024HQA;

	[CompilerGenerated]
	private List<int> _0024iQA;

	[CompilerGenerated]
	private HashSet<int> _0024IQA;

	[CompilerGenerated]
	private int _0024jQA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024gQA;
		}
		[CompilerGenerated]
		set
		{
			_0024gQA = value;
		}
	}

	public HashSet<int> CompletedLevelIds
	{
		[CompilerGenerated]
		get
		{
			return _0024GQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024GQA = value;
		}
	}

	public Dictionary<int, SixXuanXuLevelRecordInfo> LevelRecords
	{
		[CompilerGenerated]
		get
		{
			return _0024hQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024hQA = value;
		}
	}

	public HashSet<int> UnlockedTalismanIds
	{
		[CompilerGenerated]
		get
		{
			return _0024HQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024HQA = value;
		}
	}

	public List<int> EquippedTalismanIds
	{
		[CompilerGenerated]
		get
		{
			return _0024iQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024iQA = value;
		}
	}

	public HashSet<int> ClaimedDamageRewardStageIds
	{
		[CompilerGenerated]
		get
		{
			return _0024IQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024IQA = value;
		}
	}

	public int LastRankScore
	{
		[CompilerGenerated]
		get
		{
			return _0024jQA;
		}
		[CompilerGenerated]
		set
		{
			_0024jQA = value;
		}
	}

	public SixXuanXuEntryInfo()
	{
		CompletedLevelIds = new HashSet<int>();
		LevelRecords = new Dictionary<int, SixXuanXuLevelRecordInfo>();
		UnlockedTalismanIds = new HashSet<int>();
		EquippedTalismanIds = new List<int>();
		ClaimedDamageRewardStageIds = new HashSet<int>();
	}
}
