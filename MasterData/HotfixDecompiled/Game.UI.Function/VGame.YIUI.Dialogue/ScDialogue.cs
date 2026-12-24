namespace VGame.YIUI.Dialogue
{
	public sealed class ScDialogue : ScDialogueBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseSCDialoguePanel>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScDialogue <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScDialogue scDialogue = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005b;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((ScDialogueBase)(scDialogue)).u_ComScDialogueAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_005b;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_005b:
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
		private struct <OnOpenSCDialoguePanel>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScDialogue <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScDialogue scDialogue = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((Animator)(((ScDialogueBase)(scDialogue)).u_ComScDialogueAnimator)).Update((1913848805));
							eTTask = ((ETTask)(((Animator)(((ScDialogueBase)(scDialogue)).u_ComScDialogueAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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

		public void InitSC(DialogueText cfg)
		{
			int num = 4;
			int num2 = default;
			int result = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = 4;
					goto IL_0277;
				case 2:
					num2 = 2;
					goto IL_0277;
				case 0:
					num2 = 3;
					goto IL_0277;
				case 1:
					num = ((result <= ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).SC4) ? 7 : 10);
					break;
				default:
				{
					StoryComponent storyComponent = ((Entity)(((Entity)(YIUIComponent.Instance)).ClientScene())).GetComponent<StoryComponent>();
					string text3 = ((DialogueText)(cfg)).Dialogue;
					text3 = EscapeCharUtil.ToEscape((string)(text3));
					((TMP_Text)(((ScDialogueBase)(this)).u_ComTxt_DialogueTextMeshProUGUI)).text = (string)(((StringReplacer)(storyComponent.StoryStringReplacer)).ReplacePlaceholders((string)(text3)));
					List<string> list = ((DialogueText)(cfg)).UIViewParameter;
					text2 = list[0];
					text = list[ExprUtility.Xor((-2097817526), (-2097817525))];
					int.TryParse(list[2], out result);
					num2 = 1;
					num = ((result > ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).SC1) ? 6 : 9);
					break;
				}
				case 9:
					num2 = 1;
					goto IL_0277;
				case 5:
					num2 = 5;
					goto IL_0277;
				case 8:
					num = ((result <= ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).SC3) ? 0 : 1);
					break;
				case 6:
					num = ((result > ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).SC2) ? 8 : 2);
					break;
				case 10:
					if (result <= ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).SC5)
					{
						num = 5;
						break;
					}
					num2 = 6;
					goto IL_0277;
				case 3:
					{
						((UIStateBinder)(((ScDialogueBase)(this)).u_ComColorlevelmodelswitch)).ApplyState((ExprUtility.Subtract((num2), (1))));
						((TMP_Text)(((ScDialogueBase)(this)).u_ComTxt_InfoTextMeshProUGUI)).text = (string)(text);
						((Item_CharaHead_2)(((ScDialogueBase)(this)).u_UIItem_CharaHead_2)).UpdateName((string)(EscapeCharUtil.ToEscape((string)(((DialogueText)(cfg)).SpeakerName))));
						((Item_CharaHead_2)(((ScDialogueBase)(this)).u_UIItem_CharaHead_2)).UpdateIcon((string)(text2));
						return;
					}
					IL_0277:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnCloseSCDialoguePanel>d__1))]
		public unsafe ETTask OnCloseSCDialoguePanel()
		{
			<OnCloseSCDialoguePanel>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenSCDialoguePanel>d__2))]
		public unsafe ETTask OnOpenSCDialoguePanel()
		{
			<OnOpenSCDialoguePanel>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
