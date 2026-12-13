using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenSelectCardInfo
{
	[CompilerGenerated]
	private Dictionary<int, SouShenCardPoolInfo> _0024eSA;

	[CompilerGenerated]
	private Dictionary<SouShenSelectCardPoolType, int> _0024ESA;

	public Dictionary<int, SouShenCardPoolInfo> CardPools
	{
		[CompilerGenerated]
		get
		{
			return _0024eSA;
		}
		[CompilerGenerated]
		private set
		{
			_0024eSA = value;
		}
	}

	public Dictionary<SouShenSelectCardPoolType, int> ContinuousSelectTimesWithoutRare
	{
		[CompilerGenerated]
		get
		{
			return _0024ESA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ESA = value;
		}
	}

	public SouShenSelectCardInfo()
	{
		CardPools = new Dictionary<int, SouShenCardPoolInfo>();
		ContinuousSelectTimesWithoutRare = new Dictionary<SouShenSelectCardPoolType, int>(EqualityComparer.s_souShenSelectCardPoolTypeComparer);
	}
}
