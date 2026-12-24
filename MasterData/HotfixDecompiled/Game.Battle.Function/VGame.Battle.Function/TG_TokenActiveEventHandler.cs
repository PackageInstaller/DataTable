namespace VGame.Battle.Function
{
	public class TG_TokenActiveEventHandler : AFlowNodeHandler<TG_TokenActiveEvent>
	{
		public override void OnPostGraphStarted(TG_TokenActiveEvent flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((EventDispatcherComponent)(TG_TokenEventHandlerUtility.GetDispatcher((EventNode)(flowNode), (Entity)(((ValueInput<Entity>)(flowNode.target)).value)))).RegisterEvent((Action<Evt_TokenActive>)(new Action<Evt_TokenActive>(flowNode.OnFireTokenActive)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			}
			TraceRt.E0((ExprUtility.Xor((-1082289195), (-1210337769))));
			goto IL_0049;
		}

		public override void OnGraphStoped(TG_TokenActiveEvent flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((EventDispatcherComponent)(TG_TokenEventHandlerUtility.GetDispatcher((EventNode)(flowNode), (Entity)(((ValueInput<Entity>)(flowNode.target)).value)))).UnRegisterEvent((Action<Evt_TokenActive>)(new Action<Evt_TokenActive>(flowNode.OnFireTokenActive)));
				return;
			}
			TraceRt.E0((262579356));
			goto IL_003a;
		}

		public unsafe override void RegisterPorts(TG_TokenActiveEvent flowNode)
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
				TG_TokenEventHandlerUtility.RegisterBasePorts((EventNode)(flowNode), out *(ValueInput<Entity>*)((UIntPtr)Unsafe.AsPointer(ref flowNode.target)), out *(ValueInput<FP>*)((UIntPtr)Unsafe.AsPointer(ref flowNode.TriggerTimeInterval)), out *(ValueInput<int>*)((UIntPtr)Unsafe.AsPointer(ref flowNode.totalTimes)), out *(FlowOutput*)((UIntPtr)Unsafe.AsPointer(ref flowNode.exec)));
				((FlowNode)(flowNode)).AddValueOutput((string)("Owner"), (Type)(typeof(Unit)), (ValueHandlerObject)((ValueHandlerObject)(() => flowNode.evtObj.Owner)), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("Type"), (Type)(typeof(ETokenType)), (ValueHandlerObject)((ValueHandlerObject)(() => flowNode.evtObj.Type)), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("Num"), (Type)(typeof(int)), (ValueHandlerObject)((ValueHandlerObject)(() => flowNode.evtObj.Num)), (string)(""));
				return;
			}
			TraceRt.E0((154509581));
			goto IL_0029;
		}
	}
}
