using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandCardExchangeHandCard : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private List<int> _0024NGA;

	[CompilerGenerated]
	private long _0024oGA;

	public List<int> InstanceCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024NGA;
		}
		[CompilerGenerated]
		set
		{
			_0024NGA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024oGA;
		}
		[CompilerGenerated]
		set
		{
			_0024oGA = value;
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
		string text = $"CommandType:{_0024ndd()}, ControllerId:{_0024Mdd()}, TargetCharIds:";
		return CommonReportLog.CollectionReportLog(InstanceCardIds, text, ",");
	}
}
