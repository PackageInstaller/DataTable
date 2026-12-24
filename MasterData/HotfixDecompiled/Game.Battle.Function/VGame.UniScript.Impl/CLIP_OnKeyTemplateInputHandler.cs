namespace VGame.UniScript.Impl
{
	public class CLIP_OnKeyTemplateInputHandler : EventClipHandler<CLIP_OnKeyTemplateInput>
	{
		public override bool OnInitialize(CLIP_OnKeyTemplateInput clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00c3;
			IL_00c3:
			num = 3;
			goto IL_000b;
			IL_000b:
			List<EInputKey> list4 = default;
			List<EInputKey> list = default;
			int num3 = default;
			int num2 = default;
			CVKeyTemplate cVKeyTemplate = default;
			while (true)
			{
				List<EInputKey> list3;
				List<EInputKey> list2;
				int num4;
				switch (num)
				{
				case 2:
					list3 = clip.inputKeyInfos;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 8;
						continue;
					}
					goto IL_01a0;
				case 1:
					list.Add((EInputKey)num3);
					num2 += 1;
					goto IL_0165;
				case 6:
					list2 = list;
					num4 = num3;
					TraceRt.WS((311645960));
					goto IL_01bc;
				case 5:
					list4.Clear();
					num2 = 0;
					goto IL_0165;
				case 4:
					return (byte)(0) != 0;
				case 8:
					list3 = list4;
					TraceRt.WS((387827938));
					goto IL_01a0;
				case 3:
					cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((clip.vkeyTemplateID));
					num = ((cVKeyTemplate != null) ? 2 : 4);
					continue;
				case 10:
				{
					EInputKey eInputKey = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements[num2];
					list2 = clip.inputKeyInfos;
					num4 = (int)eInputKey;
					if (TraceRt.On)
					{
						num3 = num4;
						list = list2;
						num = 6;
						continue;
					}
					goto IL_01bc;
				}
				case 9:
					num = ((num2 >= ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements.Length) ? 7 : 10);
					continue;
				case 7:
					{
						return ((AActionClipHandler<CLIP_OnKeyTemplateInput>)(this)).OnInitialize((CLIP_OnKeyTemplateInput)(clip));
					}
					IL_01bc:
					num3 = num4;
					list = list2;
					num = 1;
					continue;
					IL_0165:
					num = 9;
					continue;
					IL_01a0:
					list4 = list3;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((237275334));
			goto IL_00c3;
		}

		public override void OnEnter(CLIP_OnKeyTemplateInput clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_0135;
			IL_0135:
			num = 5;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			CLIP_OnKeyTemplateInput cLIP_OnKeyTemplateInput = default;
			Unit unit = default;
			SkillComponent skillComponent = default;
			while (true)
			{
				CLIP_OnKeyTemplateInput cLIP_OnKeyTemplateInput2;
				int num3;
				switch (num)
				{
				case 2:
					cLIP_OnKeyTemplateInput2 = clip;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_OnKeyTemplateInput = cLIP_OnKeyTemplateInput2;
						num = 4;
						continue;
					}
					goto IL_015d;
				case 1:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 2;
					continue;
				case 6:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					cLIP_OnKeyTemplateInput2 = cLIP_OnKeyTemplateInput;
					num3 = TraceRt.WI((num2), (84419439));
					goto IL_015d;
				case 0:
					cLIP_OnKeyTemplateInput.bSetInputAbort = (byte)num2 != 0;
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_0209;
				case 5:
					((AActionClipHandler<CLIP_OnKeyTemplateInput>)(this)).OnEnter((CLIP_OnKeyTemplateInput)(clip));
					if (((Timeline)((ActionClip)(clip)).root).Fail)
					{
						return;
					}
					num = 6;
					continue;
				case 3:
					{
						List<EInputKey>.Enumerator enumerator = clip.inputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01a0:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0182;
										}
										num = 0;
										continue;
									}
									EInputKey current = enumerator.Current;
									((SkillComponent)(skillComponent)).AddAbortInput((EInputKey)((int)current));
									goto IL_01a0;
									continue;
									end_IL_0182:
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
						goto IL_0209;
					}
					IL_015d:
					num2 = num3;
					cLIP_OnKeyTemplateInput = cLIP_OnKeyTemplateInput2;
					num = 0;
					continue;
					IL_0209:
					switch (0)
					{
					}
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckInput)), (((byte)(0))) != 0);
					return;
				}
				break;
			}
			TraceRt.E0((246635498));
			goto IL_0135;
		}

		public override void OnExit(CLIP_OnKeyTemplateInput clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_010f;
			IL_010f:
			num = 6;
			goto IL_000c;
			IL_000c:
			CLIP_OnKeyTemplateInput cLIP_OnKeyTemplateInput = default;
			int num2 = default;
			SkillComponent skillComponent = default;
			Unit unit = default;
			while (true)
			{
				CLIP_OnKeyTemplateInput cLIP_OnKeyTemplateInput2;
				int num3;
				switch (num)
				{
				case 2:
					cLIP_OnKeyTemplateInput2 = cLIP_OnKeyTemplateInput;
					num3 = TraceRt.WI((num2), (469802313));
					goto IL_0138;
				case 4:
					cLIP_OnKeyTemplateInput.bSetInputAbort = (byte)num2 != 0;
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_01e4;
				case 0:
					cLIP_OnKeyTemplateInput2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_OnKeyTemplateInput = cLIP_OnKeyTemplateInput2;
						num = 2;
						continue;
					}
					goto IL_0138;
				case 7:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 6:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 7;
					continue;
				case 3:
					if (clip.bSetInputAbort)
					{
						num = 0;
						continue;
					}
					goto IL_01e4;
				case 1:
					{
						List<EInputKey>.Enumerator enumerator = clip.inputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								IL_019a:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_015d;
										}
										num = 0;
										continue;
									}
									EInputKey current = enumerator.Current;
									((SkillComponent)(skillComponent)).RemoveAbortInput((EInputKey)((int)current));
									goto IL_019a;
									continue;
									end_IL_015d:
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
						goto IL_01e4;
					}
					IL_0138:
					num2 = num3;
					cLIP_OnKeyTemplateInput = cLIP_OnKeyTemplateInput2;
					num = 4;
					continue;
					IL_01e4:
					switch (0)
					{
					}
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckInput)));
					((AActionClipHandler<CLIP_OnKeyTemplateInput>)(this)).OnExit((CLIP_OnKeyTemplateInput)(clip));
					return;
				}
				break;
			}
			TraceRt.E0((365209822));
			goto IL_010f;
		}

		public override void OnRootDestroyed(CLIP_OnKeyTemplateInput clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0009;
			}
			goto IL_00e6;
			IL_00e6:
			num = 2;
			goto IL_0009;
			IL_0009:
			Unit unit = default;
			int num3 = default;
			CLIP_OnKeyTemplateInput cLIP_OnKeyTemplateInput2 = default;
			SkillComponent skillComponent = default;
			while (true)
			{
				CLIP_OnKeyTemplateInput cLIP_OnKeyTemplateInput;
				int num2;
				switch (num)
				{
				case 2:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 0;
					continue;
				case 7:
					if (clip.bSetInputAbort)
					{
						num = 9;
						continue;
					}
					goto IL_0221;
				case 0:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 7;
					continue;
				case 8:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 1;
						continue;
					}
					goto IL_0221;
				case 9:
					cLIP_OnKeyTemplateInput = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_OnKeyTemplateInput2 = cLIP_OnKeyTemplateInput;
						num = 6;
						continue;
					}
					goto IL_0175;
				case 4:
					cLIP_OnKeyTemplateInput2.bSetInputAbort = (byte)num3 != 0;
					if (unit != null)
					{
						num = 8;
						continue;
					}
					goto IL_0221;
				case 6:
					cLIP_OnKeyTemplateInput = cLIP_OnKeyTemplateInput2;
					num2 = TraceRt.WI((num3), (231788597));
					goto IL_0175;
				case 1:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_0221;
				case 3:
					{
						List<EInputKey>.Enumerator enumerator = clip.inputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01c1:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_019a;
										}
										num = 1;
										continue;
									}
									EInputKey current = enumerator.Current;
									((SkillComponent)(skillComponent)).RemoveAbortInput((EInputKey)((int)current));
									goto IL_01c1;
									continue;
									end_IL_019a:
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
						goto IL_0221;
					}
					IL_0221:
					switch (0)
					{
					}
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckInput)));
					((AActionClipHandler<CLIP_OnKeyTemplateInput>)(this)).OnRootDestroyed((CLIP_OnKeyTemplateInput)(clip));
					return;
					IL_0175:
					num3 = num2;
					cLIP_OnKeyTemplateInput2 = cLIP_OnKeyTemplateInput;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((457519727));
			goto IL_00e6;
		}
	}
}
