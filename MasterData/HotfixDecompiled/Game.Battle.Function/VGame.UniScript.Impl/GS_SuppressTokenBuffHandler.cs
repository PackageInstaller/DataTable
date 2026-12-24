namespace VGame.UniScript.Impl
{
	public class GS_SuppressTokenBuffHandler : AFlowNodeHandler<GS_SuppressTokenBuff>
	{
		public override void RegisterPorts(GS_SuppressTokenBuff self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0220;
			IL_0220:
			num = 6;
			goto IL_0008;
			IL_0008:
			ValueInput<Unit> valueInput4 = default;
			GS_SuppressTokenBuff gS_SuppressTokenBuff6 = default;
			GS_SuppressTokenBuff gS_SuppressTokenBuff3 = default;
			ValueInput<bool> valueInput2 = default;
			FlowOutput flowOutput = default;
			GS_SuppressTokenBuff gS_SuppressTokenBuff = default;
			GS_SuppressTokenBuff gS_SuppressTokenBuff9 = default;
			ValueInput<bool> valueInput7 = default;
			ValueInput<ETokenType> valueInput3 = default;
			GS_SuppressTokenBuff gS_SuppressTokenBuff5 = default;
			while (true)
			{
				GS_SuppressTokenBuff gS_SuppressTokenBuff7;
				ValueInput<Unit> valueInput5;
				GS_SuppressTokenBuff gS_SuppressTokenBuff4;
				FlowOutput flowOutput2;
				GS_SuppressTokenBuff gS_SuppressTokenBuff8;
				ValueInput<bool> valueInput6;
				GS_SuppressTokenBuff gS_SuppressTokenBuff10;
				ValueInput<ETokenType> valueInput8;
				GS_SuppressTokenBuff gS_SuppressTokenBuff2;
				ValueInput<bool> valueInput;
				switch (num)
				{
				case 6:
					gS_SuppressTokenBuff7 = self;
					valueInput5 = ((FlowNode)(self)).AddValueInput<Unit>((string)("owner"), (string)("owner"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput5;
						gS_SuppressTokenBuff6 = gS_SuppressTokenBuff7;
						num = 9;
						continue;
					}
					goto IL_0238;
				case 0:
					gS_SuppressTokenBuff3.suppress = valueInput2;
					gS_SuppressTokenBuff4 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SuppressTokenBuff = gS_SuppressTokenBuff4;
						num = 11;
						continue;
					}
					goto IL_02ac;
				case 8:
					gS_SuppressTokenBuff8 = gS_SuppressTokenBuff9;
					valueInput6 = valueInput7;
					TraceRt.WO((valueInput6), (ExprUtility.Multiply((-1377592263), (-2027059018))));
					goto IL_0253;
				case 1:
					gS_SuppressTokenBuff9.useStyleToken = valueInput7;
					gS_SuppressTokenBuff10 = self;
					valueInput8 = ((FlowNode)(self)).AddValueInput<ETokenType>((string)("Token类型"), (string)("Type"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput8;
						gS_SuppressTokenBuff5 = gS_SuppressTokenBuff10;
						num = 4;
						continue;
					}
					goto IL_0270;
				case 4:
					gS_SuppressTokenBuff10 = gS_SuppressTokenBuff5;
					valueInput8 = valueInput3;
					TraceRt.WO((valueInput8), (64137474));
					goto IL_0270;
				case 9:
					gS_SuppressTokenBuff7 = gS_SuppressTokenBuff6;
					valueInput5 = valueInput4;
					TraceRt.WO((valueInput5), (ExprUtility.Add((1678078318), (-1595445481))));
					goto IL_0238;
				case 7:
					gS_SuppressTokenBuff6.owner = valueInput4;
					gS_SuppressTokenBuff8 = self;
					valueInput6 = ((ValueInput<bool>)(((FlowNode)(self)).AddValueInput<bool>((string)("角色专属Token"), (string)("useStyleToken")))).SetDefaultAndSerializedValue((((byte)(0))) != 0);
					if (TraceRt.On)
					{
						valueInput7 = valueInput6;
						gS_SuppressTokenBuff9 = gS_SuppressTokenBuff8;
						num = 8;
						continue;
					}
					goto IL_0253;
				case 2:
					gS_SuppressTokenBuff5.type = valueInput3;
					gS_SuppressTokenBuff2 = self;
					valueInput = ((ValueInput<bool>)(((FlowNode)(self)).AddValueInput<bool>((string)("无效化"), (string)("Suppress")))).SetDefaultAndSerializedValue((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_SuppressTokenBuff3 = gS_SuppressTokenBuff2;
						num = 10;
						continue;
					}
					goto IL_028e;
				case 11:
					gS_SuppressTokenBuff4 = gS_SuppressTokenBuff;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (296905841));
					goto IL_02ac;
				case 10:
					gS_SuppressTokenBuff2 = gS_SuppressTokenBuff3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (440428166));
					goto IL_028e;
				case 5:
					{
						gS_SuppressTokenBuff.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0238:
					valueInput4 = valueInput5;
					gS_SuppressTokenBuff6 = gS_SuppressTokenBuff7;
					num = 7;
					continue;
					IL_028e:
					valueInput2 = valueInput;
					gS_SuppressTokenBuff3 = gS_SuppressTokenBuff2;
					num = 0;
					continue;
					IL_02ac:
					flowOutput = flowOutput2;
					gS_SuppressTokenBuff = gS_SuppressTokenBuff4;
					num = 5;
					continue;
					IL_0270:
					valueInput3 = valueInput8;
					gS_SuppressTokenBuff5 = gS_SuppressTokenBuff10;
					num = 2;
					continue;
					IL_0253:
					valueInput7 = valueInput6;
					gS_SuppressTokenBuff9 = gS_SuppressTokenBuff8;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((75414886));
			goto IL_0220;
		}

		private unsafe static void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0042;
			IL_0042:
			num = 6;
			goto IL_000c;
			IL_000c:
			GS_SuppressTokenBuff gS_SuppressTokenBuff = default;
			Unit unit = default;
			NumericComponent numericComponent = default;
			CCharacterStyle cCharacterStyle = default;
			object obj = default;
			ETokenType current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					((FlowOutput)(gS_SuppressTokenBuff.output)).Call((f));
					return;
				case 6:
					gS_SuppressTokenBuff = ((Flow*)((nint)(&f)))->node as GS_SuppressTokenBuff;
					unit = GS_SuppressTokenBuffHandler.ResolveTarget((GS_SuppressTokenBuff)(gS_SuppressTokenBuff));
					if (unit == null)
					{
						return;
					}
					num = 8;
					continue;
				case 8:
					numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
					num = ((numericComponent != null) ? 5 : 3);
					continue;
				case 0:
					cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((((Unit)(unit)).ConfigId), (((Unit)(unit)).Style));
					if (cCharacterStyle == null)
					{
						obj2 = null;
						goto IL_017d;
					}
					num = 7;
					continue;
				case 7:
					obj2 = ((CCharacterStyle)(cCharacterStyle)).StyleToken;
					goto IL_017d;
				case 5:
					if (((ValueInput<bool>)(gS_SuppressTokenBuff.useStyleToken)).value)
					{
						num = 0;
						continue;
					}
					num = 2;
					goto IL_0262;
				case 2:
					if (obj != null)
					{
						num = 1;
						continue;
					}
					goto IL_0298;
				case 1:
					{
						List<ETokenType>.Enumerator enumerator = ((CCharacterStyle)(cCharacterStyle)).StyleToken.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0222:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										((NumericComponent)(numericComponent)).UnsuppressTokenBuff((ETokenType)((int)current));
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_01a6;
									case 3:
										((NumericComponent)(numericComponent)).SuppressTokenBuff((ETokenType)((int)current));
										break;
									default:
										current = enumerator.Current;
										num = (((ValueInput<bool>)(gS_SuppressTokenBuff.suppress)).value ? 3 : 0);
										continue;
									}
									goto IL_0222;
									continue;
									end_IL_01a6:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						goto IL_0298;
					}
					IL_017d:
					obj = obj2;
					num = 2;
					continue;
					IL_0262:
					while (true)
					{
						switch (num)
						{
						default:
							num = (((ValueInput<bool>)(gS_SuppressTokenBuff.suppress)).value ? 1 : 3);
							continue;
						case 3:
							((NumericComponent)(numericComponent)).UnsuppressTokenBuff((ETokenType)((int)((ValueInput<ETokenType>)(gS_SuppressTokenBuff.type)).value));
							break;
						case 1:
							((NumericComponent)(numericComponent)).SuppressTokenBuff((ETokenType)((int)((ValueInput<ETokenType>)(gS_SuppressTokenBuff.type)).value));
							break;
						case 0:
							((FlowOutput)(gS_SuppressTokenBuff.output)).Call((f));
							return;
						}
						break;
					}
					goto IL_0298;
					IL_0298:
					num = 0;
					goto IL_0262;
				}
				break;
			}
			TraceRt.E0((130523875));
			goto IL_0042;
		}

		private static Unit ResolveTarget(GS_SuppressTokenBuff self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_007f;
			IL_007f:
			num = 2;
			goto IL_000b;
			IL_000b:
			TeamEntity teamEntity = default;
			Entity entity = default;
			Entity entity2 = default;
			Unit result = default;
			while (true)
			{
				object obj2;
				Entity entity3;
				switch (num)
				{
				case 5:
					obj2 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_00f6;
				case 0:
					entity = entity2;
					obj2 = entity as Unit;
					if (obj2 == null)
					{
						result = (Unit)obj2;
						num = 6;
						continue;
					}
					goto IL_00f6;
				case 1:
					entity3 = ((Node)(self)).GraphAgent<Entity>();
					goto IL_00c3;
				case 4:
					return null;
				case 2:
				{
					Entity entity4 = ((ValueInput<Unit>)(self.owner)).value;
					if (entity4 == null)
					{
						num = 1;
						continue;
					}
					entity3 = entity4;
					goto IL_00c3;
				}
				case 6:
				{
					TeamEntity obj = entity as TeamEntity;
					if (obj == null)
					{
						teamEntity = obj;
						num = 4;
					}
					else
					{
						teamEntity = obj;
						num = 5;
					}
					continue;
				}
				case 7:
					{
						return result;
					}
					IL_00c3:
					entity2 = entity3;
					num = 0;
					continue;
					IL_00f6:
					result = (Unit)obj2;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((76587854));
			goto IL_007f;
		}
	}
}
