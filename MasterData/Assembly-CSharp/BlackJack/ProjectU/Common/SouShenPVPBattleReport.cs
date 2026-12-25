using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenPVPBattleReport
{
	[CompilerGenerated]
	private SouShenPVPBattleReportInfo _0024QSA;

	[CompilerGenerated]
	private BattleRecord _0024rSA;

	public ulong InstanceId => ReportInfo.InstanceId;

	public SouShenPVPBattleReportInfo ReportInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024QSA;
		}
		[CompilerGenerated]
		set
		{
			_0024QSA = value;
		}
	}

	public BattleRecord BattleRecord
	{
		[CompilerGenerated]
		get
		{
			return _0024rSA;
		}
		[CompilerGenerated]
		set
		{
			_0024rSA = value;
		}
	}
}
