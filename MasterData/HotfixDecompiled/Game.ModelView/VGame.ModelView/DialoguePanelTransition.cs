namespace VGame.ModelView
{
	public static class DialoguePanelTransition
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BeginShow>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public string panelName;

			private int <gen>5__2;

			private int <frames>5__3;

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
					int num2 = ((num == 0) ? 10 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = (DialoguePanelTransition.IsManaged((string)(panelName)) ? 12 : 2);
							continue;
						case 9:
							flag = (byte)(0) != 0;
							break;
						case 3:
							if (ET.Singleton<TimerComponent>.Instance != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d1;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 6:
							if (!string.IsNullOrEmpty(DialoguePanelTransition.GetBlockingPanel((string)(panelName))))
							{
								num2 = 3;
								continue;
							}
							goto IL_00d1;
						case 11:
							num2 = ((<gen>5__2 == _showGen) ? 6 : 9);
							continue;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_020b;
						case 12:
							<gen>5__2 = (_showGen += 1);
							<frames>5__3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_020b;
						case 8:
						{
							int num3 = <frames>5__3;
							<frames>5__3 = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
							if (num3 < 600)
							{
								num2 = 11;
								continue;
							}
							goto IL_00d1;
						}
						case 0:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00eb;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00eb;
						case 4:
							{
								flag = <gen>5__2 == _showGen;
								break;
							}
							IL_00eb:
							num2 = 1;
							continue;
							IL_020b:
							num2 = 8;
							continue;
							IL_00d1:
							num2 = 4;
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

		private static readonly string[] ManagedPanels;

		private static int _showGen;

		private const int MaxWaitFrames = 600;

		private static bool IsManaged(string panelName)
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!string.IsNullOrEmpty(panelName)) ? 2 : 5);
					break;
				case 2:
					num2 = 0;
					goto IL_0079;
				case 4:
					num = ((num2 < ManagedPanels.Length) ? 0 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 0:
					num = ((ManagedPanels[num2] == panelName) ? 3 : 7);
					break;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0079;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_0079:
					num = 4;
					break;
				}
			}
		}

		private static string GetBlockingPanel(string target)
		{
			int num2 = default;
			string text = default;
			PanelMgr panelMgr = default;
						goto __obf_state_941_default;
			__obf_state_941_0:
				if (num2 < ManagedPanels.Length)
				{
					goto __obf_state_941_3;
				}
				return null;
			__obf_state_941_5:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00ba;
			__obf_state_941_3:
				text = ManagedPanels[num2];
				if (!(text == target))
				{
					goto __obf_state_941_2;
				}
				goto IL_006b;
			__obf_state_941_2:
				if (((PanelMgr)(panelMgr)).HasOpened((string)(text), (((byte)(1))) != 0))
				{
					return text;
				}
				goto IL_006b;
			__obf_state_941_1:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00ba;
			__obf_state_941_default:
				{
					panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
					if (panelMgr != null)
					{
						goto __obf_state_941_1;
					}
					return null;
				}
			IL_006b:
				goto __obf_state_941_5;
			IL_00ba:
				goto __obf_state_941_0;


		}

		[AsyncStateMachine(typeof(<BeginShow>d__5))]
		public unsafe static ETTask<bool> BeginShow(string panelName)
		{
			<BeginShow>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.panelName = panelName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DialoguePanelTransition.<BeginShow>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void Reset()
		{
			_showGen = ExprUtility.Add((_showGen), (1));
		}

		static DialoguePanelTransition()
		{
			string[] array = new string[2];
			array[ExprUtility.Multiply((-1691519837), (0))] = "DialoguePanel";
			array[1] = "GalgameDialoguePanel";
			ManagedPanels = array;
		}
	}
}
