using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WuDaoCupEntryInfo
{
	[CompilerGenerated]
	private int _0024cWA;

	[CompilerGenerated]
	private int _0024CWA;

	[CompilerGenerated]
	private int _0024dWA;

	[CompilerGenerated]
	private HashSet<int> _0024DWA = new HashSet<int>();

	[CompilerGenerated]
	private Dictionary<int, WuDaoCupSectPassRecord> _0024eWA = new Dictionary<int, WuDaoCupSectPassRecord>();

	[CompilerGenerated]
	private HashSet<RewardSlotKey> _0024EWA = new HashSet<RewardSlotKey>();

	[CompilerGenerated]
	private Dictionary<int, int> _0024fWA = new Dictionary<int, int>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024cWA;
		}
		[CompilerGenerated]
		set
		{
			_0024cWA = value;
		}
	}

	public int CurrentDifficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024CWA;
		}
		[CompilerGenerated]
		set
		{
			_0024CWA = value;
		}
	}

	public int ProsperityLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024dWA;
		}
		[CompilerGenerated]
		set
		{
			_0024dWA = value;
		}
	}

	public HashSet<int> FinishedLevels
	{
		[CompilerGenerated]
		get
		{
			return _0024DWA;
		}
		[CompilerGenerated]
		set
		{
			_0024DWA = value;
		}
	}

	public Dictionary<int, WuDaoCupSectPassRecord> PassedSectMax
	{
		[CompilerGenerated]
		get
		{
			return _0024eWA;
		}
		[CompilerGenerated]
		set
		{
			_0024eWA = value;
		}
	}

	public HashSet<RewardSlotKey> RewardedSlots
	{
		[CompilerGenerated]
		get
		{
			return _0024EWA;
		}
		[CompilerGenerated]
		set
		{
			_0024EWA = value;
		}
	}

	public Dictionary<int, int> ChampionBySect
	{
		[CompilerGenerated]
		get
		{
			return _0024fWA;
		}
		[CompilerGenerated]
		set
		{
			_0024fWA = value;
		}
	}

	public WuDaoCupEntryInfo()
	{
		ProsperityLevel = 1;
	}

	public void _0024QNb()
	{
		ProsperityLevel = 1;
		FinishedLevels.Clear();
		ChampionBySect.Clear();
	}

	public bool _0024rNb()
	{
		return FinishedLevels.Count > 0;
	}
}
