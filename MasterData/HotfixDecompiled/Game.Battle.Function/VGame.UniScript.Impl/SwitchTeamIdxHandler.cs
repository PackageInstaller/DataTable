namespace VGame.UniScript.Impl
{
	public class SwitchTeamIdxHandler : AFlowNodeHandler<SwitchTeamIdx>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public SwitchTeamIdx node;

			public FlowOutput[] cases;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_000b;
				}
				goto IL_0069;
				IL_0069:
				num = 4;
				goto IL_000b;
				IL_000b:
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (num2 >= 0)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						((FlowOutput)(cases[num2])).Call((f));
						return;
					case 4:
					{
						Unit unit = ((Node)(node)).GraphAgent<Unit>();
						TeamEntity teamEntity = ((TeamComponent)(((Entity)(((Entity)(((Node)(node)).GraphAgent<Entity>())).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
						num2 = ((TeamEntity)(teamEntity)).GetUnitIdx((Unit)(unit));
						if (teamEntity != null)
						{
							num = 3;
							continue;
						}
						return;
					}
					case 2:
						if (num2 < TeamEntity.MaxMemberCnt)
						{
							num = 1;
							continue;
						}
						return;
					}
					break;
				}
				TraceRt.E0((165115000));
				goto IL_0069;
			}
		}

		public override void RegisterPorts(SwitchTeamIdx node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00b8;
			IL_00b8:
			num = 3;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					obj = new <>c__DisplayClass0_0();
					obj.node = node;
					obj.cases = new FlowOutput[TeamEntity.MaxMemberCnt];
					num2 = 0;
					goto IL_0032;
				case 2:
					num = ((num2 >= TeamEntity.MaxMemberCnt) ? 0 : 1);
					continue;
				case 1:
					obj.cases[num2] = ((FlowNode)(obj.node)).AddFlowOutput((string)(num2.ToString()), (string)(""));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0032;
				case 0:
					{
						((FlowNode)(obj.node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0032:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((212832486));
			goto IL_00b8;
		}
	}
}
