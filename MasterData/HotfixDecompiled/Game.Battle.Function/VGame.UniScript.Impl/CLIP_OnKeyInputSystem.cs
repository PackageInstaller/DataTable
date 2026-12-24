namespace VGame.UniScript.Impl
{
	public static class CLIP_OnKeyInputSystem
	{
		public static void OnCheckInput(this CLIP_OnKeyInput clip, Evt_OnCheckInput argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 4;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			CLIP_OnKeyInput cLIP_OnKeyInput2 = default;
			int num3 = default;
			TKeyInput current = default;
			Action<EventClip> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					if (clip.InputKeyInfos == null)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					if (clip.InputKeyInfos.Count != 0)
					{
						num = 5;
						continue;
					}
					return;
				case 4:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 1;
					continue;
				case 5:
				{
					List<TKeyInput>.Enumerator enumerator = clip.InputKeyInfos.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								CLIP_OnKeyInput cLIP_OnKeyInput;
								int num2;
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 7;
									continue;
								case 3:
									cLIP_OnKeyInput = cLIP_OnKeyInput2;
									num2 = TraceRt.WI((num3), (529572994));
									goto IL_0234;
								case 2:
									cLIP_OnKeyInput2.Triggered = (byte)num3 != 0;
									if (current.fsmStateChange)
									{
										num = 4;
										continue;
									}
									goto IL_021a;
								case 4:
									((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)current.key));
									goto IL_021a;
								case 5:
									if (clip.Triggered)
									{
										num = 0;
										continue;
									}
									goto IL_0179;
								case 10:
								{
									Action<EventClip> onTriggerEvent = clip.OnTriggerEvent;
									if (onTriggerEvent == null)
									{
										action = onTriggerEvent;
										num = 9;
									}
									else
									{
										action = onTriggerEvent;
										num = 6;
									}
									continue;
								}
								case 6:
									action(clip);
									return;
								case 0:
									if (!clip.Once)
									{
										goto IL_0179;
									}
									return;
								case 8:
									cLIP_OnKeyInput = clip;
									num2 = ExprUtility.Xor((-2097817526), (-2097817525));
									if (TraceRt.On)
									{
										num3 = num2;
										cLIP_OnKeyInput2 = cLIP_OnKeyInput;
										num = 3;
										continue;
									}
									goto IL_0234;
								case 9:
									return;
									IL_021a:
									num = 10;
									continue;
									IL_0234:
									num3 = num2;
									cLIP_OnKeyInput2 = cLIP_OnKeyInput;
									num = 2;
									continue;
									IL_0179:
									num = 8;
									continue;
								}
								current = enumerator.Current;
								if (!((CLIP_OnKeyInput)(clip)).CheckInput((Unit)(unit), (current)))
								{
									break;
								}
								num = 5;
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
				break;
			}
			TraceRt.E0((431356796));
			goto IL_0031;
		}

		public unsafe static bool CheckInput(this CLIP_OnKeyInput clip, Unit unit, TKeyInput keyInput)
		{
			int num = 8;
			VirtualInputComponent virtualInputComponent = default;
			SInputValue sInputValue2 = default;
			bool flag = default;
			SInputValue sInputValue = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (clip.forceTrigger)
					{
						goto IL_0138;
					}
					num = 0;
					break;
				default:
					virtualInputComponent = ((Entity)(unit)).GetComponent<VirtualInputComponent>();
					num = ((keyInput.key != (EInputKey)18) ? 7 : 3);
					break;
				case 6:
					return sInputValue2.BoolValue;
				case 7:
					if (!((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)((int)keyInput.key), out *(SInputValue*)((UIntPtr)(&sInputValue2))))
					{
						num = 4;
						break;
					}
					goto IL_00ef;
				case 0:
					return keyInput.invert;
				case 10:
					num = (keyInput.invert ? 2 : 6);
					break;
				case 5:
					return (flag ? 1 : 0) == 0;
				case 2:
					return (sInputValue2.BoolValue ? 1 : 0) == 0;
				case 4:
					if (!clip.forceTrigger)
					{
						num = 9;
						break;
					}
					goto IL_00ef;
				case 3:
					if (!((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)(18), out *(SInputValue*)((UIntPtr)(&sInputValue))))
					{
						num = 1;
						break;
					}
					goto IL_0138;
				case 11:
					flag = (((TSVector*)((nint)(&sInputValue.Vector3Value)))->sqrMagnitude) >= (FP.EN4);
					if (!keyInput.invert)
					{
						return flag;
					}
					num = 5;
					break;
				case 9:
					{
						return keyInput.invert;
					}
					IL_0138:
					num = 11;
					break;
					IL_00ef:
					num = 10;
					break;
				}
			}
		}
	}
}
