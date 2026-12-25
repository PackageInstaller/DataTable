using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouChooseEventInfo(int p1) : XiyouEventInfo(p1, XiyouEventType.XiyouEventType_Choose)
{
	public class EffectExtraInfo
	{
		[CompilerGenerated]
		private int _0024JxA;

		[CompilerGenerated]
		private int _0024kxA;

		public List<int> IntParams = new List<int>();

		[CompilerGenerated]
		private XiyouRelicInfo _0024KxA;

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return _0024JxA;
			}
			[CompilerGenerated]
			set
			{
				_0024JxA = value;
			}
		}

		public int EffectIndex
		{
			[CompilerGenerated]
			get
			{
				return _0024kxA;
			}
			[CompilerGenerated]
			set
			{
				_0024kxA = value;
			}
		}

		public XiyouRelicInfo Relic
		{
			[CompilerGenerated]
			get
			{
				return _0024KxA;
			}
			[CompilerGenerated]
			set
			{
				_0024KxA = value;
			}
		}
	}

	public List<EffectExtraInfo> EffectExtraInfos = new List<EffectExtraInfo>();
}
