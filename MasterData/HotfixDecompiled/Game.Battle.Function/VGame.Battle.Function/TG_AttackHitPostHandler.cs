namespace VGame.Battle.Function
{
	public class TG_AttackHitPostHandler : AFlowNodeHandler<TG_AttackHitPost>, IGenericEvtScriptHandler
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public TG_AttackHitPost flowNode;

			internal Unit <RegisterPorts>b__0()
			{
				return flowNode.Attacker;
			}

			internal Unit <RegisterPorts>b__1()
			{
				return flowNode.Defender;
			}

			internal EAttackResult <RegisterPorts>b__2()
			{
				return flowNode.AttackResult;
			}
		}

		public override void OnPostGraphStarted(TG_AttackHitPost flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 3;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
					entity = null;
					if (buffGraph != null)
					{
						num = 1;
						continue;
					}
					goto IL_0052;
				case 0:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_AttackHitPost>)(new Action<Evt_AttackHitPost>(flowNode.OnFireEvent)), (((byte)(0))) != 0);
					return;
				case 1:
					{
						entity = buffGraph.buff.ownerSkill;
						goto IL_0052;
					}
					IL_0052:
					if (entity != null)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((204079446));
			goto IL_004a;
		}

		public override void OnGraphStoped(TG_AttackHitPost flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_007a;
			IL_007a:
			num = 3;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
					entity = null;
					if (buffGraph != null)
					{
						num = 0;
						continue;
					}
					goto IL_006d;
				case 2:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_AttackHitPost>)(new Action<Evt_AttackHitPost>(flowNode.OnFireEvent)));
					return;
				case 0:
					{
						entity = buffGraph.buff.ownerSkill;
						goto IL_006d;
					}
					IL_006d:
					if (entity != null)
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((364160900));
			goto IL_007a;
		}

		public override void RegisterPorts(TG_AttackHitPost flowNodeBase)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0079;
			IL_0079:
			num = 0;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass2_0 obj = default;
			FlowOutput flowOutput = default;
			TG_AttackHitPost tG_AttackHitPost = default;
			while (true)
			{
				TG_AttackHitPost tG_AttackHitPost2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					obj = new <>c__DisplayClass2_0();
					obj.flowNode = flowNodeBase;
					tG_AttackHitPost2 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tG_AttackHitPost = tG_AttackHitPost2;
						num = 3;
						continue;
					}
					goto IL_00a8;
				case 3:
					tG_AttackHitPost2 = tG_AttackHitPost;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (478428837));
					goto IL_00a8;
				case 1:
					{
						tG_AttackHitPost.exec = flowOutput;
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("Attacker"), (ValueHandler<Unit>)(new ValueHandler<Unit>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("Defender"), (ValueHandler<Unit>)(new ValueHandler<Unit>(obj.<RegisterPorts>b__1)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("AttackResult"), (ValueHandler<EAttackResult>)(new ValueHandler<EAttackResult>(obj.<RegisterPorts>b__2)), (string)(""));
						return;
					}
					IL_00a8:
					flowOutput = flowOutput2;
					tG_AttackHitPost = tG_AttackHitPost2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((133165111));
			goto IL_0079;
		}
	}
}
