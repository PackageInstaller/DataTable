namespace VGame.YIUI.BattleGM
{
	[PanelEvent]
	public sealed class BattleGMPanel : BattleGMPanelBase, IYIUIUpdate
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureBattlePausedAsync>d__22 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 5);
					ETTask eTTask = default;
					Scene clientScene = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009d;
						default:
							clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								obj2 = null;
								break;
							}
							num2 = 6;
							continue;
						case 0:
							BattleAPI.RequestGmBattlePause((Scene)(clientScene), (((byte)(1))) != 0);
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_009d;
						case 6:
							obj2 = ((Scene)(clientScene)).CurrentScene();
							break;
						case 4:
							if (!BattleAPI.IsGmBattlePaused((Scene)(obj)))
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0030;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0030;
							}
							IL_009d:
							num2 = 1;
							continue;
						}
						obj = obj2;
						num2 = 4;
						continue;
						end_IL_0030:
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
		private struct <OnOpen>d__9 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a3;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a3;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a3:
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
		private struct <OpenAttrViewAsync>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleGMPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleGMPanel battleGMPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 9 : 3);
					BattleWorldSnapshot battleWorldSnapshot2 = default;
					ETTask eTTask2 = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							if (((BattleWorldSnapshot)(battleWorldSnapshot2)).TeamCount == 0)
							{
								goto IL_0186;
							}
							num2 = 1;
							continue;
						case 5:
							((ETTask)(eTTask2)).GetResult();
							eTTask = ((ETTask<bool>)(((BaseView)(((BattleGMPanelBase)(battleGMPanel)).u_UIBattleGMAttrView)).Open())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0084;
						case 4:
						{
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((492969112));
							UIHelper.ShowTips((string)("当前不在战斗中，无法编辑属性"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0084;
						case 1:
							eTTask2 = ((ETTask)(((BattleGMPanel)(battleGMPanel)).EnsureBattlePausedAsync())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_016e;
						default:
							num2 = ((num != (1)) ? 6 : 0);
							continue;
						case 3:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016e;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 6:
						{
							Scene scene = BattleGMPanel.CurrentScene();
							TraceRt.ViewEnter((322189847));
							BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
							TraceRt.ViewExit();
							battleWorldSnapshot2 = battleWorldSnapshot;
							if (battleWorldSnapshot2 != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0186;
						}
						case 10:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0186:
							num2 = 4;
							continue;
							IL_0084:
							num2 = 8;
							continue;
							IL_016e:
							num2 = 5;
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
		private struct <OpenBuffViewAsync>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleGMPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleGMPanel battleGMPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					ETTask<bool> eTTask = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != (1)) ? 5 : 7);
							continue;
						case 0:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a1;
						case 5:
							eTTask2 = ((ETTask)(((BattleGMPanel)(battleGMPanel)).EnsureBattlePausedAsync())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a1;
						case 7:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c7;
						case 6:
							((ETTask)(eTTask2)).GetResult();
							eTTask = ((ETTask<bool>)(((BaseView)(((BattleGMPanelBase)(battleGMPanel)).u_UIBattleGMBuffView)).Open())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01c7;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 4:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_01c7:
							num2 = 4;
							continue;
							IL_00a1:
							num2 = 6;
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
		private struct <OpenInputViewAsync>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleGMPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleGMPanel battleGMPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((BaseView)(((BattleGMPanelBase)(battleGMPanel)).u_UIBattleGMInputView)).Open())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0102;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0102;
						case 1:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0102:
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

		private bool m_LastInBattle;

		private bool m_LastPause;

		private bool m_StateCacheDirty = (byte)(1) != 0;

		private bool m_LastHudOpen;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComAIButotnUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickAI)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComPauseButtonUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickPause)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComAttrButtonUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickAttr)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComBuffButtonUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickBuff)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComCloseButtonUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickClose)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComInputButtonUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickInput)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComClearAPButtonUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickClearAP)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComToggleHudButtonUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickToggleHud)));
			m_StateCacheDirty = (byte)(1) != 0;
		}

		protected override void OnDisable()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComAIButotnUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickAI)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComPauseButtonUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickPause)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComAttrButtonUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickAttr)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComBuffButtonUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickBuff)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComCloseButtonUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickClose)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComInputButtonUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickInput)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComClearAPButtonUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickClearAP)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMPanelBase)(this)).u_ComToggleHudButtonUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickToggleHud)));
		}

		protected override void OnDestroy()
		{
			int num = 2;
			BattleGMAttrView battleGMAttrView = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((BattleGMAttrView)(battleGMAttrView)).ReleaseFullNumerics();
					return;
				}
				BattleGMAttrView battleGMAttrView2 = ((BattleGMPanelBase)(this)).u_UIBattleGMAttrView;
				if (battleGMAttrView2 == null)
				{
					battleGMAttrView = battleGMAttrView2;
					num = 1;
				}
				else
				{
					battleGMAttrView = battleGMAttrView2;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static Scene CurrentScene()
		{
			int num = 0;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 2:
					return ((Scene)(scene)).CurrentScene();
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 1;
				}
				else
				{
					scene = clientScene;
					num = 2;
				}
			}
		}

		public void OnUpdate()
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			bool flag = default;
			TextMeshProUGUI textMeshProUGUI9 = default;
			object obj2 = default;
			bool flag2 = default;
			Scene scene3 = default;
			bool flag3 = default;
			int num3 = default;
			TextMeshProUGUI textMeshProUGUI12 = default;
			object obj3 = default;
			TextMeshProUGUI textMeshProUGUI8 = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			Scene scene2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI6;
				string text2;
				TextMeshProUGUI textMeshProUGUI7;
				string text3;
				Scene scene;
				int num2;
				TextMeshProUGUI textMeshProUGUI4;
				string text;
				switch (num)
				{
				case 17:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj);
					goto IL_00d7;
				case 12:
					textMeshProUGUI6 = textMeshProUGUI2;
					text2 = "关闭Hud";
					goto IL_03de;
				case 0:
					flag = (uint)BattleScriptComponentViewSystem.GetBattleHudDesiredState((Scene)(YIUIComponent.ClientScene)) > (uint)ExprUtility.Multiply((-1691519837), (0));
					if (!m_StateCacheDirty)
					{
						num = 18;
						continue;
					}
					goto IL_008c;
				case 23:
					((TMP_Text)(textMeshProUGUI9)).text = (string)(obj2);
					m_LastPause = flag2;
					goto IL_0255;
				case 10:
					if (flag2 != m_LastPause)
					{
						goto IL_0073;
					}
					goto IL_0255;
				case 3:
					if (!m_StateCacheDirty)
					{
						num = 10;
						continue;
					}
					goto IL_0073;
				case 7:
				{
					Scene scene4 = scene3;
					flag3 = (byte)num3 != 0;
					flag2 = BattleAPI.IsGmBattlePaused((Scene)(scene4));
					if (!m_StateCacheDirty)
					{
						num = 9;
						continue;
					}
					goto IL_0183;
				}
				case 20:
					((TMP_Text)(textMeshProUGUI12)).text = (string)(obj3);
					m_LastHudOpen = flag;
					goto IL_02d8;
				case 22:
					textMeshProUGUI7 = textMeshProUGUI8;
					text3 = "战斗继续";
					goto IL_03b2;
				case 16:
				{
					TextMeshProUGUI textMeshProUGUI11 = ((BattleGMPanelBase)(this)).u_ComPauseTextTextMeshProUGUI;
					if (!flag2)
					{
						textMeshProUGUI8 = textMeshProUGUI11;
						num = 21;
					}
					else
					{
						textMeshProUGUI8 = textMeshProUGUI11;
						num = 22;
					}
					continue;
				}
				case 19:
				{
					TextMeshProUGUI textMeshProUGUI10 = ((BattleGMPanelBase)(this)).u_ComAITextTextMeshProUGUI;
					if (!flag3)
					{
						textMeshProUGUI5 = textMeshProUGUI10;
						num = 15;
					}
					else
					{
						textMeshProUGUI5 = textMeshProUGUI10;
						num = 13;
					}
					continue;
				}
				case 11:
					scene = scene2;
					num2 = (((BattleWorldSnapshot)(battleWorldSnapshot)).InBattle ? 1 : 0);
					goto IL_035a;
				case 18:
					if (flag != m_LastHudOpen)
					{
						goto IL_008c;
					}
					goto IL_02d8;
				case 9:
					if (flag3 != m_LastInBattle)
					{
						goto IL_0183;
					}
					goto IL_01b1;
				case 21:
					textMeshProUGUI7 = textMeshProUGUI8;
					text3 = "战斗暂停";
					goto IL_03b2;
				case 1:
					textMeshProUGUI6 = textMeshProUGUI2;
					text2 = "打开Hud";
					goto IL_03de;
				case 4:
					scene = scene2;
					num2 = 0;
					goto IL_035a;
				case 5:
					((GameObject)(((UnityEngine.Component)(((BattleGMPanelBase)(this)).u_ComInputButtonUIButton)).gameObject)).SetActive(((((flag3 ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((BattleGMPanelBase)(this)).u_ComBuffButtonUIButton)).gameObject)).SetActive(((flag3 ? ((byte)1) : ((byte)0))) != 0);
					m_LastInBattle = flag3;
					goto IL_01b1;
				case 15:
					textMeshProUGUI4 = textMeshProUGUI5;
					text = "Open AI";
					goto IL_0386;
				case 13:
					textMeshProUGUI4 = textMeshProUGUI5;
					text = "Close AI";
					goto IL_0386;
				case 8:
					if ((UnityEngine.Object)(((BattleGMPanelBase)(this)).u_ComAITextTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 19;
						continue;
					}
					goto IL_00d7;
				case 14:
				{
					TextMeshProUGUI textMeshProUGUI = ((BattleGMPanelBase)(this)).u_ComTextTextMeshProUGUI_1;
					if (!flag)
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 1;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 12;
					}
					continue;
				}
				case 6:
					{
						m_StateCacheDirty = (byte)(0) != 0;
						return;
					}
					IL_0073:
					num = 16;
					continue;
					IL_0386:
					obj = text;
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 17;
					continue;
					IL_01b1:
					num = 3;
					continue;
					IL_0255:
					num = 0;
					continue;
					IL_035a:
					num3 = num2;
					scene3 = scene;
					num = 7;
					continue;
					IL_00d7:
					num = 5;
					continue;
					IL_008c:
					num = 14;
					continue;
					IL_03b2:
					obj2 = text3;
					textMeshProUGUI9 = textMeshProUGUI7;
					num = 23;
					continue;
					IL_02d8:
					num = 6;
					continue;
					IL_03de:
					obj3 = text2;
					textMeshProUGUI12 = textMeshProUGUI6;
					num = 20;
					continue;
					IL_0183:
					num = 8;
					continue;
				}
				Scene scene5 = BattleGMPanel.CurrentScene();
				TraceRt.ViewEnter((311801444));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene5));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot != null)
				{
					scene2 = scene5;
					num = 11;
				}
				else
				{
					scene2 = scene5;
					num = 4;
				}
			}
		}

		private void OnClickAI()
		{
			int num = 1;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Warning((string)("[BattleGMPanel] OnClickAI 没有战斗场景"));
					return;
				default:
					scene = BattleGMPanel.CurrentScene();
					num = ((scene == null) ? 2 : 0);
					break;
				case 0:
					BattleScriptComponentViewSystem.ToggleAI((Scene)(scene));
					return;
				}
			}
		}

		private void OnClickPause()
		{
			int num = 1;
			Scene scene4 = default;
			Scene scene5 = default;
			Scene scene2 = default;
			object obj = default;
			while (true)
			{
				Scene scene3;
				object obj2;
				switch (num)
				{
				case 3:
					scene3 = scene4;
					obj2 = null;
					goto IL_0059;
				case 0:
					scene3 = scene4;
					obj2 = ((Scene)(scene5)).CurrentScene();
					goto IL_0059;
				case 2:
					{
						Scene scene = scene2;
						bool flag = BattleAPI.IsGmBattlePaused((Scene)(obj));
						BattleAPI.RequestGmBattlePause((Scene)(scene), ((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0059:
					obj = obj2;
					scene2 = scene3;
					num = 2;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene5 = clientScene;
					scene4 = clientScene;
					num = 3;
				}
				else
				{
					scene5 = clientScene;
					scene4 = clientScene;
					num = 0;
				}
			}
		}

		private void OnClickAttr()
		{
			((ETTask)(((BattleGMPanel)(this)).OpenAttrViewAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OpenAttrViewAsync>d__15))]
		private unsafe ETTask OpenAttrViewAsync()
		{
			<OpenAttrViewAsync>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickInput()
		{
			((ETTask)(((BattleGMPanel)(this)).OpenInputViewAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OpenInputViewAsync>d__17))]
		private unsafe ETTask OpenInputViewAsync()
		{
			<OpenInputViewAsync>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickClearAP()
		{
			Scene scene2 = default;
						goto __obf_state_1043_default;
			__obf_state_1043_default:
				scene2 = BattleGMPanel.CurrentScene();
				if (scene2 != null)
				{
					goto __obf_state_1043_2;
				}
				goto IL_002e;
			__obf_state_1043_3:
				Log.Warning((string)("[BattleGMPanel] OnClickClearAP 没有战斗"));
				return;
			__obf_state_1043_2:
				{
					Scene scene3 = scene2;
					TraceRt.ViewEnter((ExprUtility.Multiply((221365887), (1567290276))));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene3));
					TraceRt.ViewExit();
					if (battleWorldSnapshot != null)
					{
						goto __obf_state_1043_1;
					}
					goto IL_002e;
				}
			__obf_state_1043_1:
				{
					Scene scene = scene2;
					int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					TraceRt.ViewEnter((ExprUtility.Multiply((-693471537), (-1441791221))));
					BattleAPI.ClearAP((Scene)(scene), (((byte)num2)) != 0, (((byte)num3)) != 0);
					TraceRt.ViewExit();
					return;
				}
			IL_002e:
				goto __obf_state_1043_3;


		}

		private void OnClickToggleHud()
		{
			bool flag = (uint)BattleScriptComponentViewSystem.GetBattleHudDesiredState((Scene)(YIUIComponent.ClientScene)) > (uint)ExprUtility.Multiply((-1691519837), (0));
			BattleScriptComponentViewSystem.SwitchBattleHud((Scene)(YIUIComponent.ClientScene), ((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void OnClickBuff()
		{
			((ETTask)(((BattleGMPanel)(this)).OpenBuffViewAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OpenBuffViewAsync>d__21))]
		private unsafe ETTask OpenBuffViewAsync()
		{
			<OpenBuffViewAsync>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnsureBattlePausedAsync>d__22))]
		private unsafe ETTask EnsureBattlePausedAsync()
		{
			<EnsureBattlePausedAsync>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickClose()
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
		}
	}
}
