namespace VGame.YIUI.ScreenMask
{
	[PanelEvent]
	public sealed class ScreenMaskPanel : ScreenMaskPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScreenMaskPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScreenMaskPanel screenMaskPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							ETTask tcs = ETTask.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((DG.Tweening.Sequence)(((DG.Tweening.Sequence)(((DG.Tweening.Sequence)(DOTween.Sequence())).Join((Tween)(((RectTransform)(((ScreenMaskPanelBase)(screenMaskPanel)).u_ComRT_UpRectTransform)).DOSizeDelta((new Vector2(((RectTransform)(((ScreenMaskPanelBase)(screenMaskPanel)).u_ComRT_UpRectTransform)).sizeDelta.x, 1913848805)), (645235676), (((byte)(0))) != 0))))).Join((Tween)(((RectTransform)(((ScreenMaskPanelBase)(screenMaskPanel)).u_ComRT_DownRectTransform)).DOSizeDelta((new Vector2(((RectTransform)(((ScreenMaskPanelBase)(screenMaskPanel)).u_ComRT_DownRectTransform)).sizeDelta.x, 1913848805)), (645235676), (((byte)(0))) != 0))))).OnComplete((TweenCallback)((TweenCallback)(() =>
							{
								((ETTask)(tcs)).SetResult();
							})));
							eTTask = ((ETTask)(tcs)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0056;
						}
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0056;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0056:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d8;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d8;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00d8:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScreenMaskPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScreenMaskPanel screenMaskPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b0;
						default:
							((RectTransform)(((ScreenMaskPanelBase)(screenMaskPanel)).u_ComRT_UpRectTransform)).sizeDelta = (new Vector2(screenMaskPanel.OriWidth, 1913848805));
							((RectTransform)(((ScreenMaskPanelBase)(screenMaskPanel)).u_ComRT_DownRectTransform)).sizeDelta = (new Vector2(screenMaskPanel.OriWidth, 1913848805));
							((RectTransform)(((ScreenMaskPanelBase)(screenMaskPanel)).u_ComRT_UpRectTransform)).DOSizeDelta((new Vector2(screenMaskPanel.OriWidth, screenMaskPanel.OriHeight)), (645235676), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((RectTransform)(((ScreenMaskPanelBase)(screenMaskPanel)).u_ComRT_DownRectTransform)).DOSizeDelta((new Vector2(screenMaskPanel.OriWidth, screenMaskPanel.OriHeight)), (645235676), (((byte)(0))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00b0;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b0:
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
		private struct <ShowTalk>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int textId;

			public ScreenMaskPanel <>4__this;

			public FP time;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScreenMaskPanel screenMaskPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 1);
					ETTask eTTask = default;
					cfg.common.Text text = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020c;
						case 0:
							((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(2), (string)(((cfg.common.Text)(text)).Audio), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
							goto IL_0138;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((TMP_Text)(((ScreenMaskPanelBase)(screenMaskPanel)).u_ComW_Text1TextMeshProUGUI)).text = (string)(Lang.GetText((textId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
							((TMP_Text)(((ScreenMaskPanelBase)(screenMaskPanel)).u_ComW_Text2TextMeshProUGUI)).text = (string)(Lang.GetText((textId), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0));
							if (!string.IsNullOrWhiteSpace(((cfg.common.Text)(text)).Audio))
							{
								num2 = 0;
								continue;
							}
							goto IL_0138;
						default:
							text = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((textId));
							if (text == null)
							{
								break;
							}
							num2 = 6;
							continue;
						case 5:
							((TMP_Text)(((ScreenMaskPanelBase)(screenMaskPanel)).u_ComW_Text1TextMeshProUGUI)).text = (string)(string.Empty);
							((TMP_Text)(((ScreenMaskPanelBase)(screenMaskPanel)).u_ComW_Text2TextMeshProUGUI)).text = (string)(string.Empty);
							break;
						case 2:
						{
							TimerComponent timerComponent = ET.Singleton<TimerComponent>.Instance;
							FP fP = (time) * ((FP)(ExprUtility.Multiply((654786763), (-1431824712))));
							eTTask = ((ETTask)(((TimerComponent)(timerComponent)).WaitAsync((((FP*)((nint)(&fP)))->AsInt()), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_020c;
						}
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								if ((UnityEngine.Object)(screenMaskPanel.OwnerGameObject))
								{
									num2 = 5;
									continue;
								}
								break;
							}
							IL_0138:
							num2 = 2;
							continue;
							IL_020c:
							num2 = 7;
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

		public float OriWidth;

		public float OriHeight;

		private YIUI_ScreenMaskComponent YIUI_ScreenMaskComponent;

		protected override void Initialize()
		{
			YIUI_ScreenMaskComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_ScreenMaskComponent>();
			((BindableProperty<Evt_ShowScreenMaskText>)(YIUI_ScreenMaskComponent.Evt_ShowScreenMaskTextProperty)).Register((Action<Evt_ShowScreenMaskText>)(new Action<Evt_ShowScreenMaskText>(OnShowScreenMaskText)));
			((TMP_Text)(((ScreenMaskPanelBase)(this)).u_ComW_Text1TextMeshProUGUI)).text = (string)(string.Empty);
			((TMP_Text)(((ScreenMaskPanelBase)(this)).u_ComW_Text2TextMeshProUGUI)).text = (string)(string.Empty);
			Vector2 vector = ((RectTransform)(((ScreenMaskPanelBase)(this)).u_ComRT_UpRectTransform)).sizeDelta;
			OriWidth = vector.x;
			OriHeight = vector.y;
		}

		private void OnShowScreenMaskText(Evt_ShowScreenMaskText evt_ShowScreenMaskText)
		{
			((ETTask)(((ScreenMaskPanel)(this)).ShowTalk((evt_ShowScreenMaskText.TextID), (evt_ShowScreenMaskText.Duration)))).Coroutine();
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			((BindableProperty<Evt_ShowScreenMaskText>)(YIUI_ScreenMaskComponent.Evt_ShowScreenMaskTextProperty)).UnRegister((Action<Evt_ShowScreenMaskText>)(new Action<Evt_ShowScreenMaskText>(OnShowScreenMaskText)));
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__9))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__10))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowTalk>d__12))]
		public unsafe ETTask ShowTalk(int textId, FP time)
		{
			<ShowTalk>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.textId = textId;
			obj.time = time;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
