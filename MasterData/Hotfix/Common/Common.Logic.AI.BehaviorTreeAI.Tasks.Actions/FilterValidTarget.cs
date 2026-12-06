using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
[TaskDescription("筛选技能范围(释放范围+生效范围)+移动范围内的所有单位")]
internal class FilterValidTarget : FilterPropertyRoleAction
{
	[Tooltip("Input: SkillType")]
	public SharedSkillID m_SkillID;

	[Tooltip("Input: TargetList")]
	public SharedListOfPropertyRole Input;

	[Tooltip("Input: Boolean")]
	public SharedBool NotMove;

	[Tooltip("Output: TargetList")]
	public SharedListOfPropertyRole Output;

	public override TaskStatus OnUpdate()
	{
		List<Unique> foreachCache = GetForeachCache(Input);
		GetAndCache(ref Output, out var t);
		CGDNCFOLPIG cGDNCFOLPIG = null;
		m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB);
		IReadOnlyList<CGDNCFOLPIG> readOnlyList = AAKDAINNPBB.EPBFGENJKFI;
		if (readOnlyList != null)
		{
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				CGDNCFOLPIG cGDNCFOLPIG2 = readOnlyList.get_Item(i);
				if (cGDNCFOLPIG2.IMMLAELBCLA == m_SkillID.Value)
				{
					cGDNCFOLPIG = cGDNCFOLPIG2;
					break;
				}
			}
			if (cGDNCFOLPIG != null)
			{
				if (NotMove.IsNone || !NotMove.Value)
				{
					foreach (NCNLJOAEJGK item in m_AIDecideStaticCache.OPNELKGHPMJ)
					{
						FilterAllPropertyObject(cGDNCFOLPIG, foreachCache, item);
					}
				}
				else
				{
					FilterAllPropertyObject(cGDNCFOLPIG, foreachCache, m_BattleOwner.BHHDFGNPJGE);
				}
			}
		}
		return ReturnAndGetResult(ref Output, t);
	}

	private void FilterAllPropertyObject(CGDNCFOLPIG skill, List<Unique> foreachList, NCNLJOAEJGK moveGridPoint)
	{
		foreach (Unique @foreach in foreachList)
		{
			if (Output.Value.Contains(@foreach))
			{
				continue;
			}
			KPMGCBPIFBH battleObject = GetBattleObject(@foreach);
			if (battleObject != null)
			{
				NCNLJOAEJGK nBFCCOJHGKC = ((battleObject == m_BattleOwner) ? moveGridPoint : battleObject.BHHDFGNPJGE);
				if (skill.NPIDAGJAJMK(m_Context, battleObject, nBFCCOJHGKC, moveGridPoint, m_BattleOwner.BHHDFGNPJGE))
				{
					Output.Value.Add(@foreach);
				}
			}
		}
	}

	public FilterValidTarget()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/) < /*Error near IL_0003: ldloc 53 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
