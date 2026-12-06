using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.FixedMath;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskDescription("根据技能配置筛选法术场地格")]
[TaskCategory("BattleOnly/Action")]
internal class FilterMagicFiledGrid : FilterAction
{
	public SharedSkillID InputSkillId;

	public SharedListOfGrid MovableGrids;

	[Tooltip("false:默认输出可释放技能的移动点, true: 输出第一个移动点的释放范围")]
	public bool SkillRangeResult;

	public SharedListOfGrid OutputGrids;

	public override TaskStatus OnUpdate()
	{
		if (InputSkillId.IsNone || OutputGrids.IsNone)
		{
			return TaskStatus.Failure;
		}
		if (!m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB) || !AAKDAINNPBB.PMKJBMJBBJK(InputSkillId.Value, out var DEKFPGKMALC))
		{
			return TaskStatus.Failure;
		}
		HOOKCBGHHLC hOOKCBGHHLC = DEKFPGKMALC.OHJJNCNJCCN;
		if (hOOKCBGHHLC == null || !hOOKCBGHHLC.BHOANNJHGPA.LFHBHANKHEE)
		{
			return TaskStatus.Failure;
		}
		GetAndCache(ref OutputGrids, out var t);
		List<uint> foreachCache = GetForeachCache(MovableGrids);
		List<NCNLJOAEJGK> result = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		int occupySize = (int)m_BattleOwner.AENAHKGIEBP;
		if (SkillRangeResult)
		{
			if (foreachCache.Count > 0)
			{
				NCNLJOAEJGK center = m_GridMap.EFNOKNLJFLE(foreachCache.get_Item(0));
				BattleBtUtils.GetGridsInSkillRangeAndInBound(mBattleField, DEKFPGKMALC, center, fix64.Zero, ref result, occupySize);
				foreach (NCNLJOAEJGK item in result)
				{
					OutputGrids.Value.Add(item.GPNEDNDNELJ);
				}
			}
		}
		else
		{
			foreach (uint item2 in foreachCache)
			{
				NCNLJOAEJGK center2 = m_GridMap.EFNOKNLJFLE(item2);
				BattleBtUtils.GetGridsInSkillRangeAndInBound(mBattleField, DEKFPGKMALC, center2, fix64.Zero, ref result, occupySize);
				if (result.Count > 0)
				{
					OutputGrids.Value.Add(item2);
				}
			}
		}
		JNIOMFNJBID.EJCOJJOOHFG(result);
		return ReturnAndGetResult(ref OutputGrids, t);
	}
}
