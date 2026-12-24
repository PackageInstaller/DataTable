namespace VGame.Battle.Function
{
	public class TS_SetPSkillBlackboardHandler : AFlowNodeHandler<TS_SetPSkillBlackboard>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_SetPSkillBlackboard flowNode;

			internal FP <RegisterPorts>b__0()
			{
				return flowNode.oldVal;
			}
		}

		public override void RegisterPorts(TS_SetPSkillBlackboard flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00cc;
			IL_00cc:
			num = 4;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<object> valueInput = default;
			TS_SetPSkillBlackboard tS_SetPSkillBlackboard3 = default;
			FlowOutput flowOutput = default;
			TS_SetPSkillBlackboard tS_SetPSkillBlackboard = default;
			while (true)
			{
				TS_SetPSkillBlackboard tS_SetPSkillBlackboard4;
				ValueInput<object> valueInput2;
				TS_SetPSkillBlackboard tS_SetPSkillBlackboard2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 4:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					tS_SetPSkillBlackboard4 = obj.flowNode;
					valueInput2 = ((FlowNode)(obj.flowNode)).AddValueInput<object>((string)("bbVal"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						tS_SetPSkillBlackboard3 = tS_SetPSkillBlackboard4;
						num = 3;
						continue;
					}
					goto IL_0111;
				case 3:
					tS_SetPSkillBlackboard4 = tS_SetPSkillBlackboard3;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (359731998));
					goto IL_0111;
				case 0:
					tS_SetPSkillBlackboard3.bbVal = valueInput;
					tS_SetPSkillBlackboard2 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_SetPSkillBlackboard = tS_SetPSkillBlackboard2;
						num = 1;
						continue;
					}
					goto IL_012d;
				case 1:
					tS_SetPSkillBlackboard2 = tS_SetPSkillBlackboard;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (355174843));
					goto IL_012d;
				case 2:
					{
						tS_SetPSkillBlackboard.output = flowOutput;
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("oldVal"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0111:
					valueInput = valueInput2;
					tS_SetPSkillBlackboard3 = tS_SetPSkillBlackboard4;
					num = 0;
					continue;
					IL_012d:
					flowOutput = flowOutput2;
					tS_SetPSkillBlackboard = tS_SetPSkillBlackboard2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((90057415));
			goto IL_00cc;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000c;
			}
			goto IL_0118;
			IL_0118:
			num = 3;
			goto IL_000c;
			IL_000c:
			Entity entity = default;
			TS_SetPSkillBlackboard tS_SetPSkillBlackboard = default;
			PassiveSkillInstance passiveSkillInstance = default;
			VGame.Battle.Model.BuffGraph graph = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					entity = ((ATargetScriptBase)(tS_SetPSkillBlackboard)).Owner<Entity>();
					if (entity == null)
					{
						num = 1;
						continue;
					}
					goto IL_01b9;
				case 9:
					passiveSkillInstance = ((Entity)(entity)).TryGetFirstPassiveSkill((tS_SetPSkillBlackboard.pSkillId));
					num = ((passiveSkillInstance != null) ? 7 : 2);
					continue;
				case 0:
					((Node)(tS_SetPSkillBlackboard)).LogInfo((BattleLogTag)(20), (string)(((Graph)(graph)).GetDebugString()), (string)(tS_SetPSkillBlackboard.bbKey), (string)("【设置成功】"));
					goto IL_0199;
				case 5:
					((Node)(tS_SetPSkillBlackboard)).LogInfo((BattleLogTag)(ExprUtility.Multiply((-875938825), (1760768908))), (string)("TS_SetPSkillBlackboard 只支持在buff图中使用"));
					goto IL_0199;
				case 1:
					entity = ((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).GetOwner();
					goto IL_01b9;
				case 3:
					tS_SetPSkillBlackboard = ((Flow*)((nint)(&f)))->node as TS_SetPSkillBlackboard;
					tS_SetPSkillBlackboard.oldVal = default;
					buffGraph = ((Node)(tS_SetPSkillBlackboard)).rootGraph as VGame.Battle.Model.BuffGraph;
					passiveSkillInstance = null;
					num = ((buffGraph == null) ? 5 : 6);
					continue;
				case 8:
					((Node)(tS_SetPSkillBlackboard)).LogInfo((BattleLogTag)(20), (string)(((Graph)(graph)).GetDebugString()), (string)(tS_SetPSkillBlackboard.bbKey), (string)("【设置失败】"));
					goto IL_0199;
				case 2:
					((Node)(tS_SetPSkillBlackboard)).LogInfo((BattleLogTag)(20), (string)("未找到PSkill:"), (tS_SetPSkillBlackboard.pSkillId));
					goto IL_0199;
				case 7:
					graph = ((PassiveSkillInstance)(passiveSkillInstance)).buff.graph;
					num = (TS_SetPSkillBlackboardHandler.TrySetBlackboardValue((TS_SetPSkillBlackboard)(tS_SetPSkillBlackboard), (IBlackboard)(((Graph)(graph)).blackboard)) ? 0 : 8);
					continue;
				case 4:
					{
						((FlowOutput)(tS_SetPSkillBlackboard.output)).Call((f));
						return;
					}
					IL_0199:
					num = 4;
					continue;
					IL_01b9:
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((289534932));
			goto IL_0118;
		}

		private unsafe static bool TrySetBlackboardValue(TS_SetPSkillBlackboard flowNode, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_015c;
			IL_015c:
			num = 9;
			goto IL_000c;
			IL_000c:
			object obj5 = default;
			object obj10 = default;
			object obj8 = default;
			int num3 = default;
			TS_SetPSkillBlackboard tS_SetPSkillBlackboard4 = default;
			Variable variable = default;
			object obj4 = default;
			FP fP2 = default;
			TS_SetPSkillBlackboard tS_SetPSkillBlackboard2 = default;
			Type type = default;
			object obj3 = default;
			object obj15 = default;
			TS_SetPSkillBlackboard tS_SetPSkillBlackboard5 = default;
			int num4 = default;
			object obj14 = default;
			object obj13 = default;
			object obj12 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				TS_SetPSkillBlackboard tS_SetPSkillBlackboard;
				FP fP;
				TS_SetPSkillBlackboard tS_SetPSkillBlackboard3;
				int num2;
				object obj7;
				object obj9;
				object obj11;
				object obj6;
				switch (num)
				{
				case 15:
					obj = typeof(FP);
					goto IL_030e;
				case 5:
				{
					int num5 = 20;
					string bbKey = flowNode.bbKey;
					if (obj5 == null)
					{
						obj10 = bbKey;
						obj8 = "{0}【数值转换失败：非数字、非有限值或超出范围】输入类型：{1}，黑板类型：{2}";
						num3 = num5;
						tS_SetPSkillBlackboard4 = flowNode;
						num = 0;
					}
					else
					{
						obj10 = bbKey;
						obj8 = "{0}【数值转换失败：非数字、非有限值或超出范围】输入类型：{1}，黑板类型：{2}";
						num3 = num5;
						tS_SetPSkillBlackboard4 = flowNode;
						num = 11;
					}
					continue;
				}
				case 18:
					if (!((Port)(flowNode.bbVal)).isConnected)
					{
						num = 10;
						continue;
					}
					goto IL_0168;
				case 1:
					variable = ((IBlackboard)(blackboard)).GetVariable((string)(flowNode.bbKey), (Type)(null));
					obj5 = ((ValueInput<object>)(flowNode.bbVal)).value;
					if (obj5 == null)
					{
						num = 18;
						continue;
					}
					goto IL_0168;
				case 19:
					tS_SetPSkillBlackboard = flowNode;
					fP = (FP)obj4;
					if (TraceRt.On)
					{
						fP2 = fP;
						tS_SetPSkillBlackboard2 = tS_SetPSkillBlackboard;
						num = 2;
						continue;
					}
					goto IL_036a;
				case 13:
					type = (Type)obj3;
					if (!TS_SetPSkillBlackboardHandler.TryConvertNumber((obj5), (Type)(type), out *(object*)((UIntPtr)(&obj15))))
					{
						num = 5;
						continue;
					}
					if (variable != null)
					{
						num = 17;
						continue;
					}
					return 0 switch
					{
						_ => ((IBlackboard)(blackboard)).SetVariableValue((string)(flowNode.bbKey), (obj15)) != null, 
					};
				case 12:
					return (byte)(0) != 0;
				case 14:
					((Node)(tS_SetPSkillBlackboard5)).LogInfo((BattleLogTag)(num4), (string)(ZString.Format((string)(obj14), (string)(obj13), (Type)(obj12), (Type)(type))));
					return (byte)(0) != 0;
				case 16:
					((Node)(flowNode)).LogInfo((BattleLogTag)(ExprUtility.Multiply((-875938825), (1760768908))), (string)(ZString.Format((string)("{0}【旧值超出 FP 范围，oldVal 输出为 0】"), (string)(flowNode.bbKey))));
					goto IL_037b;
				case 6:
					tS_SetPSkillBlackboard2.oldVal = fP2;
					goto IL_037b;
				case 9:
					if (blackboard != null)
					{
						num = 8;
						continue;
					}
					goto IL_01d4;
				case 17:
					num = (TS_SetPSkillBlackboardHandler.TryConvertNumber((((Variable)(variable)).value), (Type)(typeof(FP)), out *(object*)((UIntPtr)(&obj4))) ? 19 : 16);
					continue;
				case 0:
					tS_SetPSkillBlackboard3 = tS_SetPSkillBlackboard4;
					num2 = num3;
					obj7 = obj8;
					obj9 = obj10;
					obj11 = null;
					goto IL_0344;
				case 2:
					tS_SetPSkillBlackboard = tS_SetPSkillBlackboard2;
					fP = __TraceHelpers.W_FP((fP2), (232215908));
					goto IL_036a;
				case 11:
					tS_SetPSkillBlackboard3 = tS_SetPSkillBlackboard4;
					num2 = num3;
					obj7 = obj8;
					obj9 = obj10;
					obj11 = obj5.GetType();
					goto IL_0344;
				case 8:
					if (!string.IsNullOrEmpty(flowNode.bbKey))
					{
						num = 1;
						continue;
					}
					goto IL_01d4;
				case 4:
					obj6 = ((Variable)(variable)).varType;
					goto IL_02f2;
				case 10:
					obj5 = FP.Zero;
					goto IL_0168;
				case 7:
					{
						obj = obj2;
						if (obj == null)
						{
							obj3 = obj;
							num = 15;
							continue;
						}
						goto IL_030e;
					}
					IL_02f2:
					obj2 = obj6;
					num = 7;
					continue;
					IL_0344:
					obj12 = obj11;
					obj13 = obj9;
					obj14 = obj7;
					num4 = num2;
					tS_SetPSkillBlackboard5 = tS_SetPSkillBlackboard3;
					num = 14;
					continue;
					IL_036a:
					fP2 = fP;
					tS_SetPSkillBlackboard2 = tS_SetPSkillBlackboard;
					num = 6;
					continue;
					IL_030e:
					obj3 = obj;
					num = 13;
					continue;
					IL_01d4:
					num = 12;
					continue;
					IL_037b:
					try
					{
						switch (0)
						{
						default:
							((Variable)(variable)).value = (obj15);
							return (byte)(1) != 0;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)(ZString.Format((string)("{0}【设置失败】{1}"), (string)(flowNode.bbKey), (string)(ex2.Message))));
							return (byte)(0) != 0;
						}
						}
					}
					IL_0168:
					if (variable == null)
					{
						obj6 = null;
						goto IL_02f2;
					}
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((10019170));
			goto IL_015c;
		}

		private static bool IsNumber(Type type)
		{
			int num = 4;
			TypeCode typeCode = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					if (!(type == null))
					{
						num = 5;
						break;
					}
					goto IL_002e;
				default:
					num = ((!(type == typeof(FP))) ? 2 : 7);
					break;
				case 3:
					return (((int)typeCode > (12)) ? 1 : 0) == 0;
				case 7:
					return (byte)(1) != 0;
				case 5:
					if (type.IsEnum)
					{
						goto IL_002e;
					}
					num = 0;
					break;
				case 0:
					typeCode = Type.GetTypeCode(type);
					num = (((int)typeCode < 5) ? 1 : 3);
					break;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_002e:
					num = 6;
					break;
				}
			}
		}

		private unsafe static bool TryConvertNumber(object value, Type targetType, out object result)
		{
			int num = 5;
			FP fP = default;
			long num3 = default;
			object value2 = default;
			long num12 = default;
			long num11 = default;
			long num9 = default;
			long num5 = default;
			long num7 = default;
			while (true)
			{
				FP fP2;
				switch (num)
				{
				case 3:
				{
					fP = (FP)value;
					long num15 = ((FP*)((nint)(&fP)))->RawValue;
					fP2 = FP.MinValue;
					if (num15 >= ((FP*)((nint)(&fP2)))->RawValue)
					{
						num = 6;
						break;
					}
					goto IL_0092;
				}
				case 8:
					if (value is FP)
					{
						num = 3;
						break;
					}
					goto IL_0107;
				case 1:
					return (byte)(0) != 0;
				case 2:
					if (value.GetType() == targetType)
					{
						num = 7;
						break;
					}
					try
					{
						num = 4;
						while (true)
						{
							long num4;
							long num6;
							switch (num)
							{
							case 5:
							{
								num3 = checked(Convert.ToInt64(value, CultureInfo.InvariantCulture) * (-1777630766 ^ -9010057660333325870L));
								long num10 = num3;
								fP2 = FP.MinValue;
								if (num10 >= ((FP*)((nint)(&fP2)))->RawValue)
								{
									num = 12;
									break;
								}
								goto IL_0331;
							}
							case 0:
								value2 = ExprUtility.Add((num12), (num11));
								goto IL_024a;
							case 7:
								value2 = value;
								if (value is FP)
								{
									num = 6;
									break;
								}
								goto IL_024a;
							default:
								num = ((targetType == typeof(FP)) ? 5 : 7);
								break;
							case 12:
							{
								long num14 = num3;
								fP2 = FP.MaxValue;
								if (num14 <= ((FP*)((nint)(&fP2)))->RawValue)
								{
									num = 2;
									break;
								}
								goto IL_0331;
							}
							case 6:
							{
								FP fP3 = (FP)value;
								long num13 = ExprUtility.Divide((((FP*)((nint)(&fP3)))->RawValue), (-1777630766 ^ -9010057660333325870L));
								num9 = ((FP*)((nint)(&fP3)))->RawValue % (-1777630766 ^ -9010057660333325870L);
								if (num9 < (uint)-2147483648)
								{
									num5 = num13;
									num = 3;
								}
								else
								{
									num5 = num13;
									num = 10;
								}
								break;
							}
							case 11:
								num4 = num7;
								num6 = 0;
								goto IL_03d1;
							case 3:
							{
								long num8 = num5;
								if (num9 > -2147483648)
								{
									num7 = num8;
									num = 11;
								}
								else
								{
									num7 = num8;
									num = 9;
								}
								break;
							}
							case 9:
								num4 = num7;
								num6 = -1;
								goto IL_03d1;
							case 10:
								num4 = num5;
								num6 = 1;
								goto IL_03d1;
							case 8:
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							case 2:
								result = FP.FromRaw((num3));
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 1:
								{
									result = Convert.ChangeType(value2, targetType, CultureInfo.InvariantCulture);
									return (byte)(1) != 0;
								}
								IL_024a:
								num = 1;
								break;
								IL_03d1:
								num11 = num6;
								num12 = num4;
								num = 0;
								break;
								IL_0331:
								num = 8;
								break;
							}
						}
					}
					catch (OverflowException)
					{
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
				case 7:
					result = value;
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 9:
					if (TS_SetPSkillBlackboardHandler.IsNumber((Type)(value.GetType())))
					{
						num = 4;
						break;
					}
					goto IL_00ef;
				default:
					result = null;
					if (value != null)
					{
						num = 9;
						break;
					}
					goto IL_00ef;
				case 6:
				{
					long num2 = ((FP*)((nint)(&fP)))->RawValue;
					fP2 = FP.MaxValue;
					if (num2 > ((FP*)((nint)(&fP2)))->RawValue)
					{
						goto IL_0092;
					}
					goto IL_0107;
				}
				case 4:
					{
						if (TS_SetPSkillBlackboardHandler.IsNumber((Type)(targetType)))
						{
							num = 8;
							break;
						}
						goto IL_00ef;
					}
					IL_0092:
					num = 1;
					break;
					IL_00ef:
					num = 0;
					break;
					IL_0107:
					num = 2;
					break;
				}
			}
		}
	}
}
