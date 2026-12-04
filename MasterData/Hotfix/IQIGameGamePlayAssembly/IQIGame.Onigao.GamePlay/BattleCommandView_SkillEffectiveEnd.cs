using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_SkillEffectiveEnd : BaseBattleCommandView<BattleCommand_SkillEffectiveEnd>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.SkillEffectiveEnd;

	public override uint MaxStore => 10u;

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
