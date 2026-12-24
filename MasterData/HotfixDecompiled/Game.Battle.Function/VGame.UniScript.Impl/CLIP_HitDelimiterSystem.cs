namespace VGame.UniScript.Impl
{
	public static class CLIP_HitDelimiterSystem
	{
		public static void OnCheckInput(this CLIP_HitDelimiter clip, Evt_OnCheckInput argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0082;
			IL_0082:
			num = 1;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			CLIP_HitDelimiter cLIP_HitDelimiter2 = default;
			int num3 = default;
			EInputKey current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (clip.inputKeyInfos.Count == 0)
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					if (clip.inputKeyInfos != null)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
				{
					List<EInputKey>.Enumerator enumerator = clip.inputKeyInfos.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								CLIP_HitDelimiter cLIP_HitDelimiter;
								int num2;
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 3;
									continue;
								case 6:
									cLIP_HitDelimiter2.Triggered = (byte)num3 != 0;
									((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)current));
									return;
								case 2:
									cLIP_HitDelimiter = clip;
									num2 = 1;
									if (TraceRt.On)
									{
										num3 = num2;
										cLIP_HitDelimiter2 = cLIP_HitDelimiter;
										num = 1;
										continue;
									}
									goto IL_01cd;
								case 5:
									if (clip.Triggered)
									{
										num = 4;
										continue;
									}
									goto IL_017c;
								case 4:
									if (!clip.Once)
									{
										goto IL_017c;
									}
									return;
								case 1:
									{
										cLIP_HitDelimiter = cLIP_HitDelimiter2;
										num2 = TraceRt.WI((num3), (380394874));
										goto IL_01cd;
									}
									IL_017c:
									num = 2;
									continue;
									IL_01cd:
									num3 = num2;
									cLIP_HitDelimiter2 = cLIP_HitDelimiter;
									num = 6;
									continue;
								}
								current = enumerator.Current;
								if (!((CLIP_HitDelimiter)(clip)).CheckInput((Unit)(unit), (EInputKey)((int)current)))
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
			TraceRt.E0((133752932));
			goto IL_0082;
		}

		public unsafe static bool CheckInput(this CLIP_HitDelimiter clip, Unit unit, EInputKey keyInput)
		{
			int num = 1;
			SInputValue sInputValue2 = default;
			VirtualInputComponent virtualInputComponent = default;
			SInputValue sInputValue = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 6:
					return sInputValue2.BoolValue;
				case 2:
					num = ((!((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)((int)keyInput), out *(SInputValue*)((UIntPtr)(&sInputValue2)))) ? 3 : 6);
					break;
				default:
					virtualInputComponent = ((Entity)(unit)).GetComponent<VirtualInputComponent>();
					num = ((keyInput != (EInputKey)18) ? 2 : 0);
					break;
				case 0:
					num = (((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)(18), out *(SInputValue*)((UIntPtr)(&sInputValue))) ? 4 : 5);
					break;
				case 4:
					return (((TSVector*)((nint)(&sInputValue.Vector3Value)))->sqrMagnitude) >= (FP.EN4);
				case 3:
					return (byte)(0) != 0;
				}
			}
		}
	}
}
