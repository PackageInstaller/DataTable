namespace VGame.UniScript.Impl
{
	public static class CLIP_OnKeyTemplateInputSystem
	{
		public static void OnCheckInput(this CLIP_OnKeyTemplateInput clip, Evt_OnCheckInput argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_00a6;
			IL_00a6:
			num = 1;
			goto IL_0009;
			IL_0009:
			Unit unit = default;
			CLIP_OnKeyTemplateInput cLIP_OnKeyTemplateInput = default;
			int num2 = default;
			EInputKey current2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					if (clip.inputKeyInfos != null)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					if (clip.checkMode == ConditionList.ConditionsCheckMode.AllTrueRequired)
					{
						num = 0;
						continue;
					}
					num = 1;
					goto IL_0191;
				case 2:
					if (clip.inputKeyInfos.Count != 0)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 6;
					continue;
				case 0:
					{
						List<EInputKey>.Enumerator enumerator = clip.inputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								IL_014f:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_010f;
										}
										num = 1;
										continue;
									}
									EInputKey current = enumerator.Current;
									if (!((CLIP_OnKeyTemplateInput)(clip)).CheckInput((Unit)(unit), (EInputKey)((int)current)))
									{
										return;
									}
									goto IL_014f;
									continue;
									end_IL_010f:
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
						goto IL_0191;
					}
					IL_0191:
					switch (num)
					{
					default:
						((EventClip)(clip)).Trigger();
						break;
					case 1:
					{
						List<EInputKey>.Enumerator enumerator = clip.inputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								num = 5;
								while (true)
								{
									CLIP_OnKeyTemplateInput cLIP_OnKeyTemplateInput2;
									int num3;
									switch (num)
									{
									case 3:
										if (!clip.Once)
										{
											goto IL_0272;
										}
										return;
									case 1:
										cLIP_OnKeyTemplateInput2 = cLIP_OnKeyTemplateInput;
										num3 = TraceRt.WI((num2), (194529321));
										goto IL_02e7;
									case 4:
										if (clip.Triggered)
										{
											num = 3;
											continue;
										}
										goto IL_0272;
									case 5:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 2;
										continue;
									case 6:
										cLIP_OnKeyTemplateInput2 = clip;
										num3 = ExprUtility.Xor((-2097817526), (-2097817525));
										if (TraceRt.On)
										{
											num2 = num3;
											cLIP_OnKeyTemplateInput = cLIP_OnKeyTemplateInput2;
											num = 1;
											continue;
										}
										goto IL_02e7;
									case 0:
										{
											cLIP_OnKeyTemplateInput.Triggered = (byte)num2 != 0;
											((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)current2));
											return;
										}
										IL_02e7:
										num2 = num3;
										cLIP_OnKeyTemplateInput = cLIP_OnKeyTemplateInput2;
										num = 0;
										continue;
										IL_0272:
										num = 6;
										continue;
									}
									current2 = enumerator.Current;
									if (!((CLIP_OnKeyTemplateInput)(clip)).CheckInput((Unit)(unit), (EInputKey)((int)current2)))
									{
										break;
									}
									num = 4;
								}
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
					}
					}
					return;
				}
				break;
			}
			TraceRt.E0((363677256));
			goto IL_00a6;
		}

		public unsafe static bool CheckInput(this CLIP_OnKeyTemplateInput clip, Unit unit, EInputKey keyInput)
		{
			int num = 5;
			SInputValue sInputValue2 = default;
			VirtualInputComponent virtualInputComponent = default;
			SInputValue sInputValue = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return sInputValue2.BoolValue;
				case 6:
					num = ((!((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)((int)keyInput), out *(SInputValue*)((UIntPtr)(&sInputValue2)))) ? 2 : 0);
					break;
				case 4:
					num = ((!((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)(18), out *(SInputValue*)((UIntPtr)(&sInputValue)))) ? 1 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					virtualInputComponent = ((Entity)(unit)).GetComponent<VirtualInputComponent>();
					num = ((keyInput == (EInputKey)18) ? 4 : 6);
					break;
				case 3:
					return (((TSVector*)((nint)(&sInputValue.Vector3Value)))->sqrMagnitude) >= (FP.EN4);
				case 2:
					return (byte)(0) != 0;
				}
			}
		}
	}
}
