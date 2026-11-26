using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Description("收到状态消息")]
[Name("收到其他蓝图与行为树或者状态机之类功能的内部消息逻辑", 0)]
public class GetGraphEvent : CommonOneBaseAction
{
	public EGraphEvent getEvent;

	protected override bool OnPlay()
	{
		EventAdapter<EGraphEvent>.instance.Listen(getEvent, OnEventSend);
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		EventAdapter<EGraphEvent>.instance.Cancel(getEvent, OnEventSend);
	}

	private void OnEventSend(EGraphEvent id, VarList args)
	{
	}
}
