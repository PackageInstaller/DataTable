namespace VGame.UniScript.Impl
{
	public class GS_SkillGetBlockDirHandler : AFlowNodeHandler<GS_SkillGetBlockDir>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_SkillGetBlockDir flowNode;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_01b7;
				IL_01b7:
				num = 5;
				goto IL_0008;
				IL_0008:
				Unit unit = default;
				CSubSkill cSubSkill = default;
				object obj2 = default;
				HurtComponent hurtComponent2 = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 5:
						unit = ((Node)(flowNode)).GraphAgent<Unit>();
						if (unit == null)
						{
							return;
						}
						num = 10;
						continue;
					case 2:
						num = ((CSubSkillParam)(((CSubSkill)(cSubSkill)).Param1)).AttackDir switch
						{
							EAttackDirType.Right => 9, 
							EAttackDirType.Up => 6, 
							EAttackDirType.Down => 0, 
							_ => 8, 
						};
						continue;
					case 11:
						((FlowOutput)(flowNode.outLeft)).Call((f));
						return;
					case 4:
						cSubSkill = (CSubSkill)obj2;
						num = ((cSubSkill == null) ? 11 : 2);
						continue;
					case 7:
						obj = ((HurtComponent)(hurtComponent2)).AttackInfo.SubSkillConfigClone;
						goto IL_01dc;
					case 9:
						((FlowOutput)(flowNode.outRight)).Call((f));
						return;
					case 10:
					{
						HurtComponent hurtComponent = ((Entity)(unit)).GetComponent<HurtComponent>();
						if (hurtComponent == null)
						{
							hurtComponent2 = hurtComponent;
							num = 3;
						}
						else
						{
							hurtComponent2 = hurtComponent;
							num = 7;
						}
						continue;
					}
					case 6:
						((FlowOutput)(flowNode.outUp)).Call((f));
						return;
					case 3:
						obj = null;
						goto IL_01dc;
					case 0:
						((FlowOutput)(flowNode.outDown)).Call((f));
						return;
					case 8:
						{
							((FlowOutput)(flowNode.outLeft)).Call((f));
							return;
						}
						IL_01dc:
						obj2 = obj;
						num = 4;
						continue;
					}
					break;
				}
				TraceRt.E0((34920292));
				goto IL_01b7;
			}
		}

		public override void RegisterPorts(GS_SkillGetBlockDir flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_01cc;
			IL_01cc:
			num = 4;
			goto IL_000b;
			IL_000b:
			GS_SkillGetBlockDir gS_SkillGetBlockDir = default;
			FlowOutput flowOutput = default;
			GS_SkillGetBlockDir gS_SkillGetBlockDir7 = default;
			FlowOutput flowOutput7 = default;
			GS_SkillGetBlockDir gS_SkillGetBlockDir5 = default;
			FlowOutput flowOutput5 = default;
			<>c__DisplayClass0_0 obj = default;
			FlowOutput flowOutput3 = default;
			GS_SkillGetBlockDir gS_SkillGetBlockDir3 = default;
			while (true)
			{
				GS_SkillGetBlockDir gS_SkillGetBlockDir8;
				FlowOutput flowOutput8;
				GS_SkillGetBlockDir gS_SkillGetBlockDir6;
				FlowOutput flowOutput6;
				GS_SkillGetBlockDir gS_SkillGetBlockDir2;
				FlowOutput flowOutput2;
				GS_SkillGetBlockDir gS_SkillGetBlockDir4;
				FlowOutput flowOutput4;
				switch (num)
				{
				case 2:
					gS_SkillGetBlockDir8 = gS_SkillGetBlockDir;
					flowOutput8 = flowOutput;
					TraceRt.WO((flowOutput8), (ExprUtility.Add((500667396), (-95618009))));
					goto IL_023c;
				case 7:
					gS_SkillGetBlockDir6 = gS_SkillGetBlockDir7;
					flowOutput6 = flowOutput7;
					TraceRt.WO((flowOutput6), (32199379));
					goto IL_01e4;
				case 9:
					gS_SkillGetBlockDir5.outUp = flowOutput5;
					gS_SkillGetBlockDir8 = obj.flowNode;
					flowOutput8 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Down"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput8;
						gS_SkillGetBlockDir = gS_SkillGetBlockDir8;
						num = 2;
						continue;
					}
					goto IL_023c;
				case 4:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					gS_SkillGetBlockDir6 = obj.flowNode;
					flowOutput6 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Left"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput7 = flowOutput6;
						gS_SkillGetBlockDir7 = gS_SkillGetBlockDir6;
						num = 7;
						continue;
					}
					goto IL_01e4;
				case 3:
					gS_SkillGetBlockDir7.outLeft = flowOutput7;
					gS_SkillGetBlockDir2 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Right"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						gS_SkillGetBlockDir3 = gS_SkillGetBlockDir2;
						num = 0;
						continue;
					}
					goto IL_0200;
				case 1:
					gS_SkillGetBlockDir4 = gS_SkillGetBlockDir5;
					flowOutput4 = flowOutput5;
					TraceRt.WO((flowOutput4), (434873957));
					goto IL_021e;
				case 6:
					gS_SkillGetBlockDir3.outRight = flowOutput3;
					gS_SkillGetBlockDir4 = obj.flowNode;
					flowOutput4 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Up"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput5 = flowOutput4;
						gS_SkillGetBlockDir5 = gS_SkillGetBlockDir4;
						num = 1;
						continue;
					}
					goto IL_021e;
				case 0:
					gS_SkillGetBlockDir2 = gS_SkillGetBlockDir3;
					flowOutput2 = flowOutput3;
					TraceRt.WO((flowOutput2), (613532412 ^ 0x2A8784BF));
					goto IL_0200;
				case 5:
					{
						gS_SkillGetBlockDir.outDown = flowOutput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_021e:
					flowOutput5 = flowOutput4;
					gS_SkillGetBlockDir5 = gS_SkillGetBlockDir4;
					num = 9;
					continue;
					IL_01e4:
					flowOutput7 = flowOutput6;
					gS_SkillGetBlockDir7 = gS_SkillGetBlockDir6;
					num = 3;
					continue;
					IL_0200:
					flowOutput3 = flowOutput2;
					gS_SkillGetBlockDir3 = gS_SkillGetBlockDir2;
					num = 6;
					continue;
					IL_023c:
					flowOutput = flowOutput8;
					gS_SkillGetBlockDir = gS_SkillGetBlockDir8;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1025547321), (752600255))));
			goto IL_01cc;
		}
	}
}
