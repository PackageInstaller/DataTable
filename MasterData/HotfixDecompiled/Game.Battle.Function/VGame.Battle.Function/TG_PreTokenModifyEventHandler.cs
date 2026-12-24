namespace VGame.Battle.Function
{
	public class TG_PreTokenModifyEventHandler : AFlowNodeHandler<TG_PreTokenModifyEvent>
	{
		public override void OnPostGraphStarted(TG_PreTokenModifyEvent flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((EventDispatcherComponent)(TG_TokenEventHandlerUtility.GetDispatcher((EventNode)(flowNode), (Entity)(((ValueInput<Entity>)(flowNode.target)).value)))).RegisterEvent((Action<Evt_PreTokenModify>)(new Action<Evt_PreTokenModify>(flowNode.OnFirePreTokenModify)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			}
			TraceRt.E0((468336908));
			goto IL_0029;
		}

		public override void OnGraphStoped(TG_PreTokenModifyEvent flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((EventDispatcherComponent)(TG_TokenEventHandlerUtility.GetDispatcher((EventNode)(flowNode), (Entity)(((ValueInput<Entity>)(flowNode.target)).value)))).UnRegisterEvent((Action<Evt_PreTokenModify>)(new Action<Evt_PreTokenModify>(flowNode.OnFirePreTokenModify)));
				return;
			}
			TraceRt.E0((178886728));
			goto IL_0020;
		}

		public unsafe override void RegisterPorts(TG_PreTokenModifyEvent flowNode)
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
				TG_TokenEventHandlerUtility.RegisterBasePorts((EventNode)(flowNode), out *(ValueInput<Entity>*)((UIntPtr)Unsafe.AsPointer(ref flowNode.target)), out *(ValueInput<FP>*)((UIntPtr)Unsafe.AsPointer(ref flowNode.TriggerTimeInterval)), out *(ValueInput<int>*)((UIntPtr)Unsafe.AsPointer(ref flowNode.totalTimes)), out *(FlowOutput*)((UIntPtr)Unsafe.AsPointer(ref flowNode.exec)));
				((FlowNode)(flowNode)).AddValueOutput((string)("Owner"), (Type)(typeof(Unit)), (ValueHandlerObject)((ValueHandlerObject)(() => flowNode.evtObj.Owner)), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("Type"), (Type)(typeof(ETokenType)), (ValueHandlerObject)((ValueHandlerObject)(() => flowNode.evtObj.Type)), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("Num"), (Type)(typeof(int)), (ValueHandlerObject)((ValueHandlerObject)(() => flowNode.evtObj.Num)), (string)(""));
				return;
			}
			TraceRt.E0((409573467));
			goto IL_0021;
		}
	}
}
