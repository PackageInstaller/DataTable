using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WuDaoCupEntryInfo
{
	[CompilerGenerated]
	private int _0024GwA;

	[CompilerGenerated]
	private int _0024hwA;

	[CompilerGenerated]
	private int _0024HwA;

	[CompilerGenerated]
	private HashSet<int> _0024iwA = new HashSet<int>();

	[CompilerGenerated]
	private Dictionary<int, WuDaoCupSectPassRecord> _0024IwA = new Dictionary<int, WuDaoCupSectPassRecord>();

	[CompilerGenerated]
	private HashSet<RewardSlotKey> _0024jwA = new HashSet<RewardSlotKey>();

	[CompilerGenerated]
	private Dictionary<int, int> _0024JwA = new Dictionary<int, int>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024GwA;
		}
		[CompilerGenerated]
		set
		{
			_0024GwA = value;
		}
	}

	public int CurrentDifficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024hwA;
		}
		[CompilerGenerated]
		set
		{
			_0024hwA = value;
		}
	}

	public int ProsperityLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024HwA;
		}
		[CompilerGenerated]
		set
		{
			_0024HwA = value;
		}
	}

	public HashSet<int> FinishedLevels
	{
		[CompilerGenerated]
		get
		{
			return _0024iwA;
		}
		[CompilerGenerated]
		set
		{
			_0024iwA = value;
		}
	}

	public Dictionary<int, WuDaoCupSectPassRecord> PassedSectMax
	{
		[CompilerGenerated]
		get
		{
			return _0024IwA;
		}
		[CompilerGenerated]
		set
		{
			_0024IwA = value;
		}
	}

	public HashSet<RewardSlotKey> RewardedSlots
	{
		[CompilerGenerated]
		get
		{
			return _0024jwA;
		}
		[CompilerGenerated]
		set
		{
			_0024jwA = value;
		}
	}

	public Dictionary<int, int> ChampionBySect
	{
		[CompilerGenerated]
		get
		{
			return _0024JwA;
		}
		[CompilerGenerated]
		set
		{
			_0024JwA = value;
		}
	}

	public WuDaoCupEntryInfo()
	{
		ProsperityLevel = 1;
	}

	public void _0024Knb()
	{
		ProsperityLevel = 1;
		FinishedLevels.Clear();
		ChampionBySect.Clear();
	}

	public bool _0024lnb()
	{
		return FinishedLevels.Count > 0;
	}
}
