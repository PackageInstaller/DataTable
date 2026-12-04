using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_PosChange : BaseBattleCommandView<BattleCommand_PosChange>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.PosChange;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		if (unit != null)
		{
			await base.OnPlayUpdate(unit);
			unit.pos = command.pos.ToLVector();
			unit.forward = command.forward.ToLVector();
			if (command.path.Count <= 0 || await unit.GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent).AIMove(command.path))
			{
				await unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).SyncPos();
			}
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
