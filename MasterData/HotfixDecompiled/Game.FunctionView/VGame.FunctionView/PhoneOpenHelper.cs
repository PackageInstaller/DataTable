namespace VGame.FunctionView
{
	public static class PhoneOpenHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClosePhoneAndDestroyAsync>d__4 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							if (num == (1))
							{
								num2 = 6;
							}
							else
							{
								num2 = ((!UseNewPhone) ? 3 : 4);
							}
							continue;
						case 3:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("PhonePanel"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(16)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_012d;
						case 4:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ClosePhoneNew evt_ClosePhoneNew = new Evt_ClosePhoneNew
							{
								Destroy = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
							};
							TraceRt.ViewEnter((ExprUtility.Xor((-484665019), (-221517673))));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ClosePhoneNew));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_014d;
						}
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012d;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014d;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_014d:
							num2 = 5;
							continue;
							IL_012d:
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
		private struct <OpenPhoneAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int directoryId;

			public bool showSkip;

			public OpenPhoneExtentParams extentParams;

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
					int num2 = ((num == 0) ? 11 : 8);
					ETTask eTTask = default;
					ET.EventSystem eventSystem5 = default;
					Scene scene5 = default;
					ref Evt_ShowUIPanel<int, bool, OpenPhoneExtentParams> reference3 = default;
					object obj = default;
					Evt_ShowUIPanel<int, bool, OpenPhoneExtentParams> evt_ShowUIPanel = default;
					Scene clientScene = default;
					ET.EventSystem eventSystem2 = default;
					Scene scene2 = default;
					ref Evt_ShowUIPanel<int, bool, OpenPhoneExtentParams> reference2 = default;
					while (true)
					{
						ET.EventSystem eventSystem;
						Scene scene;
						ref Evt_ShowUIPanel<int, bool, OpenPhoneExtentParams> reference;
						string text;
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
						{
							ET.EventSystem eventSystem4 = eventSystem5;
							Scene scene4 = scene5;
							reference3.PanelName = (string)obj;
							evt_ShowUIPanel.p1 = directoryId;
							evt_ShowUIPanel.p2 = showSkip;
							evt_ShowUIPanel.p3 = extentParams;
							Evt_ShowUIPanel<int, bool, OpenPhoneExtentParams> evt_ShowUIPanel2 = evt_ShowUIPanel;
							TraceRt.ViewEnter((19745744));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem4)).PublishAsync((Scene)(scene4), (evt_ShowUIPanel2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0298;
						}
						default:
							num2 = ((num == (1)) ? 1 : 7);
							continue;
						case 7:
							clientScene = YIUIComponent.ClientScene;
							num2 = (UseNewPhone ? 3 : 9);
							continue;
						case 2:
							eventSystem = eventSystem2;
							scene = scene2;
							reference = ref reference2;
							text = "PhonePanel";
							goto IL_0339;
						case 12:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
						{
							ET.EventSystem eventSystem6 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene6 = clientScene;
							evt_ShowUIPanel = default;
							if (!string.IsNullOrEmpty(panelName))
							{
								reference2 = ref evt_ShowUIPanel;
								scene2 = scene6;
								eventSystem2 = eventSystem6;
								num2 = 6;
							}
							else
							{
								reference2 = ref evt_ShowUIPanel;
								scene2 = scene6;
								eventSystem2 = eventSystem6;
								num2 = 2;
							}
							continue;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0298;
						case 10:
							((ETTask)(eTTask)).GetResult();
							break;
						case 3:
						{
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene3 = clientScene;
							Evt_OpenPhoneNew evt_OpenPhoneNew = new Evt_OpenPhoneNew
							{
								DirectoryId = directoryId,
								ShowSkip = showSkip,
								ExtentParams = extentParams
							};
							TraceRt.ViewEnter((463614984));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem3)).PublishAsync((Scene)(scene3), (evt_OpenPhoneNew));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_02a4;
						}
						case 6:
							eventSystem = eventSystem2;
							scene = scene2;
							reference = ref reference2;
							text = panelName;
							goto IL_0339;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02a4;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_02a4:
							num2 = 10;
							continue;
							IL_0339:
							obj = text;
							reference3 = ref reference;
							scene5 = scene;
							eventSystem5 = eventSystem;
							num2 = 4;
							continue;
							IL_0298:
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

		public static bool UseNewPhone = (byte)(1) != 0;

		public static void OpenPhone()
		{
			int num = 2;
			Scene clientScene = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene2 = clientScene;
					Evt_OpenPhoneNew evt_OpenPhoneNew = new Evt_OpenPhoneNew
					{
						ShowSkip = ((byte)(1) != 0)
					};
					TraceRt.ViewEnter((142719834));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene2), (evt_OpenPhoneNew));
					TraceRt.ViewExit();
					return;
				}
				default:
					clientScene = YIUIComponent.ClientScene;
					num = (UseNewPhone ? 0 : 1);
					break;
				case 1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = clientScene;
					Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
					{
						PanelName = "PhonePanel"
					};
					TraceRt.ViewEnter((309779594));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<OpenPhoneAsync>d__2))]
		public unsafe static ETTask OpenPhoneAsync(int directoryId, bool showSkip, OpenPhoneExtentParams extentParams, string panelName = null)
		{
			<OpenPhoneAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.directoryId = directoryId;
			obj.showSkip = showSkip;
			obj.extentParams = extentParams;
			obj.panelName = panelName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PhoneOpenHelper.<OpenPhoneAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void ClosePhone(string panelName = null)
		{
			int num = 3;
			ET.EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_CloseUIPanel reference3 = default;
			Scene clientScene = default;
			Evt_CloseUIPanel evt_CloseUIPanel2 = default;
			ET.EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_CloseUIPanel reference = default;
			object panelName2 = default;
			while (true)
			{
				ET.EventSystem eventSystem3;
				Scene scene3;
				ref Evt_CloseUIPanel reference2;
				string text;
				switch (num)
				{
				case 4:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					text = panelName;
					goto IL_00e5;
				case 5:
				{
					ET.EventSystem eventSystem6 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene6 = clientScene;
					evt_CloseUIPanel2 = default;
					if (!string.IsNullOrEmpty(panelName))
					{
						reference3 = ref evt_CloseUIPanel2;
						scene4 = scene6;
						eventSystem4 = eventSystem6;
						num = 4;
					}
					else
					{
						reference3 = ref evt_CloseUIPanel2;
						scene4 = scene6;
						eventSystem4 = eventSystem6;
						num = 0;
					}
					break;
				}
				case 0:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					text = "PhonePanel";
					goto IL_00e5;
				case 1:
				{
					ET.EventSystem eventSystem5 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene5 = clientScene;
					TraceRt.ViewEnter((128955614));
					((ET.EventSystem)(eventSystem5)).Publish((Scene)(scene5), (default));
					TraceRt.ViewExit();
					return;
				}
				default:
					clientScene = YIUIComponent.ClientScene;
					num = ((!UseNewPhone) ? 5 : 1);
					break;
				case 2:
					{
						ET.EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						reference.PanelName = (string)panelName2;
						Evt_CloseUIPanel evt_CloseUIPanel = evt_CloseUIPanel2;
						TraceRt.ViewEnter((26329874));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CloseUIPanel));
						TraceRt.ViewExit();
						return;
					}
					IL_00e5:
					panelName2 = text;
					reference = ref reference2;
					scene2 = scene3;
					eventSystem2 = eventSystem3;
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ClosePhoneAndDestroyAsync>d__4))]
		public unsafe static ETTask ClosePhoneAndDestroyAsync()
		{
			<ClosePhoneAndDestroyAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PhoneOpenHelper.<ClosePhoneAndDestroyAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
