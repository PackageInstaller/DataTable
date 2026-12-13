using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenPVPBattleReport
{
	[CompilerGenerated]
	private SouShenPVPBattleReportInfo _0024nRA;

	[CompilerGenerated]
	private BattleRecord _0024NRA;

	public ulong InstanceId => ReportInfo.InstanceId;

	public SouShenPVPBattleReportInfo ReportInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024nRA;
		}
		[CompilerGenerated]
		set
		{
			_0024nRA = value;
		}
	}

	public BattleRecord BattleRecord
	{
		[CompilerGenerated]
		get
		{
			return _0024NRA;
		}
		[CompilerGenerated]
		set
		{
			_0024NRA = value;
		}
	}
}
