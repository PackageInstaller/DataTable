using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SetPriorityToSkill : FilterAction
{
	public SharedInt InputTimeCount;

	public List<SharedInt> OutputSkillOrder;

	public SharedInt OutputCustomPriorityStrategy;

	public bool EnableDebug;

	public NPJNHBGDNBJ Debug_AIStrategyType;

	public SharedListOfSkill Debug_SkillList;

	public override TaskStatus OnUpdate()
	{
		m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB);
		m_BattleOwner.CIDMEPDFGNC(out MACPFNOHLDH AAKDAINNPBB2);
		OutputCustomPriorityStrategy.Value = 0;
		List<(uint, bool)> list = global::CBJBMMNFNCJ<List<(uint, bool)>>.BPNNBLKPKGL();
		NPJNHBGDNBJ nPJNHBGDNBJ = NPJNHBGDNBJ.None;
		if (EnableDebug)
		{
			nPJNHBGDNBJ = Debug_AIStrategyType;
			if (!Debug_SkillList.IsNone)
			{
				foreach (uint item in Debug_SkillList.Value)
				{
					list.Add((item, false));
				}
			}
		}
		else
		{
			FPPNKPDLAIE pLEBFMIJEPB = AAKDAINNPBB2.PLEBFMIJEPB;
			if (pLEBFMIJEPB != null)
			{
				nPJNHBGDNBJ = pLEBFMIJEPB.CHPODKEIAMO;
				foreach (LFFIFCCLOGH item2 in pLEBFMIJEPB.MBHMFOJHHHP)
				{
					list.Add((item2.BOEJKPDMCBH, item2.CELHLABBHPL));
				}
			}
		}
		OutputCustomPriorityStrategy.Value = (int)nPJNHBGDNBJ;
		foreach (SharedInt item3 in OutputSkillOrder)
		{
			item3.Value = 0;
		}
		int num = Math.Max(list.Count * 20, 100);
		switch (nPJNHBGDNBJ)
		{
		case NPJNHBGDNBJ.Priority:
			foreach (var item4 in list)
			{
				CGDNCFOLPIG cGDNCFOLPIG2 = AAKDAINNPBB.KDDGBCHFDKJ(item4.Item1);
				if (cGDNCFOLPIG2 != null)
				{
					int num4 = cGDNCFOLPIG2.OHJJNCNJCCN.JBIKOJNGKIP;
					if (num4 < OutputSkillOrder.Count && !OutputSkillOrder.get_Item(num4).IsNone)
					{
						OutputSkillOrder.get_Item(num4).Value = num;
						num -= 10;
					}
				}
			}
			break;
		case NPJNHBGDNBJ.Time:
		{
			if (list.Count <= 0)
			{
				break;
			}
			int index = InputTimeCount.Value % list.Count;
			(uint, bool) tuple = list.get_Item(index);
			int num2 = 0;
			while (tuple.Item2 && InputTimeCount.Value >= list.Count && num2 < list.Count)
			{
				num2++;
				InputTimeCount.Value++;
				index = InputTimeCount.Value % list.Count;
				tuple = list.get_Item(index);
			}
			CGDNCFOLPIG cGDNCFOLPIG = AAKDAINNPBB.KDDGBCHFDKJ(tuple.Item1);
			if (cGDNCFOLPIG != null)
			{
				int num3 = cGDNCFOLPIG.OHJJNCNJCCN.JBIKOJNGKIP;
				if (num3 < OutputSkillOrder.Count && !OutputSkillOrder.get_Item(num3).IsNone)
				{
					OutputSkillOrder.get_Item(num3).Value = num;
				}
			}
			break;
		}
		default:
			NKPCJIMOOLG.HCACLDKOOCC($"未知的AI策略类型, 单位:{m_BattleOwner.MOLMKCBPIAH} 条件策略id:{nPJNHBGDNBJ}");
			break;
		case NPJNHBGDNBJ.None:
			break;
		}
		JNIOMFNJBID.EJCOJJOOHFG(list);
		return TaskStatus.Success;
	}
}
