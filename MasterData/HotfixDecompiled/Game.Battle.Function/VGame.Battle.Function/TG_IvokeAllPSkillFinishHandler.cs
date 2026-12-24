namespace VGame.Battle.Function
{
	public class TG_IvokeAllPSkillFinishHandler : AFlowNodeHandler<TG_IvokeAllPSkillFinish>, IGenericEvtScriptHandler
	{
		public override void OnPostGraphStarted(TG_IvokeAllPSkillFinish flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0023;
			IL_0023:
			num = 0;
			goto IL_000b;
			IL_000b:
			Entity entity = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_IvokeAllPSkillFinish>)(new Action<Evt_IvokeAllPSkillFinish>(flowNode.OnFireEvent)), (((byte)(0))) != 0);
					return;
				case 1:
					entity = buffGraph.buff.ownerSkill;
					goto IL_0088;
				case 0:
					{
						buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
						entity = null;
						if (buffGraph != null)
						{
							num = 1;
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
			TraceRt.E0((276466954));
			goto IL_0023;
		}

		public override void OnGraphStoped(TG_IvokeAllPSkillFinish flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_006c;
			IL_006c:
			num = 0;
			goto IL_000b;
			IL_000b:
			Entity entity = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_IvokeAllPSkillFinish>)(new Action<Evt_IvokeAllPSkillFinish>(flowNode.OnFireEvent)));
					return;
				case 2:
					entity = buffGraph.buff.ownerSkill;
					goto IL_008e;
				case 0:
					{
						buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
						entity = null;
						if (buffGraph != null)
						{
							num = 2;
							continue;
						}
						goto IL_008e;
					}
					IL_008e:
					if (entity != null)
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((148044712));
			goto IL_006c;
		}

		public override void RegisterPorts(TG_IvokeAllPSkillFinish flowNodeBase)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0076;
			IL_0076:
			num = 2;
			goto IL_0008;
			IL_0008:
			FlowOutput flowOutput = default;
			TG_IvokeAllPSkillFinish tG_IvokeAllPSkillFinish = default;
			while (true)
			{
				TG_IvokeAllPSkillFinish tG_IvokeAllPSkillFinish2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 2:
					tG_IvokeAllPSkillFinish2 = flowNodeBase;
					flowOutput2 = ((FlowNode)(tG_IvokeAllPSkillFinish2)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tG_IvokeAllPSkillFinish = tG_IvokeAllPSkillFinish2;
						num = 0;
						continue;
					}
					goto IL_0088;
				case 0:
					tG_IvokeAllPSkillFinish2 = tG_IvokeAllPSkillFinish;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (109690270));
					goto IL_0088;
				case 1:
					{
						tG_IvokeAllPSkillFinish.exec = flowOutput;
						return;
					}
					IL_0088:
					flowOutput = flowOutput2;
					tG_IvokeAllPSkillFinish = tG_IvokeAllPSkillFinish2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((123938981));
			goto IL_0076;
		}
	}
}
