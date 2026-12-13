using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouCardShopInfo
{
	[CompilerGenerated]
	private XiyouOpenedCardPackInfo _0024jUA;

	[CompilerGenerated]
	private int _0024JUA;

	public Dictionary<int, int> PackId2Count = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024kUA;

	public XiyouOpenedCardPackInfo OpenedPackInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024jUA;
		}
		[CompilerGenerated]
		set
		{
			_0024jUA = value;
		}
	}

	public int PackCoinCount
	{
		[CompilerGenerated]
		get
		{
			return _0024JUA;
		}
		[CompilerGenerated]
		set
		{
			_0024JUA = value;
		}
	}

	public int CustomizeCardTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024kUA;
		}
		[CompilerGenerated]
		set
		{
			_0024kUA = value;
		}
	}
}
