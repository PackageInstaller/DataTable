using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class FilterAITagSkillList : FilterAction
{
	public SharedInt SkillType;

	public SharedUInt AiTag;

	public SharedUInt AoeTag;

	public SharedListOfSkill InputSkillList;

	public SharedListOfSkill OutputSkillList;

	public override TaskStatus OnUpdate()
	{
		if (InputSkillList.IsNone)
		{
			return TaskStatus.Failure;
		}
		GetAndCache(ref OutputSkillList, out var t);
		List<uint> allAbilityCache = GetAllAbilityCache(InputSkillList);
		bool flag = !AiTag.IsNone;
		bool flag2 = !AoeTag.IsNone;
		bool flag3 = !SkillType.IsNone;
		foreach (uint item in allAbilityCache)
		{
			if (flag3)
			{
				HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item);
				if (dataById == null || dataById.JBIKOJNGKIP != SkillType.Value)
				{
					continue;
				}
			}
			if (flag | flag2)
			{
				FBGLDPMKMBM dataById2 = LKPKEOCIFAI.IIPIGPNALIO.GetDataById(item, ignoreEmpty: true);
				if (dataById2 == null || (flag && AiTag.Value != dataById2.GJIKBDMDBJE) || (flag2 && AoeTag.Value != dataById2.FKALGIPFPNG))
				{
					continue;
				}
			}
			OutputSkillList.Value.Add(item);
		}
		return ReturnAndGetResult(ref OutputSkillList, t);
	}
}
