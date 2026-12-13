using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BiPVPGradeInfo
{
	[CompilerGenerated]
	private int _0024Mz;

	[CompilerGenerated]
	private List<BiPVPRoudInfo> _0024nz;

	public int Adjustment
	{
		[CompilerGenerated]
		get
		{
			return _0024Mz;
		}
		[CompilerGenerated]
		set
		{
			_0024Mz = value;
		}
	}

	public List<BiPVPRoudInfo> BiRoundInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024nz;
		}
		[CompilerGenerated]
		private set
		{
			_0024nz = value;
		}
	}

	public BiPVPGradeInfo()
	{
		BiRoundInfos = new List<BiPVPRoudInfo>();
	}

	public int _0024GEb(int _1)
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

	public int _0024hEb(int _1)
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
