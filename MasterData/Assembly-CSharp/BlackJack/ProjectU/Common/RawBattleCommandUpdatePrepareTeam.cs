using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandUpdatePrepareTeam : AbstractRawBattleCommand
{
	public List<int> BoxCharIds = new List<int>();

	[CompilerGenerated]
	private long _0024qGA;

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024qGA;
		}
		[CompilerGenerated]
		set
		{
			_0024qGA = value;
		}
	}

	public RawBattleCommandUpdatePrepareTeam(ControllerId _1, List<int> _1)
		: base(_1, BattleCommandType.UpdatePrepareTeam)
	{
		BoxCharIds.AddRange(_1);
	}

	public override string ToString()
	{
		string text = $"CommandType:{_0024pHd()}, ControllerId:{_0024OHd()}, BoxCharIds:";
		return CommonReportLog.CollectionReportLog(BoxCharIds, text, ",");
	}
}
