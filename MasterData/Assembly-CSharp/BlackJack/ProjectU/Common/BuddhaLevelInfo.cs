using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BuddhaLevelInfo
{
	[CompilerGenerated]
	private int _0024YbA;

	[CompilerGenerated]
	private int _0024zbA;

	public List<int> CurSelectedOurAffixIds = new List<int>();

	public List<int> CurSelectedEnemyAffixIds = new List<int>();

	public ConfigDataBuddhaAffixLevelInfo Config;

	private readonly int _0024ZbA;

	public int Id => _0024ZbA;

	public int HighestDifficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024YbA;
		}
		[CompilerGenerated]
		set
		{
			_0024YbA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024zbA;
		}
		[CompilerGenerated]
		set
		{
			_0024zbA = value;
		}
	}

	public BuddhaLevelInfo(int _1)
	{
		_0024ZbA = _1;
		Config = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
	}
}
