namespace VGame.Battle.Function
{
	public class TG_EventHandler<T> : AFlowNodeHandler<TG_Event<T>>, IGenericEvtScriptHandler where T : IScriptEventArg
	{
		public override void OnPostGraphStarted(TG_Event<T> flowNode)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((525429012));
			}
			if (((ValueInput<Entity>)(flowNode.target)).value != null)
			{
				((Entity)(((ValueInput<Entity>)(flowNode.target)).value)).GetComponent<EventDispatcherComponent>().RegisterEvent<T>(flowNode.OnFireEvent, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			}
			else if (typeof(T).IsSubclassOf(typeof(IPassiveEventArg)))
			{
				VGame.Battle.Model.BuffGraph buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
				Entity entity = null;
				if (buffGraph != null)
				{
					entity = buffGraph.buff.ownerSkill;
				}
				if (entity != null)
				{
					((Entity)(entity)).GetComponent<EventDispatcherComponent>().RegisterEvent<T>(flowNode.OnFireEvent, (byte)(0) != 0);
				}
			}
			else
			{
				((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>().RegisterEvent<T>(flowNode.OnFireEvent, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
			}
		}

		public override void OnGraphStoped(TG_Event<T> flowNode)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((93365454));
			}
			if (((ValueInput<Entity>)(flowNode.target)).value != null)
			{
				((Entity)(((ValueInput<Entity>)(flowNode.target)).value)).GetComponent<EventDispatcherComponent>().UnRegisterEvent<T>(flowNode.OnFireEvent);
				return;
			}
			VGame.Battle.Model.BuffGraph buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
			Entity entity = null;
			if (buffGraph != null)
			{
				entity = buffGraph.buff.ownerSkill;
			}
			if (entity != null)
			{
				((Entity)(entity)).GetComponent<EventDispatcherComponent>().UnRegisterEvent<T>(flowNode.OnFireEvent);
			}
			((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>().UnRegisterEvent<T>(flowNode.OnFireEvent);
		}

		public override void RegisterPorts(TG_Event<T> flowNodeBase)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((254974311));
			}
			TG_Event<T> tG_Event = flowNodeBase;
			ValueInput<Entity> valueInput = ((FlowNode)(flowNodeBase)).AddValueInput<Entity>((string)("目标"), (string)("target"));
			if (TraceRt.On)
			{
				TraceRt.WO((valueInput), (151242551));
			}
			tG_Event.target = valueInput;
			TG_Event<T> tG_Event2 = flowNodeBase;
			ValueInput<FP> valueInput2 = ((ValueInput<FP>)(((FlowNode)(flowNodeBase)).AddValueInput<FP>((string)("触发事件时间间隔(秒)"), (string)("triggerTimeInterval")))).SetDefaultAndSerializedValue(((0)));
			if (TraceRt.On)
			{
				TraceRt.WO((valueInput2), (485679457));
			}
			tG_Event2.TriggerTimeInterval = valueInput2;
			TG_Event<T> tG_Event3 = flowNodeBase;
			ValueInput<int> valueInput3 = ((ValueInput<int>)(((FlowNode)(flowNodeBase)).AddValueInput<int>((string)("触发次数"), (string)("times")))).SetDefaultAndSerializedValue((-1));
			if (TraceRt.On)
			{
				TraceRt.WO((valueInput3), (167355411));
			}
			tG_Event3.totalTimes = valueInput3;
			TG_Event<T> tG_Event4 = flowNodeBase;
			FlowOutput flowOutput = ((FlowNode)(flowNodeBase)).AddFlowOutput((string)("Exec"), (string)(""));
			if (TraceRt.On)
			{
				TraceRt.WO((flowOutput), (0x57CF7DAC ^ 1558875967));
			}
			tG_Event4.exec = flowOutput;
			FieldInfo[] fields = typeof(T).GetFields((BindingFlags)(20));
			for (int i = ExprUtility.Multiply((-1691519837), (0)); i < fields.Length; i += 1)
			{
				FieldInfo fieldInfo = fields[i];
				((FlowNode)(flowNodeBase)).AddValueOutput((string)(fieldInfo.Name), (Type)(fieldInfo.FieldType), (ValueHandlerObject)((ValueHandlerObject)(() => (flowNodeBase.evtObj == null) ? null : fieldInfo.GetValue(flowNodeBase.evtObj))), (string)(""));
			}
		}
	}
}
