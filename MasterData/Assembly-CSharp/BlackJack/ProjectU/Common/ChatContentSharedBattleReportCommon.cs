using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentSharedBattleReportCommon : ChatInfo
{
	[CompilerGenerated]
	private BattleReportSharedCommonInfo _0024UdA;

	public BattleReportSharedCommonInfo Report
	{
		[CompilerGenerated]
		get
		{
			return _0024UdA;
		}
		[CompilerGenerated]
		set
		{
			_0024UdA = value;
		}
	}
}
