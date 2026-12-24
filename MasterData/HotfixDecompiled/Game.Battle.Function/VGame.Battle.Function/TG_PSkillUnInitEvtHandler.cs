namespace VGame.Battle.Function
{
	public class TG_PSkillUnInitEvtHandler : AFlowNodeHandler<TG_PSkillUnInitEvt>, IGenericEvtScriptHandler
	{
		public override void OnPostGraphStarted(TG_PSkillUnInitEvt flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0023;
			IL_0023:
			num = 1;
			goto IL_000b;
			IL_000b:
			Entity entity = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					entity = buffGraph.buff.ownerSkill;
					goto IL_00d0;
				case 1:
					buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
					entity = null;
					if (buffGraph != null)
					{
						num = 3;
						continue;
					}
					goto IL_00d0;
				case 2:
					{
						((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PSkillUnInitEvent>)(new Action<Evt_PSkillUnInitEvent>(flowNode.OnFireEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_00d0:
					if (entity != null)
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((42331981), (491258839))));
			goto IL_0023;
		}

		public override void OnGraphStoped(TG_PSkillUnInitEvt flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0084;
			IL_0084:
			num = 1;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					entity = buffGraph.buff.ownerSkill;
					goto IL_007f;
				case 1:
					buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
					entity = null;
					if (buffGraph != null)
					{
						num = 3;
						continue;
					}
					goto IL_007f;
				case 2:
					{
						((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PSkillUnInitEvent>)(new Action<Evt_PSkillUnInitEvent>(flowNode.OnFireEvent)));
						return;
					}
					IL_007f:
					if (entity != null)
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((416659192));
			goto IL_0084;
		}

		public override void RegisterPorts(TG_PSkillUnInitEvt flowNodeBase)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_006b;
			IL_006b:
			num = 1;
			goto IL_0008;
			IL_0008:
			TG_PSkillUnInitEvt tG_PSkillUnInitEvt = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				TG_PSkillUnInitEvt tG_PSkillUnInitEvt2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 2:
					tG_PSkillUnInitEvt2 = tG_PSkillUnInitEvt;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (515751399));
					goto IL_00a0;
				case 1:
					tG_PSkillUnInitEvt2 = flowNodeBase;
					flowOutput2 = ((FlowNode)(tG_PSkillUnInitEvt2)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tG_PSkillUnInitEvt = tG_PSkillUnInitEvt2;
						num = 2;
						continue;
					}
					goto IL_00a0;
				case 3:
					{
						tG_PSkillUnInitEvt.exec = flowOutput;
						return;
					}
					IL_00a0:
					flowOutput = flowOutput2;
					tG_PSkillUnInitEvt = tG_PSkillUnInitEvt2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-456264739), (-1234086401))));
			goto IL_006b;
		}
	}
}
