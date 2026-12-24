namespace VGame.UniScript.Impl
{
	public class GS_GetAgainstResultHandler : AFlowNodeHandler<GS_GetAgainstResult>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_GetAgainstResult flowNode;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 6;
					goto IL_000b;
				}
				goto IL_009a;
				IL_009a:
				num = 0;
				goto IL_000b;
				IL_000b:
				Entity entity = default;
				BattleScriptComponent battleScriptComponent = default;
				object obj2 = default;
				Entity entity4 = default;
				Entity entity5 = default;
				Entity entity7 = default;
				int num3 = default;
				int num4 = default;
				TeamEntity teamEntity = default;
				object obj = default;
				while (true)
				{
					Entity entity2;
					object obj3;
					object obj4;
					int num2;
					switch (num)
					{
					case 4:
					{
						Entity entity3 = entity;
						battleScriptComponent = (BattleScriptComponent)obj2;
						if (entity3 == null)
						{
							entity4 = entity3;
							num = 3;
						}
						else
						{
							entity4 = entity3;
							num = 5;
						}
						continue;
					}
					case 7:
						entity2 = entity5;
						obj3 = ((Entity)(entity7)).GetBattleScriptComponent();
						goto IL_01e1;
					case 2:
						((FlowOutput)(flowNode.outNone)).Call((f));
						return;
					case 12:
						num3 = num4;
						if (teamEntity != null)
						{
							num = 1;
							continue;
						}
						goto IL_010f;
					case 8:
						num = ((((BattleScriptComponent)(battleScriptComponent)).GetTeamIdx((TeamEntity)(teamEntity)) != num3) ? 10 : 14);
						continue;
					case 5:
						obj4 = ((Entity)(entity4)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
						goto IL_020a;
					case 14:
						((FlowOutput)(flowNode.outWin)).Call((f));
						return;
					case 11:
						num2 = ((BattleScriptComponent)(battleScriptComponent)).GetLastAgainstWinner();
						goto IL_0217;
					case 3:
						obj4 = null;
						goto IL_020a;
					case 0:
					{
						Entity entity6 = ((Node)(flowNode)).GraphAgent<Entity>();
						if (entity6 == null)
						{
							entity7 = entity6;
							entity5 = entity6;
							num = 13;
						}
						else
						{
							entity7 = entity6;
							entity5 = entity6;
							num = 7;
						}
						continue;
					}
					case 13:
						entity2 = entity5;
						obj3 = null;
						goto IL_01e1;
					case 1:
						if (num3 < 0)
						{
							goto IL_010f;
						}
						num = 8;
						continue;
					case 9:
						teamEntity = obj as TeamEntity;
						if (battleScriptComponent == null)
						{
							num2 = -1;
							goto IL_0217;
						}
						num = 11;
						continue;
					case 10:
						{
							((FlowOutput)(flowNode.outLose)).Call((f));
							return;
						}
						IL_01e1:
						obj2 = obj3;
						entity = entity2;
						num = 4;
						continue;
						IL_010f:
						num = 2;
						continue;
						IL_0217:
						num4 = num2;
						num = 12;
						continue;
						IL_020a:
						obj = obj4;
						num = 9;
						continue;
					}
					break;
				}
				TraceRt.E0((361883663));
				goto IL_009a;
			}
		}

		public override void RegisterPorts(GS_GetAgainstResult flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00b7;
			IL_00b7:
			num = 6;
			goto IL_000b;
			IL_000b:
			GS_GetAgainstResult gS_GetAgainstResult4 = default;
			FlowOutput flowOutput4 = default;
			<>c__DisplayClass0_0 obj = default;
			FlowOutput flowOutput = default;
			GS_GetAgainstResult gS_GetAgainstResult = default;
			GS_GetAgainstResult gS_GetAgainstResult2 = default;
			FlowOutput flowOutput2 = default;
			while (true)
			{
				GS_GetAgainstResult gS_GetAgainstResult3;
				FlowOutput flowOutput3;
				GS_GetAgainstResult gS_GetAgainstResult5;
				FlowOutput flowOutput5;
				GS_GetAgainstResult gS_GetAgainstResult6;
				FlowOutput flowOutput6;
				switch (num)
				{
				case 5:
					gS_GetAgainstResult3 = gS_GetAgainstResult4;
					flowOutput3 = flowOutput4;
					TraceRt.WO((flowOutput3), (450946108));
					goto IL_0195;
				case 4:
					gS_GetAgainstResult4.outLose = flowOutput4;
					gS_GetAgainstResult5 = obj.flowNode;
					flowOutput5 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("无结果"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput5;
						gS_GetAgainstResult = gS_GetAgainstResult5;
						num = 1;
						continue;
					}
					goto IL_01b3;
				case 1:
					gS_GetAgainstResult5 = gS_GetAgainstResult;
					flowOutput5 = flowOutput;
					TraceRt.WO((flowOutput5), (365199364));
					goto IL_01b3;
				case 2:
					gS_GetAgainstResult6 = gS_GetAgainstResult2;
					flowOutput6 = flowOutput2;
					TraceRt.WO((flowOutput6), (ExprUtility.Add((1050327635), (-775153219))));
					goto IL_0179;
				case 6:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					gS_GetAgainstResult6 = obj.flowNode;
					flowOutput6 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("胜"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput6;
						gS_GetAgainstResult2 = gS_GetAgainstResult6;
						num = 2;
						continue;
					}
					goto IL_0179;
				case 7:
					gS_GetAgainstResult2.outWin = flowOutput2;
					gS_GetAgainstResult3 = obj.flowNode;
					flowOutput3 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("负"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput4 = flowOutput3;
						gS_GetAgainstResult4 = gS_GetAgainstResult3;
						num = 5;
						continue;
					}
					goto IL_0195;
				case 3:
					{
						gS_GetAgainstResult.outNone = flowOutput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_01b3:
					flowOutput = flowOutput5;
					gS_GetAgainstResult = gS_GetAgainstResult5;
					num = 3;
					continue;
					IL_0179:
					flowOutput2 = flowOutput6;
					gS_GetAgainstResult2 = gS_GetAgainstResult6;
					num = 7;
					continue;
					IL_0195:
					flowOutput4 = flowOutput3;
					gS_GetAgainstResult4 = gS_GetAgainstResult3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((207329180));
			goto IL_00b7;
		}
	}
}
