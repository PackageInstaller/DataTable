using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_Substitute : BaseBattleCommandView<BattleCommand_Substitute>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.Substitute;

	private BattleUnitViewPOD subUnit => command.subUnit;

	private int teamIndex => command.teamIndex;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		BattleData data = ctrl.data;
		UnitView rSubUnit = UnitViewFactory.CreateBattleUnitView(subUnit, teamIndex);
		data.AddUnit(rSubUnit);
		await rSubUnit.InitializeView();
		cancel.Token.ThrowIfCancellationRequested();
		UnitViewComponent rComp = rSubUnit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		DeadViewComponent rDeadComp = unit.GetComponent<DeadViewComponent>(ETComponentType.DeadViewComponent);
		while (rDeadComp != null && !rDeadComp.realDead)
		{
			await UniTask.Yield();
			cancel.Token.ThrowIfCancellationRequested();
		}
		ctrl.cameraCtrl.CameraOnSelectCharacter(rComp);
		await DelayTime(0.3f);
		rComp.Enable();
		await DelayTime(1.5f);
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
