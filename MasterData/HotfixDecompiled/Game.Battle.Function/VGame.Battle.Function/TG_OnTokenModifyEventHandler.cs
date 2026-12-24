namespace VGame.Battle.Function
{
	public class TG_OnTokenModifyEventHandler : AFlowNodeHandler<TG_OnTokenModifyEvent>
	{
		public override void OnPostGraphStarted(TG_OnTokenModifyEvent flowNode)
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
				((EventDispatcherComponent)(TG_TokenEventHandlerUtility.GetDispatcher((EventNode)(flowNode), (Entity)(((ValueInput<Entity>)(flowNode.target)).value)))).RegisterEvent((Action<Evt_OnTokenModify>)(new Action<Evt_OnTokenModify>(flowNode.OnFireOnTokenModify)), (((byte)(0))) != 0);
				return;
			}
			TraceRt.E0((142463614));
			goto IL_0029;
		}

		public override void OnGraphStoped(TG_OnTokenModifyEvent flowNode)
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
				((EventDispatcherComponent)(TG_TokenEventHandlerUtility.GetDispatcher((EventNode)(flowNode), (Entity)(((ValueInput<Entity>)(flowNode.target)).value)))).UnRegisterEvent((Action<Evt_OnTokenModify>)(new Action<Evt_OnTokenModify>(flowNode.OnFireOnTokenModify)));
				return;
			}
			TraceRt.E0((355533498));
			goto IL_0029;
		}

		public unsafe override void RegisterPorts(TG_OnTokenModifyEvent flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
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
				((FlowNode)(flowNode)).AddValueOutput((string)("pSkill"), (Type)(typeof(PassiveSkillInstance)), (ValueHandlerObject)((ValueHandlerObject)(() => flowNode.evtObj.pSkill)), (string)(""));
				return;
			}
			TraceRt.E0((490802123));
			goto IL_002f;
		}
	}
}
