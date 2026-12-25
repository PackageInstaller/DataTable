using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerTalentInfo
{
	[CompilerGenerated]
	private int _0024zDA;

	[CompilerGenerated]
	private int _0024ZDA;

	public HashSet<int> UnlockedIds = new HashSet<int>();

	public int TalentPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024zDA;
		}
		[CompilerGenerated]
		set
		{
			_0024zDA = value;
		}
	}

	public int UsedTalentPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024ZDA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZDA = value;
		}
	}

	public int TotalGotTalentPoints => TalentPoints + UsedTalentPoints;

	public void _0024qhb()
	{
		TalentPoints = 0;
		UsedTalentPoints = 0;
		UnlockedIds.Clear();
	}
}
