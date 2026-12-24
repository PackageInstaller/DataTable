namespace VGame.UniScript.Impl
{
	public class GS_AddMaxHpHandler : AFlowNodeHandler<GS_AddMaxHp>
	{
		public override void RegisterPorts(GS_AddMaxHp self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0076;
			IL_0076:
			num = 3;
			goto IL_000b;
			IL_000b:
			ValueInput<FP> valueInput = default;
			GS_AddMaxHp gS_AddMaxHp2 = default;
			GS_AddMaxHp gS_AddMaxHp = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_AddMaxHp gS_AddMaxHp4;
				ValueInput<FP> valueInput2;
				GS_AddMaxHp gS_AddMaxHp3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 3:
					gS_AddMaxHp4 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<FP>((string)("PercentAdd"), (string)("PercentAdd"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_AddMaxHp2 = gS_AddMaxHp4;
						num = 0;
						continue;
					}
					goto IL_00ef;
				case 0:
					gS_AddMaxHp4 = gS_AddMaxHp2;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (450381101));
					goto IL_00ef;
				case 2:
					gS_AddMaxHp3 = gS_AddMaxHp;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (149758323));
					goto IL_010a;
				case 5:
					gS_AddMaxHp2.percentAdd = valueInput;
					gS_AddMaxHp3 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_AddMaxHp = gS_AddMaxHp3;
						num = 2;
						continue;
					}
					goto IL_010a;
				case 4:
					{
						gS_AddMaxHp.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_00ef:
					valueInput = valueInput2;
					gS_AddMaxHp2 = gS_AddMaxHp4;
					num = 5;
					continue;
					IL_010a:
					flowOutput = flowOutput2;
					gS_AddMaxHp = gS_AddMaxHp3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-2064964439), (-1869686465))));
			goto IL_0076;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_003d;
			IL_003d:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				GS_AddMaxHp gS_AddMaxHp = ((Flow*)((nint)(&f)))->node as GS_AddMaxHp;
				FP fP = ((ValueInput<FP>)(gS_AddMaxHp.percentAdd)).value;
				List<Entity> list = default;
				PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					}
					((Entity)(((Node)(gS_AddMaxHp)).GraphAgent<Entity>())).GetRelativeEntity((EOwnerType)(1), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (List<Entity>)(list));
					List<Entity>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						NumericComponent numericComponent = default;
						object obj = default;
						Entity entity = default;
						while (true)
						{
							IL_011f:
							num = 3;
							while (true)
							{
								object obj2;
								switch (num)
								{
								case 1:
									numericComponent = (NumericComponent)obj;
									if (numericComponent != null)
									{
										num = 4;
										continue;
									}
									break;
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00dd;
									}
									num = 0;
									continue;
								case 5:
									obj2 = ((Entity)(entity)).GetComponent<NumericComponent>();
									goto IL_0219;
								case 4:
								{
									FP fP2 = (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(ExprUtility.Xor((-2097817526), (-2097817525))))) * (fP);
									((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(ExprUtility.Xor((-2097817526), (-2097817525))), (ENumericPart)(7), (fP2), (((Node)(gS_AddMaxHp)).rootGraph));
									((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(1), (ENumericPart)(1), (fP2), (((Node)(gS_AddMaxHp)).rootGraph));
									break;
								}
								case 2:
									obj2 = null;
									goto IL_0219;
								default:
									{
										Entity current = enumerator.Current;
										if (current == null)
										{
											entity = current;
											num = 2;
										}
										else
										{
											entity = current;
											num = 5;
										}
										continue;
									}
									IL_0219:
									obj = obj2;
									num = 1;
									continue;
								}
								goto IL_011f;
								continue;
								end_IL_00dd:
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
					((FlowOutput)(gS_AddMaxHp.output)).Call((f));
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
			}
			TraceRt.E0((141592749));
			goto IL_003d;
		}
	}
}
