namespace VGame.YIUI.OpinionEntry
{
	[PanelEvent]
	public sealed class OpinionEntryPanel : OpinionEntryPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__7 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0098;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0098;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0098:
							num2 = 3;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
			((UnityEngine.Events.UnityEvent)(((OpinionEntryPanelBase)(this)).u_ComOpenDebugPanelBtnUIDoubleClick.onDoubleClick)).AddListener((UnityAction)(new UnityAction(OnDoubleClick)));
			((UnityEngine.Events.UnityEvent)(((OpinionEntryPanelBase)(this)).u_ComOpenDebugPanelBtnUIDoubleClick.onSingleClick)).AddListener((UnityAction)(new UnityAction(OnClick)));
		}

		private void OnClick()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("OpinionPanel"), (EWindowOpenOption)(0)))).Coroutine();
		}

		private void OnDoubleClick()
		{
			Action<MessageBoxCallbackData> action = (MessageBoxCallbackData data) =>
			{
				int num5 = 1;
				while (true)
				{
					switch (num5)
					{
					default:
						if (data.style != (MessageBoxStyle)(1))
						{
							return;
						}
						break;
					case 0:
					{
						int num6 = ExprUtility.Xor((-2097817526), (-2097817525));
						int num7 = 0;
						TraceRt.ViewEnter((343084701));
						UIHelper.ShowTips((string)("意见反馈入口已关闭"), (TipsMode)(num6), (num7));
						TraceRt.ViewExit();
						((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel((string)("OpinionPanel"), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
						((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
						return;
					}
					}
					num5 = 0;
				}
			};
			int num = 3;
			int num2 = 1;
			int num3 = 1;
			int num4 = 1;
			TraceRt.ViewEnter((1637855907 ^ 0x70BDE4A3));
			UIHelper.ShowMessageBox((string)("确定要关闭意见反馈入口吗？"), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num), (MessageBoxType)(num2), (string)("确定"), (string)("取消"), (((byte)num3)) != 0, (BtnColor)(num4), (System.Action)(null));
			TraceRt.ViewExit();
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

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
