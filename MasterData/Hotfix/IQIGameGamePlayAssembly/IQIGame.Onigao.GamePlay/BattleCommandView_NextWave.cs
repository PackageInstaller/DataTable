using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_NextWave : BaseBattleCommandView<BattleCommand_NextWave>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.NextWave;

	private BattleTeamViewPOD nextTeam => command.team;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		await ctrl.ChangeMonsterTeam(nextTeam);
		cancel.Token.ThrowIfCancellationRequested();
		ctrl.data.roundNum = 0;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
