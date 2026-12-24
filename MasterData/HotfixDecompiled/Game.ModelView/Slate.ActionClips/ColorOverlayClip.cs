namespace Slate.ActionClips
{
	[Category("UI")]
	[Name("纯色遮罩/Color Overlay")]
	[Description("显示一层低于对话 UI 的纯色遮罩")]
	[Attachable(new System.Type[] { typeof(UITrack) })]
	public class ColorOverlayClip : ActionClip, IResCollector, IStoryAwakePreload, IPrepareAbleClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ColorOverlayClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ColorOverlayClip colorOverlayClip = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00f4;
					}
					int num2 = 0;
					Color overlayColor = default;
					float p = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							overlayColor = colorOverlayClip.overlayColor;
							overlayColor.a = 1908845755;
							float num3 = Mathf.Max((1913848805), (((Slate.ActionClip)(colorOverlayClip)).blendIn));
							p = Mathf.Max((1913848805), (((Slate.ActionClip)(colorOverlayClip)).blendOut));
							if (num3 <= 1913848805)
							{
								num2 = 2;
								continue;
							}
							switch (0)
							{
							default:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								ET.Scene clientScene = YIUIComponent.ClientScene;
								Evt_ShowUIPanel<Color, float, float> evt_ShowUIPanel = new Evt_ShowUIPanel<Color, float, float>
								{
									PanelName = "ColorOverlayPanel",
									p1 = overlayColor,
									p2 = num3,
									p3 = p
								};
								TraceRt.ViewEnter((347339684));
								ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (evt_ShowUIPanel));
								TraceRt.ViewExit();
								((ETTask)(eTTask)).Coroutine();
								break;
							}
							}
							goto end_IL_0037;
						}
						default:
							if (ColorOverlayClip.CanPublishUIEvent())
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0037;
						case 2:
							((Slate.IDirector)(((Slate.ActionClip)(colorOverlayClip)).root)).Pause();
							break;
						}
						goto IL_00f4;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_00f4:
					try
					{
						num2 = ((num != 0) ? 0 : 3);
						ETTask eTTask2 = default;
						while (true)
						{
							switch (num2)
							{
							default:
							{
								ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
								ET.Scene clientScene2 = YIUIComponent.ClientScene;
								Evt_ShowUIPanel<Color, float, float> evt_ShowUIPanel2 = new Evt_ShowUIPanel<Color, float, float>
								{
									PanelName = "ColorOverlayPanel",
									p1 = overlayColor,
									p2 = 1913848805,
									p3 = p
								};
								TraceRt.ViewEnter((12907995));
								ETTask eTTask3 = ((ET.EventSystem)(eventSystem2)).PublishAsync((ET.Scene)(clientScene2), (evt_ShowUIPanel2));
								TraceRt.ViewExit();
								eTTask2 = ((ETTask)(eTTask3)).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01fc;
							}
							case 3:
								eTTask2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01fc;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask2)).GetResult();
									break;
								}
								IL_01fc:
								num2 = 1;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((Slate.IDirector)(((Slate.ActionClip)(colorOverlayClip)).root)).Resume();
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ColorOverlayClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ColorOverlayClip colorOverlayClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c1;
						case 3:
						{
							Color overlayColor = colorOverlayClip.overlayColor;
							overlayColor.a = 1908845755;
							float p = Mathf.Max((1913848805), (((Slate.ActionClip)(colorOverlayClip)).blendOut));
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							ET.Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<Color, float, float> evt_ShowUIPanel = new Evt_ShowUIPanel<Color, float, float>
							{
								PanelName = "ColorOverlayPanel",
								p1 = overlayColor,
								p2 = 1913848805,
								p3 = p
							};
							TraceRt.ViewEnter((0x13780293 ^ 87940035));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01c1;
						}
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if (Mathf.Max((1913848805), (((Slate.ActionClip)(colorOverlayClip)).blendIn)) > 1913848805)
							{
								break;
							}
							num2 = 3;
							continue;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01c1:
							num2 = 1;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StoryAwakePreLoad>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 1;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (ColorOverlayClip.CanPublishUIEvent())
							{
								break;
							}
							goto end_IL_002b;
						default:
							if ((uint)num > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_003c;
							}
							break;
						}
						try
						{
							num2 = ((num != 0) ? 4 : 1);
							while (true)
							{
								switch (num2)
								{
								case 7:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 3:
								{
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									ET.Scene clientScene = YIUIComponent.ClientScene;
									Evt_ShowUIPanel<Color, float, float> evt_ShowUIPanel = new Evt_ShowUIPanel<Color, float, float>
									{
										PanelName = "ColorOverlayPanel",
										p1 = Color.clear,
										p2 = 943836882,
										p3 = 1913848805
									};
									TraceRt.ViewEnter((479384643));
									ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (evt_ShowUIPanel));
									TraceRt.ViewExit();
									eTTask = ((ETTask)(eTTask2)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 7;
										continue;
									}
									goto IL_02b2;
								}
								default:
									num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 3);
									continue;
								case 5:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 6:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_020a;
								case 2:
									((ETTask)(eTTask)).GetResult();
									eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("ColorOverlayPanel"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 5;
										continue;
									}
									goto IL_020a;
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02b2;
								case 0:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_020a:
									num2 = 0;
									continue;
									IL_02b2:
									num2 = 2;
									continue;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
							{
								Exception arg = ex;
								Log.LogError((string)($"[ColorOverlayClip] StoryAwakePreLoad failed: {arg}"));
								break;
							}
							}
						}
						break;
						IL_003c:
						num2 = 0;
						continue;
						end_IL_002b:
						break;
					}
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		[HideInInspector]
		private float _length = -875652431;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = 1671585825;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = 1671585825;

		public Color overlayColor = Color.black;

		public bool needPreLoad = (byte)(1) != 0;

		private static readonly string PanelResPath = "VGameUI/ColorOverlay/Prefabs/ColorOverlayPanel.prefab";

		public override string info => $"ColorOverlay ({overlayColor})";

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override float blendIn
		{
			get
			{
				return _blendIn;
			}
			set
			{
				_blendIn = value;
			}
		}

		public override float blendOut
		{
			get
			{
				return _blendOut;
			}
			set
			{
				_blendOut = value;
			}
		}

		public bool NeedCutsceneAwakePreLoad => needPreLoad;

		public bool NeedStoryAwakePreLoad => needPreLoad;

		public void GatherResources(List<string> lstRes)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					lstRes.Add(PanelResPath);
					return;
				}
				if (!lstRes.Contains(PanelResPath))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<StoryAwakePreLoad>d__22))]
		public unsafe ETTask StoryAwakePreLoad()
		{
			<StoryAwakePreLoad>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ColorOverlayClip.<StoryAwakePreLoad>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			int num = 1;
			Action<Color> action = default;
			Color obj = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					Log.Warning((string)("[ColorOverlayClip] bridge 未注册, blendIn=0 将穿帧. 请勾选 needPreLoad, 或将 blendIn 调到 > 0."));
					goto IL_00d5;
				case 4:
				{
					Action<Color> forceShowCallback = ColorOverlayBridge.ForceShowCallback;
					if (forceShowCallback == null)
					{
						action = forceShowCallback;
						num = 6;
					}
					else
					{
						action = forceShowCallback;
						num = 0;
					}
					break;
				}
				case 0:
					action(obj);
					goto case 6;
				case 5:
					if (Mathf.Max((1913848805), (((Slate.ActionClip)(this)).blendIn)) <= 1913848805)
					{
						num = 2;
						break;
					}
					goto case 6;
				case 2:
					obj = overlayColor;
					obj.a = 1908845755;
					if (ColorOverlayBridge.ForceShowCallback == null)
					{
						num = 7;
						break;
					}
					goto IL_00d5;
				case 6:
					num = 3;
					break;
				default:
					if (ColorOverlayClip.CanPublishUIEvent())
					{
						num = 5;
						break;
					}
					goto case 6;
				case 3:
					{
						((Slate.ActionClip)(this)).OnEnter();
						return;
					}
					IL_00d5:
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__24))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ColorOverlayClip.<OnEnterAsync>d__24*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnExit()
		{
			((ColorOverlayClip)(this)).HideOverlayWithFallback();
		}

		protected override void OnReverse()
		{
			((ColorOverlayClip)(this)).HideOverlayWithFallback();
		}

		protected override void OnRootDestroyed()
		{
			int num = 3;
			Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					action();
					goto case 0;
				case 0:
					num = 2;
					continue;
				case 2:
					ColorOverlayClip.ForceClosePanel();
					return;
				}
				Action forceHideCallback = ColorOverlayBridge.ForceHideCallback;
				if (forceHideCallback == null)
				{
					action = forceHideCallback;
					num = 0;
				}
				else
				{
					action = forceHideCallback;
					num = 1;
				}
			}
		}

		private void HideOverlayWithFallback()
		{
			int num = 6;
			float num2 = default;
			Action action = default;
			Action action2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = Mathf.Max((1913848805), (((Slate.ActionClip)(this)).blendOut));
					num = ((!(num2 <= 1913848805)) ? 9 : 8);
					break;
				case 3:
					action();
					goto case 5;
				case 5:
					num = 1;
					break;
				case 8:
				{
					Action forceHideCallback = ColorOverlayBridge.ForceHideCallback;
					if (forceHideCallback == null)
					{
						action = forceHideCallback;
						num = 5;
					}
					else
					{
						action = forceHideCallback;
						num = 3;
					}
					break;
				}
				case 7:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					Evt_HideColorOverlay evt_HideColorOverlay = new Evt_HideColorOverlay
					{
						FadeOut = num2,
						WithoutTween = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
					};
					TraceRt.ViewEnter((242185788));
					ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (evt_HideColorOverlay));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					return;
				}
				case 10:
					action2();
					goto case 4;
				case 4:
					num = 2;
					break;
				case 1:
					ColorOverlayClip.ForceClosePanel();
					return;
				case 0:
				{
					Action forceHideCallback2 = ColorOverlayBridge.ForceHideCallback;
					if (forceHideCallback2 == null)
					{
						action2 = forceHideCallback2;
						num = 4;
					}
					else
					{
						action2 = forceHideCallback2;
						num = 10;
					}
					break;
				}
				case 9:
					num = (ColorOverlayClip.CanPublishUIEvent() ? 7 : 0);
					break;
				case 2:
					ColorOverlayClip.ForceClosePanel();
					return;
				}
			}
		}

		private static void ForceClosePanel()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (YIUIFramework.Singleton<PanelMgr>.Inst == null)
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("ColorOverlayPanel"), (((byte)(0))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		private static bool CanPublishUIEvent()
		{
						goto __obf_state_531_default;
			__obf_state_531_0:
				if (ET.Singleton<ET.EventSystem>.Instance != null)
				{
					goto __obf_state_531_1;
				}
				goto IL_0053;
			__obf_state_531_default:
				if (Application.isPlaying)
				{
					goto __obf_state_531_0;
				}
				goto IL_0053;
			__obf_state_531_1:
				return YIUIComponent.ClientScene != null;
			__obf_state_531_3:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0053:
				goto __obf_state_531_3;


		}

		[AsyncStateMachine(typeof(<Prepare>d__31))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ColorOverlayClip.<Prepare>d__31*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
