using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_CastSkill : BaseBattleCommandView<BattleCommand_CastSkill>
{
	public int aiMoveType;

	protected override EBattleUpdateType commandType => EBattleUpdateType.CastSkill;

	public int skillID => command.skillID;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		if (unit == null)
		{
			return;
		}
		BattleRenderTurnController rTurnCtrl = ctrl.turnCtrl;
		UnitViewComponent rViewComp = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		if (skillID != 0)
		{
			CfgSkill cfgSkill = TableCenter.skill.Get(skillID);
			if (1 << cfgSkill.SkillType == 32)
			{
				await unit.GetComponent<PetViewComponent>(ETComponentType.PetViewComponent).ShowPet();
			}
		}
		cancel.Token.ThrowIfCancellationRequested();
		rTurnCtrl.turnFirstPart = false;
		unit.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent).curPartTargetPos = command.targetPos.ToLVector();
		rViewComp.OutControl();
		unit.GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent).aiMoveType = aiMoveType;
	}

	public override void OnReset()
	{
		base.OnReset();
		aiMoveType = 0;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
