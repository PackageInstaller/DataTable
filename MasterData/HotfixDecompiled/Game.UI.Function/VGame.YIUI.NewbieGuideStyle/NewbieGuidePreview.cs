namespace VGame.YIUI.NewbieGuideStyle
{
	public static class NewbieGuidePreview
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenThenRefresh>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStyleData data;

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
					NewbieGuideStylePanel newbieGuideStylePanel = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							NewbieGuideStylePanel newbieGuideStylePanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<NewbieGuideStylePanel>();
							if (newbieGuideStylePanel2 == null)
							{
								newbieGuideStylePanel = newbieGuideStylePanel2;
								num2 = 0;
							}
							else
							{
								newbieGuideStylePanel = newbieGuideStylePanel2;
								num2 = 4;
							}
							continue;
						}
						default:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<NewbieGuideStylePanel, NewbieGuideStyleData>((NewbieGuideStyleData)(data), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00fd;
						case 0:
							break;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fd;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							{
								((NewbieGuideStylePanel)(newbieGuideStylePanel)).PreviewRefresh((NewbieGuideStyleData)(data));
								break;
							}
							IL_00fd:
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

		public static bool RuntimeReady
		{
			get
			{
								goto __obf_state_485_default;
				__obf_state_485_default:
					if (YIUIFramework.Singleton<PanelMgr>.Exist)
					{
						goto __obf_state_485_2;
					}
					goto IL_005d;
				__obf_state_485_3:
					return PanelMgr.BindInit;
				__obf_state_485_2:
					if (YIUIFramework.Singleton<PanelMgr>.Inst != null)
					{
						goto __obf_state_485_3;
					}
					goto IL_005d;
				__obf_state_485_1:
					{
						return (byte)(0) != 0;
					}
				IL_005d:
					goto __obf_state_485_1;


			}
		}

		public static bool IsOpen
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<NewbieGuideStylePanel>((((byte)(1))) != 0);
					case 1:
						return (byte)(0) != 0;
					}
					num = ((!YIUIFramework.Singleton<PanelMgr>.Exist) ? 1 : 2);
				}
			}
		}

		public static string HighlightPanel { get; private set; }

		public static string HighlightPath { get; private set; }

		public static void OpenOrRefresh(NewbieGuideStyleData data)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<NewbieGuideStylePanel>((((byte)(1))) != 0)) ? 1 : 3);
					continue;
				case 3:
					((NewbieGuideStylePanel)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<NewbieGuideStylePanel>())).PreviewRefresh((NewbieGuideStyleData)(data));
					return;
				case 1:
					((ETTask)(NewbieGuidePreview.OpenThenRefresh((NewbieGuideStyleData)(data)))).Coroutine();
					return;
				}
				if (NewbieGuidePreview.RuntimeReady)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OpenThenRefresh>d__5))]
		private unsafe static ETTask OpenThenRefresh(NewbieGuideStyleData data)
		{
			<OpenThenRefresh>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void SetPreviewHighlight(string panelName, string relPath)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<NewbieGuideStylePanel>((((byte)(1))) != 0))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((NewbieGuideStylePanel)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<NewbieGuideStylePanel>())).SetPreviewHighlight((string)(panelName), (string)(relPath));
					return;
				}
				NewbieGuidePreview.HighlightPanel = (string)(panelName);
				NewbieGuidePreview.HighlightPath = (string)(relPath);
				if (YIUIFramework.Singleton<PanelMgr>.Exist)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void Close()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!YIUIFramework.Singleton<PanelMgr>.Exist)
					{
						return;
					}
					break;
				case 1:
					((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel<NewbieGuideStylePanel>((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
					return;
				}
				num = 1;
			}
		}
	}
}
