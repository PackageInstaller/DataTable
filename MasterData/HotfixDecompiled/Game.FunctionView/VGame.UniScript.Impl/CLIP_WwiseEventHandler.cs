namespace VGame.UniScript.Impl
{
	public class CLIP_WwiseEventHandler : AActionClipHandler<CLIP_WwiseEvent>
	{
		private Dictionary<CLIP_WwiseEvent, ulong> sndInstances = new Dictionary<CLIP_WwiseEvent, ulong>();

		private bool bRegister;

		public override void OnEnter(CLIP_WwiseEvent clip)
		{
			int num;
			if (clip != null)
			{
				num = 10;
				goto IL_000c;
			}
			goto IL_0054;
			IL_0054:
			num = 1;
			goto IL_000c;
			IL_000c:
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj2 = default;
			int num2 = default;
			GameObject gameObject = default;
			UnitView unitView2 = default;
			GameObjectComponent gameObjectComponent = default;
			Scene scene = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj4;
				switch (num)
				{
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PauseBattleView>)(new Action<Evt_PauseBattleView>(OnPause)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ResumeBattleView>)(new Action<Evt_ResumeBattleView>(OnResume)), (((byte)(0))) != 0);
					bRegister = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_012e;
				case 9:
					eventDispatcherComponent = (EventDispatcherComponent)obj2;
					if (eventDispatcherComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_012e;
				case 12:
					obj3 = null;
					goto IL_02a1;
				case 11:
					num2 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					gameObject = null;
					if (num2 != 0)
					{
						num = 7;
						continue;
					}
					goto IL_012e;
				case 2:
				{
					GameObjectComponent gameObjectComponent2 = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent2 == null)
					{
						gameObjectComponent = gameObjectComponent2;
						num = 13;
					}
					else
					{
						gameObjectComponent = gameObjectComponent2;
						num = 5;
					}
					continue;
				}
				case 7:
				{
					UnitView unitView = UnitViewRegistry.ViewOf((num2));
					if (unitView == null)
					{
						unitView2 = unitView;
						num = 8;
					}
					else
					{
						unitView2 = unitView;
						num = 2;
					}
					continue;
				}
				case 13:
					obj4 = null;
					goto IL_0277;
				case 8:
					obj4 = null;
					goto IL_0277;
				case 14:
				{
					int num3 = 0;
					string text = ((CLIP_WwiseEvent)(clip)).soundEvent;
					long num4 = 0;
					int num5 = 0;
					GameObject gameObject2 = gameObject;
					ulong num6 = BattleAudioManager.Play((SoundType)(num3), (string)(text), ((ulong)num4), (((byte)num5)) != 0, (null), (clip.fadeoutTime), (clip.fadeoutCurveId), (GameObject)(gameObject2), (string)(null));
					sndInstances[clip] = num6;
					CLIP_WwiseEventHandler.ApplyRealtimeParams((CLIP_WwiseEvent)(clip), (num6));
					break;
				}
				case 4:
				{
					Scene scene2 = BattleViewActor.Scene;
					if (scene2 == null)
					{
						scene = scene2;
						num = 12;
					}
					else
					{
						scene = scene2;
						num = 0;
					}
					continue;
				}
				default:
					if (((CLIP_WwiseEvent)(clip)).soundEvent != null)
					{
						num = 11;
						continue;
					}
					break;
				case 5:
					obj4 = ((GameObjectComponent)(gameObjectComponent)).GameObject;
					goto IL_0277;
				case 0:
					obj3 = ((Entity)(scene)).RootDispatcher();
					goto IL_02a1;
				case 6:
					gameObject = (GameObject)obj;
					if (!bRegister)
					{
						num = 4;
						continue;
					}
					goto IL_012e;
				case 1:
					{
						TraceRt.ViewEnter((250350573));
						((AActionClipHandler<CLIP_WwiseEvent>)(this)).OnEnter((CLIP_WwiseEvent)(clip));
						TraceRt.ViewExit();
						return;
					}
					IL_012e:
					num = 14;
					continue;
					IL_0277:
					obj = obj4;
					num = 6;
					continue;
					IL_02a1:
					obj2 = obj3;
					num = 9;
					continue;
				}
				break;
			}
			goto IL_0054;
		}

		public override void OnReverseEnter(CLIP_WwiseEvent clip)
		{
		}

		public override void OnUpdate(CLIP_WwiseEvent clip, FP time)
		{
		}

		private static void ApplyRealtimeParams(CLIP_WwiseEvent clip, ulong instanceId)
		{
			if (instanceId != 0L)
			{
				switch (0)
				{
				}
				((VGameAudioManager)(VGameAudioManager.Instance)).SetVolumeDb((instanceId), (clip.volumeDb));
				((VGameAudioManager)(VGameAudioManager.Instance)).SetPan((instanceId), (clip.pan));
			}
		}

		public override void OnExit(CLIP_WwiseEvent clip)
		{
			int num;
			if (clip != null)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			ulong value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (sndInstances.TryGetValue(clip, out value))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((value), (((byte)(1))) != 0);
					sndInstances.Remove(clip);
					break;
				default:
					if (clip.needStopWhenClipEnd)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					TraceRt.ViewEnter((133290417));
					((AActionClipHandler<CLIP_WwiseEvent>)(this)).OnExit((CLIP_WwiseEvent)(clip));
					TraceRt.ViewExit();
					return;
				}
				break;
			}
			goto IL_0032;
		}

		public override void OnRootDisabled(CLIP_WwiseEvent clip)
		{
			int num;
			if (clip != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0051;
			IL_0051:
			num = 2;
			goto IL_0008;
			IL_0008:
			ulong value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (clip.needStopWhenTimelineEnd)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					if (sndInstances.TryGetValue(clip, out value))
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((value), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					sndInstances.Remove(clip);
					break;
				case 2:
					TraceRt.ViewEnter((526810366));
					((AActionClipHandler<CLIP_WwiseEvent>)(this)).OnRootDisabled((CLIP_WwiseEvent)(clip));
					TraceRt.ViewExit();
					return;
				}
				break;
			}
			goto IL_0051;
		}

		public override void OnRootDestroyed(CLIP_WwiseEvent clip)
		{
			int num;
			if (clip != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0067;
			IL_0067:
			num = 4;
			goto IL_0008;
			IL_0008:
			ulong value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (sndInstances.TryGetValue(clip, out value))
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					if (clip.needStopWhenTimelineEnd)
					{
						num = 1;
						continue;
					}
					goto IL_002c;
				case 2:
					sndInstances.Remove(clip);
					break;
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((value), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_002c;
				case 4:
					{
						TraceRt.ViewEnter((383587308));
						((AActionClipHandler<CLIP_WwiseEvent>)(this)).OnRootDestroyed((CLIP_WwiseEvent)(clip));
						TraceRt.ViewExit();
						return;
					}
					IL_002c:
					num = 2;
					continue;
				}
				break;
			}
			goto IL_0067;
		}

		private void OnPause(Evt_PauseBattleView args)
		{
			switch (0)
			{
			default:
			{
				Dictionary<CLIP_WwiseEvent, ulong>.ValueCollection.Enumerator enumerator = sndInstances.Values.GetEnumerator();
				try
				{
					ulong current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current != 0L)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								((VGameAudioManager)(VGameAudioManager.Instance)).PauseByInstanceID((current), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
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

		private void OnResume(Evt_ResumeBattleView args)
		{
			switch (0)
			{
			default:
			{
				Dictionary<CLIP_WwiseEvent, ulong>.ValueCollection.Enumerator enumerator = sndInstances.Values.GetEnumerator();
				try
				{
					ulong current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								((VGameAudioManager)(VGameAudioManager.Instance)).ResumeByInstanceID((current), (((byte)(1))) != 0);
								break;
							default:
								current = enumerator.Current;
								if (current != 0L)
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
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
	}
}
