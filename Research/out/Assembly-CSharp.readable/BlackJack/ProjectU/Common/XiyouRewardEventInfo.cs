using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouRewardEventInfo(int p1) : XiyouEventInfo(p1, XiyouEventType.XiyouEventType_Reward)
{
	public class RewardItem
	{
		[CompilerGenerated]
		private XiyouRewardType _0024OxA;

		[CompilerGenerated]
		private int _0024pxA;

		[CompilerGenerated]
		private int _0024PxA;

		public List<XiyouRelicInfo> Relics = new List<XiyouRelicInfo>();

		[CompilerGenerated]
		private bool _0024qxA;

		public XiyouRewardType Type
		{
			[CompilerGenerated]
			get
			{
				return _0024OxA;
			}
			[CompilerGenerated]
			set
			{
				_0024OxA = value;
			}
		}

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _0024pxA;
			}
			[CompilerGenerated]
			set
			{
				_0024pxA = value;
			}
		}

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return _0024PxA;
			}
			[CompilerGenerated]
			set
			{
				_0024PxA = value;
			}
		}

		public bool IsSelect
		{
			[CompilerGenerated]
			get
			{
				return _0024qxA;
			}
			[CompilerGenerated]
			set
			{
				_0024qxA = value;
			}
		}
	}

	public List<RewardItem> RewardItems = new List<RewardItem>();
}
