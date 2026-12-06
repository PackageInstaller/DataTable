using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class FilterSkillCanReleaseToTargetGrid : FilterGridAction
{
	public SharedListOfPropertyRole InputSkillRole;

	public SharedListOfGrid InputSkillGrid;

	public SharedListOfGrid InputGrid;

	public SharedSkillID m_SkillID;

	public SharedListOfGrid Output;

	public override TaskStatus OnUpdate()
	{
		TaskStatus taskStatus = base.OnUpdate();
		if (taskStatus != TaskStatus.Success)
		{
			return taskStatus;
		}
		List<uint> foreachCache = GetForeachCache(InputGrid);
		GetAndCache(ref Output, out var t);
		Output.Value.Clear();
		m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB);
		CGDNCFOLPIG pAICNDDONKG = AAKDAINNPBB?.KDDGBCHFDKJ(m_SkillID.Value);
		if (!InputSkillRole.IsNone)
		{
			foreach (Unique item in InputSkillRole.Value)
			{
				KPMGCBPIFBH battleObject = GetBattleObject(item);
				if (battleObject == null)
				{
					continue;
				}
				foreach (uint item2 in foreachCache)
				{
					NCNLJOAEJGK nBFCCOJHGKC = ((battleObject != m_BattleOwner) ? battleObject.BHHDFGNPJGE : m_GridMap.EFNOKNLJFLE(item2));
					NCNLJOAEJGK hCOHOPBMPLC = m_GridMap.EFNOKNLJFLE(item2);
					if (pAICNDDONKG.NPIDAGJAJMK(m_Context, battleObject, nBFCCOJHGKC, hCOHOPBMPLC, m_BattleOwner.BHHDFGNPJGE))
					{
						Output.Value.Add(item2);
					}
				}
			}
		}
		else if (!InputSkillGrid.IsNone)
		{
			foreach (uint item3 in InputSkillGrid.Value)
			{
				foreach (uint item4 in foreachCache)
				{
					NCNLJOAEJGK nBFCCOJHGKC2 = m_GridMap.EFNOKNLJFLE(item3);
					NCNLJOAEJGK hCOHOPBMPLC2 = m_GridMap.EFNOKNLJFLE(item4);
					if (pAICNDDONKG.NPIDAGJAJMK(m_Context, null, nBFCCOJHGKC2, hCOHOPBMPLC2, m_BattleOwner.BHHDFGNPJGE))
					{
						Output.Value.Add(item4);
					}
				}
			}
		}
		return ReturnAndGetResult(ref Output, t);
	}
}
