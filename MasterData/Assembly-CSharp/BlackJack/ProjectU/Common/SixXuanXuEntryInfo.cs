using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SixXuanXuEntryInfo
{
	[CompilerGenerated]
	private int _0024QrA;

	[CompilerGenerated]
	private HashSet<int> _0024rrA;

	[CompilerGenerated]
	private Dictionary<int, SixXuanXuLevelRecordInfo> _0024RrA;

	[CompilerGenerated]
	private HashSet<int> _0024srA;

	[CompilerGenerated]
	private List<int> _0024SrA;

	[CompilerGenerated]
	private HashSet<int> _0024trA;

	[CompilerGenerated]
	private int _0024TrA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024QrA;
		}
		[CompilerGenerated]
		set
		{
			_0024QrA = value;
		}
	}

	public HashSet<int> CompletedLevelIds
	{
		[CompilerGenerated]
		get
		{
			return _0024rrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024rrA = value;
		}
	}

	public Dictionary<int, SixXuanXuLevelRecordInfo> LevelRecords
	{
		[CompilerGenerated]
		get
		{
			return _0024RrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024RrA = value;
		}
	}

	public HashSet<int> UnlockedTalismanIds
	{
		[CompilerGenerated]
		get
		{
			return _0024srA;
		}
		[CompilerGenerated]
		private set
		{
			_0024srA = value;
		}
	}

	public List<int> EquippedTalismanIds
	{
		[CompilerGenerated]
		get
		{
			return _0024SrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024SrA = value;
		}
	}

	public HashSet<int> ClaimedDamageRewardStageIds
	{
		[CompilerGenerated]
		get
		{
			return _0024trA;
		}
		[CompilerGenerated]
		private set
		{
			_0024trA = value;
		}
	}

	public int LastRankScore
	{
		[CompilerGenerated]
		get
		{
			return _0024TrA;
		}
		[CompilerGenerated]
		set
		{
			_0024TrA = value;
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
