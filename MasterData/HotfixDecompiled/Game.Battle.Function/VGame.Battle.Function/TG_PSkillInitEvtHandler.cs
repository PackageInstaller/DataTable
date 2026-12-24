namespace VGame.Battle.Function
{
	public class TG_PSkillInitEvtHandler : AFlowNodeHandler<TG_PSkillInitEvt>, IGenericEvtScriptHandler
	{
		public override void OnPostGraphStarted(TG_PSkillInitEvt flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0078;
			IL_0078:
			num = 2;
			goto IL_000b;
			IL_000b:
			Entity entity = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PSkillInitEvent>)(new Action<Evt_PSkillInitEvent>(flowNode.OnFireEvent)), (((byte)(0))) != 0);
					return;
				case 0:
					entity = buffGraph.buff.ownerSkill;
					goto IL_0088;
				case 2:
					{
						buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
						entity = null;
						if (buffGraph != null)
						{
							num = 0;
							continue;
						}
						goto IL_0088;
					}
					IL_0088:
					if (entity != null)
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((304964232));
			goto IL_0078;
		}

		public override void OnGraphStoped(TG_PSkillInitEvt flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_006d;
			IL_006d:
			num = 0;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PSkillInitEvent>)(new Action<Evt_PSkillInitEvent>(flowNode.OnFireEvent)));
					return;
				case 0:
					buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
					entity = null;
					if (buffGraph != null)
					{
						num = 2;
						continue;
					}
					goto IL_0020;
				case 2:
					{
						entity = buffGraph.buff.ownerSkill;
						goto IL_0020;
					}
					IL_0020:
					if (entity != null)
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((62655908));
			goto IL_006d;
		}

		public override void RegisterPorts(TG_PSkillInitEvt flowNodeBase)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_007c;
			IL_007c:
			num = 2;
			goto IL_0008;
			IL_0008:
			TG_PSkillInitEvt tG_PSkillInitEvt = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				TG_PSkillInitEvt tG_PSkillInitEvt2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					tG_PSkillInitEvt2 = tG_PSkillInitEvt;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (500623758));
					goto IL_0091;
				case 2:
					tG_PSkillInitEvt2 = flowNodeBase;
					flowOutput2 = ((FlowNode)(tG_PSkillInitEvt2)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tG_PSkillInitEvt = tG_PSkillInitEvt2;
						num = 0;
						continue;
					}
					goto IL_0091;
				case 1:
					{
						tG_PSkillInitEvt.exec = flowOutput;
						return;
					}
					IL_0091:
					flowOutput = flowOutput2;
					tG_PSkillInitEvt = tG_PSkillInitEvt2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((302684155));
			goto IL_007c;
		}
	}
}
