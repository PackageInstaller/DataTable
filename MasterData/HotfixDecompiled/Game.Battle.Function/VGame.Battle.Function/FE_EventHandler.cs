namespace VGame.Battle.Function
{
	public class FE_EventHandler<T> : AFlowNodeHandler<FE_Event<T>>, IGenericEvtScriptHandler where T : IScriptEventArg
	{
		public override void RegisterPorts(FE_Event<T> flowNode)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((172289867));
			}
			FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
			FE_Event<T> fE_Event = flowNode;
			ValueInput<Unit> valueInput = ((FlowNode)(flowNode)).AddValueInput<Unit>((string)("target"), (string)(""));
			if (TraceRt.On)
			{
				TraceRt.WO((valueInput), (469193611));
			}
			fE_Event.target = valueInput;
			((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow flow) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((423131864));
				}
				Entity entity = null;
				switch (flowNode.TargetType)
				{
				case EEventTargetType.Unit:
					entity = ((ValueInput<Unit>)(flowNode.target)).value;
					if (entity == null)
					{
						entity = ((Node)(flowNode)).GraphAgent<Unit>();
					}
					break;
				case EEventTargetType.ClientScene:
					entity = ((Node)(flowNode)).ClientScene();
					break;
				case EEventTargetType.Domain:
					entity = ((Node)(flowNode)).Domain();
					break;
				}
				if (entity == null)
				{
					((Node)(flowNode)).Fail((string)("No Unit Target"));
				}
				else
				{
					((Entity)(entity)).GetComponent<EventDispatcherComponent>().FireEvent(flowNode.evtObj);
					((FlowOutput)(output)).Call((flow));
				}
			})), (string)(""));
		}
	}
}
