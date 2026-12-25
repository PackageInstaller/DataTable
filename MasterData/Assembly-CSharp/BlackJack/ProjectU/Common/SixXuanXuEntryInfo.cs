using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SixXuanXuEntryInfo
{
	[CompilerGenerated]
	private int _0024JRA;

	[CompilerGenerated]
	private HashSet<int> _0024kRA;

	[CompilerGenerated]
	private Dictionary<int, SixXuanXuLevelRecordInfo> _0024KRA;

	[CompilerGenerated]
	private HashSet<int> _0024lRA;

	[CompilerGenerated]
	private List<int> _0024LRA;

	[CompilerGenerated]
	private HashSet<int> _0024mRA;

	[CompilerGenerated]
	private int _0024MRA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024JRA;
		}
		[CompilerGenerated]
		set
		{
			_0024JRA = value;
		}
	}

	public HashSet<int> CompletedLevelIds
	{
		[CompilerGenerated]
		get
		{
			return _0024kRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024kRA = value;
		}
	}

	public Dictionary<int, SixXuanXuLevelRecordInfo> LevelRecords
	{
		[CompilerGenerated]
		get
		{
			return _0024KRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024KRA = value;
		}
	}

	public HashSet<int> UnlockedTalismanIds
	{
		[CompilerGenerated]
		get
		{
			return _0024lRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024lRA = value;
		}
	}

	public List<int> EquippedTalismanIds
	{
		[CompilerGenerated]
		get
		{
			return _0024LRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024LRA = value;
		}
	}

	public HashSet<int> ClaimedDamageRewardStageIds
	{
		[CompilerGenerated]
		get
		{
			return _0024mRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024mRA = value;
		}
	}

	public int LastRankScore
	{
		[CompilerGenerated]
		get
		{
			return _0024MRA;
		}
		[CompilerGenerated]
		set
		{
			_0024MRA = value;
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
