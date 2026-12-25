using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BuddhaLevelInfo
{
	[CompilerGenerated]
	private int _0024QBA;

	[CompilerGenerated]
	private int _0024rBA;

	public List<int> CurSelectedOurAffixIds = new List<int>();

	public List<int> CurSelectedEnemyAffixIds = new List<int>();

	public ConfigDataBuddhaAffixLevelInfo Config;

	private readonly int _0024RBA;

	public int Id => _0024RBA;

	public int HighestDifficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024QBA;
		}
		[CompilerGenerated]
		set
		{
			_0024QBA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024rBA;
		}
		[CompilerGenerated]
		set
		{
			_0024rBA = value;
		}
	}

	public BuddhaLevelInfo(int p1)
	{
		_0024RBA = p1;
		Config = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
	}
}
