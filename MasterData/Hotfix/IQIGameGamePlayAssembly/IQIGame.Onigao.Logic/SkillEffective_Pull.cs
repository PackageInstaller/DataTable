using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Pull : SkillEffective
{
	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_Pull_ConfigData skillEffective_Pull_ConfigData)
		{
			List<LVector2> list = ListPool<LVector2>.Get();
			for (int i = 0; i < skillEffective_Pull_ConfigData.pullPos.Count; i++)
			{
				list.Add(context.skill.executor.pos + skillEffective_Pull_ConfigData.pullPos.get_Item(i).ToLVector());
			}
			Execute(target, list, context);
			ListPool<LVector2>.Put(list);
		}
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		return null;
	}

	private void Execute(Unit rTarget, List<LVector2> posList, SkillEffectiveContext context)
	{
		if (posList.Count <= 0)
		{
			return;
		}
		BattleMapController mapCtrl = rTarget.battle.playCtrl.mapCtrl;
		posList.Sort((LVector2 x, LVector2 y) => (x - rTarget.pos).magnitude.CompareTo((y - rTarget.pos).magnitude));
		bool flag = false;
		LVector2 pos = LVector2.zero;
		for (int num = 0; num < posList.Count; num++)
		{
			if (mapCtrl.MapCanUse(rTarget.guid, posList.get_Item(num), rTarget.radius))
			{
				pos = posList.get_Item(num);
				flag = true;
				break;
			}
		}
		if (flag || mapCtrl.GetMapCanUse(rTarget.guid, posList.get_Item(0), rTarget.radius, out pos))
		{
			rTarget.SetPosWithUniMove(pos, LVector2.zero, null, context.curEffectiveRespGuid);
		}
	}
}
