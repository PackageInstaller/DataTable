namespace VGame.Battle.Function
{
	public class TG_TokenCommonEventHandler : AFlowNodeHandler<TG_TokenCommonEvent>, IGenericEvtScriptHandler
	{
		public override void OnPostGraphStarted(TG_TokenCommonEvent flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((EventDispatcherComponent)(TG_TokenEventHandlerUtility.GetDispatcher((EventNode)(flowNode), (Entity)(((ValueInput<Entity>)(flowNode.target)).value)))).RegisterEvent((Action<Evt_TokenCommon>)(new Action<Evt_TokenCommon>(flowNode.OnFireTokenCommon)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			}
			TraceRt.E0((87940142));
			goto IL_0021;
		}

		public override void OnGraphStoped(TG_TokenCommonEvent flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((EventDispatcherComponent)(TG_TokenEventHandlerUtility.GetDispatcher((EventNode)(flowNode), (Entity)(((ValueInput<Entity>)(flowNode.target)).value)))).UnRegisterEvent((Action<Evt_TokenCommon>)(new Action<Evt_TokenCommon>(flowNode.OnFireTokenCommon)));
				return;
			}
			TraceRt.E0((184436530));
			goto IL_0029;
		}

		public unsafe override void RegisterPorts(TG_TokenCommonEvent flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				TG_TokenEventHandlerUtility.RegisterBasePorts((EventNode)(flowNode), out *(ValueInput<Entity>*)((UIntPtr)Unsafe.AsPointer(ref flowNode.target)), out *(ValueInput<FP>*)((UIntPtr)Unsafe.AsPointer(ref flowNode.TriggerTimeInterval)), out *(ValueInput<int>*)((UIntPtr)Unsafe.AsPointer(ref flowNode.totalTimes)), out *(FlowOutput*)((UIntPtr)Unsafe.AsPointer(ref flowNode.exec)));
				((FlowNode)(flowNode)).AddValueOutput((string)("Owner"), (Type)(typeof(Unit)), (ValueHandlerObject)((ValueHandlerObject)(() => flowNode.evtObj.Owner)), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("Type"), (Type)(typeof(ETokenType)), (ValueHandlerObject)((ValueHandlerObject)(() => flowNode.evtObj.Type)), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("Num"), (Type)(typeof(int)), (ValueHandlerObject)((ValueHandlerObject)(() => flowNode.evtObj.Num)), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("pSkill"), (Type)(typeof(PassiveSkillInstance)), (ValueHandlerObject)((ValueHandlerObject)(() => flowNode.evtObj.pSkill)), (string)(""));
				return;
			}
			TraceRt.E0((ExprUtility.Add((845649684), (-734783353))));
			goto IL_0038;
		}
	}
}
