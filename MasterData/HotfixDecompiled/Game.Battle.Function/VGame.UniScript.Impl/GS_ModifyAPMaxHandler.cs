namespace VGame.UniScript.Impl
{
	public class GS_ModifyAPMaxHandler : AFlowNodeHandler<GS_ModifyAPMax>
	{
		public override void RegisterPorts(GS_ModifyAPMax self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_012e;
			IL_012e:
			num = 7;
			goto IL_000b;
			IL_000b:
			GS_ModifyAPMax gS_ModifyAPMax4 = default;
			ValueInput<bool> valueInput2 = default;
			ValueInput<bool> valueInput4 = default;
			GS_ModifyAPMax gS_ModifyAPMax6 = default;
			GS_ModifyAPMax gS_ModifyAPMax2 = default;
			ValueInput<FP> valueInput = default;
			GS_ModifyAPMax gS_ModifyAPMax = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_ModifyAPMax gS_ModifyAPMax8;
				ValueInput<bool> valueInput6;
				GS_ModifyAPMax gS_ModifyAPMax5;
				ValueInput<bool> valueInput3;
				GS_ModifyAPMax gS_ModifyAPMax7;
				ValueInput<FP> valueInput5;
				GS_ModifyAPMax gS_ModifyAPMax3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 6:
					gS_ModifyAPMax4.isMinus = valueInput2;
					gS_ModifyAPMax8 = self;
					valueInput6 = ((FlowNode)(self)).AddValueInput<bool>((string)("敌方"), (string)("敌方"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput6;
						gS_ModifyAPMax6 = gS_ModifyAPMax8;
						num = 4;
						continue;
					}
					goto IL_01c2;
				case 0:
					gS_ModifyAPMax5 = gS_ModifyAPMax4;
					valueInput3 = valueInput2;
					TraceRt.WO((valueInput3), (ExprUtility.Add((597712576), (-537078073))));
					goto IL_01a7;
				case 4:
					gS_ModifyAPMax8 = gS_ModifyAPMax6;
					valueInput6 = valueInput4;
					TraceRt.WO((valueInput6), (452921860));
					goto IL_01c2;
				case 7:
					gS_ModifyAPMax5 = self;
					valueInput3 = ((FlowNode)(self)).AddValueInput<bool>((string)("降低数值"), (string)("降低数值"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput3;
						gS_ModifyAPMax4 = gS_ModifyAPMax5;
						num = 0;
						continue;
					}
					goto IL_01a7;
				case 9:
					gS_ModifyAPMax7 = gS_ModifyAPMax2;
					valueInput5 = valueInput;
					TraceRt.WO((valueInput5), (50247876));
					goto IL_01df;
				case 8:
					gS_ModifyAPMax6.isEnemy = valueInput4;
					gS_ModifyAPMax7 = self;
					valueInput5 = ((FlowNode)(self)).AddValueInput<FP>((string)("值"), (string)("值"));
					if (TraceRt.On)
					{
						valueInput = valueInput5;
						gS_ModifyAPMax2 = gS_ModifyAPMax7;
						num = 9;
						continue;
					}
					goto IL_01df;
				case 2:
					gS_ModifyAPMax3 = gS_ModifyAPMax;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (535586364));
					goto IL_01fd;
				case 1:
					gS_ModifyAPMax2.value = valueInput;
					gS_ModifyAPMax3 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ModifyAPMax = gS_ModifyAPMax3;
						num = 2;
						continue;
					}
					goto IL_01fd;
				case 5:
					{
						gS_ModifyAPMax.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_01a7:
					valueInput2 = valueInput3;
					gS_ModifyAPMax4 = gS_ModifyAPMax5;
					num = 6;
					continue;
					IL_01fd:
					flowOutput = flowOutput2;
					gS_ModifyAPMax = gS_ModifyAPMax3;
					num = 5;
					continue;
					IL_01df:
					valueInput = valueInput5;
					gS_ModifyAPMax2 = gS_ModifyAPMax7;
					num = 1;
					continue;
					IL_01c2:
					valueInput4 = valueInput6;
					gS_ModifyAPMax6 = gS_ModifyAPMax8;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1601077193), (-1156025875))));
			goto IL_012e;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_00c3;
			IL_00c3:
			num = 2;
			goto IL_0009;
			IL_0009:
			FP fP5 = default;
			GS_ModifyAPMax gS_ModifyAPMax = default;
			bool flag2 = default;
			bool flag = default;
			FP fP2 = default;
			int num2 = default;
			List<Entity> list = default;
			NumericComponent numericComponent = default;
			object obj2 = default;
			Entity current = default;
			FP fP3 = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				FP fP4;
				int num3;
				switch (num)
				{
				case 3:
					fP4 = fP5;
					num3 = 1;
					goto IL_00eb;
				case 2:
				{
					gS_ModifyAPMax = ((Flow*)((nint)(&f)))->node as GS_ModifyAPMax;
					flag2 = ((ValueInput<bool>)(gS_ModifyAPMax.isMinus)).value;
					flag = ((ValueInput<bool>)(gS_ModifyAPMax.isEnemy)).value;
					FP fP6 = ((ValueInput<FP>)(gS_ModifyAPMax.value)).value;
					if (!flag2)
					{
						fP5 = fP6;
						num = 3;
					}
					else
					{
						fP5 = fP6;
						num = 0;
					}
					continue;
				}
				case 0:
					fP4 = fP5;
					num3 = -1;
					goto IL_00eb;
				case 4:
					{
						FP fP = (fP2) * ((num2));
						PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
						try
						{
							switch (0)
							{
							}
							((Entity)(((Node)(gS_ModifyAPMax)).GraphAgent<Entity>())).GetRelativeEntity((EOwnerType)(1), ((flag ? ((byte)1) : ((byte)0))) != 0, (List<Entity>)(list));
							List<Entity>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									IL_01f6:
									num = 1;
									while (true)
									{
										object obj;
										switch (num)
										{
										case 9:
											numericComponent = (NumericComponent)obj2;
											if (numericComponent != null)
											{
												num = 5;
												continue;
											}
											break;
										default:
											current = enumerator.Current;
											if (current != null)
											{
												num = 2;
												continue;
											}
											obj = null;
											goto IL_036d;
										case 8:
											break;
										case 5:
											fP3 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(ExprUtility.Multiply((-875938825), (1760768908))));
											num = (flag2 ? 4 : 3);
											continue;
										case 3:
											((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(20), (ENumericPart)(7), (fP), (((Node)(gS_ModifyAPMax)).rootGraph));
											((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(20), (ENumericPart)(1), (fP), (((Node)(gS_ModifyAPMax)).rootGraph));
											goto IL_01d2;
										case 0:
										{
											TeamEntity obj3 = current as TeamEntity;
											if (obj3 == null)
											{
												teamEntity = obj3;
												num = 8;
											}
											else
											{
												teamEntity = obj3;
												num = 6;
											}
											continue;
										}
										case 4:
											((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(20), (ENumericPart)(1), (fP), (((Node)(gS_ModifyAPMax)).rootGraph));
											((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(ExprUtility.Multiply((-875938825), (1760768908))), (ENumericPart)(7), (fP), (((Node)(gS_ModifyAPMax)).rootGraph));
											goto IL_01d2;
										case 1:
											if (enumerator.MoveNext())
											{
												num = 7;
												continue;
											}
											goto end_IL_0177;
										case 2:
											obj = ((Entity)(current)).GetComponent<NumericComponent>();
											goto IL_036d;
										case 6:
											{
												((Entity)(teamEntity)).NotifyNumericConsumed((ENumericId)(20), ((fP3) - (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(20)))));
												break;
											}
											IL_036d:
											obj2 = obj;
											num = 9;
											continue;
											IL_01d2:
											num = 0;
											continue;
										}
										goto IL_01f6;
										continue;
										end_IL_0177:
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
							switch (0)
							{
							}
							((FlowOutput)(gS_ModifyAPMax.output)).Call((f));
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_00eb:
					num2 = num3;
					fP2 = fP4;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((633331779), (1986579667))));
			goto IL_00c3;
		}
	}
}
