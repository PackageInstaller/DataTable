using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WuDaoCupEntryInfo
{
	[CompilerGenerated]
	private int _0024PuA;

	[CompilerGenerated]
	private int _0024quA;

	[CompilerGenerated]
	private int _0024QuA;

	[CompilerGenerated]
	private HashSet<int> _0024ruA = new HashSet<int>();

	[CompilerGenerated]
	private Dictionary<int, WuDaoCupSectPassRecord> _0024RuA = new Dictionary<int, WuDaoCupSectPassRecord>();

	[CompilerGenerated]
	private HashSet<RewardSlotKey> _0024suA = new HashSet<RewardSlotKey>();

	[CompilerGenerated]
	private Dictionary<int, int> _0024SuA = new Dictionary<int, int>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024PuA;
		}
		[CompilerGenerated]
		set
		{
			_0024PuA = value;
		}
	}

	public int CurrentDifficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024quA;
		}
		[CompilerGenerated]
		set
		{
			_0024quA = value;
		}
	}

	public int ProsperityLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024QuA;
		}
		[CompilerGenerated]
		set
		{
			_0024QuA = value;
		}
	}

	public HashSet<int> FinishedLevels
	{
		[CompilerGenerated]
		get
		{
			return _0024ruA;
		}
		[CompilerGenerated]
		set
		{
			_0024ruA = value;
		}
	}

	public Dictionary<int, WuDaoCupSectPassRecord> PassedSectMax
	{
		[CompilerGenerated]
		get
		{
			return _0024RuA;
		}
		[CompilerGenerated]
		set
		{
			_0024RuA = value;
		}
	}

	public HashSet<RewardSlotKey> RewardedSlots
	{
		[CompilerGenerated]
		get
		{
			return _0024suA;
		}
		[CompilerGenerated]
		set
		{
			_0024suA = value;
		}
	}

	public Dictionary<int, int> ChampionBySect
	{
		[CompilerGenerated]
		get
		{
			return _0024SuA;
		}
		[CompilerGenerated]
		set
		{
			_0024SuA = value;
		}
	}

	public WuDaoCupEntryInfo()
	{
		ProsperityLevel = 1;
	}

	public void _0024hnb()
	{
		ProsperityLevel = 1;
		FinishedLevels.Clear();
		ChampionBySect.Clear();
	}

	public bool _0024Hnb()
	{
		return FinishedLevels.Count > 0;
	}
}
