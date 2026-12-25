using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentSharedBattleReportCommon : ChatInfo
{
	[CompilerGenerated]
	private BattleReportSharedCommonInfo _0024MDA;

	public BattleReportSharedCommonInfo Report
	{
		[CompilerGenerated]
		get
		{
			return _0024MDA;
		}
		[CompilerGenerated]
		set
		{
			_0024MDA = value;
		}
	}
}
