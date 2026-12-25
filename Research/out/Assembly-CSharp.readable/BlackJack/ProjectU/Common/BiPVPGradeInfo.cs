using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BiPVPGradeInfo
{
	[CompilerGenerated]
	private int _0024HZ;

	[CompilerGenerated]
	private List<BiPVPRoudInfo> _0024iZ;

	public int Adjustment
	{
		[CompilerGenerated]
		get
		{
			return _0024HZ;
		}
		[CompilerGenerated]
		set
		{
			_0024HZ = value;
		}
	}

	public List<BiPVPRoudInfo> BiRoundInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024iZ;
		}
		[CompilerGenerated]
		private set
		{
			_0024iZ = value;
		}
	}

	public BiPVPGradeInfo()
	{
		BiRoundInfos = new List<BiPVPRoudInfo>();
	}

	public int _0024ofb(int p1)
	{
		int num = 0;
		foreach (BiPVPRoudInfo biRoundInfo in BiRoundInfos)
		{
			if (biRoundInfo.Round < p1)
			{
				num += biRoundInfo.RoundHurt;
			}
		}
		return num;
	}

	public int _0024Ofb(int p1)
	{
		int num = 0;
		foreach (BiPVPRoudInfo biRoundInfo in BiRoundInfos)
		{
			if (biRoundInfo.Round < p1)
			{
				num += biRoundInfo.RoundDamage;
			}
		}
		return num;
	}
}
