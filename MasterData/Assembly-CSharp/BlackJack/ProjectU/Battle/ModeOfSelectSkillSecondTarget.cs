using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSelectSkillSecondTarget : ModeOfSelectSkillTarget
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		if (Grid2D._0024bfb(_1.SkillTarget, Grid2D.Null))
		{
			Debug.LogError("第一个英灵都没有选");
			_1.SetUIState2SelectSkillTarget(_1.CastSkillInfo);
			return;
		}
		if (!BattleHelper._0024Avb(_1.CastSkillInfo))
		{
			Debug.LogError("非双目标技能，不应该进入此模式");
			_1.SetUIState2Default();
			return;
		}
		if (Grid2D._0024bfb(_1.SkillTarget, _1))
		{
			Debug.Log($"点击到已选择的第一目标格子 clickGrid:{_1}");
			return;
		}
		if (_1.SouShenCardTargetData == null)
		{
			Debug.Log("modeHandler.SouShenCardTargetData 数据错误");
			return;
		}
		Grid2D firstTarget = _1.SouShenCardTargetData.FirstTarget;
		BattleGrid battleGrid = Singleton<BattleManager>.Instance.mainBattle._0024YwA(firstTarget);
		List<BattleGridInfo4Select> list = _1.CastSkillInfo._0024VeA(battleGrid);
		int num = list.FindIndex((BattleGridInfo4Select battleGridInfo4Select) => Grid2D._0024bfb(battleGridInfo4Select.m_battleGrid._0024DH(), _1));
		if (num != -1 && list.get_Item(num).m_selectable)
		{
			_1.SetUIState2ConfirmSkill(_1);
			return;
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1, _1: true);
		if ((actor == null || _1.ActionActor._0024DTb(actor)) && (actor == null || actor.IsVisible) && IsSelectActor(_1, actor, list, ref _1))
		{
			_1.SetUIState2ConfirmSkill(_1);
		}
	}
}
