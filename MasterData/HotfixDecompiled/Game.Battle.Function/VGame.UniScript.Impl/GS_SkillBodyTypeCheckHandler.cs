namespace VGame.UniScript.Impl
{
	public class GS_SkillBodyTypeCheckHandler : AFlowNodeHandler<GS_SkillBodyTypeCheck>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_SkillBodyTypeCheck flowNode;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 17;
					goto IL_000c;
				}
				goto IL_01bf;
				IL_01bf:
				num = 6;
				goto IL_000c;
				IL_000c:
				TeamEntity teamEntity2 = default;
				Unit unit = default;
				TeamEntity teamEntity = default;
				object obj6 = default;
				int num4 = default;
				object obj8 = default;
				Graph graph2 = default;
				int num5 = default;
				CCharacter cCharacter = default;
				object obj11 = default;
				int num8 = default;
				Graph graph4 = default;
				Unit unit2 = default;
				object obj17 = default;
				object obj15 = default;
				int num9 = default;
				object obj16 = default;
				object obj10 = default;
				object obj = default;
				int num2 = default;
				object obj2 = default;
				object obj3 = default;
				while (true)
				{
					object obj4;
					object obj5;
					int num3;
					object obj7;
					object obj9;
					object obj14;
					object obj18;
					int num10;
					object obj19;
					switch (num)
					{
					case 11:
						obj4 = ((TeamEntity)(teamEntity2)).GetCurMainMember();
						goto IL_03b6;
					case 0:
					{
						TeamEntity obj12 = ((Entity)(unit)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
						if (obj12 == null)
						{
							teamEntity = obj12;
							num = 12;
						}
						else
						{
							teamEntity = obj12;
							num = 19;
						}
						continue;
					}
					case 4:
					{
						TeamEntity obj13 = ((Entity)(unit)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(1))) != 0) as TeamEntity;
						if (obj13 == null)
						{
							teamEntity2 = obj13;
							num = 20;
						}
						else
						{
							teamEntity2 = obj13;
							num = 11;
						}
						continue;
					}
					case 13:
						obj5 = obj6;
						num3 = num4;
						obj7 = obj8;
						obj9 = graph2.name;
						goto IL_044c;
					case 10:
					{
						int num6 = num5;
						string text = ((CUnit)(cCharacter)).Name;
						Graph graph = ((Node)(flowNode)).graph;
						if (graph == null)
						{
							graph2 = graph;
							obj8 = text;
							num4 = num6;
							obj6 = "[GS_SkillBodyTypeCheck] 角色{0}({1})未配置战斗体型，请在Character@Character.xlsx补充BattleBodyType。Graph={2}";
							num = 3;
						}
						else
						{
							graph2 = graph;
							obj8 = text;
							num4 = num6;
							obj6 = "[GS_SkillBodyTypeCheck] 角色{0}({1})未配置战斗体型，请在Character@Character.xlsx补充BattleBodyType。Graph={2}";
							num = 13;
						}
						continue;
					}
					case 22:
						((FlowOutput)(flowNode.outAdultWoman)).Call((f));
						return;
					case 19:
						obj14 = ((TeamEntity)(teamEntity)).GetCurMainMember();
						goto IL_03e0;
					case 9:
						obj18 = obj11;
						num10 = num8;
						obj19 = null;
						goto IL_0412;
					case 21:
						obj18 = obj11;
						num10 = num8;
						obj19 = graph4.name;
						goto IL_0412;
					case 24:
						unit2 = (Unit)obj17;
						goto IL_007c;
					case 23:
						Log.Error((string)(ZString.Format((string)(obj15), (num9), (string)(obj16))));
						return;
					case 18:
					{
						EBattleBodyType eBattleBodyType = ((CCharacter)(cCharacter)).BattleBodyType;
						num = ExprUtility.Subtract(((int)eBattleBodyType), (ExprUtility.Xor((-2097817526), (-2097817525)))) switch
						{
							3 => 16, 
							2 => 2, 
							1 => 8, 
							0 => 22, 
							_ => 10, 
						};
						continue;
					}
					case 16:
						((FlowOutput)(flowNode.outTaffy)).Call((f));
						return;
					case 2:
						((FlowOutput)(flowNode.outLoli)).Call((f));
						return;
					case 12:
						obj14 = null;
						goto IL_03e0;
					case 5:
						num = ((!((ValueInput<bool>)(flowNode.checkEnemy)).value) ? 0 : 4);
						continue;
					case 7:
						unit2 = (Unit)obj10;
						goto IL_007c;
					case 1:
					{
						int num7 = num5;
						Graph graph3 = ((Node)(flowNode)).graph;
						if (graph3 == null)
						{
							graph4 = graph3;
							num8 = num7;
							obj11 = "[GS_SkillBodyTypeCheck] 角色{0}不是Character配置，无法读取战斗体型。Graph={1}";
							num = 9;
						}
						else
						{
							graph4 = graph3;
							num8 = num7;
							obj11 = "[GS_SkillBodyTypeCheck] 角色{0}不是Character配置，无法读取战斗体型。Graph={1}";
							num = 21;
						}
						continue;
					}
					case 8:
						((FlowOutput)(flowNode.outGirl)).Call((f));
						return;
					case 15:
						num5 = ((Unit)(unit2)).ConfigId;
						cCharacter = ((Unit)(unit2)).Config as CCharacter;
						num = ((cCharacter != null) ? 18 : 1);
						continue;
					case 6:
						unit = ((Node)(flowNode)).GraphAgent<Unit>();
						if (unit == null)
						{
							return;
						}
						num = 5;
						continue;
					case 3:
						obj5 = obj6;
						num3 = num4;
						obj7 = obj8;
						obj9 = null;
						goto IL_044c;
					case 20:
						obj4 = null;
						goto IL_03b6;
					case 14:
						{
							Log.Error((string)(ZString.Format((string)(obj), (num2), (string)(obj2), (string)(obj3))));
							return;
						}
						IL_03b6:
						obj10 = obj4;
						num = 7;
						continue;
						IL_044c:
						obj3 = obj9;
						obj2 = obj7;
						num2 = num3;
						obj = obj5;
						num = 14;
						continue;
						IL_007c:
						if (unit2 == null)
						{
							return;
						}
						num = 15;
						continue;
						IL_0412:
						obj16 = obj19;
						num9 = num10;
						obj15 = obj18;
						num = 23;
						continue;
						IL_03e0:
						obj17 = obj14;
						num = 24;
						continue;
					}
					break;
				}
				TraceRt.E0((0x651931DA ^ 1763768619));
				goto IL_01bf;
			}
		}

		public override void RegisterPorts(GS_SkillBodyTypeCheck flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0106;
			IL_0106:
			num = 11;
			goto IL_0008;
			IL_0008:
			GS_SkillBodyTypeCheck gS_SkillBodyTypeCheck3 = default;
			ValueInput<bool> valueInput2 = default;
			GS_SkillBodyTypeCheck gS_SkillBodyTypeCheck7 = default;
			FlowOutput flowOutput5 = default;
			GS_SkillBodyTypeCheck gS_SkillBodyTypeCheck = default;
			FlowOutput flowOutput = default;
			GS_SkillBodyTypeCheck gS_SkillBodyTypeCheck9 = default;
			FlowOutput flowOutput7 = default;
			<>c__DisplayClass0_0 obj = default;
			FlowOutput flowOutput3 = default;
			GS_SkillBodyTypeCheck gS_SkillBodyTypeCheck5 = default;
			while (true)
			{
				GS_SkillBodyTypeCheck gS_SkillBodyTypeCheck2;
				ValueInput<bool> valueInput;
				GS_SkillBodyTypeCheck gS_SkillBodyTypeCheck6;
				FlowOutput flowOutput4;
				GS_SkillBodyTypeCheck gS_SkillBodyTypeCheck4;
				FlowOutput flowOutput2;
				GS_SkillBodyTypeCheck gS_SkillBodyTypeCheck8;
				FlowOutput flowOutput6;
				GS_SkillBodyTypeCheck gS_SkillBodyTypeCheck10;
				FlowOutput flowOutput8;
				switch (num)
				{
				case 0:
					gS_SkillBodyTypeCheck2 = gS_SkillBodyTypeCheck3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (533023139));
					goto IL_021f;
				case 8:
					gS_SkillBodyTypeCheck6 = gS_SkillBodyTypeCheck7;
					flowOutput4 = flowOutput5;
					TraceRt.WO((flowOutput4), (71362756));
					goto IL_0277;
				case 6:
					gS_SkillBodyTypeCheck4 = gS_SkillBodyTypeCheck;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (286628353));
					goto IL_0295;
				case 7:
					gS_SkillBodyTypeCheck8 = gS_SkillBodyTypeCheck9;
					flowOutput6 = flowOutput7;
					TraceRt.WO((flowOutput6), (240621204));
					goto IL_023b;
				case 4:
					gS_SkillBodyTypeCheck7.outGirl = flowOutput5;
					gS_SkillBodyTypeCheck4 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("萝莉145体型"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SkillBodyTypeCheck = gS_SkillBodyTypeCheck4;
						num = 6;
						continue;
					}
					goto IL_0295;
				case 5:
					gS_SkillBodyTypeCheck9.outTaffy = flowOutput7;
					gS_SkillBodyTypeCheck10 = obj.flowNode;
					flowOutput8 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("成女170体型"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput8;
						gS_SkillBodyTypeCheck5 = gS_SkillBodyTypeCheck10;
						num = 2;
						continue;
					}
					goto IL_0259;
				case 2:
					gS_SkillBodyTypeCheck10 = gS_SkillBodyTypeCheck5;
					flowOutput8 = flowOutput3;
					TraceRt.WO((flowOutput8), (166121507));
					goto IL_0259;
				case 3:
					gS_SkillBodyTypeCheck3.checkEnemy = valueInput2;
					gS_SkillBodyTypeCheck8 = obj.flowNode;
					flowOutput6 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("塔菲体型"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput7 = flowOutput6;
						gS_SkillBodyTypeCheck9 = gS_SkillBodyTypeCheck8;
						num = 7;
						continue;
					}
					goto IL_023b;
				case 10:
					gS_SkillBodyTypeCheck5.outAdultWoman = flowOutput3;
					gS_SkillBodyTypeCheck6 = obj.flowNode;
					flowOutput4 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("少女160体型"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput5 = flowOutput4;
						gS_SkillBodyTypeCheck7 = gS_SkillBodyTypeCheck6;
						num = 8;
						continue;
					}
					goto IL_0277;
				case 11:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					gS_SkillBodyTypeCheck2 = obj.flowNode;
					valueInput = ((FlowNode)(obj.flowNode)).AddValueInput<bool>((string)("检测敌方"), (string)("检测敌方"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_SkillBodyTypeCheck3 = gS_SkillBodyTypeCheck2;
						num = 0;
						continue;
					}
					goto IL_021f;
				case 9:
					{
						gS_SkillBodyTypeCheck.outLoli = flowOutput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0295:
					flowOutput = flowOutput2;
					gS_SkillBodyTypeCheck = gS_SkillBodyTypeCheck4;
					num = 9;
					continue;
					IL_0277:
					flowOutput5 = flowOutput4;
					gS_SkillBodyTypeCheck7 = gS_SkillBodyTypeCheck6;
					num = 4;
					continue;
					IL_0259:
					flowOutput3 = flowOutput8;
					gS_SkillBodyTypeCheck5 = gS_SkillBodyTypeCheck10;
					num = 10;
					continue;
					IL_021f:
					valueInput2 = valueInput;
					gS_SkillBodyTypeCheck3 = gS_SkillBodyTypeCheck2;
					num = 3;
					continue;
					IL_023b:
					flowOutput7 = flowOutput6;
					gS_SkillBodyTypeCheck9 = gS_SkillBodyTypeCheck8;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((242575022));
			goto IL_0106;
		}
	}
}
