namespace VGame.YIUI.Splash_Warning
{
	[PanelEvent]
	public sealed class Splash_WarningPanel : Splash_WarningPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Splash_WarningPanel <>4__this;

			private CanvasGroup <canvasGroup>5__2;

			private TaskAwaiter <>u__1;

			private object <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Splash_WarningPanel splash_WarningPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						3 => 14, 
						5 => 5, 
						2 => 17, 
						1 => 1, 
						0 => 13, 
						4 => 6, 
						_ => 12, 
					};
					ETTask eTTask = default;
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 14:
							eTTask = (ETTask)<>u__2;
							<>u__2 = null;
							num = (<>1__state = -1);
							goto IL_03ce;
						case 7:
							num = (<>1__state = 5);
							<>u__2 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 19:
							<canvasGroup>5__2 = ((GameObject)(splash_WarningPanel.OwnerGameObject)).AddComponent<CanvasGroup>();
							goto IL_05de;
						case 17:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_04a1;
						case 2:
							((CanvasGroup)(<canvasGroup>5__2)).alpha = (1913848805);
							((CanvasGroup)(<canvasGroup>5__2)).blocksRaycasts = (((byte)(0))) != 0;
							taskAwaiter = ((Tween)(((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(<canvasGroup>5__2)).DOFade((1908845755), (1671585825)))).SetUpdate((((byte)(1))) != 0))).AsyncWaitForCompletion().GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_023f;
						case 3:
							num = (<>1__state = 3);
							<>u__2 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							num = (<>1__state = 2);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__2;
							<>u__2 = null;
							num = (<>1__state = -1);
							goto IL_052d;
						case 8:
							((ETTask)(eTTask)).GetResult();
							Log.Info((string)("癫痫面板已关闭"));
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("LoginPanel"), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0489;
						case 0:
							((ETTask)(eTTask)).GetResult();
							Log.Info((string)("游戏忠告显示完成，开始淡出"));
							taskAwaiter = ((Tween)(((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(<canvasGroup>5__2)).DOFade((1913848805), (1908845755)))).SetUpdate((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).AsyncWaitForCompletion().GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_04a1;
						case 6:
							eTTask = (ETTask)<>u__2;
							<>u__2 = null;
							num = (<>1__state = -1);
							goto IL_0551;
						case 18:
							num = (<>1__state = 4);
							<>u__2 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							taskAwaiter.GetResult();
							((CanvasGroup)(<canvasGroup>5__2)).blocksRaycasts = (((byte)(1))) != 0;
							Log.Info((string)("游戏忠告显示中（2秒）"));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((2000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_052d;
						case 20:
							num = (<>1__state = 1);
							<>u__2 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
							((ETTask)(eTTask)).GetResult();
							Log.Info((string)("黑色背景面板已关闭"));
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("Splash_WarningPanel"), (((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_0551;
						default:
							((Splash_WarningPanel)(splash_WarningPanel)).Show();
							((Splash_WarningPanel)(splash_WarningPanel)).SetupTextGlow();
							<canvasGroup>5__2 = ((GameObject)(splash_WarningPanel.OwnerGameObject)).GetComponent<CanvasGroup>();
							if ((UnityEngine.Object)(<canvasGroup>5__2) == (UnityEngine.Object)(null))
							{
								num2 = 19;
								continue;
							}
							goto IL_05de;
						case 13:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_023f;
						case 5:
							eTTask = (ETTask)<>u__2;
							<>u__2 = null;
							num = (<>1__state = -1);
							goto IL_0489;
						case 9:
							taskAwaiter.GetResult();
							((CanvasGroup)(<canvasGroup>5__2)).blocksRaycasts = (((byte)(0))) != 0;
							Log.Info((string)("游戏忠告淡出完成，关闭背景并切换到登录界面"));
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("BackGroundPanel"), (((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_03ce;
						case 15:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 10:
							{
								((ETTask)(eTTask)).GetResult();
								Log.Info((string)("登录界面已打开"));
								flag = (byte)(1) != 0;
								break;
							}
							IL_04a1:
							num2 = 9;
							continue;
							IL_05de:
							num2 = 2;
							continue;
							IL_0551:
							num2 = 8;
							continue;
							IL_0489:
							num2 = 10;
							continue;
							IL_052d:
							num2 = 0;
							continue;
							IL_03ce:
							num2 = 16;
							continue;
							IL_023f:
							num2 = 11;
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

		public void Show()
		{
		}

		private void SetupTextGlow()
		{
			try
			{
								goto __obf_state_210_default;
				__obf_state_210_1:
					((TMP_Text)(((Splash_WarningPanelBase)(this)).u_ComYIUITextTMPTextMeshProUGUI)).fontSize = (-1059642007);
					((Graphic)(((Splash_WarningPanelBase)(this)).u_ComYIUITextTMPTextMeshProUGUI)).color = (Color.white);
					((TMP_Text)(((Splash_WarningPanelBase)(this)).u_ComYIUITextTMPTextMeshProUGUI)).fontStyle = (FontStyles)(1);
					((TMP_Text)(((Splash_WarningPanelBase)(this)).u_ComYIUITextTMPTextMeshProUGUI)).fontMaterial = (Material)(new Material(((TMP_Text)(((Splash_WarningPanelBase)(this)).u_ComYIUITextTMPTextMeshProUGUI)).fontSharedMaterial));
					((Material)(((TMP_Text)(((Splash_WarningPanelBase)(this)).u_ComYIUITextTMPTextMeshProUGUI)).fontMaterial)).EnableKeyword((string)("GLOW_ON"));
					((Material)(((TMP_Text)(((Splash_WarningPanelBase)(this)).u_ComYIUITextTMPTextMeshProUGUI)).fontMaterial)).SetColor((string)("_GlowColor"), (new Color(1908845755, 1908845755, 1908845755, 1671585825)));
					((Material)(((TMP_Text)(((Splash_WarningPanelBase)(this)).u_ComYIUITextTMPTextMeshProUGUI)).fontMaterial)).SetFloat((string)("_GlowPower"), (-1530698754));
					((Material)(((TMP_Text)(((Splash_WarningPanelBase)(this)).u_ComYIUITextTMPTextMeshProUGUI)).fontMaterial)).SetFloat((string)("_GlowOuter"), (1657413863));
					Log.Info((string)("标题文本发光效果已设置"));
					return;
				__obf_state_210_default:
					if ((UnityEngine.Object)(((Splash_WarningPanelBase)(this)).u_ComYIUITextTMPTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						goto __obf_state_210_1;
					}
					return;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception arg = ex;
				Log.Error((string)($"设置文本发光效果异常: {arg}"));
			}
		}
	}
}
