namespace VGame.YIUI.DebugSetCultivationContent
{
	[PanelEvent]
	public sealed class DebugSetCultivationContentPanel : DebugSetCultivationContentPanelBase
	{
		private enum ParseResult
		{
			Skip,
			Valid,
			Invalid
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass16_0
		{
			public int sid;

			internal bool <SendInquiryChainAsync>b__0(cfg.Cultivation.CInquiryStory x)
			{
				return ((cfg.Cultivation.CInquiryStory)(x)).UnlockTaskID == sid;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HandleConfirmAsync>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DebugSetCultivationContentPanel <>4__this;

			private ParseResult <parseCL>5__2;

			private int <clPool>5__3;

			private int <clIdx>5__4;

			private ParseResult <parseBY>5__5;

			private int <byPool>5__6;

			private int <byIdx>5__7;

			private cfg.Cultivation.CInquiryTask <researchTask>5__8;

			private int <liveSubtype>5__9;

			private int <>7__wrap9;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DebugSetCultivationContentPanel debugSetCultivationContentPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						3 => 36, 
						0 => 17, 
						5 => 20, 
						8 => 40, 
						2 => 24, 
						4 => 12, 
						1 => 46, 
						7 => 39, 
						6 => 1, 
						_ => 7, 
					};
					ETTask<int> eTTask = default;
					int num3 = default;
					string text2 = default;
					int result = default;
					ParseResult parseResult = default;
					int num9 = default;
					int num7 = default;
					int num8 = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 68:
							num = (<>1__state = 8);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 62:
							num2 = ((<parseCL>5__2 == (ParseResult)2) ? 19 : 51);
							continue;
						case 8:
							<>7__wrap9 = num3;
							eTTask = ((ETTask<int>)(((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).SendMustSuccessAsync((2), (<liveSubtype>5__9), (1)))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 33;
								continue;
							}
							goto IL_0930;
						case 55:
							<>7__wrap9 = num3;
							eTTask = ((ETTask<int>)(((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).SendMustSuccessAsync((ExprUtility.Add((2018297415), (-2018297411))), (1), (ExprUtility.Xor((-2097817526), (-2097817525)))))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 38;
								continue;
							}
							goto IL_0db0;
						case 60:
							<>7__wrap9 = num3;
							eTTask = ((ETTask<int>)(((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).SendMustSuccessAsync((ExprUtility.Add((2018297415), (-2018297411))), (0), (1)))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_04a7;
						case 63:
						{
							int num6 = ((ETTask<int>)(eTTask)).GetResult();
							num3 = <>7__wrap9 + num6;
							goto IL_0a44;
						}
						case 61:
							if (text2 != "0")
							{
								num2 = 50;
								continue;
							}
							goto IL_09d4;
						case 51:
							num2 = ((<parseBY>5__5 != (ParseResult)2) ? 54 : 66);
							continue;
						case 29:
						{
							int num6 = ((ETTask<int>)(eTTask)).GetResult();
							num3 = <>7__wrap9 + num6;
							goto IL_093c;
						}
						case 65:
							((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).ShowErrorTip((string)(ZString.Concat((string)("调查任务 ID 不存在: "), (result))));
							break;
						case 67:
							if (((cfg.Cultivation.CInquiryTask)(<researchTask>5__8)).InquiryTaskType != (cfg.Cultivation.EInquiryTaskType)2)
							{
								num2 = 10;
								continue;
							}
							goto IL_09d4;
						case 47:
							<>7__wrap9 = num3;
							eTTask = ((ETTask<int>)(((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).SendMustSuccessAsync((4), (2), (1)))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 52;
								continue;
							}
							goto IL_07ee;
						case 41:
							((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).ShowErrorTip((string)("调查任务 ID 必须是数字"));
							break;
						case 64:
							if (<parseBY>5__5 == (ParseResult)(1))
							{
								num2 = 14;
								continue;
							}
							goto IL_093c;
						case 12:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0db0;
						case 15:
							if (((Toggle)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_TNToggle)).isOn)
							{
								num2 = 60;
								continue;
							}
							goto IL_038e;
						case 1:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0930;
						case 53:
						{
							int num6 = ((ETTask<int>)(eTTask)).GetResult();
							num3 = <>7__wrap9 + num6;
							goto IL_0764;
						}
						case 33:
							num = (<>1__state = 6);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 23:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 44:
							if (<parseCL>5__2 == (ParseResult)(1))
							{
								num2 = 11;
								continue;
							}
							goto IL_052e;
						case 56:
							<researchTask>5__8 = ((cfg.Cultivation.TbInquiryTask)(((Tables)(CfgManager.tables)).TbInquiryTask)).GetOrDefault((result));
							num2 = ((<researchTask>5__8 != null) ? 67 : 65);
							continue;
						case 50:
							if (int.TryParse(text2, out result))
							{
								num2 = 0;
								continue;
							}
							goto IL_07c1;
						case 39:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0906;
						case 36:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04a7;
						case 34:
							<>7__wrap9 = num3;
							eTTask = ((ETTask<int>)(((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).SendCmdAsync((string)(ZString.Concat((string)("gm:CultivateModifyCurrentLiveSubType("), (<liveSubtype>5__9), (string)(")")))))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 45;
								continue;
							}
							goto IL_0906;
						case 42:
							if (((Toggle)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_LiveToggle)).isOn)
							{
								num2 = 59;
								continue;
							}
							goto IL_0764;
						case 35:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							if (parseResult == (ParseResult)(1))
							{
								num2 = 30;
								continue;
							}
							goto IL_0642;
						case 40:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0483;
						case 9:
							obj2 = ((TMP_InputField)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_ResearchInput_Rand)).text.Trim();
							goto IL_0ff6;
						case 3:
							if (((Toggle)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_LiveToggle)).isOn)
							{
								num2 = 18;
								continue;
							}
							goto IL_09c8;
						case 6:
							if (num9 < LiveSubtypeValues.Length)
							{
								num2 = 13;
								continue;
							}
							goto IL_0cfd;
						case 18:
							((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).ShowErrorTip((string)("勾了直播必定大成功就必须在下拉框选择直播子类型"));
							break;
						case 5:
							((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).ShowErrorTip((string)("体能演出组格式应为 poolId,idx 或留空"));
							break;
						case 48:
						{
							int num6 = ((ETTask<int>)(eTTask)).GetResult();
							num3 = <>7__wrap9 + num6;
							goto IL_04b3;
						}
						case 17:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0c35;
						case 52:
							num = (<>1__state = 5);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 54:
							result = 0;
							<researchTask>5__8 = null;
							if (((TMP_InputField)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_ResearchInput_Rand)).text == null)
							{
								obj2 = null;
								goto IL_0ff6;
							}
							num2 = 9;
							continue;
						case 69:
						{
							int num6 = ((ETTask<int>)(eTTask)).GetResult();
							num3 = <>7__wrap9 + num6;
							goto IL_074c;
						}
						case 21:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 27:
							<>7__wrap9 = num3;
							eTTask = ((ETTask<int>)(((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).SendInquiryChainAsync((cfg.Cultivation.CInquiryTask)(<researchTask>5__8)))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 68;
								continue;
							}
							goto IL_0483;
						case 19:
							((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).ShowErrorTip((string)("策略演出组格式应为 poolId,idx 或留空"));
							break;
						case 13:
							<liveSubtype>5__9 = LiveSubtypeValues[num9];
							goto IL_0cfd;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							<>7__wrap9 = num3;
							eTTask = ((ETTask<int>)(((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).SendStoryLogicAsync((4), (1), (<byPool>5__6), (<byIdx>5__7)))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 21;
								continue;
							}
							goto IL_0268;
						case 32:
							if (<researchTask>5__8 != null)
							{
								num2 = 27;
								continue;
							}
							goto IL_04b3;
						case 22:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 46:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0268;
						case 20:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_07ee;
						case 38:
							num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 37:
							<liveSubtype>5__9 = -1;
							num9 = ((TMP_Dropdown)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_LiveDropdownTMP_Dropdown)).value;
							if (num9 >= 0)
							{
								num2 = 6;
								continue;
							}
							goto IL_0cfd;
						case 45:
							num = (<>1__state = 7);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 66:
							((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).ShowErrorTip((string)("表演演出组格式应为 poolId,idx 或留空"));
							break;
						case 24:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0c91;
						case 59:
							if (<liveSubtype>5__9 >= 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_0764;
						case 26:
						{
							int num6 = ((ETTask<int>)(eTTask)).GetResult();
							num3 = <>7__wrap9 + num6;
							goto IL_052e;
						}
						case 25:
							if (<liveSubtype>5__9 < 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_09c8;
						default:
							((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).HideErrorTip();
							parseResult = DebugSetCultivationContentPanel.TryParsePoolIdx((TMP_InputField)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_TNInput_Rand), out num7, out num8);
							<parseCL>5__2 = DebugSetCultivationContentPanel.TryParsePoolIdx((TMP_InputField)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_CLInput_Rand), out <clPool>5__3, out <clIdx>5__4);
							<parseBY>5__5 = DebugSetCultivationContentPanel.TryParsePoolIdx((TMP_InputField)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_BYInput_Rand), out <byPool>5__6, out <byIdx>5__7);
							num2 = ((parseResult != (ParseResult)2) ? 62 : 5);
							continue;
						case 58:
							if (((Toggle)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_BYToggle)).isOn)
							{
								num2 = 55;
								continue;
							}
							goto IL_074c;
						case 16:
						{
							int num6 = ((ETTask<int>)(eTTask)).GetResult();
							num3 = <>7__wrap9 + num6;
							goto IL_038e;
						}
						case 30:
							<>7__wrap9 = num3;
							eTTask = ((ETTask<int>)(((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).SendStoryLogicAsync((4), (0), (num7), (num8)))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0c35;
						case 43:
						{
							int num6 = ((ETTask<int>)(eTTask)).GetResult();
							num3 = <>7__wrap9 + num6;
							goto IL_0f38;
						}
						case 28:
							if (((Toggle)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_CLToggle)).isOn)
							{
								num2 = 47;
								continue;
							}
							goto IL_0f38;
						case 11:
							<>7__wrap9 = num3;
							eTTask = ((ETTask<int>)(((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).SendStoryLogicAsync((4), (2), (<clPool>5__3), (<clIdx>5__4)))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 22;
								continue;
							}
							goto IL_0c91;
						case 49:
						{
							int num6 = ((ETTask<int>)(eTTask)).GetResult();
							num3 = <>7__wrap9 + num6;
							goto IL_0642;
						}
						case 57:
							text2 = (string)obj;
							if (!string.IsNullOrEmpty(text2))
							{
								num2 = 61;
								continue;
							}
							goto IL_09d4;
						case 10:
							((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).ShowErrorTip((string)(ZString.Concat((string)("ID "), (result), (string)(" 不是调查剧情任务（type="), ((int)((cfg.Cultivation.CInquiryTask)(<researchTask>5__8)).InquiryTaskType), (string)("）"))));
							break;
						case 31:
							if (<liveSubtype>5__9 >= 0)
							{
								num2 = 34;
								continue;
							}
							goto IL_0a44;
						case 0:
							if (result > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 56;
								continue;
							}
							goto IL_07c1;
						case 4:
							{
								string text = ZString.Concat((string)("已下发 "), (num3), (string)(" 条 GM；回主界面再进入养成生效"));
								int num4 = 0;
								int num5 = 0;
								TraceRt.ViewEnter((406714304));
								UIHelper.ShowTips((string)(text), (TipsMode)(num4), (num5));
								TraceRt.ViewExit();
								((BasePanel)(debugSetCultivationContentPanel)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
								break;
							}
							IL_0764:
							num2 = 31;
							continue;
							IL_0930:
							num2 = 53;
							continue;
							IL_038e:
							num2 = 58;
							continue;
							IL_0f38:
							num2 = 42;
							continue;
							IL_04a7:
							num2 = 16;
							continue;
							IL_0c91:
							num2 = 26;
							continue;
							IL_07ee:
							num2 = 43;
							continue;
							IL_0268:
							num2 = 29;
							continue;
							IL_074c:
							num2 = 28;
							continue;
							IL_093c:
							num2 = 44;
							continue;
							IL_0c35:
							num2 = 49;
							continue;
							IL_04b3:
							num2 = 4;
							continue;
							IL_0cfd:
							num2 = 25;
							continue;
							IL_0db0:
							num2 = 69;
							continue;
							IL_09c8:
							num2 = 35;
							continue;
							IL_0ff6:
							obj = obj2;
							num2 = 57;
							continue;
							IL_0483:
							num2 = 48;
							continue;
							IL_0642:
							num2 = 64;
							continue;
							IL_0906:
							num2 = 63;
							continue;
							IL_09d4:
							num2 = 37;
							continue;
							IL_07c1:
							num2 = 41;
							continue;
							IL_0a44:
							num2 = 32;
							continue;
							IL_052e:
							num2 = 15;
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
					<researchTask>5__8 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<researchTask>5__8 = null;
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
		private struct <OnOpen>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DebugSetCultivationContentPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DebugSetCultivationContentPanel debugSetCultivationContentPanel = <>4__this;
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
							((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).HideErrorTip();
							eTTask = ((ETTask)(((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).RefreshDisplay())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_009f;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009f;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_009f:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshDisplay>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DebugSetCultivationContentPanel <>4__this;

			private CultivationComponent <cult>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DebugSetCultivationContentPanel debugSetCultivationContentPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 10 : 8);
					TextMeshProUGUI textMeshProUGUI3 = default;
					int num3 = default;
					Scene clientScene = default;
					ref <RefreshDisplay>d__8 reference = default;
					ETTask<bool> eTTask = default;
					ref <RefreshDisplay>d__8 reference2 = default;
					object obj2 = default;
					TextMeshProUGUI textMeshProUGUI = default;
					object obj = default;
					while (true)
					{
						TextMeshProUGUI textMeshProUGUI4;
						string text;
						ref <RefreshDisplay>d__8 reference3;
						object obj3;
						switch (num2)
						{
						case 3:
							textMeshProUGUI4 = textMeshProUGUI3;
							text = ZString.Concat((string)("当前日程ID: "), (num3));
							goto IL_0319;
						case 4:
							textMeshProUGUI4 = textMeshProUGUI3;
							text = "当前日程ID: 未设置";
							goto IL_0319;
						default:
							((TMP_Dropdown)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_LiveDropdownTMP_Dropdown)).ClearOptions();
							((TMP_Dropdown)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_LiveDropdownTMP_Dropdown)).AddOptions((List<TMP_Dropdown.OptionData>)(new List<TMP_Dropdown.OptionData>
							{
								new TMP_Dropdown.OptionData("不修改"),
								new TMP_Dropdown.OptionData("杂谈回"),
								new TMP_Dropdown.OptionData("游戏回"),
								new TMP_Dropdown.OptionData("才艺回")
							}));
							((TMP_Dropdown)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_LiveDropdownTMP_Dropdown)).value = (0);
							((TMP_Dropdown)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_LiveDropdownTMP_Dropdown)).RefreshShownValue();
							num3 = 0;
							clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								reference = ref this;
								num2 = 5;
							}
							else
							{
								reference = ref this;
								num2 = 11;
							}
							continue;
						case 0:
							num3 = ((CultivationComponent)(<cult>5__2)).GetScheduleID();
							if (num3 == 0)
							{
								num2 = 12;
								continue;
							}
							goto IL_0202;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							reference3 = ref reference;
							obj3 = null;
							goto IL_02ed;
						case 10:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007a;
						case 11:
							reference3 = ref reference;
							obj3 = ((Entity)(clientScene)).CultivationComp();
							goto IL_02ed;
						case 12:
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(<cult>5__2)).NetworkComp())).RequestCultivateInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_007a;
						case 1:
							reference2.<cult>5__2 = (CultivationComponent)obj2;
							if (<cult>5__2 != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0202;
						case 9:
						{
							TextMeshProUGUI textMeshProUGUI2 = ((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_CurrentDateID;
							if (num3 <= 0)
							{
								textMeshProUGUI3 = textMeshProUGUI2;
								num2 = 4;
							}
							else
							{
								textMeshProUGUI3 = textMeshProUGUI2;
								num2 = 3;
							}
							continue;
						}
						case 2:
							((ETTask<bool>)(eTTask)).GetResult();
							num3 = ((CultivationComponent)(<cult>5__2)).GetScheduleID();
							goto IL_0202;
						case 7:
							{
								((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
								((TMP_Text)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_LiveText)).text = (string)("当前直播: 未设置");
								((TMP_InputField)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_TNInput_Rand)).text = (string)(string.Empty);
								((TMP_InputField)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_CLInput_Rand)).text = (string)(string.Empty);
								((TMP_InputField)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_BYInput_Rand)).text = (string)(string.Empty);
								((TMP_InputField)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_ResearchInput_Rand)).text = (string)(string.Empty);
								((Toggle)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_TNToggle)).isOn = (((byte)(0))) != 0;
								((Toggle)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_CLToggle)).isOn = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
								((Toggle)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_BYToggle)).isOn = (((byte)(0))) != 0;
								((Toggle)(((DebugSetCultivationContentPanelBase)(debugSetCultivationContentPanel)).u_ComU_LiveToggle)).isOn = (((byte)(0))) != 0;
								break;
							}
							IL_0202:
							num2 = 9;
							continue;
							IL_0319:
							obj = text;
							textMeshProUGUI = textMeshProUGUI4;
							num2 = 7;
							continue;
							IL_007a:
							num2 = 2;
							continue;
							IL_02ed:
							obj2 = obj3;
							reference2 = ref reference3;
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
					<cult>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<cult>5__2 = null;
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
		private struct <SendCmdAsync>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<int> <>t__builder;

			public string cmd;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				int num4;
				try
				{
					int num2 = ((num == 0) ? 11 : 5);
					int num3 = default;
					IResp resp = default;
					string text = default;
					NetworkResult<ZoneGmCmdResp> networkResult = default;
					ETTask<NetworkResult<ZoneGmCmdResp>> eTTask = default;
					NetworkComponent networkComponent = default;
					Scene clientScene = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 10:
							num3 = ((RetInfo)(((IResp)(resp)).RetInfo)).RetCode;
							text = ((RetInfo)(((IResp)(resp)).RetInfo)).RetMsg;
							goto IL_026a;
						case 8:
							Log.Warning((string)(ZString.Concat((string)("[DebugSetCultivationContent] NetworkComponent 不存在，跳过: "), (string)(cmd))));
							num4 = 0;
							break;
						case 9:
							networkResult = ((ETTask<NetworkResult<ZoneGmCmdResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneGmCmdResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 6 : 4);
							continue;
						case 2:
						{
							ZoneGmCmdReq zoneGmCmdReq = new ZoneGmCmdReq();
							((ZoneGmCmdReq)(zoneGmCmdReq)).LuaString = (string)(cmd);
							ZoneGmCmdReq zoneGmCmdReq2 = zoneGmCmdReq;
							eTTask = ((ETTask<NetworkResult<ZoneGmCmdResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneGmCmdResp>(((uint)(51384325)), (IMsg)(zoneGmCmdReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneGmCmdResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01a6;
						}
						case 4:
							num4 = ExprUtility.Xor((-2097817526), (-2097817525));
							break;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							Log.Info((string)(ZString.Concat((string)("[DebugSetCultivationContent] 下发: "), (string)(cmd))));
							clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								obj2 = null;
								goto IL_02ff;
							}
							num2 = 7;
							continue;
						case 6:
							num3 = 0;
							text = string.Empty;
							resp = ((NetworkResult<ZoneGmCmdResp>*)((nint)(&networkResult)))->Data;
							if (resp != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_026a;
						case 11:
							eTTask = (ETTask<NetworkResult<ZoneGmCmdResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a6;
						case 7:
							obj2 = ((Entity)(clientScene)).GetComponent<NetworkComponent>();
							goto IL_02ff;
						case 0:
							if (((IResp)(resp)).RetInfo != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_026a;
						case 3:
							networkComponent = (NetworkComponent)obj;
							num2 = ((networkComponent == null) ? 8 : 2);
							continue;
						case 12:
							{
								Log.Warning((string)(ZString.Format((string)("[DebugSetCultivationContent] 服务端拒绝: {0} (RetCode={1}, RetMsg={2})"), (string)(cmd), (num3), (string)(text))));
								num4 = 0;
								break;
							}
							IL_01a6:
							num2 = 9;
							continue;
							IL_02ff:
							obj = obj2;
							num2 = 3;
							continue;
							IL_026a:
							num2 = 12;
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
					((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((num4));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SendInquiryChainAsync>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<int> <>t__builder;

			public cfg.Cultivation.CInquiryTask target;

			public DebugSetCultivationContentPanel <>4__this;

			private <>c__DisplayClass16_0 <>8__1;

			private int <scriptId>5__2;

			private int <targetId>5__3;

			private List<int> <frontList>5__4;

			private List<int> <storyList>5__5;

			private int <frontTake>5__6;

			private List<cfg.Cultivation.CInquiryStory> <inquiryStoryLs>5__7;

			private int <>7__wrap7;

			private object <>u__1;

			private int <>7__wrap8;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DebugSetCultivationContentPanel debugSetCultivationContentPanel = <>4__this;
				int num3;
				try
				{
					int num2 = num switch
					{
						2 => 6, 
						1 => 1, 
						0 => 7, 
						_ => 29, 
					};
					ETTask<int> eTTask = default;
					int num4 = default;
					int num5 = default;
					List<cfg.Cultivation.CInquiryTask> list = default;
					cfg.Cultivation.CInquiryTask cInquiryTask = default;
					cfg.Cultivation.CInquiryStory cInquiryStory = default;
					int num9 = default;
					while (true)
					{
						int num7;
						switch (num2)
						{
						case 7:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0232;
						case 3:
						{
							int num6 = ((ETTask<int>)(eTTask)).GetResult();
							num4 = <>7__wrap8 + num6;
							num6 = <>7__wrap7;
							<>7__wrap7 = num6 + (1);
							goto IL_03f3;
						}
						case 4:
						{
							int num6 = ((ETTask<int>)(eTTask)).GetResult();
							num4 = <>7__wrap8 + num6;
							if (<>8__1.sid < <targetId>5__3)
							{
								num2 = 19;
								continue;
							}
							goto IL_0582;
						}
						case 27:
							num7 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0786;
						case 12:
							num2 = ((num5 < list.Count) ? 26 : 8);
							continue;
						default:
							num4 = 0;
							<scriptId>5__2 = ((cfg.Cultivation.CInquiryTask)(target)).ScriptID;
							<targetId>5__3 = ((cfg.Cultivation.CInquiryTask)(target)).TaskID;
							<frontList>5__4 = new List<int>();
							<storyList>5__5 = new List<int>();
							list = ((cfg.Cultivation.TbInquiryTask)(((Tables)(CfgManager.tables)).TbInquiryTask)).DataList;
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_077a;
						case 18:
							num2 = ((((cfg.Cultivation.CInquiryTask)(cInquiryTask)).InquiryTaskType != (cfg.Cultivation.EInquiryTaskType)(1)) ? 13 : 14);
							continue;
						case 22:
							if (((cfg.Cultivation.CInquiryTask)(cInquiryTask)).ScriptID == <scriptId>5__2)
							{
								num2 = 18;
								continue;
							}
							goto IL_04fb;
						case 24:
							<>8__1 = new <>c__DisplayClass16_0();
							<>8__1.sid = <storyList>5__5[<>7__wrap7];
							cInquiryStory = <inquiryStoryLs>5__7.Find((cfg.Cultivation.CInquiryStory x) => ((cfg.Cultivation.CInquiryStory)(x)).UnlockTaskID == <>8__1.sid);
							if (cInquiryStory != null)
							{
								num2 = 21;
								continue;
							}
							goto IL_058e;
						case 20:
							<>7__wrap8 = num4;
							eTTask = ((ETTask<int>)(((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).SendCmdAsync((string)(ZString.Concat((string)("gm:CultivateCompleteInquiryTask("), (<scriptId>5__2), (string)(","), (<frontList>5__4[<>7__wrap7]), (string)(")")))))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_03e7;
						case 26:
							cInquiryTask = list[num5];
							if (cInquiryTask != null)
							{
								num2 = 22;
								continue;
							}
							goto IL_04fb;
						case 25:
						{
							int num8 = num9;
							<>7__wrap8 = num4;
							eTTask = ((ETTask<int>)(((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).SendCmdAsync((string)(ZString.Concat((string)("gm:CultivateSetInquiryBigStory("), (<scriptId>5__2), (string)(","), (((cfg.Cultivation.CInquiryStory)(cInquiryStory)).ID), (string)(","), (num8), (string)(")")))))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_0667;
						}
						case 5:
							<storyList>5__5.Add(((cfg.Cultivation.CInquiryTask)(cInquiryTask)).TaskID);
							goto IL_04fb;
						case 0:
							num2 = ((<>7__wrap7 < <frontTake>5__6) ? 20 : 11);
							continue;
						case 17:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							<frontList>5__4.Add(((cfg.Cultivation.CInquiryTask)(cInquiryTask)).TaskID);
							goto IL_04fb;
						case 8:
							<frontList>5__4.Sort();
							<storyList>5__5.Sort();
							<>7__wrap7 = num4;
							eTTask = ((ETTask<int>)(((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).SendCmdAsync((string)("gm:InquiryReset()")))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 28;
								continue;
							}
							goto IL_0232;
						case 23:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
						{
							int num6 = <>7__wrap7;
							<>7__wrap7 = num6 + ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0126;
						}
						case 21:
							if (<>8__1.sid >= <targetId>5__3)
							{
								num2 = 27;
								continue;
							}
							num7 = 2;
							goto IL_0786;
						case 28:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							if (<>7__wrap7 < <storyList>5__5.Count)
							{
								num2 = 24;
								continue;
							}
							goto IL_0582;
						case 11:
							<inquiryStoryLs>5__7 = ((cfg.Cultivation.TbInquiryStory)(((Tables)(CfgManager.tables)).TbInquiryStory)).DataList;
							<>7__wrap7 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0126;
						case 15:
						{
							int num6 = ((ETTask<int>)(eTTask)).GetResult();
							num4 = <>7__wrap7 + num6;
							<frontTake>5__6 = <frontList>5__4.Count;
							<>7__wrap7 = 0;
							goto IL_03f3;
						}
						case 9:
							num5 += 1;
							goto IL_077a;
						case 6:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0667;
						case 1:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03e7;
						case 13:
							if (((cfg.Cultivation.CInquiryTask)(cInquiryTask)).InquiryTaskType == (cfg.Cultivation.EInquiryTaskType)2)
							{
								num2 = 5;
								continue;
							}
							goto IL_04fb;
						case 19:
							<>8__1 = null;
							goto IL_058e;
						case 10:
							{
								num3 = num4;
								break;
							}
							IL_0582:
							num2 = 10;
							continue;
							IL_0126:
							num2 = 2;
							continue;
							IL_077a:
							num2 = 12;
							continue;
							IL_03f3:
							num2 = 0;
							continue;
							IL_0667:
							num2 = 4;
							continue;
							IL_0786:
							num9 = num7;
							num2 = 25;
							continue;
							IL_03e7:
							num2 = 3;
							continue;
							IL_058e:
							num2 = 16;
							continue;
							IL_0232:
							num2 = 15;
							continue;
							IL_04fb:
							num2 = 9;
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
					<frontList>5__4 = null;
					<storyList>5__5 = null;
					<inquiryStoryLs>5__7 = null;
					((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<frontList>5__4 = null;
				<storyList>5__5 = null;
				<inquiryStoryLs>5__7 = null;
				((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((num3));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SendMustSuccessAsync>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<int> <>t__builder;

			public DebugSetCultivationContentPanel <>4__this;

			public int scheduleType;

			public int subType;

			public int isSuccess;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DebugSetCultivationContentPanel debugSetCultivationContentPanel = <>4__this;
				int num3;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask<int> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<int>)(((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).SendCmdAsync((string)(ZString.Concat((string)("gm:CultivateModifyArrangeMustSuccess({"), (scheduleType), (string)(","), (subType), (string)(","), (isSuccess), (string)("})")))))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_004d;
						case 1:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 2:
							{
								num3 = ((ETTask<int>)(eTTask)).GetResult();
								break;
							}
							IL_004d:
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
					((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((num3));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SendStoryLogicAsync>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<int> <>t__builder;

			public DebugSetCultivationContentPanel <>4__this;

			public int scheduleType;

			public int subType;

			public int poolId;

			public int idx;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DebugSetCultivationContentPanel debugSetCultivationContentPanel = <>4__this;
				int num3;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask<int> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011b;
						default:
							eTTask = ((ETTask<int>)(((DebugSetCultivationContentPanel)(debugSetCultivationContentPanel)).SendCmdAsync((string)(ZString.Concat((string)("gm:CultivateModifyArrangeStoryLogic({"), (scheduleType), (string)(","), (subType), (string)(","), (poolId), (string)(","), (idx), (string)("})")))))).GetAwaiter();
							if (!((ETTask<int>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011b;
						case 1:
							{
								num3 = ((ETTask<int>)(eTTask)).GetResult();
								break;
							}
							IL_011b:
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
					((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((num3));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static readonly int[] LiveSubtypeValues;

		private static readonly char[] PoolIdxSep;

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

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RefreshDisplay>d__8))]
		private unsafe ETTask RefreshDisplay()
		{
			<RefreshDisplay>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventU_Button_CloseAction()
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		protected override void OnEventU_Button_Close_XAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
		}

		protected override void OnEventU_Button_ConfirmAction()
		{
			((ETTask)(((DebugSetCultivationContentPanel)(this)).HandleConfirmAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<HandleConfirmAsync>d__12))]
		private unsafe ETTask HandleConfirmAsync()
		{
			<HandleConfirmAsync>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendStoryLogicAsync>d__13))]
		private unsafe ETTask<int> SendStoryLogicAsync(int scheduleType, int subType, int poolId, int idx)
		{
			<SendStoryLogicAsync>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<int>.Create();
			obj.<>4__this = this;
			obj.scheduleType = scheduleType;
			obj.subType = subType;
			obj.poolId = poolId;
			obj.idx = idx;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<int>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<int>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendMustSuccessAsync>d__14))]
		private unsafe ETTask<int> SendMustSuccessAsync(int scheduleType, int subType, int isSuccess)
		{
			<SendMustSuccessAsync>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<int>.Create();
			obj.<>4__this = this;
			obj.scheduleType = scheduleType;
			obj.subType = subType;
			obj.isSuccess = isSuccess;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<int>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<int>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendCmdAsync>d__15))]
		private unsafe ETTask<int> SendCmdAsync(string cmd)
		{
			<SendCmdAsync>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<int>.Create();
			obj.cmd = cmd;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<int>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<int>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SendInquiryChainAsync>d__16))]
		private unsafe ETTask<int> SendInquiryChainAsync(cfg.Cultivation.CInquiryTask target)
		{
			<SendInquiryChainAsync>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<int>.Create();
			obj.<>4__this = this;
			obj.target = target;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<int>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<int>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static ParseResult TryParsePoolIdx(TMP_InputField input, out int poolId, out int idx)
		{
			int num = 17;
			string[] array = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					return (ParseResult)ExprUtility.Multiply((-1691519837), (0));
				case 5:
					if (array.Length > 2)
					{
						return (ParseResult)2;
					}
					num = 10;
					break;
				case 18:
					if (array.Length == 2)
					{
						num = 2;
						break;
					}
					goto IL_029a;
				case 16:
					if (!(text == "0"))
					{
						num = 13;
						break;
					}
					goto IL_00ac;
				case 13:
					if (!(text == "0,0"))
					{
						num = 15;
						break;
					}
					goto IL_00ac;
				case 11:
					text2 = ((TMP_InputField)(input)).text;
					num = ((!string.IsNullOrEmpty(text2)) ? 7 : 4);
					break;
				case 3:
					return (ParseResult)(0);
				default:
					poolId = 0;
					idx = 0;
					num = ((UnityEngine.Object)(input) == (UnityEngine.Object)(null) ? 8 : 11);
					break;
				case 8:
					return (ParseResult)ExprUtility.Multiply((-1691519837), (0));
				case 12:
					num = ((poolId <= 0) ? 6 : 18);
					break;
				case 1:
					array = text.Split(PoolIdxSep, (StringSplitOptions)(1));
					num = ((array.Length != 0) ? 5 : 14);
					break;
				case 2:
					if (!int.TryParse(array[1], out idx))
					{
						return (ParseResult)2;
					}
					goto IL_029a;
				case 6:
					return (ParseResult)(0);
				case 10:
					if (!int.TryParse(array[0], out poolId))
					{
						return (ParseResult)2;
					}
					num = 12;
					break;
				case 9:
					return (ParseResult)(0);
				case 4:
					return (ParseResult)ExprUtility.Multiply((-1691519837), (0));
				case 7:
					text = text2.Trim();
					num = ((!string.IsNullOrEmpty(text)) ? 16 : 3);
					break;
				case 15:
					if (!(text == "0，0"))
					{
						num = 1;
						break;
					}
					goto IL_00ac;
				case 0:
					{
						return (ParseResult)(1);
					}
					IL_00ac:
					num = 9;
					break;
					IL_029a:
					num = 0;
					break;
				}
			}
		}

		private void ShowErrorTip(string msg)
		{
			((GameObject)(((UnityEngine.Component)(((DebugSetCultivationContentPanelBase)(this)).u_ComU_Text_Errortip)).gameObject)).SetActive((((byte)(1))) != 0);
			((TMP_Text)(((DebugSetCultivationContentPanelBase)(this)).u_ComU_Text_Errortip)).text = (string)(msg);
		}

		private void HideErrorTip()
		{
			((GameObject)(((UnityEngine.Component)(((DebugSetCultivationContentPanelBase)(this)).u_ComU_Text_Errortip)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		static DebugSetCultivationContentPanel()
		{
			int[] array = new int[4];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.2F63719DF76283C009FC71CBE1ED655F2913379DC1B6D9F4AC17930ECB0F7535), 16, 150, -228066310);
			LiveSubtypeValues = array;
			char[] array2 = new char[ExprUtility.Add((2018297415), (-2018297411))];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.5B0756309F11A7611870B69E7B1FFBDE4746D9CE0517953F8E6609087FCCFEF4), 8, 174, -480369843);
			PoolIdxSep = array2;
		}
	}
}
