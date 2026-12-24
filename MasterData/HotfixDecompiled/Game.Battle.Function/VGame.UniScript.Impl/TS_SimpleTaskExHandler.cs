namespace VGame.UniScript.Impl
{
	public class TS_SimpleTaskExHandler : AFlowNodeHandler<TS_SimpleTaskEx>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_SimpleTaskEx self;

			public FlowOutput outPort;

			internal unsafe void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 8;
					goto IL_0008;
				}
				goto IL_012c;
				IL_012c:
				num = 7;
				goto IL_0008;
				IL_0008:
				IUniAgent uniAgent = default;
				Unit unit = default;
				int num3 = default;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 1:
					{
						Unit obj = uniAgent as Unit;
						if (obj == null)
						{
							unit = obj;
							num = 4;
						}
						else
						{
							unit = obj;
							num = 3;
						}
						continue;
					}
					case 3:
						num2 = ((((Unit)(unit)).Type == (EEntityType)(4)) ? 1 : 0);
						goto IL_01b2;
					case 2:
						uniAgent = ((TeamEntity)(((BattleScriptComponent)(((Entity)(((Entity)(uniAgent as Entity)).CurrentScene())).GetComponent<BattleScriptComponent>())).GetDirectorSkillTeam())).GetCurMainMember();
						goto IL_00f1;
					case 0:
						((SimpleTask)(self.actionTask)).ExecuteOnNode((IUniAgent)(uniAgent), (Node)(self), (Graph)(((Node)(self)).rootGraph));
						if (((Flow*)((nint)(&f)))->node != null)
						{
							num = 5;
							continue;
						}
						return;
					case 6:
						if (num3 != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00f1;
					case 4:
						num2 = 0;
						goto IL_01b2;
					case 5:
						((FlowOutput)(outPort)).Call((f));
						return;
					case 7:
						{
							((Task)(self.actionTask)).SetOwnerSystem((ITaskSystem)(((Node)(self)).rootGraph));
							uniAgent = ((ATargetScriptBase)(self)).Owner<IUniAgent>();
							if (uniAgent != null)
							{
								num = 1;
								continue;
							}
							goto IL_00f1;
						}
						IL_01b2:
						num3 = num2;
						num = 6;
						continue;
						IL_00f1:
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((226205183));
				goto IL_012c;
			}
		}

		public override void RegisterPorts(TS_SimpleTaskEx self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0062;
			IL_0062:
			num = 0;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					obj.outPort = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					if (obj.self.actionTask != null)
					{
						goto IL_00ac;
					}
					return;
				case 1:
					((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
					return;
				}
				break;
				IL_00ac:
				num = 1;
			}
			TraceRt.E0((179417398));
			goto IL_0062;
		}
	}
}
