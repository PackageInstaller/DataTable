namespace VGame.UniScript.Impl
{
	public class TS_GetUnitBlackboardHandler<T> : AFlowNodeHandler<TS_GetUnitBlackboard<T>>, IBlackboardGenericScriptHandler
	{
		public override void RegisterPorts(TS_GetUnitBlackboard<T> flowNode)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((0x3B12A60F ^ 607588483));
			}
			TS_GetUnitBlackboard<T> tS_GetUnitBlackboard = flowNode;
			ValueInput<string> valueInput = ((FlowNode)(flowNode)).AddValueInput<string>((string)("变量名"), (string)("bbn"));
			if (TraceRt.On)
			{
				TraceRt.WO((valueInput), (147259828));
			}
			tS_GetUnitBlackboard.bbName = valueInput;
			flowNode.AddValueOutput("变量值", "v", () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((475147436));
				}
				T source = default;
				string text = ((ValueInput<string>)(flowNode.bbName)).value;
				Unit unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
				if (unit != null && !string.IsNullOrEmpty(text))
				{
					BlackboardComponent blackboardComponent = ((Entity)(unit)).GetComponent<BlackboardComponent>();
					if (blackboardComponent != null)
					{
						Type typeFromHandle = typeof(T);
						if (typeFromHandle == typeof(FP))
						{
							FP source2 = ((BlackboardComponent)(blackboardComponent)).GetFP((string)(text));
							source = Unsafe.As<FP, T>(ref source2);
						}
						else if (typeFromHandle == typeof(TSVector))
						{
							TSVector source3 = ((BlackboardComponent)(blackboardComponent)).GetVector((string)(text));
							source = Unsafe.As<TSVector, T>(ref source3);
							((BlackboardComponent)(blackboardComponent)).SetVector((string)(text), (Unsafe.As<T, TSVector>(ref source)));
						}
						else if (!typeFromHandle.IsValueType)
						{
							object source4 = ((BlackboardComponent)(blackboardComponent)).GetObject((string)(text));
							source = Unsafe.As<object, T>(ref source4);
						}
					}
				}
				return source;
			});
		}
	}
}
