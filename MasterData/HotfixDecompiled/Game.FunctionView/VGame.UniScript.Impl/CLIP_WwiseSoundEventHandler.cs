namespace VGame.UniScript.Impl
{
	public class CLIP_WwiseSoundEventHandler : AActionClipHandler<CLIP_WwiseSoundEvent>
	{
		private Dictionary<CLIP_WwiseSoundEvent, HashSet<ulong>> sndInstances = new Dictionary<CLIP_WwiseSoundEvent, HashSet<ulong>>();

		private bool bRegister;

		public override void OnEnter(CLIP_WwiseSoundEvent clip)
		{
			if (clip == null)
			{
				return;
			}
			int num = 0;
			int num3 = default;
			int num6 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num5 = default;
			Scene scene2 = default;
			GameObject gameObject = default;
			object obj4 = default;
			UnitView unitView = default;
			GameObjectComponent gameObjectComponent = default;
			int num2 = default;
			while (true)
			{
				int num4;
				object obj2;
				object obj;
				switch (num)
				{
				case 7:
					num3 = num6;
					if (num3 >= 0)
					{
						num = 6;
						break;
					}
					goto IL_0160;
				case 9:
					eventDispatcherComponent = (EventDispatcherComponent)obj3;
					if (eventDispatcherComponent != null)
					{
						num = 16;
						break;
					}
					goto IL_00ac;
				case 8:
					num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((num5));
					goto IL_02bb;
				default:
					if (clip.soundId != 0)
					{
						num = 10;
						break;
					}
					return;
				case 12:
					obj2 = null;
					goto IL_030f;
				case 4:
				{
					Scene scene3 = BattleViewActor.Scene;
					if (scene3 == null)
					{
						scene2 = scene3;
						num = 12;
					}
					else
					{
						scene2 = scene3;
						num = 11;
					}
					break;
				}
				case 1:
					gameObject = (GameObject)obj4;
					if (!bRegister)
					{
						num = 4;
						break;
					}
					goto IL_00ac;
				case 10:
					num5 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					if (num5 == 0)
					{
						return;
					}
					num = 3;
					break;
				case 11:
					obj2 = ((Entity)(scene2)).RootDispatcher();
					goto IL_030f;
				case 17:
				{
					GameObjectComponent gameObjectComponent2 = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent2 == null)
					{
						gameObjectComponent = gameObjectComponent2;
						num = 14;
					}
					else
					{
						gameObjectComponent = gameObjectComponent2;
						num = 5;
					}
					break;
				}
				case 16:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PauseBattleView>)(new Action<Evt_PauseBattleView>(OnPause)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ResumeBattleView>)(new Action<Evt_ResumeBattleView>(OnResume)), (((byte)(0))) != 0);
					bRegister = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_00ac;
				case 3:
					unitView = UnitViewRegistry.ViewOf((num5));
					num = ((unitView == null) ? 2 : 13);
					break;
				case 13:
					num2 = ((UnitView)(unitView)).ConfigId;
					goto IL_0160;
				case 2:
				{
					num2 = 0;
					Scene scene = BattleViewActor.Scene;
					TraceRt.ViewEnter((41808374));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						num4 = -1;
						goto IL_02bb;
					}
					num = 8;
					break;
				}
				case 6:
					num2 = result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num3)).ConfigId;
					goto IL_0160;
				case 5:
					obj = ((GameObjectComponent)(gameObjectComponent)).GameObject;
					goto IL_02e5;
				case 14:
					obj = null;
					goto IL_02e5;
				case 15:
					{
						HashSet<ulong> hashSet = new HashSet<ulong>();
						((VGameAudioManager)(VGameAudioManager.Instance)).PlayVTypeSound((clip.soundId), (num2), (HashSet<ulong>)(hashSet), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(gameObject));
						sndInstances[clip] = hashSet;
						CLIP_WwiseSoundEventHandler.ApplyRealtimeParams((CLIP_WwiseSoundEvent)(clip), (HashSet<ulong>)(hashSet));
						TraceRt.ViewEnter((512587343));
						((AActionClipHandler<CLIP_WwiseSoundEvent>)(this)).OnEnter((CLIP_WwiseSoundEvent)(clip));
						TraceRt.ViewExit();
						return;
					}
					IL_030f:
					obj3 = obj2;
					num = 9;
					break;
					IL_02e5:
					obj4 = obj;
					num = 1;
					break;
					IL_02bb:
					num6 = num4;
					num = 7;
					break;
					IL_0160:
					if (unitView == null)
					{
						obj = null;
						goto IL_02e5;
					}
					num = 17;
					break;
					IL_00ac:
					num = 15;
					break;
				}
			}
		}

		public override void OnReverseEnter(CLIP_WwiseSoundEvent clip)
		{
		}

		public override void OnUpdate(CLIP_WwiseSoundEvent clip, FP time)
		{
		}

		private unsafe static void ApplyRealtimeParams(CLIP_WwiseSoundEvent clip, HashSet<ulong> list)
		{
			if (list == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				HashSet<ulong>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					ulong num2 = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								((VGameAudioManager)(VGameAudioManager.Instance)).SetVolumeDb((num2), (clip.volumeDb));
								((VGameAudioManager)(VGameAudioManager.Instance)).SetPan((num2), (clip.pan));
								break;
							default:
								num2 = ((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->Current;
								if (num2 != 0L)
								{
									num = 0;
									continue;
								}
								break;
							case 1:
								if (((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							}
							break;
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
		}

		public override void OnExit(CLIP_WwiseSoundEvent clip)
		{
			int num;
			if (clip != null)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 1;
			goto IL_0008;
			IL_0008:
			HashSet<ulong> value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (sndInstances.TryGetValue(clip, out value))
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					CLIP_WwiseSoundEventHandler.StopAll((HashSet<ulong>)(value));
					sndInstances.Remove(clip);
					break;
				default:
					if (clip.needStopWhenClipEnd)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					TraceRt.ViewEnter((277790443));
					((AActionClipHandler<CLIP_WwiseSoundEvent>)(this)).OnExit((CLIP_WwiseSoundEvent)(clip));
					TraceRt.ViewExit();
					return;
				}
				break;
			}
			goto IL_0028;
		}

		public override void OnRootDisabled(CLIP_WwiseSoundEvent clip)
		{
			int num;
			if (clip != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			HashSet<ulong> value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (sndInstances.TryGetValue(clip, out value))
					{
						num = 3;
						continue;
					}
					break;
				default:
					if (clip.needStopWhenTimelineEnd)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					CLIP_WwiseSoundEventHandler.StopAll((HashSet<ulong>)(value));
					sndInstances.Remove(clip);
					break;
				case 0:
					TraceRt.ViewEnter((131820796));
					((AActionClipHandler<CLIP_WwiseSoundEvent>)(this)).OnRootDisabled((CLIP_WwiseSoundEvent)(clip));
					TraceRt.ViewExit();
					return;
				}
				break;
			}
			goto IL_0020;
		}

		public override void OnRootDestroyed(CLIP_WwiseSoundEvent clip)
		{
			if (clip == null)
			{
				return;
			}
			int num = 0;
			HashSet<ulong> value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (sndInstances.TryGetValue(clip, out value))
					{
						break;
					}
					return;
				case 1:
					CLIP_WwiseSoundEventHandler.StopAll((HashSet<ulong>)(value));
					sndInstances.Remove(clip);
					return;
				}
				num = 1;
			}
		}

		private unsafe static void StopAll(HashSet<ulong> list)
		{
			if (list == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				HashSet<ulong>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					ulong num2 = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((num2), (((byte)(1))) != 0);
								break;
							case 1:
								if (((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							default:
								num2 = ((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->Current;
								if (num2 != 0L)
								{
									num = 0;
									continue;
								}
								break;
							}
							break;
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
		}

		private unsafe void OnPause(Evt_PauseBattleView args)
		{
			switch (0)
			{
			default:
			{
				Dictionary<CLIP_WwiseSoundEvent, HashSet<ulong>>.ValueCollection.Enumerator enumerator = sndInstances.Values.GetEnumerator();
				try
				{
					HashSet<ulong> current = default;
					ulong num2 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current != null)
								{
									goto IL_0048;
								}
								break;
							case 0:
							{
								HashSet<ulong>.Enumerator enumerator2 = current.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00dc:
										num = 2;
										while (true)
										{
											switch (num)
											{
											default:
												num2 = ((HashSet<ulong>.Enumerator*)((nint)(&enumerator2)))->Current;
												if (num2 != 0L)
												{
													num = 0;
													continue;
												}
												break;
											case 0:
												((VGameAudioManager)(VGameAudioManager.Instance)).PauseByInstanceID((num2), (((byte)(1))) != 0);
												break;
											case 2:
												if (((HashSet<ulong>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
												{
													num = 1;
													continue;
												}
												goto end_IL_007f;
											}
											goto IL_00dc;
											continue;
											end_IL_007f:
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								break;
							}
							}
							break;
							IL_0048:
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
		}

		private unsafe void OnResume(Evt_ResumeBattleView args)
		{
			switch (0)
			{
			default:
			{
				Dictionary<CLIP_WwiseSoundEvent, HashSet<ulong>>.ValueCollection.Enumerator enumerator = sndInstances.Values.GetEnumerator();
				try
				{
					HashSet<ulong> current = default;
					ulong num2 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current != null)
								{
									goto IL_0061;
								}
								break;
							case 0:
							{
								HashSet<ulong>.Enumerator enumerator2 = current.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00ca:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (!((HashSet<ulong>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
												{
													goto end_IL_007f;
												}
												num = 1;
												continue;
											default:
												num2 = ((HashSet<ulong>.Enumerator*)((nint)(&enumerator2)))->Current;
												if (num2 != 0L)
												{
													num = 2;
													continue;
												}
												break;
											case 2:
												((VGameAudioManager)(VGameAudioManager.Instance)).ResumeByInstanceID((num2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
												break;
											}
											goto IL_00ca;
											continue;
											end_IL_007f:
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								break;
							}
							}
							break;
							IL_0061:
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
		}
	}
}
