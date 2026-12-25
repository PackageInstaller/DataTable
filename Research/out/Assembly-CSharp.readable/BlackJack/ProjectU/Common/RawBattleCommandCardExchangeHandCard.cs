using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandCardExchangeHandCard : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private List<int> _0024IhA;

	[CompilerGenerated]
	private long _0024jhA;

	public List<int> InstanceCardIds
	{
		[CompilerGenerated]
		get
		{
			return _0024IhA;
		}
		[CompilerGenerated]
		set
		{
			_0024IhA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024jhA;
		}
		[CompilerGenerated]
		set
		{
			_0024jhA = value;
		}
	}

	public RawBattleCommandCardExchangeHandCard(ControllerId p1, List<int> p2)
		: base(p1, BattleCommandType.CardExchangeHandCard)
	{
		InstanceCardIds = new List<int>();
		if (p2 != null && p2.Count > 0)
		{
			InstanceCardIds.AddRange(p2);
		}
		ExecuteTime = 0L;
	}

	public override string ToString()
	{
		string p = $"CommandType:{_0024rId()}, ControllerId:{_0024QId()}, TargetCharIds:";
		return CommonReportLog.CollectionReportLog(InstanceCardIds, p, ",");
	}
}
