using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检查战斗状态机状态", 0)]
[Category("Battle/Common/Condition")]
public class CheckBattleFieldState : ConditionTask
{
	private IFieldState _iFieldState;

	[Name("设置状态", 0)]
	public EBattleFieldState state;

	protected override string info => "检查战斗状态机状态";

	protected override string OnInit()
	{
		_iFieldState = entity.GetEntity<AliveEntity>() as IFieldState;
		return base.OnInit();
	}

	protected override bool OnCheck()
	{
		if (_iFieldState != null && _iFieldState.GetFieldState() == state)
		{
			return true;
		}
		return false;
	}
}
