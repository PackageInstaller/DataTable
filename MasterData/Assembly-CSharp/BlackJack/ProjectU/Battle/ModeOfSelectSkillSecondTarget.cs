using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSelectSkillSecondTarget : ModeOfSelectSkillTarget
{
	public override void Process(BattleModeHandler p1, Grid2D p2)
	{
		if (Grid2D._0024hFb(p1.SkillTarget, Grid2D.Null))
		{
			Debug.LogError("第一个英灵都没有选");
			p1.SetUIState2SelectSkillTarget(p1.CastSkillInfo);
			return;
		}
		if (!BattleHelper._0024iVb(p1.CastSkillInfo))
		{
			Debug.LogError("非双目标技能，不应该进入此模式");
			p1.SetUIState2Default();
			return;
		}
		if (Grid2D._0024hFb(p1.SkillTarget, p2))
		{
			Debug.Log($"点击到已选择的第一目标格子 clickGrid:{p2}");
			return;
		}
		if (p1.SouShenCardTargetData == null)
		{
			Debug.Log("modeHandler.SouShenCardTargetData 数据错误");
			return;
		}
		Grid2D firstTarget = p1.SouShenCardTargetData.FirstTarget;
		BattleGrid p3 = Singleton<BattleManager>.Instance.mainBattle._0024SWA(firstTarget);
		List<BattleGridInfo4Select> list = p1.CastSkillInfo._0024aEA(p3);
		int num = list.FindIndex((BattleGridInfo4Select battleGridInfo4Select) => Grid2D._0024hFb(battleGridInfo4Select.m_battleGrid._0024DH(), p2));
		if (num != -1 && list.get_Item(num).m_selectable)
		{
			p1.SetUIState2ConfirmSkill(p2);
			return;
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p2, p2: true);
		if ((actor == null || p1.ActionActor._0024lub(actor)) && (actor == null || actor.IsVisible) && IsSelectActor(p1, actor, list, ref p2))
		{
			p1.SetUIState2ConfirmSkill(p2);
		}
	}
}
