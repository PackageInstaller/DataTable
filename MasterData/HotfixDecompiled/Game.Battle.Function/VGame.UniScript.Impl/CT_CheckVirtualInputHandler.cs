namespace VGame.UniScript.Impl
{
	public class CT_CheckVirtualInputHandler : AConditionTaskHandler<CT_CheckVirtualInput>
	{
		protected unsafe override bool OnCheck(CT_CheckVirtualInput task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0009;
			}
			goto IL_00c3;
			IL_00c3:
			num = 2;
			goto IL_0009;
			IL_0009:
			VirtualInputComponent virtualInputComponent = default;
			SInputValue sInputValue = default;
			TInputListen current = default;
			int num2 = default;
			TInputListen current2 = default;
			SInputValue sInputValue2 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (task.InputKey.Count != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0094;
				case 4:
					virtualInputComponent = ((Entity)(((Task)(task)).Agent<Unit>())).GetComponent<VirtualInputComponent>();
					if (task.checkMode == ConditionList.ConditionsCheckMode.AllTrueRequired)
					{
						num = 0;
						continue;
					}
					num = 1;
					goto IL_02c8;
				case 2:
					if (task.InputKey != null)
					{
						num = 1;
						continue;
					}
					goto IL_0094;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					{
						List<TInputListen>.Enumerator enumerator = task.InputKey.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0208:
								num = 1;
								while (true)
								{
									int num3;
									switch (num)
									{
									case 4:
										num = (sInputValue.BoolValue ? 11 : 9);
										continue;
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00fc;
										}
										num = 8;
										continue;
									case 9:
										num3 = ((((TSVector*)((nint)(&sInputValue.Vector3Value)))->magnitude) > ((FP)(240918158)) ? 1 : 0);
										goto IL_0286;
									case 0:
										if (sInputValue.Tap)
										{
											num = 7;
											continue;
										}
										goto IL_01c2;
									case 2:
										return (byte)(0) != 0;
									default:
										current = enumerator.Current;
										num = ((!((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)((int)current.key), out *(SInputValue*)((UIntPtr)(&sInputValue)))) ? 10 : 0);
										continue;
									case 5:
										if (!sInputValue.Tap)
										{
											num = 3;
											continue;
										}
										break;
									case 3:
										if (!current.hold)
										{
											break;
										}
										goto IL_01ce;
									case 11:
										num3 = 1;
										goto IL_0286;
									case 10:
										return (byte)(0) != 0;
									case 7:
										if (!current.tap)
										{
											goto IL_01c2;
										}
										goto IL_01ce;
									case 6:
										{
											if (num2 == 0)
											{
												num = 2;
												continue;
											}
											break;
										}
										IL_01c2:
										num = 5;
										continue;
										IL_01ce:
										num = 4;
										continue;
										IL_0286:
										num2 = num3;
										num = 6;
										continue;
									}
									goto IL_0208;
									continue;
									end_IL_00fc:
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
						num = 0;
						goto IL_02c8;
					}
					IL_0094:
					num = 3;
					continue;
					IL_02c8:
					switch (num)
					{
					default:
						return (byte)(1) != 0;
					case 1:
					{
						List<TInputListen>.Enumerator enumerator = task.InputKey.GetEnumerator();
						try
						{
							while (true)
							{
								IL_03fe:
								num = 2;
								while (true)
								{
									int num4;
									switch (num)
									{
									default:
										current2 = enumerator.Current;
										if (((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)((int)current2.key), out *(SInputValue*)((UIntPtr)(&sInputValue2))))
										{
											num = 4;
											continue;
										}
										break;
									case 4:
										if (sInputValue2.Tap)
										{
											num = 8;
											continue;
										}
										goto IL_0454;
									case 7:
										if (!current2.hold)
										{
											break;
										}
										goto IL_037c;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_030f;
										}
										num = 5;
										continue;
									case 9:
										num4 = ((((TSVector*)((nint)(&sInputValue2.Vector3Value)))->magnitude) > ((FP)(240918158)) ? 1 : 0);
										goto IL_048a;
									case 6:
										num = (sInputValue2.BoolValue ? 0 : 9);
										continue;
									case 1:
										if (!sInputValue2.Tap)
										{
											num = 7;
											continue;
										}
										break;
									case 8:
										if (current2.tap)
										{
											goto IL_037c;
										}
										goto IL_0454;
									case 10:
										if (num5 != 0)
										{
											num = 3;
											continue;
										}
										break;
									case 3:
										return (byte)(1) != 0;
									case 0:
										{
											num4 = 1;
											goto IL_048a;
										}
										IL_037c:
										num = 6;
										continue;
										IL_048a:
										num5 = num4;
										num = 10;
										continue;
										IL_0454:
										num = 1;
										continue;
									}
									goto IL_03fe;
									continue;
									end_IL_030f:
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
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					}
				}
				break;
			}
			TraceRt.E0((530618728));
			goto IL_00c3;
		}
	}
}
