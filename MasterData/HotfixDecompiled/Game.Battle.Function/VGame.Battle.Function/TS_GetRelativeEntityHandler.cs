namespace VGame.Battle.Function
{
	public class TS_GetRelativeEntityHandler : AFlowNodeHandler<TS_GetRelativeEntity>
	{
		public override void RegisterPorts(TS_GetRelativeEntity flowNode)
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
				((FlowNode)(flowNode)).AddValueOutput((string)("CurMain"), (ValueHandler<Unit>)((ValueHandler<Unit>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 3;
						goto IL_0008;
					}
					goto IL_0090;
					IL_0090:
					num2 = 2;
					goto IL_0008;
					IL_0008:
					TeamEntity teamEntity = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
						{
							TeamEntity obj = ((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0) as TeamEntity;
							if (obj == null)
							{
								teamEntity = obj;
								num2 = 0;
							}
							else
							{
								teamEntity = obj;
								num2 = 1;
							}
							continue;
						}
						case 0:
							return (Unit)null;
						case 1:
							return ((TeamEntity)(teamEntity)).GetCurMainMember();
						}
						break;
					}
					TraceRt.E0((0x72A5AC6A ^ 1990251339));
					goto IL_0090;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("CurTeam"), (ValueHandler<TeamEntity>)((ValueHandler<TeamEntity>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_0029;
					IL_0029:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 0:
						return ((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0) as TeamEntity;
					}
					TraceRt.E0((512629084));
					goto IL_0029;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("EnemyMain"), (ValueHandler<Unit>)((ValueHandler<Unit>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_0081;
					IL_0081:
					num2 = 2;
					goto IL_0008;
					IL_0008:
					TeamEntity teamEntity = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							return (Unit)null;
						case 2:
						{
							TeamEntity obj = ((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetRelativeEntity((((byte)(1))) != 0, (((byte)(1))) != 0) as TeamEntity;
							if (obj == null)
							{
								teamEntity = obj;
								num2 = 3;
							}
							else
							{
								teamEntity = obj;
								num2 = 0;
							}
							continue;
						}
						case 0:
							return ((TeamEntity)(teamEntity)).GetCurMainMember();
						}
						break;
					}
					TraceRt.E0((469483453));
					goto IL_0081;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("EnemyTeam"), (ValueHandler<TeamEntity>)((ValueHandler<TeamEntity>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_0020;
					IL_0020:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 0:
						return ((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetRelativeEntity((((byte)(1))) != 0, (((byte)(1))) != 0) as TeamEntity;
					}
					TraceRt.E0((331718764));
					goto IL_0020;
				})), (string)(""));
				return;
			}
			TraceRt.E0((305498351));
			goto IL_0029;
		}
	}
}
