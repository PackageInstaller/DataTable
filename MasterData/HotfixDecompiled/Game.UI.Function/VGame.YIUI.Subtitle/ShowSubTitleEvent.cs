namespace VGame.YIUI.Subtitle
{
	[Event(SceneType.Client)]
	public class ShowSubTitleEvent : AAsyncEvent<Evt_ShowSubTitle>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenSubtitlePanel>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PanelMgr panelMgr;

			public int textID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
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
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fc;
						default:
							eTTask = ((ETTask)(((PanelMgr)(panelMgr)).OpenPanelAsync<SubtitlePanel, int>((textID), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fc;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00fc:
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
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_ShowSubTitle evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 11 : 5);
					ETTask eTTask2 = default;
					PanelMgr panelMgr = default;
					ETTask<BasePanel> eTTask = default;
					SubtitlePanel subtitlePanel = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013b;
						case 8:
							eTTask2 = ((ETTask)(ShowSubTitleEvent.OpenSubtitlePanel((PanelMgr)(panelMgr), (evt.textID)))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_013b;
						case 3:
							eTTask = ((ETTask<BasePanel>)(((PanelMgr)(panelMgr)).GetPanelAsync((string)("SubtitlePanel")))).GetAwaiter();
							if (!((ETTask<BasePanel>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0227;
						case 1:
							((SubtitlePanel)(subtitlePanel)).HideAndDelayClose();
							break;
						case 0:
							((ETTask)(eTTask2)).GetResult();
							break;
						case 12:
							num2 = (evt.isShow ? 8 : 3);
							continue;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 9:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							subtitlePanel = ((ETTask<BasePanel>)(eTTask)).GetResult() as SubtitlePanel;
							if (subtitlePanel != null)
							{
								num2 = 4;
								continue;
							}
							break;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 7 : 2);
							continue;
						case 2:
							panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
							if (panelMgr != null)
							{
								num2 = 12;
								continue;
							}
							break;
						case 4:
							if (((UIBase)(subtitlePanel)).ActiveSelf)
							{
								num2 = 1;
								continue;
							}
							break;
						case 7:
							{
								eTTask = (ETTask<BasePanel>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0227;
							}
							IL_0227:
							num2 = 10;
							continue;
							IL_013b:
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_ShowSubTitle evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenSubtitlePanel>d__1))]
		private unsafe static ETTask OpenSubtitlePanel(PanelMgr panelMgr, int textID)
		{
			<OpenSubtitlePanel>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.panelMgr = panelMgr;
			obj.textID = textID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
