using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GDTribulationBattleResult
{
	[CompilerGenerated]
	private int _0024JGA;

	[CompilerGenerated]
	private bool _0024kGA;

	[CompilerGenerated]
	private List<BagItem> _0024KGA;

	[CompilerGenerated]
	private List<int> _0024lGA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024LGA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024JGA;
		}
		[CompilerGenerated]
		set
		{
			_0024JGA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024kGA;
		}
		[CompilerGenerated]
		set
		{
			_0024kGA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024KGA;
		}
		[CompilerGenerated]
		set
		{
			_0024KGA = value;
		}
	}

	public List<int> AchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024lGA;
		}
		[CompilerGenerated]
		set
		{
			_0024lGA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024LGA;
		}
		[CompilerGenerated]
		set
		{
			_0024LGA = value;
		}
	}

	public GDTribulationBattleResult()
	{
		AchievementIds = new List<int>();
	}
}
