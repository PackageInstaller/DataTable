using Lens.Gameplay.Modules.Azur.CommonUnitState;

namespace Lens.Gameplay.Modules.Azur.Playable;

public class WorldItemLogicStateHandler : BaseLogicStateHandler
{
	public override void ChangeState(ECommonUnitStateType stateType, bool immediately = false)
	{
		base.ChangeState(stateType, immediately);
		if (Entity != null && (bool)Entity.worldData.WorldItemContrl)
		{
			Entity.worldData.WorldItemContrl.SwitchState(stateType, immediately);
		}
	}
}
