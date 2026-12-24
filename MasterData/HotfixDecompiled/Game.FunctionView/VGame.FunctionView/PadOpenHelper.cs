namespace VGame.FunctionView
{
	public static class PadOpenHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClosePadAndDestroyAsync>d__4 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 7 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("PadPanel"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(16)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01dd;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0069;
						default:
							if (num == ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 6;
							}
							else
							{
								num2 = (UseNewPad ? 4 : 2);
							}
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01dd;
						case 4:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ClosePadNew evt_ClosePadNew = new Evt_ClosePadNew
							{
								Destroy = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
							};
							TraceRt.ViewEnter((340507807));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ClosePadNew));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0069;
						}
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							((ETTask)(eTTask)).GetResult();
							break;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0069:
							num2 = 8;
							continue;
							IL_01dd:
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
		private struct <OpenPadAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int view;

			public string panelName;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 10);
					Scene clientScene = default;
					ETTask eTTask = default;
					ET.EventSystem eventSystem2 = default;
					Scene scene2 = default;
					ref Evt_ShowUIPanel<int> reference2 = default;
					ET.EventSystem eventSystem4 = default;
					Scene scene4 = default;
					ref Evt_ShowUIPanel<int> reference3 = default;
					object obj = default;
					Evt_ShowUIPanel<int> evt_ShowUIPanel = default;
					while (true)
					{
						ET.EventSystem eventSystem;
						Scene scene;
						ref Evt_ShowUIPanel<int> reference;
						string text;
						switch (num2)
						{
						case 5:
							clientScene = YIUIComponent.ClientScene;
							num2 = (UseNewPad ? 3 : 12);
							continue;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0255;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f8;
						case 11:
							eventSystem = eventSystem2;
							scene = scene2;
							reference = ref reference2;
							text = "PadPanel";
							goto IL_0311;
						default:
							num2 = ((num != (1)) ? 5 : 9);
							continue;
						case 2:
						{
							ET.EventSystem eventSystem6 = eventSystem4;
							Scene scene6 = scene4;
							reference3.PanelName = (string)obj;
							evt_ShowUIPanel.p1 = view;
							Evt_ShowUIPanel<int> evt_ShowUIPanel2 = evt_ShowUIPanel;
							TraceRt.ViewEnter((520378461 ^ 0xD405657));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem6)).PublishAsync((Scene)(scene6), (evt_ShowUIPanel2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0255;
						}
						case 12:
						{
							ET.EventSystem eventSystem5 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene5 = clientScene;
							evt_ShowUIPanel = default;
							if (!string.IsNullOrEmpty(panelName))
							{
								reference2 = ref evt_ShowUIPanel;
								scene2 = scene5;
								eventSystem2 = eventSystem5;
								num2 = 6;
							}
							else
							{
								reference2 = ref evt_ShowUIPanel;
								scene2 = scene5;
								eventSystem2 = eventSystem5;
								num2 = 11;
							}
							continue;
						}
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
						{
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene3 = clientScene;
							Evt_OpenPadNew evt_OpenPadNew = new Evt_OpenPadNew
							{
								View = view
							};
							TraceRt.ViewEnter((169737230));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem3)).PublishAsync((Scene)(scene3), (evt_OpenPadNew));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f8;
						}
						case 6:
							eventSystem = eventSystem2;
							scene = scene2;
							reference = ref reference2;
							text = panelName;
							goto IL_0311;
						case 7:
							((ETTask)(eTTask)).GetResult();
							break;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0311:
							obj = text;
							reference3 = ref reference;
							scene4 = scene;
							eventSystem4 = eventSystem;
							num2 = 2;
							continue;
							IL_00f8:
							num2 = 7;
							continue;
							IL_0255:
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
		private struct <OpenPadNewsAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int view;

			public Evt_ShowNewsGroup newsGroup;

			public string panelName;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 6 : 10);
					ET.EventSystem eventSystem5 = default;
					Scene scene5 = default;
					ref Evt_ShowUIPanel<int, Evt_ShowNewsGroup> reference3 = default;
					object obj = default;
					Evt_ShowUIPanel<int, Evt_ShowNewsGroup> evt_ShowUIPanel = default;
					ETTask eTTask = default;
					Scene clientScene = default;
					ET.EventSystem eventSystem2 = default;
					Scene scene2 = default;
					ref Evt_ShowUIPanel<int, Evt_ShowNewsGroup> reference2 = default;
					while (true)
					{
						ET.EventSystem eventSystem;
						Scene scene;
						ref Evt_ShowUIPanel<int, Evt_ShowNewsGroup> reference;
						string text;
						switch (num2)
						{
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 5);
							continue;
						case 3:
						{
							ET.EventSystem eventSystem4 = eventSystem5;
							Scene scene4 = scene5;
							reference3.PanelName = (string)obj;
							evt_ShowUIPanel.p1 = view;
							evt_ShowUIPanel.p2 = newsGroup;
							Evt_ShowUIPanel<int, Evt_ShowNewsGroup> evt_ShowUIPanel2 = evt_ShowUIPanel;
							TraceRt.ViewEnter((488357208));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem4)).PublishAsync((Scene)(scene4), (evt_ShowUIPanel2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0313;
						}
						case 12:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
						{
							ET.EventSystem eventSystem6 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene6 = clientScene;
							Evt_OpenPadNew evt_OpenPadNew = new Evt_OpenPadNew
							{
								View = view,
								HasNewsGroup = ((byte)(1) != 0),
								NewsGroup = newsGroup
							};
							TraceRt.ViewEnter((199773490));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem6)).PublishAsync((Scene)(scene6), (evt_OpenPadNew));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_028f;
						}
						case 7:
							eventSystem = eventSystem2;
							scene = scene2;
							reference = ref reference2;
							text = panelName;
							goto IL_0343;
						case 4:
							((ETTask)(eTTask)).GetResult();
							break;
						case 5:
							clientScene = YIUIComponent.ClientScene;
							num2 = ((!UseNewPad) ? 11 : 0);
							continue;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_028f;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0313;
						case 1:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
						{
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene3 = clientScene;
							evt_ShowUIPanel = default;
							if (!string.IsNullOrEmpty(panelName))
							{
								reference2 = ref evt_ShowUIPanel;
								scene2 = scene3;
								eventSystem2 = eventSystem3;
								num2 = 7;
							}
							else
							{
								reference2 = ref evt_ShowUIPanel;
								scene2 = scene3;
								eventSystem2 = eventSystem3;
								num2 = 8;
							}
							continue;
						}
						case 8:
							eventSystem = eventSystem2;
							scene = scene2;
							reference = ref reference2;
							text = "PadPanel";
							goto IL_0343;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_028f:
							num2 = 4;
							continue;
							IL_0343:
							obj = text;
							reference3 = ref reference;
							scene5 = scene;
							eventSystem5 = eventSystem;
							num2 = 3;
							continue;
							IL_0313:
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

		public static bool UseNewPad = (byte)(1) != 0;

		[AsyncStateMachine(typeof(<OpenPadAsync>d__1))]
		public unsafe static ETTask OpenPadAsync(int view, string panelName = null)
		{
			<OpenPadAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.view = view;
			obj.panelName = panelName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PadOpenHelper.<OpenPadAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenPadNewsAsync>d__2))]
		public unsafe static ETTask OpenPadNewsAsync(int view, Evt_ShowNewsGroup newsGroup, string panelName = null)
		{
			<OpenPadNewsAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.view = view;
			obj.newsGroup = newsGroup;
			obj.panelName = panelName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PadOpenHelper.<OpenPadNewsAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void ClosePad(string panelName = null)
		{
			int num = 2;
			ET.EventSystem eventSystem5 = default;
			Scene scene5 = default;
			ref Evt_CloseUIPanel reference3 = default;
			Scene clientScene = default;
			Evt_CloseUIPanel evt_CloseUIPanel2 = default;
			ET.EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_CloseUIPanel reference = default;
			object panelName2 = default;
			while (true)
			{
				ET.EventSystem eventSystem4;
				Scene scene4;
				ref Evt_CloseUIPanel reference2;
				string text;
				switch (num)
				{
				case 1:
					eventSystem4 = eventSystem5;
					scene4 = scene5;
					reference2 = ref reference3;
					text = "PadPanel";
					goto IL_00e5;
				default:
					clientScene = YIUIComponent.ClientScene;
					num = (UseNewPad ? 4 : 5);
					break;
				case 5:
				{
					ET.EventSystem eventSystem6 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene6 = clientScene;
					evt_CloseUIPanel2 = default;
					if (!string.IsNullOrEmpty(panelName))
					{
						reference3 = ref evt_CloseUIPanel2;
						scene5 = scene6;
						eventSystem5 = eventSystem6;
						num = 0;
					}
					else
					{
						reference3 = ref evt_CloseUIPanel2;
						scene5 = scene6;
						eventSystem5 = eventSystem6;
						num = 1;
					}
					break;
				}
				case 0:
					eventSystem4 = eventSystem5;
					scene4 = scene5;
					reference2 = ref reference3;
					text = panelName;
					goto IL_00e5;
				case 4:
				{
					ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene3 = clientScene;
					TraceRt.ViewEnter((352889271));
					((ET.EventSystem)(eventSystem3)).Publish((Scene)(scene3), (default));
					TraceRt.ViewExit();
					return;
				}
				case 3:
					{
						ET.EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						reference.PanelName = (string)panelName2;
						Evt_CloseUIPanel evt_CloseUIPanel = evt_CloseUIPanel2;
						TraceRt.ViewEnter((85675675));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CloseUIPanel));
						TraceRt.ViewExit();
						return;
					}
					IL_00e5:
					panelName2 = text;
					reference = ref reference2;
					scene2 = scene4;
					eventSystem2 = eventSystem4;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ClosePadAndDestroyAsync>d__4))]
		public unsafe static ETTask ClosePadAndDestroyAsync()
		{
			<ClosePadAndDestroyAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PadOpenHelper.<ClosePadAndDestroyAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
