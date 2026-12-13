using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenPVPBattleReport
{
	[CompilerGenerated]
	private SouShenPVPBattleReportInfo _0024XsA;

	[CompilerGenerated]
	private BattleRecord _0024ysA;

	public ulong InstanceId => ReportInfo.InstanceId;

	public SouShenPVPBattleReportInfo ReportInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024XsA;
		}
		[CompilerGenerated]
		set
		{
			_0024XsA = value;
		}
	}

	public BattleRecord BattleRecord
	{
		[CompilerGenerated]
		get
		{
			return _0024ysA;
		}
		[CompilerGenerated]
		set
		{
			_0024ysA = value;
		}
	}
}
