using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentSharedBattleReportCommon : ChatInfo
{
	[CompilerGenerated]
	private BattleReportSharedCommonInfo _0024RdA;

	public BattleReportSharedCommonInfo Report
	{
		[CompilerGenerated]
		get
		{
			return _0024RdA;
		}
		[CompilerGenerated]
		set
		{
			_0024RdA = value;
		}
	}
}
