namespace VGame.UniScript.Impl
{
	public class GS_ProtectTokenBuffHandler : AFlowNodeHandler<GS_ProtectTokenBuff>
	{
		public override void RegisterPorts(GS_ProtectTokenBuff self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_014b;
			IL_014b:
			num = 2;
			goto IL_0008;
			IL_0008:
			GS_ProtectTokenBuff gS_ProtectTokenBuff7 = default;
			ValueInput<Unit> valueInput5 = default;
			GS_ProtectTokenBuff gS_ProtectTokenBuff2 = default;
			ValueInput<bool> valueInput = default;
			GS_ProtectTokenBuff gS_ProtectTokenBuff9 = default;
			ValueInput<bool> valueInput7 = default;
			GS_ProtectTokenBuff gS_ProtectTokenBuff4 = default;
			ValueInput<ETokenType> valueInput3 = default;
			FlowOutput flowOutput = default;
			GS_ProtectTokenBuff gS_ProtectTokenBuff = default;
			while (true)
			{
				GS_ProtectTokenBuff gS_ProtectTokenBuff8;
				ValueInput<Unit> valueInput6;
				GS_ProtectTokenBuff gS_ProtectTokenBuff5;
				ValueInput<bool> valueInput4;
				GS_ProtectTokenBuff gS_ProtectTokenBuff10;
				ValueInput<bool> valueInput8;
				GS_ProtectTokenBuff gS_ProtectTokenBuff3;
				ValueInput<ETokenType> valueInput2;
				GS_ProtectTokenBuff gS_ProtectTokenBuff6;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					gS_ProtectTokenBuff8 = gS_ProtectTokenBuff7;
					valueInput6 = valueInput5;
					TraceRt.WO((valueInput6), (39734937));
					goto IL_0226;
				case 2:
					gS_ProtectTokenBuff8 = self;
					valueInput6 = ((FlowNode)(self)).AddValueInput<Unit>((string)("owner"), (string)("owner"));
					if (TraceRt.On)
					{
						valueInput5 = valueInput6;
						gS_ProtectTokenBuff7 = gS_ProtectTokenBuff8;
						num = 0;
						continue;
					}
					goto IL_0226;
				case 8:
					gS_ProtectTokenBuff5 = gS_ProtectTokenBuff2;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (ExprUtility.Xor((-1302375857), (-1300315517))));
					goto IL_0241;
				case 10:
					gS_ProtectTokenBuff10 = gS_ProtectTokenBuff9;
					valueInput8 = valueInput7;
					TraceRt.WO((valueInput8), (ExprUtility.Multiply((572302435), (1843498560))));
					goto IL_027c;
				case 4:
					gS_ProtectTokenBuff3 = gS_ProtectTokenBuff4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (501005838));
					goto IL_025e;
				case 1:
					gS_ProtectTokenBuff4.type = valueInput3;
					gS_ProtectTokenBuff10 = self;
					valueInput8 = ((ValueInput<bool>)(((FlowNode)(self)).AddValueInput<bool>((string)("保护"), (string)("Protect")))).SetDefaultAndSerializedValue((((byte)(1))) != 0);
					if (TraceRt.On)
					{
						valueInput7 = valueInput8;
						gS_ProtectTokenBuff9 = gS_ProtectTokenBuff10;
						num = 10;
						continue;
					}
					goto IL_027c;
				case 11:
					gS_ProtectTokenBuff9.protect = valueInput7;
					gS_ProtectTokenBuff6 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ProtectTokenBuff = gS_ProtectTokenBuff6;
						num = 7;
						continue;
					}
					goto IL_029a;
				case 5:
					gS_ProtectTokenBuff7.owner = valueInput5;
					gS_ProtectTokenBuff5 = self;
					valueInput4 = ((ValueInput<bool>)(((FlowNode)(self)).AddValueInput<bool>((string)("角色专属Token"), (string)("useStyleToken")))).SetDefaultAndSerializedValue((((byte)(0))) != 0);
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						gS_ProtectTokenBuff2 = gS_ProtectTokenBuff5;
						num = 8;
						continue;
					}
					goto IL_0241;
				case 7:
					gS_ProtectTokenBuff6 = gS_ProtectTokenBuff;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Add((-1646662202), (1761925719))));
					goto IL_029a;
				case 3:
					gS_ProtectTokenBuff2.useStyleToken = valueInput;
					gS_ProtectTokenBuff3 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<ETokenType>((string)("Token类型"), (string)("Type"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_ProtectTokenBuff4 = gS_ProtectTokenBuff3;
						num = 4;
						continue;
					}
					goto IL_025e;
				case 9:
					{
						gS_ProtectTokenBuff.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0241:
					valueInput = valueInput4;
					gS_ProtectTokenBuff2 = gS_ProtectTokenBuff5;
					num = 3;
					continue;
					IL_0226:
					valueInput5 = valueInput6;
					gS_ProtectTokenBuff7 = gS_ProtectTokenBuff8;
					num = 5;
					continue;
					IL_029a:
					flowOutput = flowOutput2;
					gS_ProtectTokenBuff = gS_ProtectTokenBuff6;
					num = 9;
					continue;
					IL_025e:
					valueInput3 = valueInput2;
					gS_ProtectTokenBuff4 = gS_ProtectTokenBuff3;
					num = 1;
					continue;
					IL_027c:
					valueInput7 = valueInput8;
					gS_ProtectTokenBuff9 = gS_ProtectTokenBuff10;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((327979446));
			goto IL_014b;
		}

		private unsafe static void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_0106;
			IL_0106:
			num = 3;
			goto IL_000c;
			IL_000c:
			GS_ProtectTokenBuff gS_ProtectTokenBuff = default;
			CCharacterStyle cCharacterStyle = default;
			NumericComponent numericComponent = default;
			Unit unit = default;
			object obj = default;
			ETokenType current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
					if (((ValueInput<bool>)(gS_ProtectTokenBuff.useStyleToken)).value)
					{
						num = 2;
						continue;
					}
					num = 3;
					goto IL_0259;
				case 4:
					((FlowOutput)(gS_ProtectTokenBuff.output)).Call((f));
					return;
				case 1:
					obj2 = ((CCharacterStyle)(cCharacterStyle)).StyleToken;
					goto IL_0174;
				case 5:
					numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
					num = ((numericComponent != null) ? 6 : 4);
					continue;
				case 3:
					gS_ProtectTokenBuff = ((Flow*)((nint)(&f)))->node as GS_ProtectTokenBuff;
					unit = GS_ProtectTokenBuffHandler.ResolveTarget((GS_ProtectTokenBuff)(gS_ProtectTokenBuff));
					if (unit != null)
					{
						num = 5;
						continue;
					}
					return;
				case 2:
					cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((((Unit)(unit)).ConfigId), (((Unit)(unit)).Style));
					if (cCharacterStyle != null)
					{
						num = 1;
						continue;
					}
					obj2 = null;
					goto IL_0174;
				case 0:
					if (obj != null)
					{
						num = 8;
						continue;
					}
					goto IL_027b;
				case 8:
					{
						List<ETokenType>.Enumerator enumerator = ((CCharacterStyle)(cCharacterStyle)).StyleToken.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01ca:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_019d;
									case 0:
										((NumericComponent)(numericComponent)).UnprotectTokenBuff((ETokenType)((int)current));
										break;
									default:
										current = enumerator.Current;
										num = (((ValueInput<bool>)(gS_ProtectTokenBuff.protect)).value ? 1 : 0);
										continue;
									case 1:
										((NumericComponent)(numericComponent)).ProtectTokenBuff((ETokenType)((int)current));
										break;
									}
									goto IL_01ca;
									continue;
									end_IL_019d:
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
						goto IL_027b;
					}
					IL_0174:
					obj = obj2;
					num = 0;
					continue;
					IL_0259:
					while (true)
					{
						switch (num)
						{
						default:
							num = ((!((ValueInput<bool>)(gS_ProtectTokenBuff.protect)).value) ? 2 : 1);
							continue;
						case 2:
							((NumericComponent)(numericComponent)).UnprotectTokenBuff((ETokenType)((int)((ValueInput<ETokenType>)(gS_ProtectTokenBuff.type)).value));
							break;
						case 1:
							((NumericComponent)(numericComponent)).ProtectTokenBuff((ETokenType)((int)((ValueInput<ETokenType>)(gS_ProtectTokenBuff.type)).value));
							break;
						case 0:
							((FlowOutput)(gS_ProtectTokenBuff.output)).Call((f));
							return;
						}
						break;
					}
					goto IL_027b;
					IL_027b:
					num = 0;
					goto IL_0259;
				}
				break;
			}
			TraceRt.E0((0x1A8A8580 ^ 519903687));
			goto IL_0106;
		}

		private static Unit ResolveTarget(GS_ProtectTokenBuff self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 4;
			goto IL_0008;
			IL_0008:
			Entity entity4 = default;
			TeamEntity teamEntity = default;
			Entity entity3 = default;
			Unit result = default;
			while (true)
			{
				Entity entity2;
				object obj;
				switch (num)
				{
				case 3:
					return null;
				case 0:
					entity2 = ((Node)(self)).GraphAgent<Entity>();
					goto IL_00c0;
				case 2:
				{
					TeamEntity obj2 = entity4 as TeamEntity;
					if (obj2 == null)
					{
						teamEntity = obj2;
						num = 3;
					}
					else
					{
						teamEntity = obj2;
						num = 1;
					}
					continue;
				}
				case 1:
					obj = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_00f3;
				case 5:
					entity4 = entity3;
					obj = entity4 as Unit;
					if (obj == null)
					{
						result = (Unit)obj;
						num = 2;
						continue;
					}
					goto IL_00f3;
				case 4:
				{
					Entity entity = ((ValueInput<Unit>)(self.owner)).value;
					if (entity != null)
					{
						entity2 = entity;
						goto IL_00c0;
					}
					num = 0;
					continue;
				}
				case 6:
					{
						return result;
					}
					IL_00c0:
					entity3 = entity2;
					num = 5;
					continue;
					IL_00f3:
					result = (Unit)obj;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((123140534));
			goto IL_0030;
		}
	}
}
