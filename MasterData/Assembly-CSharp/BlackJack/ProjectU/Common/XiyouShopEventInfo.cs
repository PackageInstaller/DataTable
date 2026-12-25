using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouShopEventInfo(int p1) : XiyouEventInfo(p1, XiyouEventType.XiyouEventType_Shop)
{
	public class ShopItem
	{
		[CompilerGenerated]
		private int _0024lxA;

		[CompilerGenerated]
		private int _0024LxA;

		[CompilerGenerated]
		private int _0024mxA;

		[CompilerGenerated]
		private int _0024MxA;

		[CompilerGenerated]
		private XiyouRelicInfo _0024nxA;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _0024lxA;
			}
			[CompilerGenerated]
			set
			{
				_0024lxA = value;
			}
		}

		public int Price
		{
			[CompilerGenerated]
			get
			{
				return _0024LxA;
			}
			[CompilerGenerated]
			set
			{
				_0024LxA = value;
			}
		}

		public int BuyTimes
		{
			[CompilerGenerated]
			get
			{
				return _0024mxA;
			}
			[CompilerGenerated]
			set
			{
				_0024mxA = value;
			}
		}

		public int BuyTimesMax
		{
			[CompilerGenerated]
			get
			{
				return _0024MxA;
			}
			[CompilerGenerated]
			set
			{
				_0024MxA = value;
			}
		}

		public XiyouRelicInfo Relic
		{
			[CompilerGenerated]
			get
			{
				return _0024nxA;
			}
			[CompilerGenerated]
			set
			{
				_0024nxA = value;
			}
		}
	}

	public List<ShopItem> ShopItems = new List<ShopItem>();
}
