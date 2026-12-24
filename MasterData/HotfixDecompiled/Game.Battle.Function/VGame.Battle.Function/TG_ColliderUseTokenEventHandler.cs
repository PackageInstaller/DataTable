namespace VGame.Battle.Function
{
	public class TG_ColliderUseTokenEventHandler : AFlowNodeHandler<TG_ColliderUseTokenEvent>
	{
		public override void OnPostGraphStarted(TG_ColliderUseTokenEvent flowNode)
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
				((EventDispatcherComponent)(TG_TokenEventHandlerUtility.GetDispatcher((EventNode)(flowNode), (Entity)(((ValueInput<Entity>)(flowNode.target)).value)))).RegisterEvent((Action<Evt_ColliderUseToken>)(new Action<Evt_ColliderUseToken>(flowNode.OnFireColliderUseToken)), (((byte)(0))) != 0);
				return;
			}
			TraceRt.E0((259269572));
			goto IL_0029;
		}

		public override void OnGraphStoped(TG_ColliderUseTokenEvent flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((EventDispatcherComponent)(TG_TokenEventHandlerUtility.GetDispatcher((EventNode)(flowNode), (Entity)(((ValueInput<Entity>)(flowNode.target)).value)))).UnRegisterEvent((Action<Evt_ColliderUseToken>)(new Action<Evt_ColliderUseToken>(flowNode.OnFireColliderUseToken)));
				return;
			}
			TraceRt.E0((404998779 ^ 0x444F983));
			goto IL_0018;
		}

		public unsafe override void RegisterPorts(TG_ColliderUseTokenEvent flowNode)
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
				TG_TokenEventHandlerUtility.RegisterBasePorts((EventNode)(flowNode), out *(ValueInput<Entity>*)((UIntPtr)Unsafe.AsPointer(ref flowNode.target)), out *(ValueInput<FP>*)((UIntPtr)Unsafe.AsPointer(ref flowNode.TriggerTimeInterval)), out *(ValueInput<int>*)((UIntPtr)Unsafe.AsPointer(ref flowNode.totalTimes)), out *(FlowOutput*)((UIntPtr)Unsafe.AsPointer(ref flowNode.exec)));
				((FlowNode)(flowNode)).AddValueOutput((string)("Owner"), (Type)(typeof(Unit)), (ValueHandlerObject)((ValueHandlerObject)(() => flowNode.evtObj.Owner)), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("Type"), (Type)(typeof(ETokenType)), (ValueHandlerObject)((ValueHandlerObject)(() => flowNode.evtObj.Type)), (string)(""));
				return;
			}
			TraceRt.E0((151627823));
			goto IL_0029;
		}
	}
}
