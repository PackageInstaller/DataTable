using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_SkillEffectiveResponseEnd : BaseBattleCommandView<BattleCommand_SkillEffectiveResponseEnd>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.SkillEffectiveResponseEnd;

	public override uint MaxStore => 10u;

	public override void Free()
	{
		ClassPool.Put(this);
	}

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		if (unit != null)
		{
			await base.OnPlayUpdate(unit);
			ISerializeCustomPOD rCommandData = command.data?.pod;
			UnitView rAttacker = unit;
			await PlayFinalBlowAfterHit(() => BattleCommandViewHelper.Action(ctrl, rAttacker, rCommandData));
		}
	}
}
