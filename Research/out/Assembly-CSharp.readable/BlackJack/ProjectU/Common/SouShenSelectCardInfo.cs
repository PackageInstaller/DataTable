using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenSelectCardInfo
{
	[CompilerGenerated]
	private Dictionary<int, SouShenCardPoolInfo> _0024xSA;

	[CompilerGenerated]
	private Dictionary<SouShenSelectCardPoolType, int> _0024XSA;

	public Dictionary<int, SouShenCardPoolInfo> CardPools
	{
		[CompilerGenerated]
		get
		{
			return _0024xSA;
		}
		[CompilerGenerated]
		private set
		{
			_0024xSA = value;
		}
	}

	public Dictionary<SouShenSelectCardPoolType, int> ContinuousSelectTimesWithoutRare
	{
		[CompilerGenerated]
		get
		{
			return _0024XSA;
		}
		[CompilerGenerated]
		private set
		{
			_0024XSA = value;
		}
	}

	public SouShenSelectCardInfo()
	{
		CardPools = new Dictionary<int, SouShenCardPoolInfo>();
		ContinuousSelectTimesWithoutRare = new Dictionary<SouShenSelectCardPoolType, int>(EqualityComparer.s_souShenSelectCardPoolTypeComparer);
	}
}
