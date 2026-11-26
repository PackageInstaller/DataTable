using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("持续不可打断的状态", 0)]
[Category("Entity/LSA/Follow")]
public class CheckIsContinueState : ConditionTask
{
	protected override bool OnCheck()
	{
		bool result = false;
		if (!entity.GetEntity<AliveEntity>().IsValid())
		{
			return false;
		}
		EFsmStateType currentStateType = entity.GetEntity<AliveEntity>().state.GetCurrentStateType();
		if (currentStateType == EFsmStateType.LandOn || currentStateType == EFsmStateType.LandOnW || currentStateType == EFsmStateType.TakeOff || currentStateType == EFsmStateType.TakeOffW)
		{
			result = true;
		}
		return result;
	}
}
