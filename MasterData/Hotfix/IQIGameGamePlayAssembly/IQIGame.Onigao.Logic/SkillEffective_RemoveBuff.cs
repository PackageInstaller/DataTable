using System.Collections.Generic;
using System.Linq;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_RemoveBuff : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_RemoveBuff_ConfigData skillEffective_RemoveBuff_ConfigData)
		{
			Unit executor = context.skill.executor;
			LFloat value = skillEffective_RemoveBuff_ConfigData.buffID.GetValue(executor, target, 0, context.skill);
			LFloat value2 = skillEffective_RemoveBuff_ConfigData.stack.GetValue(executor, target, 0, context.skill);
			LFloat value3 = skillEffective_RemoveBuff_ConfigData.tag.GetValue(executor, target, 0, context.skill);
			LFloat value4 = skillEffective_RemoveBuff_ConfigData.group.GetValue(executor, target, 0, context.skill);
			return Add(target, value, value2, value3, value4, context);
		}
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		if (action.customConfig is SkillEffectiveAction_RemoveBuff_ConfigData skillEffectiveAction_RemoveBuff_ConfigData)
		{
			Unit executor = context.skill.executor;
			int buffID = skillEffectiveAction_RemoveBuff_ConfigData.buffID?.GetValue(executor, target, context).ToInt() ?? 0;
			int stack = skillEffectiveAction_RemoveBuff_ConfigData.stack?.GetValue(executor, target, context).ToInt() ?? 0;
			int tag = skillEffectiveAction_RemoveBuff_ConfigData.tag?.GetValue(executor, target, context).ToInt() ?? 0;
			int num = skillEffectiveAction_RemoveBuff_ConfigData.group?.GetValue(executor, target, context).ToInt() ?? 0;
			return Add(target, buffID, stack, tag, num, context);
		}
		return null;
	}

	private BuffData Add(Unit target, int buffID, int stack, int tag, int group, SkillEffectiveContext context)
	{
		BuffComponent component = target.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
		if (buffID > 0)
		{
			component.Remove(buffID, stack);
		}
		else
		{
			HashSet<int> hashSet = HashSetPool<int>.Get();
			if (tag > 0)
			{
				for (int i = 0; i < component.buffList.Count; i++)
				{
					if (component.buffList.get_Item(i).config.Tag.Contains(tag))
					{
						hashSet.Add(component.buffList.get_Item(i).guid);
					}
				}
			}
			if (group > 0)
			{
				for (int j = 0; j < component.buffList.Count; j++)
				{
					if (component.buffList.get_Item(j).config.Group == group)
					{
						hashSet.Add(component.buffList.get_Item(j).guid);
					}
				}
			}
			foreach (int item in hashSet)
			{
				if (component.TryGet(item, out var buff))
				{
					component.Destroy(buff);
				}
			}
			HashSetPool<int>.Put(hashSet);
		}
		return null;
	}
}
