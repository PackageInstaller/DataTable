using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class JiuruTowerFormationInfo
{
	[CompilerGenerated]
	private int _0024BJA;

	public HashSet<int> Formations = new HashSet<int>();

	public int SubLevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024BJA;
		}
		[CompilerGenerated]
		set
		{
			_0024BJA = value;
		}
	}

	public JiuruTowerFormationInfo(int _1)
	{
		SubLevelId = _1;
	}
}
