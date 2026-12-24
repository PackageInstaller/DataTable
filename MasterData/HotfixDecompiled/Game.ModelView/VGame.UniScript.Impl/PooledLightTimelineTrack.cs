namespace VGame.UniScript.Impl
{
	public abstract class PooledLightTimelineTrack : LightTimelineTrack
	{
		[NonSerialized]
		private EntityRef<LightGOCollectorComponent> _pendingCollector;

		[NonSerialized]
		private KeyableActionClip _pendingClip;

		protected abstract GameObject CreateLightGo(GameObject actorGo);

		protected abstract void ReleaseLightGo();

		protected LightGOCollectorComponent GetLightCollector()
		{
			int num = 4;
			IViewMirrorSource viewMirrorSource = default;
			object obj2 = default;
			IActor actor2 = default;
			UnitView unitView = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					return null;
				case 5:
					viewMirrorSource = obj2 as IViewMirrorSource;
					if (viewMirrorSource != null)
					{
						num = 0;
						break;
					}
					return null;
				case 3:
					obj = ((IActor)(actor2)).Agent;
					goto IL_00a1;
				case 0:
				{
					UnitView unitView2 = UnitViewRegistry.ViewOf((((IViewMirrorSource)(viewMirrorSource)).ViewId));
					if (unitView2 == null)
					{
						unitView = unitView2;
						num = 1;
					}
					else
					{
						unitView = unitView2;
						num = 6;
					}
					break;
				}
				default:
				{
					IActor actor = ((TimelineTrack)(this)).actor;
					if (actor == null)
					{
						actor2 = actor;
						num = 2;
					}
					else
					{
						actor2 = actor;
						num = 3;
					}
					break;
				}
				case 2:
					obj = null;
					goto IL_00a1;
				case 6:
					{
						return ((Entity)(unitView)).GetComponent<LightGOCollectorComponent>();
					}
					IL_00a1:
					obj2 = obj;
					num = 5;
					break;
				}
			}
		}

		protected override bool OnInitialize()
		{
			int num = 6;
			LightGOCollectorComponent lightGOCollectorComponent = default;
			IActor actor = default;
			GameObject gameObject = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					Log.Warning((string)(ZString.Format((string)("[{0}] Actor's GameObject is null, cannot create light"), (string)(GetType().Name))));
					goto IL_00d7;
				case 7:
					obj2 = null;
					goto IL_0165;
				case 1:
					_pendingCollector = (EntityRef<LightGOCollectorComponent>)(LightGOCollectorComponent)(lightGOCollectorComponent);
					((LightGOCollectorComponent)(lightGOCollectorComponent)).WaitForModel((Action)(new Action(OnModelReady)));
					goto IL_00d7;
				case 9:
					obj2 = ((IActor)(actor)).GameObject();
					goto IL_0165;
				case 3:
					((PooledLightTimelineTrack)(this)).CreateLightGo((GameObject)(gameObject));
					goto IL_00d7;
				case 0:
					gameObject = (GameObject)obj;
					num = ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null) ? 3 : 4);
					continue;
				case 4:
					if (Threader.applicationIsPlaying)
					{
						num = 2;
						continue;
					}
					goto IL_0142;
				case 2:
					lightGOCollectorComponent = ((PooledLightTimelineTrack)(this)).GetLightCollector();
					if (lightGOCollectorComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_0142;
				case 8:
					{
						return ((TimelineTrack)(this)).OnInitialize();
					}
					IL_0165:
					obj = obj2;
					num = 0;
					continue;
					IL_0142:
					num = 5;
					continue;
					IL_00d7:
					num = 8;
					continue;
				}
				((PooledLightTimelineTrack)(this)).CancelPendingLight();
				IActor actor2 = ((TimelineTrack)(this)).actor;
				if (actor2 == null)
				{
					actor = actor2;
					num = 7;
				}
				else
				{
					actor = actor2;
					num = 9;
				}
			}
		}

		public void MarkPendingClip(KeyableActionClip clip)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_pendingClip = clip;
					return;
				}
				if ((LightGOCollectorComponent)(_pendingCollector) != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void ClearPendingClip(KeyableActionClip clip)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_pendingClip = null;
					return;
				}
				if (_pendingClip == clip)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnModelReady()
		{
			int num = 9;
			VGame.ModelView.UniScript.Timeline.AnimationDataCollection animationDataCollection2 = default;
			LightGOCollectorComponent lightGOCollectorComponent = default;
			Game.Base.UniScript.TL.IDirector director = default;
			GameObject gameObject2 = default;
			GameObject gameObject = default;
			KeyableActionClip pendingClip = default;
			FP fP2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(animationDataCollection2)).SetSnapshot();
					goto case 8;
				case 0:
					if (lightGOCollectorComponent == ((PooledLightTimelineTrack)(this)).GetLightCollector() && director != null)
					{
						num = 3;
						break;
					}
					return;
				case 2:
				{
					FP fP4 = ((Game.Base.UniScript.TL.IDirector)(director)).viewLogicTime;
					TraceRt.ViewEnter((174693760));
					FP fP5 = ((TimelineTrack)(this)).endTime;
					TraceRt.ViewExit();
					if ((fP4) >= (fP5))
					{
						return;
					}
					num = 4;
					break;
				}
				case 4:
					gameObject2 = ((IActor)(((TimelineTrack)(this)).actor)).GameObject();
					if ((UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 5:
					gameObject = ((PooledLightTimelineTrack)(this)).CreateLightGo((GameObject)(gameObject2));
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) && pendingClip != null)
					{
						num = 1;
						break;
					}
					return;
				default:
					lightGOCollectorComponent = (LightGOCollectorComponent)(_pendingCollector);
					pendingClip = _pendingClip;
					((PooledLightTimelineTrack)(this)).CancelPendingLight();
					director = ((TimelineTrack)(this)).root;
					if (lightGOCollectorComponent != null)
					{
						num = 0;
						break;
					}
					return;
				case 3:
					if (!((Game.Base.UniScript.TL.IDirector)(director)).isViewActive)
					{
						return;
					}
					num = 2;
					break;
				case 8:
					num = 6;
					break;
				case 1:
				{
					fP2 = (((Game.Base.UniScript.TL.IDirector)(director)).viewLogicTime) - (((Game.Base.UniScript.TL.ActionClip)(pendingClip)).startTime);
					VGame.ModelView.UniScript.Timeline.AnimationDataCollection animationDataCollection = ((KeyableActionClip)(pendingClip)).animationData;
					if (animationDataCollection == null)
					{
						animationDataCollection2 = animationDataCollection;
						num = 8;
					}
					else
					{
						animationDataCollection2 = animationDataCollection;
						num = 7;
					}
					break;
				}
				case 6:
				{
					KeyableActionClip keyableActionClip = pendingClip;
					FP fP = fP2;
					FP fP3 = fP2;
					TraceRt.ViewEnter((371725005));
					((Game.Base.UniScript.TL.ActionClip)(keyableActionClip)).OnUpdate((fP), (fP3));
					TraceRt.ViewExit();
					((GameObject)(gameObject)).SetActive((((byte)(1))) != 0);
					return;
				}
				}
			}
		}

		private void CancelPendingLight()
		{
			LightGOCollectorComponent lightGOCollectorComponent = default;
						goto __obf_state_832_default;
			__obf_state_832_default:
				lightGOCollectorComponent = (LightGOCollectorComponent)(_pendingCollector);
				if (lightGOCollectorComponent != null)
				{
					goto __obf_state_832_0;
				}
				goto IL_0022;
			__obf_state_832_0:
				((LightGOCollectorComponent)(lightGOCollectorComponent)).CancelWaitForModel((Action)(new Action(OnModelReady)));
				goto IL_0022;
			__obf_state_832_1:
				{
					_pendingCollector = default;
					_pendingClip = null;
					return;
				}
			IL_0022:
				goto __obf_state_832_1;


		}

		protected override void OnExit()
		{
			((PooledLightTimelineTrack)(this)).CancelPendingLight();
			((PooledLightTimelineTrack)(this)).ReleaseLightGo();
			TraceRt.ViewEnter((271557755));
			((Game.Base.UniScript.TL.ActionTrack)(this)).OnExit();
			TraceRt.ViewExit();
		}

		protected override void OnRootDestroyed()
		{
			((PooledLightTimelineTrack)(this)).CancelPendingLight();
			((PooledLightTimelineTrack)(this)).ReleaseLightGo();
			TraceRt.ViewEnter((470075412));
			((Game.Base.UniScript.TL.ActionTrack)(this)).OnRootDestroyed();
			TraceRt.ViewExit();
		}
	}
}
