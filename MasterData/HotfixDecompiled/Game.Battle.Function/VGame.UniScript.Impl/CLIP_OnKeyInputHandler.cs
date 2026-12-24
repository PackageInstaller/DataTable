namespace VGame.UniScript.Impl
{
	public class CLIP_OnKeyInputHandler : EventClipHandler<CLIP_OnKeyInput>
	{
		public override void OnEnter(CLIP_OnKeyInput clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_0059;
			IL_0059:
			num = 0;
			goto IL_000c;
			IL_000c:
			CLIP_OnKeyInput cLIP_OnKeyInput2 = default;
			int num3 = default;
			Unit unit = default;
			SkillComponent skillComponent = default;
			while (true)
			{
				CLIP_OnKeyInput cLIP_OnKeyInput;
				int num2;
				switch (num)
				{
				case 2:
					cLIP_OnKeyInput = cLIP_OnKeyInput2;
					num2 = TraceRt.WI((num3), (319389993));
					goto IL_0163;
				case 0:
					((AActionClipHandler<CLIP_OnKeyInput>)(this)).OnEnter((CLIP_OnKeyInput)(clip));
					if (((Timeline)((ActionClip)(clip)).root).Fail)
					{
						return;
					}
					num = 1;
					continue;
				case 6:
					cLIP_OnKeyInput = clip;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_OnKeyInput2 = cLIP_OnKeyInput;
						num = 2;
						continue;
					}
					goto IL_0163;
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 5;
					continue;
				case 4:
					cLIP_OnKeyInput2.bSetInputAbort = (byte)num3 != 0;
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_0214;
				case 5:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 6;
						continue;
					}
					return;
				case 3:
					{
						List<TKeyInput>.Enumerator enumerator = clip.InputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01a6:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0188;
										}
										num = 0;
										continue;
									}
									((SkillComponent)(skillComponent)).AddAbortInput((EInputKey)((int)enumerator.Current.key));
									goto IL_01a6;
									continue;
									end_IL_0188:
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
						goto IL_0214;
					}
					IL_0214:
					switch (0)
					{
					}
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckInput)), (((byte)(0))) != 0);
					return;
					IL_0163:
					num3 = num2;
					cLIP_OnKeyInput2 = cLIP_OnKeyInput;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((39217314));
			goto IL_0059;
		}

		public override void OnExit(CLIP_OnKeyInput clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_008a;
			IL_008a:
			num = 0;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			CLIP_OnKeyInput cLIP_OnKeyInput2 = default;
			Unit unit = default;
			SkillComponent skillComponent = default;
			while (true)
			{
				CLIP_OnKeyInput cLIP_OnKeyInput;
				int num2;
				switch (num)
				{
				case 4:
					if (clip.bSetInputAbort)
					{
						num = 3;
						continue;
					}
					goto IL_01ec;
				case 3:
					cLIP_OnKeyInput = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_OnKeyInput2 = cLIP_OnKeyInput;
						num = 6;
						continue;
					}
					goto IL_013b;
				case 0:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 7;
					continue;
				case 2:
					cLIP_OnKeyInput2.bSetInputAbort = (byte)num3 != 0;
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_01ec;
				case 7:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 4;
					continue;
				case 6:
					cLIP_OnKeyInput = cLIP_OnKeyInput2;
					num2 = TraceRt.WI((num3), (239215672));
					goto IL_013b;
				case 1:
					{
						List<TKeyInput>.Enumerator enumerator = clip.InputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								IL_017c:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0160;
										}
										num = 0;
										continue;
									}
									((SkillComponent)(skillComponent)).RemoveAbortInput((EInputKey)((int)enumerator.Current.key));
									goto IL_017c;
									continue;
									end_IL_0160:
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
						goto IL_01ec;
					}
					IL_01ec:
					switch (0)
					{
					}
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckInput)));
					((AActionClipHandler<CLIP_OnKeyInput>)(this)).OnExit((CLIP_OnKeyInput)(clip));
					return;
					IL_013b:
					num3 = num2;
					cLIP_OnKeyInput2 = cLIP_OnKeyInput;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((391334786));
			goto IL_008a;
		}

		public override void OnRootDestroyed(CLIP_OnKeyInput clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_014e;
			IL_014e:
			num = 2;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			CLIP_OnKeyInput cLIP_OnKeyInput3 = default;
			object obj = default;
			int num3 = default;
			CLIP_OnKeyInput cLIP_OnKeyInput2 = default;
			SkillComponent skillComponent = default;
			while (true)
			{
				CLIP_OnKeyInput cLIP_OnKeyInput4;
				object obj2;
				CLIP_OnKeyInput cLIP_OnKeyInput;
				int num2;
				switch (num)
				{
				case 0:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 3;
						continue;
					}
					goto IL_02ae;
				case 7:
					cLIP_OnKeyInput4 = cLIP_OnKeyInput3;
					obj2 = obj;
					TraceRt.WO((obj2), (512885365));
					goto IL_01dd;
				case 8:
					cLIP_OnKeyInput = clip;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_OnKeyInput2 = cLIP_OnKeyInput;
						num = 11;
						continue;
					}
					goto IL_01fd;
				case 4:
					cLIP_OnKeyInput2.bSetInputAbort = (byte)num3 != 0;
					if (unit != null)
					{
						num = 0;
						continue;
					}
					goto IL_02ae;
				case 6:
					cLIP_OnKeyInput4 = clip;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						cLIP_OnKeyInput3 = cLIP_OnKeyInput4;
						num = 7;
						continue;
					}
					goto IL_01dd;
				case 11:
					cLIP_OnKeyInput = cLIP_OnKeyInput2;
					num2 = TraceRt.WI((num3), (0x1BF3DBDB ^ 224563331));
					goto IL_01fd;
				case 1:
					cLIP_OnKeyInput3.OnTriggerEvent = (Action<EventClip>)obj;
					if (clip.bSetInputAbort)
					{
						num = 8;
						continue;
					}
					goto IL_02ae;
				case 5:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 6;
					continue;
				case 2:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 5;
					continue;
				case 3:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 10;
						continue;
					}
					goto IL_02ae;
				case 10:
					{
						List<TKeyInput>.Enumerator enumerator = clip.InputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0247:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0222;
									}
									((SkillComponent)(skillComponent)).RemoveAbortInput((EInputKey)((int)enumerator.Current.key));
									goto IL_0247;
									continue;
									end_IL_0222:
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
						goto IL_02ae;
					}
					IL_02ae:
					switch (0)
					{
					}
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckInput)));
					((AActionClipHandler<CLIP_OnKeyInput>)(this)).OnRootDestroyed((CLIP_OnKeyInput)(clip));
					return;
					IL_01fd:
					num3 = num2;
					cLIP_OnKeyInput2 = cLIP_OnKeyInput;
					num = 4;
					continue;
					IL_01dd:
					obj = obj2;
					cLIP_OnKeyInput3 = cLIP_OnKeyInput4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-459515108), (979201351))));
			goto IL_014e;
		}
	}
}
