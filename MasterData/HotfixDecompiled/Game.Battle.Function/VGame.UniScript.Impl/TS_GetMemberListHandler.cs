namespace VGame.UniScript.Impl
{
	public class TS_GetMemberListHandler : AFlowNodeHandler<TS_GetMemberList>
	{
		public override void RegisterPorts(TS_GetMemberList flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddValueOutput((string)("MemberList"), (ValueHandler<List<Unit>>)((ValueHandler<List<Unit>>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 6;
						goto IL_0009;
					}
					goto IL_008f;
					IL_008f:
					num2 = 4;
					goto IL_0009;
					IL_0009:
					object obj = default;
					int? num3 = default;
					object obj3 = default;
					VGame.Battle.Model.BuffGraph buffGraph = default;
					Entity entity = default;
					TeamEntity teamEntity = default;
					while (true)
					{
						object obj2;
						int? num4;
						switch (num2)
						{
						case 3:
							Log.Error((string)(ZString.Format((string)(obj), (num3))));
							return (List<Unit>)null;
						case 7:
							obj2 = obj3;
							num4 = buffGraph.buff.buffConfigId;
							goto IL_0156;
						case 4:
							entity = ((ATargetScriptBase)(flowNode)).Owner<Entity>();
							if (entity == null)
							{
								return (List<Unit>)null;
							}
							num2 = 0;
							continue;
						case 1:
							obj2 = obj3;
							num4 = null;
							goto IL_0156;
						case 2:
							buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
							if (buffGraph == null)
							{
								obj3 = "TS_GetMemberList Get Null Team {0}";
								num2 = 1;
							}
							else
							{
								obj3 = "TS_GetMemberList Get Null Team {0}";
								num2 = 7;
							}
							continue;
						case 0:
							teamEntity = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
							num2 = ((teamEntity == null) ? 2 : 5);
							continue;
						case 5:
							{
								return ((TeamEntity)(teamEntity)).TeamMember;
							}
							IL_0156:
							num3 = num4;
							obj = obj2;
							num2 = 3;
							continue;
						}
						break;
					}
					TraceRt.E0((157240899));
					goto IL_008f;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("Main"), (ValueHandler<Unit>)((ValueHandler<Unit>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 3;
						goto IL_000c;
					}
					goto IL_00eb;
					IL_00eb:
					num2 = 1;
					goto IL_000c;
					IL_000c:
					object obj3 = default;
					Entity entity = default;
					TeamEntity teamEntity = default;
					VGame.Battle.Model.BuffGraph buffGraph = default;
					object obj = default;
					int? num3 = default;
					while (true)
					{
						object obj2;
						int? num4;
						switch (num2)
						{
						case 6:
							obj2 = obj3;
							num4 = null;
							goto IL_0159;
						case 1:
							entity = ((ATargetScriptBase)(flowNode)).Owner<Entity>();
							if (entity == null)
							{
								return (Unit)null;
							}
							num2 = 2;
							continue;
						case 2:
							teamEntity = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
							num2 = ((teamEntity != null) ? 4 : 5);
							continue;
						case 5:
							buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
							if (buffGraph == null)
							{
								obj3 = "TS_GetMemberList Get Null Team {0}";
								num2 = 6;
							}
							else
							{
								obj3 = "TS_GetMemberList Get Null Team {0}";
								num2 = 7;
							}
							continue;
						case 7:
							obj2 = obj3;
							num4 = buffGraph.buff.buffConfigId;
							goto IL_0159;
						case 0:
							Log.Error((string)(ZString.Format((string)(obj), (num3))));
							return (Unit)null;
						case 4:
							{
								return ((TeamEntity)(teamEntity)).GetCurMainMember();
							}
							IL_0159:
							num3 = num4;
							obj = obj2;
							num2 = 0;
							continue;
						}
						break;
					}
					TraceRt.E0((204541543));
					goto IL_00eb;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("Member2"), (ValueHandler<Unit>)((ValueHandler<Unit>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 7;
						goto IL_000c;
					}
					goto IL_005b;
					IL_005b:
					num2 = 3;
					goto IL_000c;
					IL_000c:
					VGame.Battle.Model.BuffGraph buffGraph = default;
					object obj3 = default;
					object obj = default;
					int? num3 = default;
					Entity entity = default;
					TeamEntity teamEntity = default;
					while (true)
					{
						object obj2;
						int? num4;
						switch (num2)
						{
						case 4:
							buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
							if (buffGraph == null)
							{
								obj3 = "TS_GetMemberList Get Null Team {0}";
								num2 = 0;
							}
							else
							{
								obj3 = "TS_GetMemberList Get Null Team {0}";
								num2 = 1;
							}
							continue;
						case 1:
							obj2 = obj3;
							num4 = buffGraph.buff.buffConfigId;
							goto IL_0156;
						case 6:
							Log.Error((string)(ZString.Format((string)(obj), (num3))));
							return (Unit)null;
						case 0:
							obj2 = obj3;
							num4 = null;
							goto IL_0156;
						case 3:
							entity = ((ATargetScriptBase)(flowNode)).Owner<Entity>();
							if (entity != null)
							{
								num2 = 5;
								continue;
							}
							return (Unit)null;
						case 5:
							teamEntity = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
							num2 = ((teamEntity != null) ? 2 : 4);
							continue;
						case 2:
							{
								return ((TeamEntity)(teamEntity)).GetMemberByIdx((1));
							}
							IL_0156:
							num3 = num4;
							obj = obj2;
							num2 = 6;
							continue;
						}
						break;
					}
					TraceRt.E0((74839482));
					goto IL_005b;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("Member3"), (ValueHandler<Unit>)((ValueHandler<Unit>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 6;
						goto IL_000c;
					}
					goto IL_0091;
					IL_0091:
					num2 = 5;
					goto IL_000c;
					IL_000c:
					object obj2 = default;
					int? num3 = default;
					object obj = default;
					VGame.Battle.Model.BuffGraph buffGraph = default;
					Entity entity = default;
					TeamEntity teamEntity = default;
					while (true)
					{
						object obj3;
						int? num4;
						switch (num2)
						{
						case 0:
							Log.Error((string)(ZString.Format((string)(obj2), (num3))));
							return (Unit)null;
						case 3:
							obj3 = obj;
							num4 = null;
							goto IL_0162;
						case 7:
							buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
							if (buffGraph == null)
							{
								obj = "TS_GetMemberList Get Null Team {0}";
								num2 = 3;
							}
							else
							{
								obj = "TS_GetMemberList Get Null Team {0}";
								num2 = 2;
							}
							continue;
						case 2:
							obj3 = obj;
							num4 = buffGraph.buff.buffConfigId;
							goto IL_0162;
						case 5:
							entity = ((ATargetScriptBase)(flowNode)).Owner<Entity>();
							if (entity != null)
							{
								num2 = 4;
								continue;
							}
							return (Unit)null;
						case 4:
							teamEntity = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
							num2 = ((teamEntity == null) ? 7 : 1);
							continue;
						case 1:
							{
								return ((TeamEntity)(teamEntity)).GetMemberByIdx((2));
							}
							IL_0162:
							num3 = num4;
							obj2 = obj3;
							num2 = 0;
							continue;
						}
						break;
					}
					TraceRt.E0((72956677));
					goto IL_0091;
				})), (string)(""));
				return;
			}
			TraceRt.E0((188037426));
			goto IL_003a;
		}
	}
}
