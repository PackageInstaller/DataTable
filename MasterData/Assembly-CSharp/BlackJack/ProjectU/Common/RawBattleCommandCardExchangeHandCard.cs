using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandCardExchangeHandCard : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private List<int> _0024QGA;

	[CompilerGenerated]
	private long _0024rGA;

	public List<int> InstanceCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024QGA;
		}
		[CompilerGenerated]
		set
		{
			_0024QGA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024rGA;
		}
		[CompilerGenerated]
		set
		{
			_0024rGA = value;
		}
	}

	public RawBattleCommandCardExchangeHandCard(ControllerId _1, List<int> _1)
		: base(_1, BattleCommandType.CardExchangeHandCard)
	{
		InstanceCardIds = new List<int>();
		if (_1 != null && _1.Count > 0)
		{
			InstanceCardIds.AddRange(_1);
		}
		ExecuteTime = 0L;
	}

	public override string ToString()
	{
		string text = $"CommandType:{_0024pHd()}, ControllerId:{_0024OHd()}, TargetCharIds:";
		return CommonReportLog.CollectionReportLog(InstanceCardIds, text, ",");
	}
}
