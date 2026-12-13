using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouShopEventInfo(int _1) : XiyouEventInfo(_1, XiyouEventType.XiyouEventType_Shop)
{
	public class ShopItem
	{
		[CompilerGenerated]
		private int _0024YUA;

		[CompilerGenerated]
		private int _0024zUA;

		[CompilerGenerated]
		private int _0024ZUA;

		[CompilerGenerated]
		private int _0024avA;

		[CompilerGenerated]
		private XiyouRelicInfo _0024AvA;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _0024YUA;
			}
			[CompilerGenerated]
			set
			{
				_0024YUA = value;
			}
		}

		public int Price
		{
			[CompilerGenerated]
			get
			{
				return _0024zUA;
			}
			[CompilerGenerated]
			set
			{
				_0024zUA = value;
			}
		}

		public int BuyTimes
		{
			[CompilerGenerated]
			get
			{
				return _0024ZUA;
			}
			[CompilerGenerated]
			set
			{
				_0024ZUA = value;
			}
		}

		public int BuyTimesMax
		{
			[CompilerGenerated]
			get
			{
				return _0024avA;
			}
			[CompilerGenerated]
			set
			{
				_0024avA = value;
			}
		}

		public XiyouRelicInfo Relic
		{
			[CompilerGenerated]
			get
			{
				return _0024AvA;
			}
			[CompilerGenerated]
			set
			{
				_0024AvA = value;
			}
		}
	}

	public List<ShopItem> ShopItems = new List<ShopItem>();
}
