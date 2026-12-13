using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouRewardEventInfo(int _1) : XiyouEventInfo(_1, XiyouEventType.XiyouEventType_Reward)
{
	public class RewardItem
	{
		[CompilerGenerated]
		private XiyouRewardType _0024cvA;

		[CompilerGenerated]
		private int _0024CvA;

		[CompilerGenerated]
		private int _0024dvA;

		public List<XiyouRelicInfo> Relics = new List<XiyouRelicInfo>();

		[CompilerGenerated]
		private bool _0024DvA;

		public XiyouRewardType Type
		{
			[CompilerGenerated]
			get
			{
				return _0024cvA;
			}
			[CompilerGenerated]
			set
			{
				_0024cvA = value;
			}
		}

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _0024CvA;
			}
			[CompilerGenerated]
			set
			{
				_0024CvA = value;
			}
		}

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return _0024dvA;
			}
			[CompilerGenerated]
			set
			{
				_0024dvA = value;
			}
		}

		public bool IsSelect
		{
			[CompilerGenerated]
			get
			{
				return _0024DvA;
			}
			[CompilerGenerated]
			set
			{
				_0024DvA = value;
			}
		}
	}

	public List<RewardItem> RewardItems = new List<RewardItem>();
}
