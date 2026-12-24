namespace VGame.YIUI.EmailMain
{
	[PanelEvent]
	public sealed class EmailMainPanel : EmailMainPanelBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<MailData> <>9__24_0;

			internal int <GetDefaultMailComparer>b__24_0(MailData lhs, MailData rhs)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
					{
						int num2 = ((MailData)(lhs)).ReadStatus.CompareTo(((MailData)(rhs)).ReadStatus);
						if (num2 != 0)
						{
							return num2;
						}
						break;
					}
					case 0:
						return ((MailData)(rhs)).SendTime.CompareTo(((MailData)(lhs)).SendTime);
					}
					num = 0;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass38_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<OnDeleteReadClicked>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public MessageBoxStyle style;

				public <>c__DisplayClass38_0 <>4__this;

				public Func<ETTask> closeAction;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass38_0 obj = <>4__this;
					try
					{
						int num2 = num switch
						{
							1 => 14, 
							0 => 1, 
							2 => 10, 
							3 => 6, 
							_ => 13, 
						};
						ETTask eTTask = default;
						ETTask<(bool, bool)> eTTask2 = default;
						while (true)
						{
							switch (num2)
							{
							case 8:
								eTTask = ((ETTask)(((EmailMainPanel)(obj.<>4__this)).RefreshMailList())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 16;
									continue;
								}
								goto IL_03c6;
							case 0:
								var (flag, flag2) = ((ETTask<(bool, bool)>)(eTTask2)).GetResult();
								if (flag)
								{
									if (flag2)
									{
										num2 = 4;
										continue;
									}
									goto IL_01c8;
								}
								num2 = 9;
								continue;
							case 11:
								((ETTask)(eTTask)).GetResult();
								goto IL_01e0;
							case 16:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 12:
								((ETTask)(eTTask)).GetResult();
								break;
							case 7:
								num = (<>1__state = 0);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(bool, bool)>*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 5:
								num = (<>1__state = 3);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 4:
								((EmailMainPanel)(obj.<>4__this)).HideMailDetailPanel();
								goto IL_01c8;
							default:
								if (style == (MessageBoxStyle)(1))
								{
									num2 = 15;
									continue;
								}
								goto IL_01e0;
							case 2:
								eTTask = ((ETTask)(closeAction())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_031c;
							case 9:
								eTTask = ((ETTask)(closeAction())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_02ed;
							case 1:
								eTTask2 = (ETTask<(bool, bool)>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0144;
							case 14:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02ed;
							case 3:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 15:
								eTTask2 = ((ETTask<(bool, bool)>)(((MailComponent)(obj.<>4__this.mailComponent)).DeleteAllReadMails((List<MailData>)(obj.readMails), (MailData)(obj.<>4__this.currentMail)))).GetAwaiter();
								if (!((ETTask<(bool, bool)>)(eTTask2)).IsCompleted)
								{
									num2 = 7;
									continue;
								}
								goto IL_0144;
							case 10:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03c6;
							case 6:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_031c;
							case 17:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0144:
								num2 = 0;
								continue;
								IL_01c8:
								num2 = 8;
								continue;
								IL_02ed:
								num2 = 12;
								continue;
								IL_031c:
								num2 = 17;
								continue;
								IL_03c6:
								num2 = 11;
								continue;
								IL_01e0:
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

			public EmailMainPanel <>4__this;

			public List<MailData> readMails;

			[AsyncStateMachine(typeof(<<OnDeleteReadClicked>b__0>d))]
			internal unsafe ETTask <OnDeleteReadClicked>b__0(MessageBoxStyle style, Func<ETTask> closeAction)
			{
				<<OnDeleteReadClicked>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.style = style;
				obj.closeAction = closeAction;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass40_0
		{
			public EmailMainPanel <>4__this;

			public MailData mail;

			internal void <OnCollectButtonClicked>b__0(MessageBoxCallbackData callbackData)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (callbackData.style == (MessageBoxStyle)(1))
						{
							break;
						}
						return;
					case 1:
						((ETTask)(((EmailMainPanel)(<>4__this)).DoCollectMail((MailData)(mail)))).Coroutine();
						return;
					}
					num = 1;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass43_0
		{
			public EmailMainPanel <>4__this;

			public MailData mail;

			internal void <OnDeleteCurrentMailClicked>b__0(MessageBoxCallbackData callbackData)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (callbackData.style == (MessageBoxStyle)(1))
						{
							break;
						}
						return;
					case 1:
						((ETTask)(((EmailMainPanel)(<>4__this)).DoDeleteMail((MailData)(mail)))).Coroutine();
						return;
					}
					num = 1;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DoClaimCurrentMailAttachment>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MailData mail;

			public EmailMainPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EmailMainPanel emailMainPanel = <>4__this;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 2 : 7);
							ETTask<MailData> eTTask = default;
							MailData mailData = default;
							while (true)
							{
								switch (num2)
								{
								case 5:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 0:
									if (emailMainPanel.mailComponent == null)
									{
										goto end_IL_0057;
									}
									num2 = 4;
									continue;
								case 3:
								{
									emailMainPanel.currentMail = mailData;
									((EmailMainPanel)(emailMainPanel)).SetupMailDetailUI((MailData)(mailData));
									((EmailMainPanel)(emailMainPanel)).UpdateClaimedIconsForCurrentMail();
									string text2 = Lang.GetText((ExprUtility.Xor((755055749), (755345559))), (((byte)(0))) != 0);
									int num5 = 0;
									int num6 = ExprUtility.Multiply((-1691519837), (0));
									TraceRt.ViewEnter((187686208));
									UIHelper.ShowTips((string)(text2), (TipsMode)(num5), (num6));
									TraceRt.ViewExit();
									goto end_IL_0057;
								}
								default:
									if (mail != null)
									{
										num2 = 0;
										continue;
									}
									goto end_IL_0057;
								case 7:
									eTTask = (ETTask<MailData>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									break;
								case 6:
									mailData = ((ETTask<MailData>)(eTTask)).GetResult();
									num2 = ((mailData != null) ? 3 : 1);
									continue;
								case 4:
									eTTask = ((ETTask<MailData>)(((MailComponent)(emailMainPanel.mailComponent)).TryClaimMailAttachments((MailData)(mail)))).GetAwaiter();
									if (!((ETTask<MailData>)(eTTask)).IsCompleted)
									{
										num2 = 5;
										continue;
									}
									break;
								case 1:
								{
									string text = Lang.GetText((300051), (((byte)(0))) != 0);
									int num3 = 0;
									int num4 = ExprUtility.Multiply((-1691519837), (0));
									TraceRt.ViewEnter((116321644));
									UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
									TraceRt.ViewExit();
									goto end_IL_0057;
								}
								}
								num2 = 6;
								continue;
								end_IL_0057:
								break;
							}
						}
						catch
						{
							switch (0)
							{
							default:
							{
								string text3 = Lang.GetText((300052), (((byte)(0))) != 0);
								int num7 = 0;
								int num8 = ExprUtility.Multiply((-1691519837), (0));
								TraceRt.ViewEnter((460456578));
								UIHelper.ShowTips((string)(text3), (TipsMode)(num7), (num8));
								TraceRt.ViewExit();
								break;
							}
							}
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
		private struct <DoCollectMail>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MailData mail;

			public EmailMainPanel <>4__this;

			private int <collectIndex>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EmailMainPanel emailMainPanel = <>4__this;
				try
				{
					switch (0)
					{
					default:
						_ = 1;
						try
						{
							int num2 = ((num != 0) ? 19 : 0);
							ETTask<(bool, MailData)> eTTask = default;
							int num6 = default;
							ETTask eTTask2 = default;
							bool item2 = default;
							MailData item = default;
							int num7 = default;
							while (true)
							{
								int num5;
								switch (num2)
								{
								case 14:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(bool, MailData)>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 13:
									num2 = ((((MailData)(emailMainPanel._allMailData[num6])).MailId == ((MailData)(mail)).MailId) ? 1 : 5);
									continue;
								case 2:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 12:
									num5 = ExprUtility.Multiply((-1691519837), (0));
									break;
								case 15:
									<collectIndex>5__2 = -1;
									num6 = 0;
									goto IL_02d9;
								case 3:
									if (num6 >= emailMainPanel._allMailData.Count)
									{
										goto IL_0386;
									}
									num2 = 13;
									continue;
								case 6:
									eTTask = ((ETTask<(bool, MailData)>)(((MailComponent)(emailMainPanel.mailComponent)).TryCollectMail((MailData)(mail)))).GetAwaiter();
									if (!((ETTask<(bool, MailData)>)(eTTask)).IsCompleted)
									{
										num2 = 14;
										continue;
									}
									goto IL_045c;
								case 11:
								{
									((ETTask)(eTTask2)).GetResult();
									string text2 = Lang.GetText((300054), (((byte)(0))) != 0);
									int num8 = 0;
									int num9 = ExprUtility.Multiply((-1691519837), (0));
									TraceRt.ViewEnter((415798361));
									UIHelper.ShowTips((string)(text2), (TipsMode)(num8), (num9));
									TraceRt.ViewExit();
									goto end_IL_0063;
								}
								case 16:
									emailMainPanel.currentMail = ((MailComponent)(emailMainPanel.mailComponent)).GetMailAfterCollect((<collectIndex>5__2));
									eTTask2 = ((ETTask)(((EmailMainPanel)(emailMainPanel)).RefreshMailList())).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_0303;
								case 5:
									num6 += 1;
									goto IL_02d9;
								case 4:
								{
									(bool, MailData) tuple = ((ETTask<(bool, MailData)>)(eTTask)).GetResult();
									item2 = tuple.Item1;
									item = tuple.Item2;
									num2 = ((item != null) ? 8 : 12);
									continue;
								}
								case 18:
									if (mail == null)
									{
										goto end_IL_0063;
									}
									num2 = 17;
									continue;
								case 10:
								{
									bool flag = (byte)num7 != 0;
									num2 = ((ExprUtility.Or((item2 ? 1 : 0), (flag ? 1 : 0)) == 0) ? 7 : 16);
									continue;
								}
								case 1:
									<collectIndex>5__2 = num6;
									goto IL_0386;
								case 17:
									if (emailMainPanel.mailComponent != null)
									{
										num2 = 15;
										continue;
									}
									goto end_IL_0063;
								case 9:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0303;
								case 0:
									eTTask = (ETTask<(bool, MailData)>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_045c;
								default:
									num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 18);
									continue;
								case 8:
									num5 = ((((MailData)(item)).IsCollected == (1)) ? 1 : 0);
									break;
								case 7:
									{
										string text = Lang.GetText((300053), (((byte)(0))) != 0);
										int num3 = 0;
										int num4 = 0;
										TraceRt.ViewEnter((200430045));
										UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
										TraceRt.ViewExit();
										goto end_IL_0063;
									}
									IL_045c:
									num2 = 4;
									continue;
									IL_0386:
									num2 = 6;
									continue;
									IL_02d9:
									num2 = 3;
									continue;
									IL_0303:
									num2 = 11;
									continue;
								}
								num7 = num5;
								num2 = 10;
								continue;
								end_IL_0063:
								break;
							}
						}
						catch
						{
							switch (0)
							{
							default:
							{
								string text3 = Lang.GetText((300053), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								int num10 = 0;
								int num11 = 0;
								TraceRt.ViewEnter((ExprUtility.Multiply((-1721654555), (-2088739025))));
								UIHelper.ShowTips((string)(text3), (TipsMode)(num10), (num11));
								TraceRt.ViewExit();
								break;
							}
							}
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
		private struct <DoDeleteMail>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MailData mail;

			public EmailMainPanel <>4__this;

			private int <deleteIndex>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EmailMainPanel emailMainPanel = <>4__this;
				try
				{
					switch (0)
					{
					default:
						ExprUtility.Xor((-2097817526), (-2097817525));
						try
						{
							int num2 = ((num == 0) ? 11 : 13);
							int num5 = default;
							ETTask eTTask = default;
							int num6 = default;
							while (true)
							{
								switch (num2)
								{
								case 5:
									<deleteIndex>5__2 = num5;
									goto IL_017a;
								case 4:
									if (emailMainPanel.mailComponent != null)
									{
										num2 = 0;
										continue;
									}
									break;
								case 3:
									if (mail != null)
									{
										num2 = 4;
										continue;
									}
									break;
								case 11:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_03a7;
								case 0:
									num6 = ((MailComponent)(emailMainPanel.mailComponent)).ResolveMailType((MailData)(mail), (0));
									if (num6 == 0)
									{
										break;
									}
									num2 = 7;
									continue;
								case 10:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_03b3;
								case 6:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 15:
									if (num5 >= emailMainPanel._allMailData.Count)
									{
										goto IL_017a;
									}
									num2 = 2;
									continue;
								case 7:
									<deleteIndex>5__2 = -1;
									num5 = 0;
									goto IL_01f3;
								case 1:
									((ETTask)(eTTask)).GetResult();
									emailMainPanel.currentMail = ((MailComponent)(emailMainPanel.mailComponent)).GetSystemMailAfterDelete((<deleteIndex>5__2));
									eTTask = ((ETTask)(((EmailMainPanel)(emailMainPanel)).RefreshMailList())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 6;
										continue;
									}
									goto IL_03b3;
								default:
									num2 = ((num != (1)) ? 3 : 10);
									continue;
								case 8:
								{
									List<ulong> list = new List<ulong> { ((MailData)(mail)).MailId };
									eTTask = ((ETTask)(((MailComponent)(emailMainPanel.mailComponent)).DeleteMail((num6), (List<ulong>)(list)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 14;
										continue;
									}
									goto IL_03a7;
								}
								case 14:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 2:
									num2 = ((((MailData)(emailMainPanel._allMailData[num5])).MailId == ((MailData)(mail)).MailId) ? 5 : 9);
									continue;
								case 9:
									num5 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_01f3;
								case 12:
									{
										((ETTask)(eTTask)).GetResult();
										string text = Lang.GetText((300057), (((byte)(0))) != 0);
										int num3 = ExprUtility.Multiply((-1691519837), (0));
										int num4 = 0;
										TraceRt.ViewEnter((422792677));
										UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
										TraceRt.ViewExit();
										break;
									}
									IL_017a:
									num2 = 8;
									continue;
									IL_03a7:
									num2 = 1;
									continue;
									IL_01f3:
									num2 = 15;
									continue;
									IL_03b3:
									num2 = 12;
									continue;
								}
								break;
							}
						}
						catch
						{
							switch (0)
							{
							default:
							{
								string text2 = Lang.GetText((300058), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								int num7 = ExprUtility.Multiply((-1691519837), (0));
								int num8 = 0;
								TraceRt.ViewEnter((262373465));
								UIHelper.ShowTips((string)(text2), (TipsMode)(num7), (num8));
								TraceRt.ViewExit();
								break;
							}
							}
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
		private struct <OnCloseTween>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public EmailMainPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EmailMainPanel emailMainPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Animator)(((EmailMainPanelBase)(emailMainPanel)).u_ComEmailMainPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00db;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00db;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00db:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnDeleteReadClicked>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public EmailMainPanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EmailMainPanel emailMainPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					<>c__DisplayClass38_0 obj = default;
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						default:
							obj = new <>c__DisplayClass38_0();
							obj.<>4__this = <>4__this;
							if (emailMainPanel.mailComponent == null)
							{
								break;
							}
							num2 = 3;
							continue;
						case 0:
						{
							PopupData popupData = new PopupData
							{
								Title = Lang.GetText((300833), (((byte)(0))) != 0),
								ContentText = Lang.GetText((300830), (((byte)(0))) != 0),
								OkLabel = Lang.GetText((300831), (((byte)(0))) != 0),
								CancelLabel = Lang.GetText((300832), (((byte)(0))) != 0),
								Style = (MessageBoxStyle)3,
								Callback = obj.<OnDeleteReadClicked>b__0
							};
							awaiter = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(popupData), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01d1;
						}
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 5:
							if (obj.readMails.Count == 0)
							{
								goto IL_01aa;
							}
							num2 = 0;
							continue;
						case 3:
							obj.readMails = ((MailComponent)(emailMainPanel.mailComponent)).GetReadMails();
							if (obj.readMails != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_01aa;
						case 6:
						{
							string text = Lang.GetText((0x77AE1688 ^ 2007663239), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((520808822));
							UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 2:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d1;
						case 7:
							{
								((ETTask)(awaiter)).GetResult();
								break;
							}
							IL_01aa:
							num2 = 6;
							continue;
							IL_01d1:
							num2 = 7;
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
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnFavoritesButtonClicked>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 2 : 3);
							ETTask awaiter = default;
							while (true)
							{
								switch (num2)
								{
								case 0:
									num = (<>1__state = 0);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								case 3:
									awaiter = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_005e;
								default:
									awaiter = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("EmailFavoritesPanel"), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
									if (!((ETTask)(awaiter)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_005e;
								case 1:
									{
										((ETTask)(awaiter)).GetResult();
										((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30129), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
										break;
									}
									IL_005e:
									num2 = 1;
									continue;
								}
								break;
							}
						}
						catch
						{
							switch (0)
							{
							default:
							{
								string text = Lang.GetText((300055), (((byte)(0))) != 0);
								int num3 = 0;
								int num4 = ExprUtility.Multiply((-1691519837), (0));
								TraceRt.ViewEnter((182561997));
								UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
								TraceRt.ViewExit();
								break;
							}
							}
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOneKeyReceiveClicked>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public EmailMainPanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EmailMainPanel emailMainPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 4);
					ETTask<int> awaiter2 = default;
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 5);
							continue;
						case 3:
							if (emailMainPanel.mailComponent == null)
							{
								break;
							}
							num2 = 2;
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = awaiter2;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						case 6:
							awaiter = ((ETTask)(((EmailMainPanel)(emailMainPanel)).RefreshMailList())).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_009c;
						case 9:
							if (((ETTask<int>)(awaiter2)).GetResult() == 0)
							{
								break;
							}
							num2 = 6;
							continue;
						case 7:
							awaiter2 = (ETTask<int>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010a;
						case 2:
							awaiter2 = ((ETTask<int>)(((MailComponent)(emailMainPanel.mailComponent)).ClaimAllUnreceivedAttachments())).GetAwaiter();
							if (!((ETTask<int>)(awaiter2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_010a;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 5:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						case 0:
							{
								((ETTask)(awaiter)).GetResult();
								break;
							}
							IL_010a:
							num2 = 9;
							continue;
							IL_009c:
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public EmailMainPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EmailMainPanel emailMainPanel = <>4__this;
				bool flag;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 0 : 2);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_00db;
								case 1:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								default:
									eTTask = ((ETTask)(((EmailMainPanel)(emailMainPanel)).RefreshMailList())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_00db;
								case 3:
									{
										((ETTask)(eTTask)).GetResult();
										flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										break;
									}
									IL_00db:
									num2 = 3;
									continue;
								}
								break;
							}
						}
						catch (Exception)
						{
							switch (0)
							{
							default:
								Log.Error((string)("邮件面板初始化失败"));
								flag = (byte)(1) != 0;
								break;
							}
						}
						break;
					}
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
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
		private struct <OnOpenTween>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public EmailMainPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EmailMainPanel emailMainPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Animator)(((EmailMainPanelBase)(emailMainPanel)).u_ComEmailMainPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0134;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0134;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0134:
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
		private struct <RefreshMailList>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public EmailMainPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EmailMainPanel emailMainPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 17 : 24);
					ETTask eTTask = default;
					YIUILoopScroll<MailData, ItemEmail> yIUILoopScroll3 = default;
					int num5 = default;
					YIUILoopScroll<MailData, ItemEmail> yIUILoopScroll = default;
					int num3 = default;
					int num4 = default;
					MailData mailData = default;
					YIUILoopScroll<MailData, ItemEmail> yIUILoopScroll2 = default;
					while (true)
					{
						switch (num2)
						{
						case 13:
							((EmailMainPanel)(emailMainPanel)).UpdateEmptyState((((byte)(1))) != 0);
							goto end_IL_0037;
						case 17:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0207;
						case 5:
							num2 = 13;
							break;
						case 8:
							num2 = 23;
							break;
						case 20:
							((YIUILoopScroll<MailData, ItemEmail>)(yIUILoopScroll3)).SetDataRefresh((IList<MailData>)(emailMainPanel._allMailData));
							goto case 11;
						case 1:
							num5 += 1;
							goto IL_017c;
						case 0:
							((YIUILoopScroll<MailData, ItemEmail>)(yIUILoopScroll)).SetDataRefresh((IList<MailData>)(emailMainPanel._allMailData), (num3));
							goto case 8;
						case 19:
							if (num5 < emailMainPanel._allMailData.Count)
							{
								num2 = 22;
								break;
							}
							goto IL_00c2;
						case 12:
							num4 = num5;
							goto IL_00c2;
						case 23:
							((EmailMainPanel)(emailMainPanel)).SetupMailDetailUI((MailData)(mailData));
							((EmailMainPanel)(emailMainPanel)).UpdateEmptyState((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto end_IL_0037;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((EmailMainPanel)(emailMainPanel)).HideMailDetailPanel();
							((EmailMainPanel)(emailMainPanel)).UpdateEmptyState((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto end_IL_0037;
						case 21:
						{
							emailMainPanel.currentMail = null;
							YIUILoopScroll<MailData, ItemEmail> loopScrollMailList3 = emailMainPanel._loopScrollMailList;
							if (loopScrollMailList3 == null)
							{
								yIUILoopScroll3 = loopScrollMailList3;
								num2 = 11;
							}
							else
							{
								yIUILoopScroll3 = loopScrollMailList3;
								num2 = 20;
							}
							break;
						}
						case 16:
						{
							((EmailMainPanel)(emailMainPanel)).UpdateMailCount((0));
							((EmailMainPanel)(emailMainPanel)).HideMailDetailPanel();
							emailMainPanel.currentMail = null;
							YIUILoopScroll<MailData, ItemEmail> loopScrollMailList2 = emailMainPanel._loopScrollMailList;
							if (loopScrollMailList2 == null)
							{
								yIUILoopScroll2 = loopScrollMailList2;
								num2 = 5;
							}
							else
							{
								yIUILoopScroll2 = loopScrollMailList2;
								num2 = 6;
							}
							break;
						}
						case 10:
							((EmailMainPanel)(emailMainPanel)).UpdateMailCount((emailMainPanel._allMailData.Count));
							num2 = ((emailMainPanel._allMailData.Count <= 0) ? 21 : 4);
							break;
						case 14:
							num4 = -1;
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_017c;
						case 6:
							((YIUILoopScroll<MailData, ItemEmail>)(yIUILoopScroll2)).SetDataRefresh((IList<MailData>)(emailMainPanel._allMailData));
							goto case 5;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								break;
							}
							goto IL_0207;
						case 18:
							if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
							{
								num3 = num4;
							}
							goto IL_015e;
						case 2:
							((ETTask)(eTTask)).GetResult();
							emailMainPanel._allMailData.Clear();
							if (emailMainPanel.mailComponent != null)
							{
								num2 = 15;
								break;
							}
							goto IL_046e;
						case 11:
							num2 = 3;
							break;
						case 22:
							num2 = ((((MailData)(emailMainPanel._allMailData[num5])).MailId != ((MailData)(emailMainPanel.currentMail)).MailId) ? 1 : 12);
							break;
						case 7:
							((MailComponent)(emailMainPanel.mailComponent)).GetSystemMails((List<MailData>)(emailMainPanel._allMailData));
							emailMainPanel._allMailData.Sort(EmailMainPanel.GetDefaultMailComparer());
							num3 = ExprUtility.Multiply((-1691519837), (0));
							if (emailMainPanel.currentMail != null)
							{
								num2 = 14;
								break;
							}
							goto IL_015e;
						case 15:
							if (!((MailComponent)(emailMainPanel.mailComponent)).HasMails())
							{
								goto IL_046e;
							}
							num2 = 7;
							break;
						case 4:
							{
								mailData = (emailMainPanel.currentMail = emailMainPanel._allMailData[num3]);
								YIUILoopScroll<MailData, ItemEmail> loopScrollMailList = emailMainPanel._loopScrollMailList;
								if (loopScrollMailList == null)
								{
									yIUILoopScroll = loopScrollMailList;
									num2 = 8;
								}
								else
								{
									yIUILoopScroll = loopScrollMailList;
									num2 = 0;
								}
								break;
							}
							IL_00c2:
							num2 = 18;
							break;
							IL_046e:
							num2 = 16;
							break;
							IL_015e:
							num2 = 10;
							break;
							IL_017c:
							num2 = 19;
							break;
							IL_0207:
							num2 = 2;
							break;
						}
						continue;
						end_IL_0037:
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

		private MailComponent mailComponent;

		private EventDispatcherComponent eventDispatcher;

		private MailData currentMail;

		private YIUILoopScroll<MailData, ItemEmail> _loopScrollMailList;

		private List<MailData> _allMailData = new List<MailData>();

		private YIUILoopScroll<ItemData, Item_GoodsNew> _loopScrollAwardList;

		private List<ItemData> _allAwardData = new List<ItemData>();

		private MailData _currentMailForAwards;

		private GameObject _btnCollectGreen;

		private GameObject _btnCollectRed;

		private bool _isCollectBtnInClaimMode;

		protected override void Initialize()
		{
			int num = 2;
			EmailMainPanel emailMainPanel2 = default;
			Scene clientScene = default;
			Scene scene = default;
			EmailMainPanel emailMainPanel3 = default;
			object obj2 = default;
			while (true)
			{
				EmailMainPanel emailMainPanel;
				object obj;
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(((EmailMainPanelBase)(this)).u_ComTxt_EmailTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					return;
				case 6:
					emailMainPanel = emailMainPanel2;
					obj = null;
					break;
				case 4:
					eventDispatcher = ((Entity)(clientScene)).GetComponent<EventDispatcherComponent>();
					goto IL_0086;
				case 3:
					((Panel_Back)(((EmailMainPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnClickBackBtn)));
					goto IL_0091;
				default:
				{
					Scene clientScene2 = YIUIComponent.ClientScene;
					if (clientScene2 == null)
					{
						scene = clientScene2;
						emailMainPanel2 = this;
						num = 6;
					}
					else
					{
						scene = clientScene2;
						emailMainPanel2 = this;
						num = 5;
					}
					continue;
				}
				case 7:
					((TMP_Text)(((EmailMainPanelBase)(this)).u_ComTxt_EmailTextMeshProUGUI)).AddListenClickLinkPart((Action<string>)(new Action<string>(OnClickLinkCallback)), (-1719887780));
					return;
				case 8:
					_loopScrollMailList = new YIUILoopScroll<MailData, ItemEmail>(((EmailMainPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, MailItemRenderer);
					((YIUILoopScroll<MailData, ItemEmail>)(_loopScrollMailList)).SetOnClickInfo((string)("u_EventSelect"), (YIUILoopScroll<MailData, ItemEmail>.OnClickItemEvent)(new YIUILoopScroll<MailData, ItemEmail>.OnClickItemEvent(MailItemClick)));
					((YIUILoopScroll<MailData, ItemEmail>)(_loopScrollMailList)).ChangeMaxClickCount((1), (((byte)(1))) != 0);
					((YIUILoopScroll<MailData, ItemEmail>)(_loopScrollMailList)).ChangeRepetitionCancel((((byte)(0))) != 0);
					_loopScrollAwardList = new YIUILoopScroll<ItemData, Item_GoodsNew>(((EmailMainPanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, AwardItemRenderer);
					((EmailMainPanel)(this)).BindActionButtons();
					_btnCollectGreen = ((UnityEngine.Component)(((EmailMainPanelBase)(this)).u_ComGreenRectTransform)).gameObject;
					_btnCollectRed = ((UnityEngine.Component)(((EmailMainPanelBase)(this)).u_ComRedRectTransform)).gameObject;
					if (((EmailMainPanelBase)(this)).u_UIPanel_Back != null)
					{
						num = 3;
						continue;
					}
					goto IL_0091;
				case 1:
					emailMainPanel3.mailComponent = (MailComponent)obj2;
					clientScene = YIUIComponent.ClientScene;
					if (clientScene != null)
					{
						num = 4;
						continue;
					}
					goto IL_0086;
				case 5:
					{
						emailMainPanel = emailMainPanel2;
						obj = ((Entity)(scene)).MailComp();
						break;
					}
					IL_0086:
					num = 8;
					continue;
					IL_0091:
					num = 0;
					continue;
				}
				obj2 = obj;
				emailMainPanel3 = emailMainPanel;
				num = 1;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (eventDispatcher != null)
					{
						break;
					}
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcher)).RegisterEvent((Action<Evt_Mail_DataUpdated>)(new Action<Evt_Mail_DataUpdated>(OnMailDataUpdated)), (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		protected override void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					currentMail = null;
					if (eventDispatcher != null)
					{
						break;
					}
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcher)).UnRegister((Action<Evt_Mail_DataUpdated>)(new Action<Evt_Mail_DataUpdated>(OnMailDataUpdated)));
					return;
				}
				num = 1;
			}
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickBackBtn()
		{
			Scene clientScene = YIUIComponent.ClientScene;
			TraceRt.ViewEnter((271981340));
			ETTask eTTask = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
			TraceRt.ViewExit();
			((ETTask)(eTTask)).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__18))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__19))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(10));
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(10));
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add("VGameUI/EmailMain/Prefabs/ItemEmail.prefab");
			lstRes.Add("VGameUI/Achievement/Prefabs/DependentRes/Item/Item_GoodsNew.prefab");
		}

		[AsyncStateMachine(typeof(<RefreshMailList>d__23))]
		private unsafe ETTask RefreshMailList()
		{
			<RefreshMailList>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static Comparer<MailData> GetDefaultMailComparer()
		{
			int num = 2;
			Comparison<MailData> comparison = default;
			while (true)
			{
				Comparison<MailData> comparison2;
				switch (num)
				{
				case 0:
					comparison2 = (<>c.<>9__24_0 = (MailData lhs, MailData rhs) =>
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
							{
								int num3 = ((MailData)(lhs)).ReadStatus.CompareTo(((MailData)(rhs)).ReadStatus);
								if (num3 != 0)
								{
									return num3;
								}
								break;
							}
							case 0:
								return ((MailData)(rhs)).SendTime.CompareTo(((MailData)(lhs)).SendTime);
							}
							num2 = 0;
						}
					});
					goto IL_004f;
				default:
					comparison2 = <>c.<>9__24_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						num = 0;
						break;
					}
					goto IL_004f;
				case 1:
					{
						return Comparer<MailData>.Create(comparison);
					}
					IL_004f:
					comparison = comparison2;
					num = 1;
					break;
				}
			}
		}

		private void MailItemRenderer(int index, MailData data, ItemEmail item, bool select)
		{
			((ItemEmail)(item)).UpdateMailData((MailData)(data), ((select ? ((byte)1) : ((byte)0))) != 0);
			((ItemEmail)(item)).SetClickCallback((Action<ItemEmail>)(new Action<ItemEmail>(OnMailItemClicked)));
		}

		private void MailItemClick(int index, MailData data, ItemEmail item, bool select)
		{
			if (data != null)
			{
				switch (select ? 1 : 0)
				{
				default:
					((EmailMainPanel)(this)).HandleMailItemSelect((MailData)(data), (ItemEmail)(item));
					break;
				case 0:
					((ItemEmail)(item)).UpdateMailData((MailData)(data), (((byte)(0))) != 0);
					break;
				}
			}
		}

		private void OnMailItemClicked(ItemEmail item)
		{
			if (item == null)
			{
				return;
			}
			int num = 3;
			YIUILoopScroll<MailData, ItemEmail> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ItemEmail)(item)).GetMailData() != null)
					{
						num = 0;
						break;
					}
					return;
				case 0:
				{
					YIUILoopScroll<MailData, ItemEmail> loopScrollMailList = _loopScrollMailList;
					if (loopScrollMailList == null)
					{
						yIUILoopScroll = loopScrollMailList;
						num = 2;
					}
					else
					{
						yIUILoopScroll = loopScrollMailList;
						num = 1;
					}
					break;
				}
				case 2:
					return;
				case 1:
					((YIUILoopScroll<MailData, ItemEmail>)(yIUILoopScroll)).OnClickItem((ItemEmail)(item));
					return;
				}
			}
		}

		private void HandleMailItemSelect(MailData data, ItemEmail item)
		{
			int num = 0;
			MailComponent mailComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((ETTask)(((MailComponent)(mailComponent)).TryMarkReadOnSelect((MailData)(data)))).Coroutine();
					goto case 3;
				case 1:
				{
					MailComponent mailComponent2 = this.mailComponent;
					if (mailComponent2 == null)
					{
						mailComponent = mailComponent2;
						num = 3;
					}
					else
					{
						mailComponent = mailComponent2;
						num = 5;
					}
					break;
				}
				default:
					currentMail = data;
					if (((MailData)(data)).ReadStatus == 0)
					{
						num = 4;
						break;
					}
					goto case 3;
				case 3:
					num = 2;
					break;
				case 4:
					if (!((MailData)(data)).HasClaimableAttachment())
					{
						num = 1;
						break;
					}
					goto case 3;
				case 2:
					((ItemEmail)(item)).UpdateMailData((MailData)(data), (((byte)(1))) != 0);
					((EmailMainPanel)(this)).SetupMailDetailUI((MailData)(data));
					return;
				}
			}
		}

		private void AwardItemRenderer(int index, ItemData data, Item_GoodsNew item, bool select)
		{
						goto __obf_state_635_default;
			__obf_state_635_default:
				((Item_GoodsNew)(item)).InitializeByItemId((((ItemData)(data)).ItemID), ((int)((ItemData)(data)).Count));
				if (_currentMailForAwards != null)
				{
					goto __obf_state_635_1;
				}
				goto IL_004a;
			__obf_state_635_3:
				((Item_GoodsNew)(item)).ChangeStatus((((byte)(0))) != 0);
				return;
			__obf_state_635_1:
				if (((MailData)(_currentMailForAwards)).RecvStatus == (1))
				{
					goto __obf_state_635_3;
				}
				goto IL_004a;
			__obf_state_635_2:
				{
					((Item_GoodsNew)(item)).ChangeStatus2();
					return;
				}
			IL_004a:
				goto __obf_state_635_2;


		}

		private void UpdateMailCount(int count)
		{
			((TMP_Text)(((EmailMainPanelBase)(this)).u_ComTxtNumTextMeshProUGUI)).text = (string)(ZString.Format((string)(Lang.GetText((300037), (((byte)(0))) != 0)), (count)));
		}

		private string ConvertTimestampToDisplayFormat(long timestamp)
		{
			int num = 3;
			DateTime dateTime = default;
			DateTime date = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					dateTime = TimeZoneInfo.ConvertTime(new DateTime(1970, 1, 1, 0, 0, ExprUtility.Multiply((-1691519837), (0)), (DateTimeKind)(1)), TimeZoneInfo.Local).AddSeconds(timestamp);
					date = DateTime.Now.Date;
					num = ((dateTime.Date == date) ? 4 : 0);
					break;
				case 0:
					if (dateTime.Date == date.AddDays(2059825081))
					{
						return "昨天";
					}
					num = 2;
					break;
				default:
					if (timestamp <= 0)
					{
						return "";
					}
					num = 1;
					break;
				case 4:
					return "今天 " + dateTime.ToString("HH:mm");
				case 2:
					return dateTime.ToString("MM-dd");
				}
			}
		}

		private void OnMailDataUpdated(Evt_Mail_DataUpdated evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((EmailMainPanel)(this)).UpdateCurrentMailDetail();
					((EmailMainPanel)(this)).UpdateClaimedIconsForCurrentMail();
					return;
				}
				((ETTask)(((EmailMainPanel)(this)).RefreshMailList())).Coroutine();
				if (currentMail != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void UpdateCurrentMailDetail()
		{
			MailData mailData = default;
						goto __obf_state_636_default;
			__obf_state_636_1:
				if (mailComponent == null)
				{
					return;
				}
				goto __obf_state_636_3;
			__obf_state_636_default:
				if (currentMail != null)
				{
					goto __obf_state_636_1;
				}
				return;
			__obf_state_636_3:
				mailData = ((MailComponent)(mailComponent)).FindByMailId((((MailData)(currentMail)).MailId));
				if (mailData != null)
				{
					goto __obf_state_636_0;
				}
				return;
			__obf_state_636_0:
				currentMail = mailData;
				((EmailMainPanel)(this)).SetupMailDetailUI((MailData)(currentMail));
				return;


		}

		private void SetupMailDetailUI(MailData mail)
		{
			int num = ((mail != null) ? 8 : 34);
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI7 = default;
			List<ItemData> list = default;
			DateTime dateTime = default;
			int num7 = default;
			object obj4 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			bool flag = default;
			YIUILoopScroll<ItemData, Item_GoodsNew> yIUILoopScroll2 = default;
			LayoutGroup layoutGroup = default;
			YIUILoopScroll<ItemData, Item_GoodsNew> yIUILoopScroll = default;
			bool flag2 = default;
			int num4 = default;
			int num5 = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			object obj3 = default;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI8;
				string text4;
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				string text2;
				int num3;
				int num2;
				TextMeshProUGUI textMeshProUGUI4;
				string text3;
				switch (num)
				{
				case 22:
				{
					string text5 = (string)obj2;
					((TMP_Text)(((EmailMainPanelBase)(this)).u_ComTxt_EmailTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(text5), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((TMP_Text)(((EmailMainPanelBase)(this)).u_ComTxt_EmailTextMeshProUGUI)).RefreshLinkTriggersPart((1671585825));
					goto IL_036a;
				}
				case 36:
					textMeshProUGUI8 = textMeshProUGUI7;
					text4 = Lang.GetText((300041), (((byte)(0))) != 0);
					goto IL_09f9;
				case 41:
					((UIBase)(((EmailMainPanelBase)(this)).u_UIIconCollect_1)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0919;
				case 17:
					if ((UnityEngine.Object)(((EmailMainPanelBase)(this)).u_ComTxt_SenderTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 40;
						break;
					}
					goto IL_0745;
				case 38:
					((GameObject)(((UnityEngine.Component)(((EmailMainPanelBase)(this)).u_ComItemGroupRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					_allAwardData.Clear();
					list = ((MailData)(mail)).GetVisibleAwardItems();
					if (list != null)
					{
						num = 5;
						break;
					}
					goto IL_03b9;
				case 24:
				{
					int num6 = (int)(DateTime.Now.Date - dateTime.Date).TotalDays;
					num7 = (0x23965891 ^ 597055631) - num6;
					TextMeshProUGUI textMeshProUGUI6 = ((EmailMainPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI;
					if (num7 <= 0)
					{
						textMeshProUGUI7 = textMeshProUGUI6;
						num = 36;
					}
					else
					{
						textMeshProUGUI7 = textMeshProUGUI6;
						num = 35;
					}
					break;
				}
				case 40:
					textMeshProUGUI2 = ((EmailMainPanelBase)(this)).u_ComTxt_SenderTextMeshProUGUI;
					text = ((MailData)(mail)).Src;
					if (text == null)
					{
						obj4 = text;
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 31;
						break;
					}
					goto IL_0a19;
				case 50:
					text2 = Lang.GetText((300043), (((byte)(0))) != 0);
					goto IL_0a37;
				case 10:
					num = ((UnityEngine.Object)(((EmailMainPanelBase)(this)).u_ComItemGroupRectTransform) != (UnityEngine.Object)(null) ? 38 : 19);
					break;
				case 12:
					num3 = 0;
					goto IL_09a1;
				case 37:
					((UIBase)(((EmailMainPanelBase)(this)).u_UIIconCollect)).SetActive(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0751;
				case 44:
					if ((UnityEngine.Object)(((EmailMainPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI_1) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0433;
				case 11:
				case 43:
					num = 25;
					break;
				case 33:
					((TMP_Text)(((EmailMainPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI_1)).text = (string)(dateTime.ToString("yyyy-MM-dd HH:mm:ss"));
					goto IL_0433;
				case 42:
					if (dateTime != DateTime.MinValue)
					{
						num = 24;
						break;
					}
					goto IL_03d1;
				case 26:
				{
					_currentMailForAwards = mail;
					YIUILoopScroll<ItemData, Item_GoodsNew> loopScrollAwardList2 = _loopScrollAwardList;
					if (loopScrollAwardList2 == null)
					{
						yIUILoopScroll2 = loopScrollAwardList2;
						num = 11;
					}
					else
					{
						yIUILoopScroll2 = loopScrollAwardList2;
						num = 2;
					}
					break;
				}
				case 0:
					if (dateTime != DateTime.MinValue)
					{
						num = 33;
						break;
					}
					goto IL_0433;
				case 15:
					if ((UnityEngine.Object)(((EmailMainPanelBase)(this)).u_ComTxt_EmailTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 45;
						break;
					}
					goto IL_036a;
				case 35:
					textMeshProUGUI8 = textMeshProUGUI7;
					text4 = ZString.Format((string)(Lang.GetText((300040), (((byte)(0))) != 0)), (num7));
					goto IL_09f9;
				case 8:
					((GameObject)(((UnityEngine.Component)(((EmailMainPanelBase)(this)).u_ComPanel_EmailContentRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					currentMail = mail;
					layoutGroup = ((UnityEngine.Component)(((EmailMainPanelBase)(this)).u_ComPanel_EmailContentRectTransform)).GetComponent<LayoutGroup>();
					num = ((!(UnityEngine.Object)(layoutGroup) != (UnityEngine.Object)(null)) ? 12 : 4);
					break;
				case 30:
					if (((EmailMainPanelBase)(this)).u_UIIconCollect_1 != null)
					{
						num = 41;
						break;
					}
					goto IL_0919;
				case 20:
					if ((UnityEngine.Object)(((EmailMainPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 47;
						break;
					}
					goto IL_07ba;
				case 3:
					num = ((!((MailData)(mail)).HasClaimableAttachment()) ? 28 : 14);
					break;
				case 7:
					((YIUILoopScroll<ItemData, Item_GoodsNew>)(yIUILoopScroll)).SetDataRefresh((IList<ItemData>)(_allAwardData));
					goto case 11;
				case 32:
					flag2 = (byte)num4 != 0;
					if ((UnityEngine.Object)(layoutGroup) != (UnityEngine.Object)(null))
					{
						num = 39;
						break;
					}
					goto IL_0875;
				case 29:
					flag = (byte)num5 != 0;
					_isCollectBtnInClaimMode = flag;
					if ((UnityEngine.Object)(_btnCollectGreen) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0970;
				case 21:
					if ((UnityEngine.Object)(((EmailMainPanelBase)(this)).u_ComTxt_TimeTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 42;
						break;
					}
					goto IL_03d1;
				case 48:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj4);
					goto IL_0745;
				case 4:
					num3 = (((Behaviour)(layoutGroup)).enabled ? 1 : 0);
					goto IL_09a1;
				case 9:
					((TMP_Text)(textMeshProUGUI5)).text = (string)(obj3);
					goto IL_03d1;
				case 23:
					((Behaviour)(layoutGroup)).enabled = (((byte)(1))) != 0;
					return;
				case 14:
					num2 = ((((MailData)(mail)).RecvStatus == 0) ? 1 : 0);
					goto IL_09cf;
				case 47:
					textMeshProUGUI4 = ((EmailMainPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI;
					text3 = ((MailData)(mail)).Title;
					if (text3 == null)
					{
						obj = text3;
						textMeshProUGUI = textMeshProUGUI4;
						num = 16;
						break;
					}
					goto IL_09bf;
				case 39:
					((Behaviour)(layoutGroup)).enabled = (((byte)(0))) != 0;
					goto IL_0875;
				case 46:
					dateTime = DateTime.MinValue;
					if (((MailData)(mail)).SendTime > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 13;
						break;
					}
					goto IL_084e;
				case 16:
					textMeshProUGUI4 = textMeshProUGUI;
					text3 = Lang.GetText((ExprUtility.Add((778909760), (-778609721))), (((byte)(0))) != 0);
					goto IL_09bf;
				case 2:
					((YIUILoopScroll<ItemData, Item_GoodsNew>)(yIUILoopScroll2)).SetDataRefresh((IList<ItemData>)(_allAwardData));
					goto case 11;
				case 45:
					text2 = MailContentFormatter.Build((string)(((MailData)(mail)).Content), (IList<int>)(((MailData)(mail)).ContentTextIds));
					if (text2 == null)
					{
						obj2 = text2;
						num = 50;
						break;
					}
					goto IL_0a37;
				case 1:
					((GameObject)(_btnCollectRed)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0457;
				case 28:
					num2 = 0;
					goto IL_09cf;
				case 49:
					if (((EmailMainPanelBase)(this)).u_UIIconCollect != null)
					{
						num = 37;
						break;
					}
					goto IL_0751;
				case 19:
				{
					_allAwardData.Clear();
					YIUILoopScroll<ItemData, Item_GoodsNew> loopScrollAwardList = _loopScrollAwardList;
					if (loopScrollAwardList == null)
					{
						yIUILoopScroll = loopScrollAwardList;
						num = 43;
					}
					else
					{
						yIUILoopScroll = loopScrollAwardList;
						num = 7;
					}
					break;
				}
				case 25:
					if (ExprUtility.And(((UnityEngine.Object)(layoutGroup) != (UnityEngine.Object)(null) ? 1 : 0), (flag2 ? 1 : 0)) != 0)
					{
						num = 23;
						break;
					}
					return;
				case 31:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = Lang.GetText((ExprUtility.Multiply((-339466659), (1183862674))), (((byte)(0))) != 0);
					goto IL_0a19;
				case 27:
					if ((UnityEngine.Object)(_btnCollectRed) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0457;
				case 13:
					dateTime = TimeZoneInfo.ConvertTime(new DateTime(1970, 1, ExprUtility.Xor((-2097817526), (-2097817525)), ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((-1691519837), (0)), 0, (DateTimeKind)(1)), TimeZoneInfo.Local).AddSeconds(((MailData)(mail)).SendTime);
					goto IL_084e;
				case 6:
					((GameObject)(_btnCollectGreen)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0970;
				default:
					((EmailMainPanel)(this)).HideMailDetailPanel();
					return;
				case 18:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					goto IL_07ba;
				case 5:
					{
						_allAwardData.AddRange(list);
						goto IL_03b9;
					}
					IL_036a:
					num = 10;
					break;
					IL_0433:
					num = 15;
					break;
					IL_0751:
					num = 21;
					break;
					IL_0457:
					num = 30;
					break;
					IL_09a1:
					num4 = num3;
					num = 32;
					break;
					IL_084e:
					num = 20;
					break;
					IL_09bf:
					obj = text3;
					textMeshProUGUI = textMeshProUGUI4;
					num = 18;
					break;
					IL_09cf:
					num5 = num2;
					num = 29;
					break;
					IL_0745:
					num = 44;
					break;
					IL_0970:
					num = 27;
					break;
					IL_0875:
					num = 46;
					break;
					IL_0a37:
					obj2 = text2;
					num = 22;
					break;
					IL_0919:
					num = 49;
					break;
					IL_07ba:
					num = 3;
					break;
					IL_0a19:
					obj4 = text;
					textMeshProUGUI3 = textMeshProUGUI2;
					num = 48;
					break;
					IL_09f9:
					obj3 = text4;
					textMeshProUGUI5 = textMeshProUGUI8;
					num = 9;
					break;
					IL_03b9:
					num = 26;
					break;
					IL_03d1:
					num = 17;
					break;
				}
			}
		}

		private void HideMailDetailPanel()
		{
			((GameObject)(((UnityEngine.Component)(((EmailMainPanelBase)(this)).u_ComPanel_EmailContentRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			currentMail = null;
		}

		private void BindActionButtons()
		{
			((UnityEventBase)(((Button)(((EmailMainPanelBase)(this)).u_ComBtn_ClaimUIButton)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(((EmailMainPanelBase)(this)).u_ComBtn_ClaimUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnOneKeyReceiveClicked)));
			((UnityEventBase)(((Button)(((EmailMainPanelBase)(this)).u_ComBtn_DeleteUIButton)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(((EmailMainPanelBase)(this)).u_ComBtn_DeleteUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnDeleteReadClicked)));
			((UnityEventBase)(((Button)(((EmailMainPanelBase)(this)).u_ComBtn_CollectUIButton)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(((EmailMainPanelBase)(this)).u_ComBtn_CollectUIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						if (currentMail == null)
						{
							return;
						}
						num = 1;
						break;
					case 1:
						num = ((!_isCollectBtnInClaimMode) ? 3 : 0);
						break;
					case 0:
						((ETTask)(((EmailMainPanel)(this)).DoClaimCurrentMailAttachment((MailData)(currentMail)))).Coroutine();
						return;
					case 3:
						((EmailMainPanel)(this)).OnCollectButtonClicked((MailData)(currentMail));
						return;
					}
				}
			})));
			((UnityEventBase)(((Button)(((EmailMainPanelBase)(this)).u_ComBtn_FavoritesUIButton)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(((EmailMainPanelBase)(this)).u_ComBtn_FavoritesUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnFavoritesButtonClicked)));
			((UnityEventBase)(((Button)(((EmailMainPanelBase)(this)).u_ComBtn_DanTiaoDeleteUIButton)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(((EmailMainPanelBase)(this)).u_ComBtn_DanTiaoDeleteUIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (currentMail == null)
						{
							return;
						}
						break;
					case 1:
						((EmailMainPanel)(this)).OnDeleteCurrentMailClicked((MailData)(currentMail));
						return;
					}
					num = 1;
				}
			})));
		}

		[AsyncStateMachine(typeof(<OnOneKeyReceiveClicked>d__37))]
		private void OnOneKeyReceiveClicked()
		{
			<OnOneKeyReceiveClicked>d__37 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<OnDeleteReadClicked>d__38))]
		private void OnDeleteReadClicked()
		{
			<OnDeleteReadClicked>d__38 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<DoClaimCurrentMailAttachment>d__39))]
		private unsafe ETTask DoClaimCurrentMailAttachment(MailData mail)
		{
			<DoClaimCurrentMailAttachment>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.mail = mail;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnCollectButtonClicked(MailData mail)
		{
			int num = 4;
			<>c__DisplayClass40_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					string text = Lang.GetText((300052), (((byte)(0))) != 0);
					int num6 = 0;
					int num7 = 0;
					TraceRt.ViewEnter((399922389));
					UIHelper.ShowTips((string)(text), (TipsMode)(num6), (num7));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					num = ((!((MailComponent)(mailComponent)).IsMailCollected((MailData)(obj.mail))) ? 2 : 1);
					break;
				case 3:
					if (mailComponent != null)
					{
						num = 0;
						break;
					}
					return;
				default:
					obj = new <>c__DisplayClass40_0();
					obj.<>4__this = this;
					obj.mail = mail;
					if (obj.mail != null)
					{
						num = 3;
						break;
					}
					return;
				case 2:
				{
					Action<MessageBoxCallbackData> action = obj.<OnCollectButtonClicked>b__0;
					int num2 = 3;
					int num3 = 1;
					int num4 = 1;
					int num5 = 5;
					TraceRt.ViewEnter((207745971));
					UIHelper.ShowMessageBox((string)("确认收藏此邮件吗？"), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num2), (MessageBoxType)(num3), (string)("收藏"), (string)("取消"), (((byte)num4)) != 0, (BtnColor)(num5), (System.Action)(null));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<DoCollectMail>d__41))]
		private unsafe ETTask DoCollectMail(MailData mail)
		{
			<DoCollectMail>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.mail = mail;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnFavoritesButtonClicked>d__42))]
		private void OnFavoritesButtonClicked()
		{
			<OnFavoritesButtonClicked>d__42 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		private void OnDeleteCurrentMailClicked(MailData mail)
		{
			<>c__DisplayClass43_0 obj = default;
						goto __obf_state_637_default;
			__obf_state_637_0:
				if (((MailData)(obj.mail)).RecvStatus == 0)
				{
					goto __obf_state_637_4;
				}
				goto IL_00aa;
			__obf_state_637_4:
				{
					string text = Lang.GetText((300056), (((byte)(0))) != 0);
					int num6 = 0;
					int num7 = 0;
					TraceRt.ViewEnter((149616641));
					UIHelper.ShowTips((string)(text), (TipsMode)(num6), (num7));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_637_3:
				if (((MailData)(obj.mail)).HasClaimableAttachment())
				{
					goto __obf_state_637_0;
				}
				goto IL_00aa;
			__obf_state_637_default:
				obj = new <>c__DisplayClass43_0();
				obj.<>4__this = this;
				obj.mail = mail;
				if (obj.mail == null)
				{
					return;
				}
				goto __obf_state_637_5;
			__obf_state_637_5:
				if (mailComponent != null)
				{
					goto __obf_state_637_3;
				}
				return;
			__obf_state_637_2:
				{
					Action<MessageBoxCallbackData> action = obj.<OnDeleteCurrentMailClicked>b__0;
					int num2 = 3;
					int num3 = 1;
					int num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num5 = 0;
					TraceRt.ViewEnter((45035302));
					UIHelper.ShowMessageBox((string)("确认删除此邮件吗？"), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num2), (MessageBoxType)(num3), (string)("删除"), (string)("取消"), (((byte)num4)) != 0, (BtnColor)(num5), (System.Action)(null));
					TraceRt.ViewExit();
					return;
				}
			IL_00aa:
				goto __obf_state_637_2;


		}

		[AsyncStateMachine(typeof(<DoDeleteMail>d__44))]
		private unsafe ETTask DoDeleteMail(MailData mail)
		{
			<DoDeleteMail>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.mail = mail;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateClaimedIconsForCurrentMail()
		{
			int num = 2;
			YIUILoopScroll<ItemData, Item_GoodsNew> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (currentMail != null)
					{
						num = 3;
						break;
					}
					return;
				case 4:
				{
					_currentMailForAwards = currentMail;
					YIUILoopScroll<ItemData, Item_GoodsNew> loopScrollAwardList = _loopScrollAwardList;
					if (loopScrollAwardList == null)
					{
						yIUILoopScroll = loopScrollAwardList;
						num = 0;
					}
					else
					{
						yIUILoopScroll = loopScrollAwardList;
						num = 1;
					}
					break;
				}
				case 0:
					return;
				case 3:
					if (_loopScrollAwardList == null)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					((YIUILoopScroll<ItemData, Item_GoodsNew>)(yIUILoopScroll)).SetDataRefresh((IList<ItemData>)(_allAwardData));
					return;
				}
			}
		}

		private void UpdateEmptyState(bool isEmpty)
		{
						goto __obf_state_638_default;
			__obf_state_638_3:
				((GameObject)(((UnityEngine.Component)(((EmailMainPanelBase)(this)).u_ComEmailNumRectTransform)).gameObject)).SetActive(((((isEmpty ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_638_0:
				if ((UnityEngine.Object)(((EmailMainPanelBase)(this)).u_ComEmailNumRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_638_3;
				}
				return;
			__obf_state_638_5:
				((GameObject)(((UnityEngine.Component)(((EmailMainPanelBase)(this)).u_ComBtnGroupRectTransform)).gameObject)).SetActive(((((isEmpty ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0134;
			__obf_state_638_2:
				if ((UnityEngine.Object)(((EmailMainPanelBase)(this)).u_ComItemEmptyRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_638_4;
				}
				goto IL_0155;
			__obf_state_638_4:
				((GameObject)(((UnityEngine.Component)(((EmailMainPanelBase)(this)).u_ComItemEmptyRectTransform)).gameObject)).SetActive(((isEmpty ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0155;
			__obf_state_638_6:
				((GameObject)(((UnityEngine.Component)(((EmailMainPanelBase)(this)).u_ComNode_LeftEmptyRectTransform)).gameObject)).SetActive(((isEmpty ? ((byte)1) : ((byte)0))) != 0);
				goto IL_014a;
			__obf_state_638_1:
				if ((UnityEngine.Object)(((EmailMainPanelBase)(this)).u_ComBtnGroupRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_638_5;
				}
				goto IL_0134;
			__obf_state_638_default:
				{
					if ((UnityEngine.Object)(((EmailMainPanelBase)(this)).u_ComNode_LeftEmptyRectTransform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_638_6;
					}
					goto IL_014a;
				}
			IL_0134:
				goto __obf_state_638_0;
			IL_014a:
				goto __obf_state_638_2;
			IL_0155:
				goto __obf_state_638_1;


		}

		private void OnClickLinkCallback(string linkId)
		{
			int num = 1;
			int result = default;
			while (true)
			{
				switch (num)
				{
				default:
					Log.LogInfo((string)("Email linkID==={0}"), (string)(linkId));
					if (!int.TryParse(linkId, out result))
					{
						return;
					}
					break;
				case 0:
					((SurveyPopupSDKModule)(((SDKManager)(SDKManager.Instance)).GetModule<SurveyPopupSDKModule>())).OpenSurveyPopup((result));
					return;
				}
				num = 0;
			}
		}
	}
}
