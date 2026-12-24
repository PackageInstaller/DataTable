namespace VGame.UniScript.Impl
{
	public class TS_SetUnitBlackboardHandler<T> : AFlowNodeHandler<TS_SetUnitBlackboard<T>>, IBlackboardGenericScriptHandler
	{
		public override void RegisterPorts(TS_SetUnitBlackboard<T> flowNode)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((3813932));
			}
			TS_SetUnitBlackboard<T> tS_SetUnitBlackboard = flowNode;
			ValueInput<string> valueInput = ((FlowNode)(flowNode)).AddValueInput<string>((string)("变量名"), (string)("bbn"));
			if (TraceRt.On)
			{
				TraceRt.WO((valueInput), (225788137));
			}
			tS_SetUnitBlackboard.bbName = valueInput;
			TS_SetUnitBlackboard<T> tS_SetUnitBlackboard2 = flowNode;
			ValueInput<T> valueInput2 = flowNode.AddValueInput<T>("值", "v");
			if (TraceRt.On)
			{
				TraceRt.WO((valueInput2), (ExprUtility.Add((1630249481), (-1325970707))));
			}
			tS_SetUnitBlackboard2.val = valueInput2;
			TS_SetUnitBlackboard<T> tS_SetUnitBlackboard3 = flowNode;
			FlowOutput flowOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
			if (TraceRt.On)
			{
				TraceRt.WO((flowOutput), (64182121));
			}
			tS_SetUnitBlackboard3.output = flowOutput;
			((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow flow) =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((341374408));
				}
				string text = ((ValueInput<string>)(flowNode.bbName)).value;
				T source = flowNode.val.value;
				Entity entity = ((ATargetScriptBase)(flowNode)).Owner<Entity>();
				if (entity != null && !string.IsNullOrEmpty(text))
				{
					BlackboardComponent blackboardComponent = ((Entity)(entity)).GetComponent<BlackboardComponent>();
					if (blackboardComponent != null)
					{
						Type typeFromHandle = typeof(T);
						if (typeFromHandle == typeof(FP))
						{
							((BlackboardComponent)(blackboardComponent)).SetFP((string)(text), (Unsafe.As<T, FP>(ref source)));
						}
						else if (typeFromHandle == typeof(TSVector))
						{
							((BlackboardComponent)(blackboardComponent)).SetVector((string)(text), (Unsafe.As<T, TSVector>(ref source)));
						}
						else if (!typeFromHandle.IsValueType)
						{
							((BlackboardComponent)(blackboardComponent)).SetObject((string)(text), (Unsafe.As<T, object>(ref source)));
						}
					}
				}
				((FlowOutput)(flowNode.output)).Call((flow));
			})), (string)(""));
		}
	}
}
