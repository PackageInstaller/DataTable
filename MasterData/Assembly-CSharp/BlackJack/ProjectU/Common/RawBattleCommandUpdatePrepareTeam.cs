using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandUpdatePrepareTeam : AbstractRawBattleCommand
{
	public List<int> BoxCharIds = new List<int>();

	[CompilerGenerated]
	private long _0024ihA;

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ihA;
		}
		[CompilerGenerated]
		set
		{
			_0024ihA = value;
		}
	}

	public RawBattleCommandUpdatePrepareTeam(ControllerId p1, List<int> p2)
		: base(p1, BattleCommandType.UpdatePrepareTeam)
	{
		BoxCharIds.AddRange(p2);
	}

	public override string ToString()
	{
		string p = $"CommandType:{_0024rId()}, ControllerId:{_0024QId()}, BoxCharIds:";
		return CommonReportLog.CollectionReportLog(BoxCharIds, p, ",");
	}
}
