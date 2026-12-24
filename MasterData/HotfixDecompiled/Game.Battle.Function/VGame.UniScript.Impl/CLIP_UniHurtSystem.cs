namespace VGame.UniScript.Impl
{
	public static class CLIP_UniHurtSystem
	{
		public static void OnCheckAtkInput(this CLIP_UniHurt clip, Evt_OnCheckInput argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0091;
			IL_0091:
			num = 3;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			EInputKey current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (clip.atkInputKeyInfos != null)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 2;
					continue;
				case 4:
					if (clip.atkInputKeyInfos.Count != 0)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
				{
					List<EInputKey>.Enumerator enumerator = clip.atkInputKeyInfos.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)current));
									return;
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								current = enumerator.Current;
								if (!((CLIP_UniHurt)(clip)).CheckInput((Unit)(unit), (EInputKey)((int)current)))
								{
									break;
								}
								num = 2;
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
			TraceRt.E0((395428288));
			goto IL_0091;
		}

		public static void OnCheckHurtPerformInput(this CLIP_UniHurt clip, Evt_OnCheckInput argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_008f;
			IL_008f:
			num = 5;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			EInputKey current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					if (clip.hurtPerformInputKeyInfos != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					if (clip.hurtPerformInputKeyInfos.Count != 0)
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
				{
					List<EInputKey>.Enumerator enumerator = clip.hurtPerformInputKeyInfos.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)current));
									return;
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								current = enumerator.Current;
								if (!((CLIP_UniHurt)(clip)).CheckInput((Unit)(unit), (EInputKey)((int)current)))
								{
									break;
								}
								num = 2;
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
			TraceRt.E0((140251900));
			goto IL_008f;
		}

		public static void OnCheckMoveInput(this CLIP_UniHurt clip, Evt_OnCheckInput argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00c0;
			IL_00c0:
			num = 1;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			EInputKey current = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (clip.moveInputKeyInfos.Count == 0)
					{
						return;
					}
					num = 4;
					continue;
				case 3:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					if (clip.moveInputKeyInfos == null)
					{
						return;
					}
					num = 5;
					continue;
				case 4:
				{
					List<EInputKey>.Enumerator enumerator = clip.moveInputKeyInfos.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									((Graph)(((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).CurrentSkill)).Stop((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									return;
								case 2:
									((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)current));
									return;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									return;
								case 4:
									num = ((current != (EInputKey)18) ? 2 : 0);
									continue;
								}
								current = enumerator.Current;
								if (!((CLIP_UniHurt)(clip)).CheckInput((Unit)(unit), (EInputKey)((int)current)))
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
				break;
			}
			TraceRt.E0((ExprUtility.Add((1174744756), (-919820153))));
			goto IL_00c0;
		}

		public unsafe static bool CheckInput(this CLIP_UniHurt clip, Unit unit, EInputKey keyInput)
		{
			int num = 6;
			VirtualInputComponent virtualInputComponent = default;
			SInputValue sInputValue2 = default;
			SInputValue sInputValue = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)((int)keyInput), out *(SInputValue*)((UIntPtr)(&sInputValue2)))) ? 1 : 3);
					break;
				case 3:
					return sInputValue2.BoolValue;
				case 0:
					return (((TSVector*)((nint)(&sInputValue.Vector3Value)))->sqrMagnitude) >= (FP.EN4);
				case 5:
					return (byte)(0) != 0;
				default:
					virtualInputComponent = ((Entity)(unit)).GetComponent<VirtualInputComponent>();
					num = ((keyInput == (EInputKey)18) ? 2 : 4);
					break;
				case 2:
					num = (((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)(18), out *(SInputValue*)((UIntPtr)(&sInputValue))) ? 0 : 5);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public static void OnCheckChangeAtkInput(this CLIP_UniHurt clip, Evt_OnCheckInput argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 2;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((CLIP_UniHurt)(clip)).CheckInput((Unit)(unit), (EInputKey)(ExprUtility.Add((-603827156), (603827175))));
					return;
				}
				break;
			}
			TraceRt.E0((351463176));
			goto IL_0028;
		}
	}
}
