namespace VGame.ModelView
{
	public class WwiseAudioPrefab : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass24_0
		{
			public WwiseAudioPrefab <>4__this;

			public int session;

			public ulong instanceId;

			internal void <PlayOnce>b__0()
			{
				((WwiseAudioPrefab)(<>4__this)).OnAudioComplete((session), (instanceId));
			}
		}

		[CompilerGenerated]
		private sealed class <LoopAudioCoroutine>d__26 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public WwiseAudioPrefab <>4__this;

			public int session;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <LoopAudioCoroutine>d__26(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 10;
				WwiseAudioPrefab wwiseAudioPrefab = default;
				while (true)
				{
					switch (num)
					{
					case 7:
						<>1__state = -1;
						goto IL_0069;
					case 5:
						num = (((WwiseAudioPrefab)(wwiseAudioPrefab)).PlayOnce() ? 2 : 0);
						break;
					case 6:
						<>1__state = -1;
						num = ((wwiseAudioPrefab.setting.loopDelayMs <= 0) ? 11 : 1);
						break;
					case 2:
						wwiseAudioPrefab.currentLoopCount += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0059;
					case 9:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					default:
					{
						int num2 = <>1__state;
						wwiseAudioPrefab = <>4__this;
						num = num2 switch
						{
							0 => 6, 
							2 => 7, 
							1 => 13, 
							_ => 9, 
						};
						break;
					}
					case 4:
						wwiseAudioPrefab.loopCoroutine = null;
						if (session == wwiseAudioPrefab.playSession)
						{
							num = 8;
							break;
						}
						goto IL_0049;
					case 11:
						<>2__current = null;
						<>1__state = 2;
						return (byte)(1) != 0;
					case 8:
						if (!wwiseAudioPrefab.isPlaying)
						{
							goto IL_0049;
						}
						num = 5;
						break;
					case 13:
						<>1__state = -1;
						goto IL_0069;
					case 0:
						wwiseAudioPrefab.isPlaying = (byte)(0) != 0;
						goto IL_0059;
					case 12:
						return (byte)(0) != 0;
					case 1:
						<>2__current = new WaitForSeconds(ExprUtility.Divide((wwiseAudioPrefab.setting.loopDelayMs), (474423589)));
						<>1__state = 1;
						return (byte)(1) != 0;
					case 3:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_0069:
						num = 4;
						break;
						IL_0049:
						num = 12;
						break;
						IL_0059:
						num = 3;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		public AudioSetting setting = new AudioSetting();

		private const SoundType PLAY_SOUND_TYPE = SoundType.SFX;

		private ulong gameObjectID;

		private bool isPlaying;

		private Coroutine loopCoroutine;

		private List<ulong> playingInstances = new List<ulong>();

		private int currentLoopCount;

		private int playSession;

		private Camera mainCamera;

		private BoxCollider clickCollider;

		private bool isLoadingShowing;

		private const float OCCLUSION_TOLERANCE = 0.01f;

		private static readonly RaycastHit[] s_occlusionHits = new RaycastHit[16];

		public bool IsPlaying => isPlaying;

		public string LoopProgress
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return $"无限循环 (当前: {currentLoopCount})";
					case 3:
						num = ((setting.loopCount != 0) ? 1 : 0);
						continue;
					case 1:
						return $"{currentLoopCount}/{setting.loopCount}";
					}
					if (!setting.loopEnabled)
					{
						return "N/A";
					}
					num = 3;
				}
			}
		}

		public string EventStatus
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((string.IsNullOrEmpty(((VGameAudioManager)(VGameAudioManager.Instance)).getSoundEventBank((string)(setting.soundEvent))) ? 1 : 0) != 0)
						{
							return "❌ 无效";
						}
						return "✅ 有效";
					}
					if (!string.IsNullOrEmpty(setting.soundEvent))
					{
						num = 0;
						continue;
					}
					return "⚠\ufe0f 未设置事件";
				}
			}
		}

		private void Awake()
		{
			gameObjectID = (ulong)((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).GetInstanceID();
			((WwiseAudioPrefab)(this)).RefreshClickCollider();
			mainCamera = Camera.main;
		}

		private void OnEnable()
		{
			((WwiseAudioPrefab)(this)).RegisterLoadingEvents();
			((WwiseAudioPrefab)(this)).RefreshLoadingShowingState();
			((WwiseAudioPrefab)(this)).CheckCurrentScene();
		}

		private void OnDisable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((WwiseAudioPrefab)(this)).StopAudio();
					return;
				}
				((WwiseAudioPrefab)(this)).UnRegisterLoadingEvents();
				if (setting.stopOnSceneLeave)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void RegisterLoadingEvents()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj2 = default;
			ET.Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_0068;
				case 4:
					eventDispatcherComponent = (EventDispatcherComponent)obj2;
					if (eventDispatcherComponent == null)
					{
						return;
					}
					num = 1;
					continue;
				case 3:
					obj = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_0068;
				case 1:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_LoadingPanelShow>)(new Action<Evt_LoadingPanelShow>(OnLoadingPanelShow)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_LoadingPanelHide>)(new Action<Evt_LoadingPanelHide>(OnLoadingPanelHide)), (((byte)(0))) != 0);
						return;
					}
					IL_0068:
					obj2 = obj;
					num = 4;
					continue;
				}
				ET.Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 0;
				}
				else
				{
					scene = clientScene;
					num = 3;
				}
			}
		}

		private void UnRegisterLoadingEvents()
		{
			int num = 0;
			ET.Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_0068;
				case 4:
					obj2 = null;
					goto IL_0068;
				case 1:
					eventDispatcherComponent = (EventDispatcherComponent)obj;
					if (eventDispatcherComponent == null)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_LoadingPanelShow>)(new Action<Evt_LoadingPanelShow>(OnLoadingPanelShow)));
						((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_LoadingPanelHide>)(new Action<Evt_LoadingPanelHide>(OnLoadingPanelHide)));
						return;
					}
					IL_0068:
					obj = obj2;
					num = 1;
					continue;
				}
				ET.Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 4;
				}
				else
				{
					scene = clientScene;
					num = 2;
				}
			}
		}

		private void RefreshLoadingShowingState()
		{
			int num = 1;
			UILoadingComponent uILoadingComponent = default;
			object obj2 = default;
			WwiseAudioPrefab wwiseAudioPrefab3 = default;
			YIUIComponent yIUIComponent = default;
			WwiseAudioPrefab wwiseAudioPrefab = default;
			int num2 = default;
			while (true)
			{
				object obj;
				WwiseAudioPrefab wwiseAudioPrefab2;
				int num3;
				switch (num)
				{
				case 3:
					uILoadingComponent = (UILoadingComponent)obj2;
					if (uILoadingComponent != null)
					{
						wwiseAudioPrefab3 = this;
						num = 6;
					}
					else
					{
						wwiseAudioPrefab3 = this;
						num = 5;
					}
					break;
				case 0:
					obj = ((Entity)(yIUIComponent)).GetComponent<UILoadingComponent>();
					goto IL_0086;
				default:
				{
					YIUIComponent instance = YIUIComponent.Instance;
					if (instance == null)
					{
						yIUIComponent = instance;
						num = 2;
					}
					else
					{
						yIUIComponent = instance;
						num = 0;
					}
					break;
				}
				case 2:
					obj = null;
					goto IL_0086;
				case 5:
					wwiseAudioPrefab2 = wwiseAudioPrefab3;
					num3 = 0;
					goto IL_00ac;
				case 6:
					wwiseAudioPrefab2 = wwiseAudioPrefab3;
					num3 = (((UILoadingComponent)(uILoadingComponent)).IsLoadingShowing() ? 1 : 0);
					goto IL_00ac;
				case 4:
					{
						wwiseAudioPrefab.isLoadingShowing = (byte)num2 != 0;
						return;
					}
					IL_00ac:
					num2 = num3;
					wwiseAudioPrefab = wwiseAudioPrefab2;
					num = 4;
					break;
					IL_0086:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		private void OnLoadingPanelShow(Evt_LoadingPanelShow evt)
		{
			isLoadingShowing = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((WwiseAudioPrefab)(this)).PauseAudioForLoading();
		}

		private void OnLoadingPanelHide(Evt_LoadingPanelHide evt)
		{
			isLoadingShowing = (byte)(0) != 0;
			((WwiseAudioPrefab)(this)).ResumeAudioForLoading();
		}

		private void PauseAudioForLoading()
		{
			int num = 1;
			ulong current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!isPlaying)
					{
						return;
					}
					break;
				case 0:
				{
					List<ulong>.Enumerator enumerator = playingInstances.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current != 0L)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									((VGameAudioManager)(VGameAudioManager.Instance)).PauseByInstanceID((current), (((byte)(1))) != 0);
									break;
								case 0:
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
				num = 0;
			}
		}

		private void ResumeAudioForLoading()
		{
			int num = 0;
			ulong current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!isPlaying)
					{
						return;
					}
					break;
				case 1:
				{
					List<ulong>.Enumerator enumerator = playingInstances.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									((VGameAudioManager)(VGameAudioManager.Instance)).ResumeByInstanceID((current), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								default:
									current = enumerator.Current;
									if (current != 0L)
									{
										num = 1;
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
				num = 1;
			}
		}

		private void Update()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					break;
				case 0:
					((WwiseAudioPrefab)(this)).TryHandleClick();
					return;
				}
				num = 0;
			}
		}

		public void PlayAudio()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					AudioUtils.AudioLogInfo((string)("音频管理器未启用，无法播放"), (((byte)(0))) != 0);
					return;
				case 4:
					if (isPlaying)
					{
						num = 3;
						break;
					}
					goto IL_00c8;
				case 3:
					((WwiseAudioPrefab)(this)).StopAudio();
					goto IL_00c8;
				case 0:
					AudioUtils.AudioLogInfo((string)("未设置Sound Event"), (((byte)(0))) != 0);
					return;
				default:
					num = (((VGameAudioManager)(VGameAudioManager.Instance)).Enable ? 6 : 1);
					break;
				case 6:
					num = ((!string.IsNullOrEmpty(setting.soundEvent)) ? 4 : 0);
					break;
				case 5:
					{
						currentLoopCount = 0;
						isPlaying = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						((WwiseAudioPrefab)(this)).PlayOnce();
						return;
					}
					IL_00c8:
					num = 5;
					break;
				}
			}
		}

		public void StopAudio()
		{
			int num = 1;
			ulong current = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((MonoBehaviour)(this)).StopCoroutine((Coroutine)(loopCoroutine));
					loopCoroutine = null;
					goto IL_0039;
				default:
					if (!isPlaying)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					playSession += 1;
					if (loopCoroutine != null)
					{
						num = 3;
						break;
					}
					goto IL_0039;
				case 0:
					{
						List<ulong>.Enumerator enumerator = playingInstances.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00b8:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0099;
										}
										num = 2;
										continue;
									default:
										current = enumerator.Current;
										if (current != 0L)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										((VGameAudioManager)(VGameAudioManager.Instance)).UnregisterCompleteCallback((current));
										((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((current), (((byte)(1))) != 0);
										break;
									}
									goto IL_00b8;
									continue;
									end_IL_0099:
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
						switch (0)
						{
						}
						playingInstances.Clear();
						isPlaying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						currentLoopCount = ExprUtility.Multiply((-1691519837), (0));
						return;
					}
					IL_0039:
					num = 0;
					break;
				}
			}
		}

		private bool PlayOnce()
		{
			int num = 1;
			<>c__DisplayClass24_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					playingInstances.Add(obj.instanceId);
					if (isLoadingShowing)
					{
						num = 0;
						break;
					}
					goto IL_00dd;
				default:
					obj = new <>c__DisplayClass24_0();
					obj.<>4__this = this;
					obj.instanceId = ((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)(setting.soundEvent), (gameObjectID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (null), (setting.stopFadeTimeMs), (setting.fadeCurveType), (GameObject)(((UnityEngine.Component)(this)).gameObject), (string)(null), (((byte)(1))) != 0);
					num = ((obj.instanceId == 0L) ? 3 : 4);
					break;
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).PauseByInstanceID((obj.instanceId), (((byte)(1))) != 0);
					goto IL_00dd;
				case 3:
					return (byte)(0) != 0;
				case 2:
					{
						obj.session = playSession;
						((VGameAudioManager)(VGameAudioManager.Instance)).RegisterCompleteCallback((obj.instanceId), (Action)(new Action(obj.<PlayOnce>b__0)));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00dd:
					num = 2;
					break;
				}
			}
		}

		private void OnAudioComplete(int session, ulong instanceId)
		{
			int num = 11;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					if (setting.loopCount > 0)
					{
						num = 1;
						break;
					}
					return;
				case 15:
					if (!isPlaying)
					{
						return;
					}
					num = 12;
					break;
				case 4:
					num2 = 0;
					goto IL_0275;
				case 12:
					playingInstances.Remove(instanceId);
					if (setting.loopEnabled)
					{
						num = 14;
						break;
					}
					goto IL_007a;
				case 16:
					if (currentLoopCount >= setting.loopCount)
					{
						goto IL_007a;
					}
					goto IL_00d1;
				case 13:
					isPlaying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (setting.loopEnabled)
					{
						num = 3;
						break;
					}
					return;
				case 9:
					if (((VGameAudioManager)(VGameAudioManager.Instance)).Enable)
					{
						num = 5;
						break;
					}
					goto IL_007a;
				case 7:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
					return;
				case 0:
					if (!string.IsNullOrEmpty(setting.soundEvent))
					{
						num = 9;
						break;
					}
					goto IL_007a;
				case 6:
					if (session != playSession)
					{
						return;
					}
					num = 15;
					break;
				case 2:
					loopCoroutine = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((WwiseAudioPrefab)(this)).LoopAudioCoroutine((session))));
					return;
				case 8:
					num = ((num3 == 0) ? 13 : 2);
					break;
				case 5:
					num2 = (((Behaviour)(this)).isActiveAndEnabled ? 1 : 0);
					goto IL_0275;
				case 10:
					if (Application.isPlaying)
					{
						num = 7;
						break;
					}
					return;
				case 1:
					if (currentLoopCount >= setting.loopCount)
					{
						num = 10;
						break;
					}
					return;
				case 14:
					if (setting.loopCount != 0)
					{
						num = 16;
						break;
					}
					goto IL_00d1;
				default:
					{
						if ((UnityEngine.Object)(this) == (UnityEngine.Object)(null))
						{
							return;
						}
						num = 6;
						break;
					}
					IL_00d1:
					num = 0;
					break;
					IL_007a:
					num = 4;
					break;
					IL_0275:
					num3 = num2;
					num = 8;
					break;
				}
			}
		}

		[IteratorStateMachine(typeof(<LoopAudioCoroutine>d__26))]
		private IEnumerator LoopAudioCoroutine(int session)
		{
			return new <LoopAudioCoroutine>d__26(0)
			{
				<>4__this = this,
				session = session
			};
		}

		private void CheckCurrentScene()
		{
						goto __obf_state_871_default;
			__obf_state_871_5:
				if (!isPlaying)
				{
					goto __obf_state_871_2;
				}
				return;
			__obf_state_871_1:
				((WwiseAudioPrefab)(this)).PlayAudio();
				return;
			__obf_state_871_default:
				if (setting.triggerType == AudioSetting.TriggerType.OnAwake)
				{
					goto __obf_state_871_3;
				}
				return;
			__obf_state_871_3:
				if (Application.isPlaying)
				{
					goto __obf_state_871_5;
				}
				return;
			__obf_state_871_2:
				if (!string.IsNullOrEmpty(setting.soundEvent))
				{
					goto __obf_state_871_0;
				}
				return;
			__obf_state_871_0:
				if (((VGameAudioManager)(VGameAudioManager.Instance)).Enable)
				{
					goto __obf_state_871_1;
				}
				return;


		}

		private unsafe void TryHandleClick()
		{
			int num = 14;
			Ray ray = default;
			RaycastHit raycastHit = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 9:
					if ((UnityEngine.Object)(clickCollider) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 7:
					if ((UnityEngine.Object)(mainCamera) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 10;
					break;
				default:
					if (!Input.GetMouseButtonDown((0)))
					{
						return;
					}
					num = 12;
					break;
				case 12:
					if (setting.triggerType == (AudioSetting.TriggerType)(1))
					{
						num = 9;
						break;
					}
					return;
				case 11:
					if (!((WwiseAudioPrefab)(this)).IsOccluded((ray), (((RaycastHit*)((nint)(&raycastHit)))->distance)))
					{
						num = 3;
						break;
					}
					return;
				case 8:
					if (!string.IsNullOrEmpty(setting.soundEvent))
					{
						num = 5;
						break;
					}
					return;
				case 4:
					if (((Behaviour)(mainCamera)).isActiveAndEnabled)
					{
						goto IL_00b8;
					}
					goto IL_023c;
				case 3:
					if (((VGameAudioManager)(VGameAudioManager.Instance)).Enable)
					{
						num = 1;
						break;
					}
					return;
				case 5:
					if (!(UnityEngine.Object)(mainCamera) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_023c;
				case 6:
					if (((Collider)(clickCollider)).enabled)
					{
						num = 8;
						break;
					}
					return;
				case 13:
					mainCamera = Camera.main;
					goto IL_00b8;
				case 10:
					ray = ((Camera)(mainCamera)).ScreenPointToRay((Input.mousePosition));
					num2 = (((Collider)(clickCollider)).Raycast((ray), out *(RaycastHit*)((UIntPtr)(&raycastHit)), (((Camera)(mainCamera)).farClipPlane)) ? 1 : 0);
					if (num2 != 0)
					{
						num3 = num2;
						num = 2;
						break;
					}
					goto IL_025e;
				case 0:
					if (num3 == 0)
					{
						return;
					}
					num = 11;
					break;
				case 2:
					num2 = num3;
					((RaycastHit*)((nint)(&raycastHit)))->distance;
					goto IL_025e;
				case 1:
					{
						((WwiseAudioPrefab)(this)).PlayAudio();
						return;
					}
					IL_025e:
					num3 = num2;
					num = 0;
					break;
					IL_023c:
					num = 13;
					break;
					IL_00b8:
					num = 7;
					break;
				}
			}
		}

		private unsafe bool IsOccluded(Ray ray, float clickDistance)
		{
			int num = 1;
			Collider collider = default;
			int num3 = default;
			int num4 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (!((Transform)(((UnityEngine.Component)(collider)).transform)).IsChildOf((Transform)(((UnityEngine.Component)(this)).transform)))
					{
						num = 8;
						break;
					}
					goto IL_0037;
				case 4:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0184;
				case 2:
					num = ((num3 >= num4) ? 3 : 5);
					break;
				case 5:
					collider = ((RaycastHit*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_occlusionHits[num3])))->collider;
					if ((UnityEngine.Object)(collider) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0037;
				case 0:
					num4 = Physics.RaycastNonAlloc((ray), (s_occlusionHits), (num2), (0xF4B0474 ^ -256574577), (QueryTriggerInteraction)(1));
					num3 = 0;
					goto IL_0184;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num2 = ExprUtility.Subtract((clickDistance), (755033775));
					num = ((num2 <= 1913848805) ? 6 : 0);
					break;
				case 8:
					return (byte)(1) != 0;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0037:
					num = 4;
					break;
					IL_0184:
					num = 2;
					break;
				}
			}
		}

		private unsafe static bool IsPointerOverUI()
		{
			int num = 7;
			UnityEngine.EventSystems.EventSystem eventSystem = default;
			int num2 = default;
			Touch touch = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					eventSystem = UnityEngine.EventSystems.EventSystem.current;
					num = ((UnityEngine.Object)(eventSystem) == (UnityEngine.Object)(null) ? 0 : 6);
					break;
				case 8:
					num = ((num2 < Input.touchCount) ? 3 : 2);
					break;
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b9;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b9;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					touch = Input.GetTouch((num2));
					if (((Touch*)((nint)(&touch)))->phase == UnityEngine.TouchPhase.Began)
					{
						num = 1;
						break;
					}
					goto IL_004f;
				case 1:
					if (((UnityEngine.EventSystems.EventSystem)(eventSystem)).IsPointerOverGameObject((((Touch*)((nint)(&touch)))->fingerId)))
					{
						num = 5;
						break;
					}
					goto IL_004f;
				case 2:
					{
						return ((UnityEngine.EventSystems.EventSystem)(eventSystem)).IsPointerOverGameObject();
					}
					IL_004f:
					num = 4;
					break;
					IL_00b9:
					num = 8;
					break;
				}
			}
		}

		public void RefreshClickCollider()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					clickCollider = ((UnityEngine.Component)(this)).GetComponent<BoxCollider>();
					if ((UnityEngine.Object)(clickCollider) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0068;
				case 2:
					if ((UnityEngine.Object)(clickCollider) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0068;
				case 3:
					clickCollider = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<BoxCollider>();
					goto IL_0068;
				default:
					num = ((setting.triggerType != (AudioSetting.TriggerType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 2);
					break;
				case 6:
					((Collider)(clickCollider)).enabled = (((byte)(0))) != 0;
					return;
				case 5:
					if (!(UnityEngine.Object)(clickCollider) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 4:
					{
						((Collider)(clickCollider)).isTrigger = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						((BoxCollider)(clickCollider)).center = (setting.clickColliderCenter);
						((BoxCollider)(clickCollider)).size = (((AudioSetting)(setting)).GetClickColliderSize());
						((Collider)(clickCollider)).enabled = (((byte)(1))) != 0;
						return;
					}
					IL_0068:
					num = 4;
					break;
				}
			}
		}

		public void ValidateEvent()
		{
			int num = 4;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					text = ((VGameAudioManager)(VGameAudioManager.Instance)).getSoundEventBank((string)(setting.soundEvent));
					num = (((string.IsNullOrEmpty(text) ? 1 : 0) != ExprUtility.Multiply((-1691519837), (0))) ? 3 : 0);
					break;
				default:
					num = (string.IsNullOrEmpty(setting.soundEvent) ? 2 : 1);
					break;
				case 0:
				{
					string[] array = new string[5];
					array[0] = "✅ 事件有效: ";
					array[1] = setting.soundEvent;
					array[2] = "（关联Bank: ";
					array[3] = text;
					array[4] = "）";
					AudioUtils.AudioLogInfo((string)(string.Concat(array).ToString()), (((byte)(0))) != 0);
					return;
				}
				case 2:
					AudioUtils.AudioLogInfo((string)("未设置Sound Event"), (((byte)(0))) != 0);
					return;
				case 3:
					AudioUtils.AudioLogInfo((string)(("❌ 事件无效: " + setting.soundEvent + "（无关联Bank）").ToString()), (((byte)(0))) != 0);
					return;
				}
			}
		}

		private void OnDrawGizmos()
		{
			((WwiseAudioPrefab)(this)).DrawAudioSourceIcon();
		}

		private void OnDrawGizmosSelected()
		{
			((WwiseAudioPrefab)(this)).DrawAdditionalInfo();
		}

		private void DrawAudioSourceIcon()
		{
			Gizmos.DrawIcon((((Transform)(((UnityEngine.Component)(this)).transform)).position), (string)("AudioSource Gizmo"), (((byte)(1))) != 0);
			Gizmos.color = (((WwiseAudioPrefab)(this)).GetGizmoColor());
			Gizmos.DrawWireSphere((((Transform)(((UnityEngine.Component)(this)).transform)).position), (-1530698754));
		}

		private void DrawAdditionalInfo()
		{
						goto __obf_state_872_default;
			__obf_state_872_2:
				{
					Matrix4x4 matrix4x = Gizmos.matrix;
					Gizmos.matrix = (((Transform)(((UnityEngine.Component)(this)).transform)).localToWorldMatrix);
					Gizmos.DrawWireCube((setting.clickColliderCenter), (((AudioSetting)(setting)).GetClickColliderSize()));
					Gizmos.matrix = (matrix4x);
					goto IL_00b8;
				}
			__obf_state_872_default:
				Gizmos.color = (Color.yellow);
				if (setting.triggerType == (AudioSetting.TriggerType)(1))
				{
					goto __obf_state_872_2;
				}
				goto IL_00b8;
			__obf_state_872_1:
				{
					Gizmos.color = (new Color(1913848805, 1913848805, 1908845755, 1657413863));
					Gizmos.DrawWireSphere((((Transform)(((UnityEngine.Component)(this)).transform)).position), (1625819369));
					return;
				}
			IL_00b8:
				goto __obf_state_872_1;


		}

		private Color GetGizmoColor()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					bool flag = (string.IsNullOrEmpty(((VGameAudioManager)(VGameAudioManager.Instance)).getSoundEventBank((string)(setting.soundEvent))) ? 1 : 0) == 0;
					if (isPlaying)
					{
						num = 1;
					}
					else
					{
						num = ((!flag) ? 5 : 0);
					}
					break;
				}
				case 5:
					return Color.red;
				case 4:
					return Color.gray;
				case 0:
					return Color.white;
				default:
					num = (string.IsNullOrEmpty(setting.soundEvent) ? 4 : 3);
					break;
				case 1:
					return Color.green;
				}
			}
		}
	}
}
