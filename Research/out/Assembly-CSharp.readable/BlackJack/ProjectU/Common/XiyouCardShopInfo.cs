using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouCardShopInfo
{
	[CompilerGenerated]
	private XiyouOpenedCardPackInfo _0024VWA;

	[CompilerGenerated]
	private int _0024wWA;

	public Dictionary<int, int> PackId2Count = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024WWA;

	public XiyouOpenedCardPackInfo OpenedPackInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024VWA;
		}
		[CompilerGenerated]
		set
		{
			_0024VWA = value;
		}
	}

	public int PackCoinCount
	{
		[CompilerGenerated]
		get
		{
			return _0024wWA;
		}
		[CompilerGenerated]
		set
		{
			_0024wWA = value;
		}
	}

	public int CustomizeCardTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024WWA;
		}
		[CompilerGenerated]
		set
		{
			_0024WWA = value;
		}
	}
}
