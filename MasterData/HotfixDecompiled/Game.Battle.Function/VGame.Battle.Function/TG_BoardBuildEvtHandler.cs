namespace VGame.Battle.Function
{
	public class TG_BoardBuildEvtHandler : AFlowNodeHandler<TG_BoardBuildEvt>, IGenericEvtScriptHandler
	{
		public override void OnPostGraphStarted(TG_BoardBuildEvt flowNode)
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
				((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).GraphAgent<Entity>())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BoardBuildEvent>)(new Action<Evt_BoardBuildEvent>(flowNode.OnFireEvent)), (((byte)(0))) != 0);
				return;
			}
			TraceRt.E0((525440826));
			goto IL_002f;
		}

		public override void OnGraphStoped(TG_BoardBuildEvt flowNode)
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
				((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).GraphAgent<Entity>())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_BoardBuildEvent>)(new Action<Evt_BoardBuildEvent>(flowNode.OnFireEvent)));
				return;
			}
			TraceRt.E0((222225536));
			goto IL_0021;
		}

		public override void RegisterPorts(TG_BoardBuildEvt flowNodeBase)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005c;
			IL_005c:
			num = 3;
			goto IL_0008;
			IL_0008:
			TG_BoardBuildEvt tG_BoardBuildEvt = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				TG_BoardBuildEvt tG_BoardBuildEvt2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 1:
					tG_BoardBuildEvt2 = tG_BoardBuildEvt;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (430675256));
					goto IL_0091;
				case 3:
					tG_BoardBuildEvt2 = flowNodeBase;
					flowOutput2 = ((FlowNode)(tG_BoardBuildEvt2)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tG_BoardBuildEvt = tG_BoardBuildEvt2;
						num = 1;
						continue;
					}
					goto IL_0091;
				case 2:
					{
						tG_BoardBuildEvt.exec = flowOutput;
						return;
					}
					IL_0091:
					flowOutput = flowOutput2;
					tG_BoardBuildEvt = tG_BoardBuildEvt2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((514919067));
			goto IL_005c;
		}
	}
}
