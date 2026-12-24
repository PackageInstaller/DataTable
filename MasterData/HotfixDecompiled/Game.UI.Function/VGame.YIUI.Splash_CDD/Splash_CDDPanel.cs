namespace VGame.YIUI.Splash_CDD
{
	[PanelEvent]
	public sealed class Splash_CDDPanel : Splash_CDDPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Splash_CDDPanel <>4__this;

			private CanvasGroup <canvasGroup>5__2;

			private TaskAwaiter <>u__1;

			private object <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Splash_CDDPanel splash_CDDPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						3 => 12, 
						1 => 6, 
						0 => 14, 
						2 => 3, 
						_ => 2, 
					};
					ETTask eTTask = default;
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							eTTask = (ETTask)<>u__2;
							<>u__2 = null;
							num = (<>1__state = -1);
							goto IL_013a;
						case 11:
							((CanvasGroup)(<canvasGroup>5__2)).alpha = (1913848805);
							((CanvasGroup)(<canvasGroup>5__2)).blocksRaycasts = (((byte)(0))) != 0;
							taskAwaiter = ((Tween)(((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(<canvasGroup>5__2)).DOFade((1908845755), (1671585825)))).SetUpdate((((byte)(1))) != 0))).AsyncWaitForCompletion().GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_02a9;
						case 14:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_02a9;
						case 6:
							eTTask = (ETTask)<>u__2;
							<>u__2 = null;
							num = (<>1__state = -1);
							goto IL_02c1;
						case 8:
							taskAwaiter.GetResult();
							((CanvasGroup)(<canvasGroup>5__2)).blocksRaycasts = (((byte)(1))) != 0;
							Log.Info((string)("CDD画面显示中（3秒）"));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((3000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_02c1;
						default:
							<canvasGroup>5__2 = ((GameObject)(splash_CDDPanel.OwnerGameObject)).GetComponent<CanvasGroup>();
							if ((UnityEngine.Object)(<canvasGroup>5__2) == (UnityEngine.Object)(null))
							{
								num2 = 10;
								continue;
							}
							goto IL_0422;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							taskAwaiter = ((Tween)(((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(<canvasGroup>5__2)).DOFade((1913848805), (1671585825)))).SetUpdate((((byte)(1))) != 0))).AsyncWaitForCompletion().GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_02b5;
						case 7:
							taskAwaiter.GetResult();
							((CanvasGroup)(<canvasGroup>5__2)).blocksRaycasts = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
							Log.Info((string)("CDD画面淡出完成"));
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("Splash_CDDPanel"), (((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_013a;
						case 10:
							<canvasGroup>5__2 = ((GameObject)(splash_CDDPanel.OwnerGameObject)).AddComponent<CanvasGroup>();
							goto IL_0422;
						case 5:
							num = (<>1__state = 3);
							<>u__2 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_02b5;
						case 9:
							num = (<>1__state = 1);
							<>u__2 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							num = (<>1__state = 2);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_013a:
							num2 = 1;
							continue;
							IL_02b5:
							num2 = 7;
							continue;
							IL_02a9:
							num2 = 8;
							continue;
							IL_0422:
							num2 = 11;
							continue;
							IL_02c1:
							num2 = 0;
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
					<canvasGroup>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<canvasGroup>5__2 = null;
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

		protected override void Initialize()
		{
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
		}

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetupPanel()
		{
			Image image = default;
						goto __obf_state_211_default;
			__obf_state_211_3:
				image = ((GameObject)(OwnerGameObject)).GetComponent<Image>();
				if ((UnityEngine.Object)(image) == (UnityEngine.Object)(null))
				{
					goto __obf_state_211_1;
				}
				goto IL_004b;
			__obf_state_211_4:
				((GameObject)(OwnerGameObject)).AddComponent<CanvasGroup>();
				goto IL_00a8;
			__obf_state_211_1:
				image = ((GameObject)(OwnerGameObject)).AddComponent<Image>();
				goto IL_004b;
			__obf_state_211_default:
				if ((UnityEngine.Object)(((GameObject)(OwnerGameObject)).GetComponent<CanvasGroup>()) == (UnityEngine.Object)(null))
				{
					goto __obf_state_211_4;
				}
				goto IL_00a8;
			__obf_state_211_2:
				{
					((Graphic)(image)).color = (Color.red);
					return;
				}
			IL_004b:
				goto __obf_state_211_2;
			IL_00a8:
				goto __obf_state_211_3;


		}
	}
}
