namespace VGame.Battle.Function
{
	public class TG_ChessBuildEvtHandler : AFlowNodeHandler<TG_ChessBuildEvt>, IGenericEvtScriptHandler
	{
		public override void OnPostGraphStarted(TG_ChessBuildEvt flowNode)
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
				((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).GraphAgent<Entity>())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ChessBuildEvent>)(new Action<Evt_ChessBuildEvent>(flowNode.OnFireEvent)), (((byte)(0))) != 0);
				return;
			}
			TraceRt.E0((0x19E1ADED ^ 189238487));
			goto IL_0029;
		}

		public override void OnGraphStoped(TG_ChessBuildEvt flowNode)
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
				((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).GraphAgent<Entity>())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_ChessBuildEvent>)(new Action<Evt_ChessBuildEvent>(flowNode.OnFireEvent)));
				return;
			}
			TraceRt.E0((ExprUtility.Add((-1162581453), (1602897597))));
			goto IL_0029;
		}

		public override void RegisterPorts(TG_ChessBuildEvt flowNodeBase)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0085;
			IL_0085:
			num = 0;
			goto IL_0008;
			IL_0008:
			TG_ChessBuildEvt tG_ChessBuildEvt = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				TG_ChessBuildEvt tG_ChessBuildEvt2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 3:
					tG_ChessBuildEvt2 = tG_ChessBuildEvt;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (503960176));
					goto IL_009d;
				case 0:
					tG_ChessBuildEvt2 = flowNodeBase;
					flowOutput2 = ((FlowNode)(tG_ChessBuildEvt2)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tG_ChessBuildEvt = tG_ChessBuildEvt2;
						num = 3;
						continue;
					}
					goto IL_009d;
				case 2:
					{
						tG_ChessBuildEvt.exec = flowOutput;
						return;
					}
					IL_009d:
					flowOutput = flowOutput2;
					tG_ChessBuildEvt = tG_ChessBuildEvt2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1579195743), (142208007))));
			goto IL_0085;
		}
	}
}
