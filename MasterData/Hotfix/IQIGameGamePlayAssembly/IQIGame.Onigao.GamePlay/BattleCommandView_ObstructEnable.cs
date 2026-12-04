using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_ObstructEnable : BaseBattleCommandView<BattleCommand_ObstructEnable>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.ObstructEnable;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		if (unit == null)
		{
			return;
		}
		CollisionViewComponent component = unit.GetComponent<CollisionViewComponent>(ETComponentType.CollisionViewComponent);
		if (component != null)
		{
			if (command.enable)
			{
				component.Enable();
			}
			else
			{
				component.Disable();
			}
		}
	}
}
