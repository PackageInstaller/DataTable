using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
[TaskDescription("SetPriorityToSkill 变体版本: 优先级数值计算与本体一致, 按策划在InputSkillIdList中声明的技能位置, 一一对应写入OutputSkillOrder. 解决同一技能类型存在多多个普攻)优先级互相覆盖无法区分的问题")]
internal class SetPriorityToSkillBySkillId : FilterAction
{
	[Tooltip("时间轴策略的轮换计数")]
	public SharedInt InputTimeCount;

	[Tooltip("策划声明需要获取优先级的技能ID列表, OutputSkillOrder按此列表位置一一对应")]
	public List<SharedUInt> InputSkillIdList;

	[Tooltip("按InputSkillIdList位置一一对应输出的优先级数值, 与本体OutputSkillOrder同名同语义")]
	public List<SharedInt> OutputSkillOrder;

	[Tooltip("输出的AI策略类型: 1默认 2优先级 3时间轴")]
	public SharedInt OutputCustomPriorityStrategy;

	public override TaskStatus OnUpdate()
	{
		m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB);
		m_BattleOwner.CIDMEPDFGNC(out MACPFNOHLDH AAKDAINNPBB2);
		OutputCustomPriorityStrategy.Value = 0;
		List<(uint, bool)> list = global::CBJBMMNFNCJ<List<(uint, bool)>>.BPNNBLKPKGL();
		NPJNHBGDNBJ nPJNHBGDNBJ = NPJNHBGDNBJ.None;
		FPPNKPDLAIE pLEBFMIJEPB = AAKDAINNPBB2.PLEBFMIJEPB;
		if (pLEBFMIJEPB != null)
		{
			nPJNHBGDNBJ = pLEBFMIJEPB.CHPODKEIAMO;
			foreach (LFFIFCCLOGH item in pLEBFMIJEPB.MBHMFOJHHHP)
			{
				list.Add((item.BOEJKPDMCBH, item.CELHLABBHPL));
			}
		}
		OutputCustomPriorityStrategy.Value = (int)nPJNHBGDNBJ;
		foreach (SharedInt item2 in OutputSkillOrder)
		{
			item2.Value = 0;
		}
		int num = Math.Max(list.Count * 20, 100);
		switch (nPJNHBGDNBJ)
		{
		case NPJNHBGDNBJ.Priority:
			foreach (var item3 in list)
			{
				CGDNCFOLPIG cGDNCFOLPIG2 = AAKDAINNPBB.KDDGBCHFDKJ(item3.Item1);
				if (cGDNCFOLPIG2 != null)
				{
					int num4 = FindIndexInInput(item3.Item1);
					if (num4 >= 0 && num4 < OutputSkillOrder.Count && !OutputSkillOrder.get_Item(num4).IsNone)
					{
						OutputSkillOrder.get_Item(num4).Value = num;
					}
					num -= 10;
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
				int num3 = FindIndexInInput(tuple.Item1);
				if (num3 >= 0 && num3 < OutputSkillOrder.Count && !OutputSkillOrder.get_Item(num3).IsNone)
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

	private int FindIndexInInput(uint skillId)
	{
		for (int i = 0; i < InputSkillIdList.Count; i++)
		{
			if (InputSkillIdList.get_Item(i).Value == skillId)
			{
				return i;
			}
		}
		return -1;
	}
}
