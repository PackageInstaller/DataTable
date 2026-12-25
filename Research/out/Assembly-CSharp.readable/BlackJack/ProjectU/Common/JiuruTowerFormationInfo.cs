using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class JiuruTowerFormationInfo
{
	[CompilerGenerated]
	private int _0024WJA;

	public HashSet<int> Formations = new HashSet<int>();

	public int SubLevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024WJA;
		}
		[CompilerGenerated]
		set
		{
			_0024WJA = value;
		}
	}

	public JiuruTowerFormationInfo(int p1)
	{
		SubLevelId = p1;
	}
}
