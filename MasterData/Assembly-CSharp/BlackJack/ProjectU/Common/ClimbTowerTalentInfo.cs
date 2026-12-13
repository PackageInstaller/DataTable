using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerTalentInfo
{
	[CompilerGenerated]
	private int _0024eDA;

	[CompilerGenerated]
	private int _0024EDA;

	public HashSet<int> UnlockedIds = new HashSet<int>();

	public int TalentPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024eDA;
		}
		[CompilerGenerated]
		set
		{
			_0024eDA = value;
		}
	}

	public int UsedTalentPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024EDA;
		}
		[CompilerGenerated]
		set
		{
			_0024EDA = value;
		}
	}

	public int TotalGotTalentPoints => TalentPoints + UsedTalentPoints;

	public void _0024HGb()
	{
		TalentPoints = 0;
		UsedTalentPoints = 0;
		UnlockedIds.Clear();
	}
}
