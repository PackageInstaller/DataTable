using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerTalentInfo
{
	[CompilerGenerated]
	private int _0024hDA;

	[CompilerGenerated]
	private int _0024HDA;

	public HashSet<int> UnlockedIds = new HashSet<int>();

	public int TalentPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024hDA;
		}
		[CompilerGenerated]
		set
		{
			_0024hDA = value;
		}
	}

	public int UsedTalentPoints
	{
		[CompilerGenerated]
		get
		{
			return _0024HDA;
		}
		[CompilerGenerated]
		set
		{
			_0024HDA = value;
		}
	}

	public int TotalGotTalentPoints => TalentPoints + UsedTalentPoints;

	public void _0024kGb()
	{
		TalentPoints = 0;
		UsedTalentPoints = 0;
		UnlockedIds.Clear();
	}
}
