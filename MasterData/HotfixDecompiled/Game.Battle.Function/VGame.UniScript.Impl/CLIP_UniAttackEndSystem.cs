namespace VGame.UniScript.Impl
{
	public static class CLIP_UniAttackEndSystem
	{
		public static void OnCheckAtkInput(this CLIP_UniAttackEnd clip, Evt_OnCheckInput argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00aa;
			IL_00aa:
			num = 5;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			EInputKey current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (clip.atkInputKeyInfos != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (clip.atkInputKeyInfos.Count == 0)
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 5:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 1;
						continue;
					}
					return;
				case 4:
				{
					List<EInputKey>.Enumerator enumerator = clip.atkInputKeyInfos.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)current));
									return;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								current = enumerator.Current;
								if (!((CLIP_UniAttackEnd)(clip)).CheckInput((Unit)(unit), (EInputKey)((int)current)))
								{
									break;
								}
								num = 0;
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
			TraceRt.E0((111021370));
			goto IL_00aa;
		}

		public static void OnCheckEndInput(this CLIP_UniAttackEnd clip, Evt_OnCheckInput argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00b9;
			IL_00b9:
			num = 1;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			EInputKey current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (clip.endKeyInfos.Count == 0)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					if (clip.endKeyInfos == null)
					{
						return;
					}
					num = 2;
					continue;
				case 3:
				{
					List<EInputKey>.Enumerator enumerator = clip.endKeyInfos.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return;
								case 1:
									((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)current));
									return;
								}
								current = enumerator.Current;
								if (!((CLIP_UniAttackEnd)(clip)).CheckInput((Unit)(unit), (EInputKey)((int)current)))
								{
									break;
								}
								num = 1;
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
			TraceRt.E0((384325421));
			goto IL_00b9;
		}

		public static void OnCheckMoveInput(this CLIP_UniAttackEnd clip, Evt_OnCheckInput argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00c4;
			IL_00c4:
			num = 4;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			EInputKey current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 5;
					continue;
				case 2:
					if (clip.moveInputKeyInfos.Count != 0)
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					if (clip.moveInputKeyInfos == null)
					{
						return;
					}
					num = 2;
					continue;
				case 3:
				{
					List<EInputKey>.Enumerator enumerator = clip.moveInputKeyInfos.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									((Graph)(((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).CurrentSkill)).Stop((((byte)(0))) != 0);
									return;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									return;
								case 1:
									num = ((current != (EInputKey)18) ? 4 : 0);
									continue;
								case 4:
									((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)current));
									return;
								}
								current = enumerator.Current;
								if (!((CLIP_UniAttackEnd)(clip)).CheckInput((Unit)(unit), (EInputKey)((int)current)))
								{
									break;
								}
								num = 1;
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
			TraceRt.E0((ExprUtility.Add((1085476516), (-982375897))));
			goto IL_00c4;
		}

		public unsafe static bool CheckInput(this CLIP_UniAttackEnd clip, Unit unit, EInputKey keyInput)
		{
			int num = 1;
			SInputValue sInputValue = default;
			SInputValue sInputValue2 = default;
			VirtualInputComponent virtualInputComponent = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					return (((TSVector*)((nint)(&sInputValue.Vector3Value)))->sqrMagnitude) >= (FP.EN4);
				case 8:
					return sInputValue2.BoolValue;
				case 3:
					num = (((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)((int)keyInput), out *(SInputValue*)((UIntPtr)(&sInputValue2))) ? 8 : 4);
					break;
				case 6:
					num = (((VirtualInputComponent)(virtualInputComponent)).TryGetInputValue((EInputKey)(18), out *(SInputValue*)((UIntPtr)(&sInputValue))) ? 7 : 5);
					break;
				case 2:
					num = ((keyInput == (EInputKey)18) ? 6 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					virtualInputComponent = ((Entity)(unit)).GetComponent<VirtualInputComponent>();
					num = ((virtualInputComponent == null) ? 0 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public static void OnCheckChangeAtkInput(this CLIP_UniAttackEnd clip, Evt_OnCheckInput argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0083;
			IL_0083:
			num = 1;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					if (((CLIP_UniAttackEnd)(clip)).CheckInput((Unit)(unit), (EInputKey)(19)))
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					((TeamComponent)(((Entity)(((Entity)(unit)).CurrentScene())).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					return;
				}
				break;
			}
			TraceRt.E0((1103098));
			goto IL_0083;
		}
	}
}
