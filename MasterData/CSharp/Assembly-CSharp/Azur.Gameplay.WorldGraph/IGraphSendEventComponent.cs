using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Lens.Framework;

namespace Azur.Gameplay.WorldGraph;

public interface IGraphSendEventComponent : IGraphOperateComponent, IClass
{
	void GraphUnRegister(EGraphSendEventType eventEnum, IEventDispatcher<EGraphSendEventType>.Listener listener);

	void GraphRegister(EGraphSendEventType eventEnum, IEventDispatcher<EGraphSendEventType>.Listener listener);

	void GraphDispatch(EGraphSendEventType eventType, VarList varList = null);
}
