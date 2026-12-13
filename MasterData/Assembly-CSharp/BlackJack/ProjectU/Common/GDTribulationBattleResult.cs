using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GDTribulationBattleResult
{
	[CompilerGenerated]
	private int _0024OgA;

	[CompilerGenerated]
	private bool _0024pgA;

	[CompilerGenerated]
	private List<BagItem> _0024PgA;

	[CompilerGenerated]
	private List<int> _0024qgA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024QgA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024OgA;
		}
		[CompilerGenerated]
		set
		{
			_0024OgA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024pgA;
		}
		[CompilerGenerated]
		set
		{
			_0024pgA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024PgA;
		}
		[CompilerGenerated]
		set
		{
			_0024PgA = value;
		}
	}

	public List<int> AchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024qgA;
		}
		[CompilerGenerated]
		set
		{
			_0024qgA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024QgA;
		}
		[CompilerGenerated]
		set
		{
			_0024QgA = value;
		}
	}

	public GDTribulationBattleResult()
	{
		AchievementIds = new List<int>();
	}
}
