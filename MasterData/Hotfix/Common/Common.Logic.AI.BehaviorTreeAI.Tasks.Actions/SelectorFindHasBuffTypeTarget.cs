using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Battle.Define;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

internal class SelectorFindHasBuffTypeTarget : FilterAction
{
	public SharedListOfPropertyRole InputRole;

	public List<EBuffTag> BuffType;

	[Tooltip("True: 有该类型的Buff, False:相反")]
	public bool Has;

	public BTCompareType CompareType;

	public bool SingleResult;

	public int CompareCnt;

	public SharedListOfPropertyRole OutputRole;

	public override TaskStatus OnUpdate()
	{
		List<Unique> foreachCache = GetForeachCache(InputRole);
		GetAndCache(ref OutputRole, out var t);
		List<EGIAOLOPOLM> list = global::CBJBMMNFNCJ<List<EGIAOLOPOLM>>.BPNNBLKPKGL();
		ulong num = 0uL;
		foreach (EBuffTag item in BuffType)
		{
			num |= (ulong)item;
		}
		foreach (Unique item2 in foreachCache)
		{
			KPMGCBPIFBH kPMGCBPIFBH = mBattleField.IDHPIPJFOED.DNBBMBFIJIP(item2);
			if (kPMGCBPIFBH == null || !kPMGCBPIFBH.CIDMEPDFGNC(out PAHBFDAMEIH AAKDAINNPBB))
			{
				continue;
			}
			AAKDAINNPBB.OCLCEHELBIM(num, list);
			if ((!Has) ? (list.Count == 0) : CompareRet(list.Count))
			{
				OutputRole.Value.Add(item2);
				if (SingleResult)
				{
					break;
				}
			}
		}
		JNIOMFNJBID.EJCOJJOOHFG(list);
		return ReturnAndGetResult(ref OutputRole, t);
	}

	private bool CompareRet(int cnt)
	{
		return CompareType switch
		{
			BTCompareType.LessThan => cnt < CompareCnt, 
			BTCompareType.LessThanOrEqualTo => cnt <= CompareCnt, 
			BTCompareType.EqualTo => cnt == CompareCnt, 
			BTCompareType.NotEqualTo => cnt != CompareCnt, 
			BTCompareType.GreaterThanOrEqualTo => cnt >= CompareCnt, 
			BTCompareType.GreaterThan => cnt > CompareCnt, 
			_ => false, 
		};
	}
}
