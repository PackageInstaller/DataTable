using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Lens.Framework;

namespace Azur.Gameplay.WorldGraph;

public class SendEventComponent : IGraphSendEventComponent, IGraphOperateComponent, IClass
{
	private SingletonEventDispatcher<EGraphSendEventType> m_SingletonEvent;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EOperateType GetOperateType()
	{
		return EOperateType.GraphSendEvent;
	}

	public void Init(GraphOperateData data)
	{
		m_SingletonEvent = new SingletonEventDispatcher<EGraphSendEventType>();
		if (data is SendEventComponentInitData sendEventComponentInitData)
		{
			m_SingletonEvent.rid = sendEventComponentInitData.rid;
		}
	}

	public void SetParam(GraphOperateData data)
	{
	}

	public GraphReturnData GetData(GraphGetParamData data)
	{
		return null;
	}

	public bool Operate(GraphOperateData data, ref GraphOperateReturnData returnData)
	{
		return true;
	}

	public void OnReset()
	{
		m_SingletonEvent?.Dispose();
		m_SingletonEvent = null;
	}

	public void GraphUnRegister(EGraphSendEventType eventEnum, IEventDispatcher<EGraphSendEventType>.Listener listener)
	{
		m_SingletonEvent?.UnregisterEvent(eventEnum, listener);
	}

	public void GraphRegister(EGraphSendEventType eventEnum, IEventDispatcher<EGraphSendEventType>.Listener listener)
	{
		m_SingletonEvent?.RegisterEvent(eventEnum, listener);
	}

	public void GraphDispatch(EGraphSendEventType eventType, VarList varList = null)
	{
		m_SingletonEvent?.DispatchEvent(eventType, varList);
	}
}
