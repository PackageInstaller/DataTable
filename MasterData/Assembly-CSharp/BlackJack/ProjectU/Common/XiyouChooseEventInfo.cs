using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouChooseEventInfo(int _1) : XiyouEventInfo(_1, XiyouEventType.XiyouEventType_Choose)
{
	public class EffectExtraInfo
	{
		[CompilerGenerated]
		private int _0024xUA;

		[CompilerGenerated]
		private int _0024XUA;

		public List<int> IntParams = new List<int>();

		[CompilerGenerated]
		private XiyouRelicInfo _0024yUA;

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return _0024xUA;
			}
			[CompilerGenerated]
			set
			{
				_0024xUA = value;
			}
		}

		public int EffectIndex
		{
			[CompilerGenerated]
			get
			{
				return _0024XUA;
			}
			[CompilerGenerated]
			set
			{
				_0024XUA = value;
			}
		}

		public XiyouRelicInfo Relic
		{
			[CompilerGenerated]
			get
			{
				return _0024yUA;
			}
			[CompilerGenerated]
			set
			{
				_0024yUA = value;
			}
		}
	}

	public List<EffectExtraInfo> EffectExtraInfos = new List<EffectExtraInfo>();
}
