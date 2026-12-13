using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BiPVPGradeInfo
{
	[CompilerGenerated]
	private int _0024Pz;

	[CompilerGenerated]
	private List<BiPVPRoudInfo> _0024qz;

	public int Adjustment
	{
		[CompilerGenerated]
		get
		{
			return _0024Pz;
		}
		[CompilerGenerated]
		set
		{
			_0024Pz = value;
		}
	}

	public List<BiPVPRoudInfo> BiRoundInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024qz;
		}
		[CompilerGenerated]
		private set
		{
			_0024qz = value;
		}
	}

	public BiPVPGradeInfo()
	{
		BiRoundInfos = new List<BiPVPRoudInfo>();
	}

	public int _0024iEb(int _1)
	{
		int num = 0;
		foreach (BiPVPRoudInfo biRoundInfo in BiRoundInfos)
		{
			if (biRoundInfo.Round < _1)
			{
				num += biRoundInfo.RoundHurt;
			}
		}
		return num;
	}

	public int _0024IEb(int _1)
	{
		int num = 0;
		foreach (BiPVPRoudInfo biRoundInfo in BiRoundInfos)
		{
			if (biRoundInfo.Round < _1)
			{
				num += biRoundInfo.RoundDamage;
			}
		}
		return num;
	}
}
