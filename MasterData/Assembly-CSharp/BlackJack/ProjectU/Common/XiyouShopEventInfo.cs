using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouShopEventInfo(int _1) : XiyouEventInfo(_1, XiyouEventType.XiyouEventType_Shop)
{
	public class ShopItem
	{
		[CompilerGenerated]
		private int _0024PWA;

		[CompilerGenerated]
		private int _0024qWA;

		[CompilerGenerated]
		private int _0024QWA;

		[CompilerGenerated]
		private int _0024rWA;

		[CompilerGenerated]
		private XiyouRelicInfo _0024RWA;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _0024PWA;
			}
			[CompilerGenerated]
			set
			{
				_0024PWA = value;
			}
		}

		public int Price
		{
			[CompilerGenerated]
			get
			{
				return _0024qWA;
			}
			[CompilerGenerated]
			set
			{
				_0024qWA = value;
			}
		}

		public int BuyTimes
		{
			[CompilerGenerated]
			get
			{
				return _0024QWA;
			}
			[CompilerGenerated]
			set
			{
				_0024QWA = value;
			}
		}

		public int BuyTimesMax
		{
			[CompilerGenerated]
			get
			{
				return _0024rWA;
			}
			[CompilerGenerated]
			set
			{
				_0024rWA = value;
			}
		}

		public XiyouRelicInfo Relic
		{
			[CompilerGenerated]
			get
			{
				return _0024RWA;
			}
			[CompilerGenerated]
			set
			{
				_0024RWA = value;
			}
		}
	}

	public List<ShopItem> ShopItems = new List<ShopItem>();
}
