using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouRewardEventInfo(int _1) : XiyouEventInfo(_1, XiyouEventType.XiyouEventType_Reward)
{
	public class RewardItem
	{
		[CompilerGenerated]
		private XiyouRewardType _0024tWA;

		[CompilerGenerated]
		private int _0024TWA;

		[CompilerGenerated]
		private int _0024uWA;

		public List<XiyouRelicInfo> Relics = new List<XiyouRelicInfo>();

		[CompilerGenerated]
		private bool _0024UWA;

		public XiyouRewardType Type
		{
			[CompilerGenerated]
			get
			{
				return _0024tWA;
			}
			[CompilerGenerated]
			set
			{
				_0024tWA = value;
			}
		}

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _0024TWA;
			}
			[CompilerGenerated]
			set
			{
				_0024TWA = value;
			}
		}

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return _0024uWA;
			}
			[CompilerGenerated]
			set
			{
				_0024uWA = value;
			}
		}

		public bool IsSelect
		{
			[CompilerGenerated]
			get
			{
				return _0024UWA;
			}
			[CompilerGenerated]
			set
			{
				_0024UWA = value;
			}
		}
	}

	public List<RewardItem> RewardItems = new List<RewardItem>();
}
