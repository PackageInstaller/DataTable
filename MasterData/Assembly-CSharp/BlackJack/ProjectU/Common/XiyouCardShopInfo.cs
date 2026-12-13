using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouCardShopInfo
{
	[CompilerGenerated]
	private XiyouOpenedCardPackInfo _0024aWA;

	[CompilerGenerated]
	private int _0024AWA;

	public Dictionary<int, int> PackId2Count = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024bWA;

	public XiyouOpenedCardPackInfo OpenedPackInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024aWA;
		}
		[CompilerGenerated]
		set
		{
			_0024aWA = value;
		}
	}

	public int PackCoinCount
	{
		[CompilerGenerated]
		get
		{
			return _0024AWA;
		}
		[CompilerGenerated]
		set
		{
			_0024AWA = value;
		}
	}

	public int CustomizeCardTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024bWA;
		}
		[CompilerGenerated]
		set
		{
			_0024bWA = value;
		}
	}
}
