using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BuddhaLevelInfo
{
	[CompilerGenerated]
	private int _0024VbA;

	[CompilerGenerated]
	private int _0024wbA;

	public List<int> CurSelectedOurAffixIds = new List<int>();

	public List<int> CurSelectedEnemyAffixIds = new List<int>();

	public ConfigDataBuddhaAffixLevelInfo Config;

	private readonly int _0024WbA;

	public int Id => _0024WbA;

	public int HighestDifficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024VbA;
		}
		[CompilerGenerated]
		set
		{
			_0024VbA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024wbA;
		}
		[CompilerGenerated]
		set
		{
			_0024wbA = value;
		}
	}

	public BuddhaLevelInfo(int _1)
	{
		_0024WbA = _1;
		Config = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
	}
}
