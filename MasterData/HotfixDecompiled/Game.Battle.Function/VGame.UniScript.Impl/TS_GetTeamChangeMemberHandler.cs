namespace VGame.UniScript.Impl
{
	public class TS_GetTeamChangeMemberHandler : AFlowNodeHandler<TS_GetTeamChangeMember>
	{
		public override void RegisterPorts(TS_GetTeamChangeMember flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FlowNode)(flowNode)).AddValueOutput((string)("CurrentMain"), (ValueHandler<Unit>)((ValueHandler<Unit>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_000b;
					}
					goto IL_00b0;
					IL_00b0:
					num2 = 6;
					goto IL_000b;
					IL_000b:
					Entity entity = default;
					object obj2 = default;
					TeamEntity teamEntity = default;
					while (true)
					{
						object obj3;
						switch (num2)
						{
						case 2:
							return (Unit)null;
						case 4:
							obj3 = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
							goto IL_00d3;
						case 6:
						{
							Entity entity2 = ((ATargetScriptBase)(flowNode)).Owner<Entity>();
							if (entity2 == null)
							{
								entity = entity2;
								num2 = 5;
							}
							else
							{
								entity = entity2;
								num2 = 4;
							}
							continue;
						}
						case 5:
							obj3 = null;
							goto IL_00d3;
						case 0:
						{
							TeamEntity obj = obj2 as TeamEntity;
							if (obj == null)
							{
								teamEntity = obj;
								num2 = 2;
							}
							else
							{
								teamEntity = obj;
								num2 = 3;
							}
							continue;
						}
						case 3:
							{
								return ((TeamEntity)(teamEntity)).GetCurMainMember();
							}
							IL_00d3:
							obj2 = obj3;
							num2 = 0;
							continue;
						}
						break;
					}
					TraceRt.E0((412223306));
					goto IL_00b0;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("OldMember"), (ValueHandler<Unit>)((ValueHandler<Unit>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 2;
						goto IL_0008;
					}
					goto IL_00a7;
					IL_00a7:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					Entity entity = default;
					object obj3 = default;
					TeamEntity teamEntity = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 3:
							obj = null;
							goto IL_00ca;
						case 1:
						{
							Entity entity2 = ((ATargetScriptBase)(flowNode)).Owner<Entity>();
							if (entity2 == null)
							{
								entity = entity2;
								num2 = 3;
							}
							else
							{
								entity = entity2;
								num2 = 6;
							}
							continue;
						}
						case 5:
							return (Unit)null;
						case 4:
						{
							TeamEntity obj2 = obj3 as TeamEntity;
							if (obj2 == null)
							{
								teamEntity = obj2;
								num2 = 5;
							}
							else
							{
								teamEntity = obj2;
								num2 = 0;
							}
							continue;
						}
						case 6:
							obj = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_00ca;
						case 0:
							{
								return ((TeamEntity)(teamEntity)).changeSkillOldMember;
							}
							IL_00ca:
							obj3 = obj;
							num2 = 4;
							continue;
						}
						break;
					}
					TraceRt.E0((273528831));
					goto IL_00a7;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("NewMember"), (ValueHandler<Unit>)((ValueHandler<Unit>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 2;
						goto IL_0008;
					}
					goto IL_0084;
					IL_0084:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					object obj2 = default;
					TeamEntity teamEntity = default;
					Entity entity = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 5:
						{
							TeamEntity obj3 = obj2 as TeamEntity;
							if (obj3 == null)
							{
								teamEntity = obj3;
								num2 = 6;
							}
							else
							{
								teamEntity = obj3;
								num2 = 3;
							}
							continue;
						}
						case 0:
						{
							Entity entity2 = ((ATargetScriptBase)(flowNode)).Owner<Entity>();
							if (entity2 == null)
							{
								entity = entity2;
								num2 = 1;
							}
							else
							{
								entity = entity2;
								num2 = 4;
							}
							continue;
						}
						case 1:
							obj = null;
							goto IL_00ca;
						case 6:
							return (Unit)null;
						case 4:
							obj = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
							goto IL_00ca;
						case 3:
							{
								return ((TeamEntity)(teamEntity)).changeSkillNewMember;
							}
							IL_00ca:
							obj2 = obj;
							num2 = 5;
							continue;
						}
						break;
					}
					TraceRt.E0((209616318));
					goto IL_0084;
				})), (string)(""));
				return;
			}
			TraceRt.E0((495905950));
			goto IL_0020;
		}
	}
}
