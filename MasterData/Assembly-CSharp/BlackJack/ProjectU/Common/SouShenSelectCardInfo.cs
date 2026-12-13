using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenSelectCardInfo
{
	[CompilerGenerated]
	private Dictionary<int, SouShenCardPoolInfo> _0024TRA;

	[CompilerGenerated]
	private Dictionary<SouShenSelectCardPoolType, int> _0024uRA;

	public Dictionary<int, SouShenCardPoolInfo> CardPools
	{
		[CompilerGenerated]
		get
		{
			return _0024TRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024TRA = value;
		}
	}

	public Dictionary<SouShenSelectCardPoolType, int> ContinuousSelectTimesWithoutRare
	{
		[CompilerGenerated]
		get
		{
			return _0024uRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024uRA = value;
		}
	}

	public SouShenSelectCardInfo()
	{
		CardPools = new Dictionary<int, SouShenCardPoolInfo>();
		ContinuousSelectTimesWithoutRare = new Dictionary<SouShenSelectCardPoolType, int>(EqualityComparer.s_souShenSelectCardPoolTypeComparer);
	}
}
