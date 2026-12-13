using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouChooseEventInfo(int _1) : XiyouEventInfo(_1, XiyouEventType.XiyouEventType_Choose)
{
	public class EffectExtraInfo
	{
		[CompilerGenerated]
		private int _0024oWA;

		[CompilerGenerated]
		private int _0024OWA;

		public List<int> IntParams = new List<int>();

		[CompilerGenerated]
		private XiyouRelicInfo _0024pWA;

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return _0024oWA;
			}
			[CompilerGenerated]
			set
			{
				_0024oWA = value;
			}
		}

		public int EffectIndex
		{
			[CompilerGenerated]
			get
			{
				return _0024OWA;
			}
			[CompilerGenerated]
			set
			{
				_0024OWA = value;
			}
		}

		public XiyouRelicInfo Relic
		{
			[CompilerGenerated]
			get
			{
				return _0024pWA;
			}
			[CompilerGenerated]
			set
			{
				_0024pWA = value;
			}
		}
	}

	public List<EffectExtraInfo> EffectExtraInfos = new List<EffectExtraInfo>();
}
