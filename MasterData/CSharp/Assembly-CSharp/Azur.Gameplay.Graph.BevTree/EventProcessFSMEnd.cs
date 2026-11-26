using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Description("FSM流程状态机事件结束")]
[Name("FSM流程状态机事件结束回调", 0)]
[Icon("World", false, "")]
public class EventProcessFSMEnd : CommonOneBaseAction
{
	protected override bool OnPlay()
	{
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		EventManager.Dispatch(EEventType.ProcessFSMStateEnd, null);
	}
}
