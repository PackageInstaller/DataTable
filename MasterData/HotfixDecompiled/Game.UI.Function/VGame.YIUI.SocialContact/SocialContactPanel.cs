namespace VGame.YIUI.SocialContact
{
	[PanelEvent]
	public sealed class SocialContactPanel : SocialContactPanelBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass31_0
		{
			public ZoneFriendListItem data;

			internal bool <OnFriendItemClicked>b__0(SocialContactFriendData x)
			{
				return ((SocialContactFriendData)(x)).Id == ((ZoneFriendListItem)(data)).Id;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClickFriendAddCallback>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MessageBoxStyle style;

			public Func<ETTask> closeAction;

			private object <>u__1;

			private unsafe void MoveNext()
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
						_ = 1;
						try
						{
							int num2 = ((num != 0) ? 1 : 2);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 0:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_0055;
								case 5:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_0055;
								default:
									num2 = ((num != (1)) ? 7 : 9);
									break;
								case 7:
									num2 = ((style != (MessageBoxStyle)(4)) ? 8 : 4);
									break;
								case 8:
									eTTask = ((ETTask)(closeAction())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 6;
										break;
									}
									goto IL_008d;
								case 3:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 9:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_008d;
								case 6:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_01f1;
								case 4:
									{
										eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<PopupPanel>((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 3;
											break;
										}
										goto IL_01f1;
									}
									IL_01f1:
									num2 = 5;
									break;
									IL_008d:
									num2 = 0;
									break;
								}
								continue;
								end_IL_0055:
								break;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
								Log.Error((string)(ex.ToString()));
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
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
		private struct <ClickFriendRequestCallback>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MessageBoxStyle style;

			public SocialContactPanel <>4__this;

			public Func<ETTask> closeAction;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SocialContactPanel socialContactPanel = <>4__this;
				try
				{
					switch (0)
					{
					default:
						_ = 3;
						try
						{
							int num2 = num switch
							{
								0 => 11, 
								3 => 4, 
								2 => 9, 
								1 => 13, 
								_ => 0, 
							};
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 6:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 8:
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								default:
									num2 = ((style != (MessageBoxStyle)(4)) ? 3 : 2);
									continue;
								case 13:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02f2;
								case 2:
									eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<PopupPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_02ce;
								case 10:
									((ETTask)(eTTask)).GetResult();
									eTTask = ((ETTask)(((SocialContactPanel)(socialContactPanel)).RefreshFriendListUI())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 6;
										continue;
									}
									goto IL_02f2;
								case 14:
									((ETTask)(eTTask)).GetResult();
									break;
								case 4:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0263;
								case 1:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 9:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0257;
								case 5:
									((ETTask)(eTTask)).GetResult();
									eTTask = ((ETTask)(((SocialContactPanel)(socialContactPanel)).RefreshRedDotState())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 8;
										continue;
									}
									goto IL_0257;
								case 11:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_02ce;
								case 3:
									eTTask = ((ETTask)(closeAction())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 7;
										continue;
									}
									goto IL_0263;
								case 12:
									((ETTask)(eTTask)).GetResult();
									break;
								case 7:
									{
										num = (<>1__state = 3);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									}
									IL_02f2:
									num2 = 5;
									continue;
									IL_0257:
									num2 = 12;
									continue;
									IL_0263:
									num2 = 14;
									continue;
									IL_02ce:
									num2 = 10;
									continue;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
								Log.Error((string)(ex.ToString()));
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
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
		private struct <DeleteFriendRequest>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SocialContactPanel <>4__this;

			public ZoneFriendListItem data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SocialContactPanel socialContactPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 18 : 21);
					ZoneFriendListItem zoneFriendListItem2 = default;
					YIUI_SocialContactComponent yIUI_SocialContactComponent6 = default;
					ZoneFriendListItem zoneFriendListItem4 = default;
					ZoneFriendListItem zoneFriendListItem3 = default;
					object obj2 = default;
					YIUI_SocialContactComponent yIUI_SocialContactComponent4 = default;
					ETTask<bool> eTTask = default;
					YIUI_SocialContactComponent yIUI_SocialContactComponent2 = default;
					while (true)
					{
						ZoneFriendListItem zoneFriendListItem;
						object obj;
						switch (num2)
						{
						case 9:
							socialContactPanel._selectedFriendIndex = 0;
							zoneFriendListItem = ((SocialContactFriendData)(socialContactPanel._friendDataList[ExprUtility.Multiply((-1691519837), (0))])).RawData;
							if (zoneFriendListItem == null)
							{
								zoneFriendListItem2 = zoneFriendListItem;
								num2 = 11;
								break;
							}
							goto IL_0459;
						case 13:
						{
							int num5 = 0;
							int num6 = 0;
							TraceRt.ViewEnter((ExprUtility.Add((439216010), (-404286793))));
							UIHelper.ShowTips((string)("删除失败，请稍后重试"), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 15:
							((YIUI_SocialContactComponent)(yIUI_SocialContactComponent6)).StartChatWithFriend((ZoneFriendListItem)(zoneFriendListItem4));
							goto case 19;
						case 6:
							zoneFriendListItem3 = (ZoneFriendListItem)obj2;
							if (zoneFriendListItem3 != null)
							{
								num2 = 8;
								break;
							}
							goto IL_0261;
						case 17:
							((SocialContactPanel)(socialContactPanel)).RefreshFriendLoopScroll();
							goto IL_0261;
						case 20:
						{
							YIUI_SocialContactComponent yIUI_SocialContactComponent3 = ((SocialContactPanel)(socialContactPanel)).SocialContact;
							if (yIUI_SocialContactComponent3 == null)
							{
								yIUI_SocialContactComponent4 = yIUI_SocialContactComponent3;
								num2 = 14;
							}
							else
							{
								yIUI_SocialContactComponent4 = yIUI_SocialContactComponent3;
								num2 = 2;
							}
							break;
						}
						default:
							eTTask = ((ETTask<bool>)(((YIUI_SocialContactComponent)(((SocialContactPanel)(socialContactPanel)).SocialContact)).DeleteFriend((((ZoneFriendListItem)(data)).Id)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								break;
							}
							goto IL_0305;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((SocialContactPanel)(socialContactPanel)).ShowChatEmpty();
							goto IL_0261;
						case 0:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 1 : 13);
							break;
						case 7:
							obj = null;
							goto IL_043d;
						case 3:
						{
							zoneFriendListItem4 = zoneFriendListItem2;
							YIUI_SocialContactComponent yIUI_SocialContactComponent5 = ((SocialContactPanel)(socialContactPanel)).SocialContact;
							if (yIUI_SocialContactComponent5 == null)
							{
								yIUI_SocialContactComponent6 = yIUI_SocialContactComponent5;
								num2 = 19;
							}
							else
							{
								yIUI_SocialContactComponent6 = yIUI_SocialContactComponent5;
								num2 = 15;
							}
							break;
						}
						case 19:
							num2 = 17;
							break;
						case 14:
							num2 = 5;
							break;
						case 18:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0305;
						case 16:
							obj = ((YIUI_SocialContactComponent)(yIUI_SocialContactComponent2)).CurrentChatFriend;
							goto IL_043d;
						case 8:
							if (((ZoneFriendListItem)(zoneFriendListItem3)).Id == ((ZoneFriendListItem)(data)).Id)
							{
								num2 = 4;
								break;
							}
							goto IL_0261;
						case 11:
							zoneFriendListItem = ((SocialContactPanel)(socialContactPanel)).CreateZoneFriendListItem((SocialContactFriendData)(socialContactPanel._friendDataList[0]));
							goto IL_0459;
						case 2:
							((YIUI_SocialContactComponent)(yIUI_SocialContactComponent4)).EndCurrentChat();
							goto case 14;
						case 10:
							((SocialContactPanel)(socialContactPanel)).RefreshChatUI();
							goto end_IL_0037;
						case 4:
							num2 = ((socialContactPanel._friendDataList.Count <= ExprUtility.Multiply((-1691519837), (0))) ? 20 : 9);
							break;
						case 1:
							{
								int num3 = 0;
								int num4 = 0;
								TraceRt.ViewEnter((394525508));
								UIHelper.ShowTips((string)("操作成功"), (TipsMode)(num3), (num4));
								TraceRt.ViewExit();
								((SocialContactPanel)(socialContactPanel)).ConvertToLoopScrollData((List<ZoneFriendListItem>)(((YIUI_SocialContactComponent)(((SocialContactPanel)(socialContactPanel)).SocialContact)).FriendList));
								((SocialContactPanel)(socialContactPanel)).RefreshFriendLoopScroll();
								YIUI_SocialContactComponent yIUI_SocialContactComponent = ((SocialContactPanel)(socialContactPanel)).SocialContact;
								if (yIUI_SocialContactComponent == null)
								{
									yIUI_SocialContactComponent2 = yIUI_SocialContactComponent;
									num2 = 7;
								}
								else
								{
									yIUI_SocialContactComponent2 = yIUI_SocialContactComponent;
									num2 = 16;
								}
								break;
							}
							IL_0305:
							num2 = 0;
							break;
							IL_0459:
							zoneFriendListItem2 = zoneFriendListItem;
							num2 = 3;
							break;
							IL_043d:
							obj2 = obj;
							num2 = 6;
							break;
							IL_0261:
							num2 = 10;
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
		private struct <OnOpen>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SocialContactPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SocialContactPanel socialContactPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 14 : 4);
					ETTask eTTask = default;
					Scene clientScene = default;
					ZoneFriendListItem zoneFriendListItem2 = default;
					while (true)
					{
						ZoneFriendListItem zoneFriendListItem3;
						switch (num2)
						{
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0371;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014b;
						case 13:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((SocialContactPanel)(socialContactPanel)).RefreshRedDotState())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_014b;
						case 16:
						{
							Scene scene = clientScene;
							int num3 = 0;
							TraceRt.ViewEnter((205200918));
							((Entity)(scene)).AddComponent<YIUI_SocialContactComponent>((((byte)num3)) != 0);
							TraceRt.ViewExit();
							goto IL_0275;
						}
						case 2:
							zoneFriendListItem3 = ((SocialContactPanel)(socialContactPanel)).CreateZoneFriendListItem((SocialContactFriendData)(socialContactPanel._friendDataList[ExprUtility.Multiply((-1691519837), (0))]));
							goto IL_0400;
						case 8:
							socialContactPanel._isManageMode = (byte)(0) != 0;
							if ((UnityEngine.Object)(((SocialContactPanelBase)(socialContactPanel)).u_ComFriendSetBtn) != (UnityEngine.Object)(null))
							{
								num2 = 9;
								continue;
							}
							goto IL_0294;
						case 12:
							clientScene = YIUIComponent.ClientScene;
							if (((Entity)(clientScene)).GetComponent<YIUI_SocialContactComponent>() == null)
							{
								num2 = 16;
								continue;
							}
							goto IL_0275;
						case 3:
							((ETTask)(eTTask)).GetResult();
							num2 = ((socialContactPanel._friendDataList.Count <= 0) ? 0 : 7);
							continue;
						default:
							num2 = ((num != (1)) ? 12 : 15);
							continue;
						case 5:
							socialContactPanel._selectedFriendIndex = ExprUtility.Multiply((-1691519837), (0));
							eTTask = ((ETTask)(((SocialContactPanel)(socialContactPanel)).RefreshFriendListUI())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0371;
						case 9:
							((UIStateBinder)(((SocialContactPanelBase)(socialContactPanel)).u_ComFriendSetBtn)).ApplyState((ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_0294;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((SocialContactPanel)(socialContactPanel)).ShowChatEmpty();
							goto IL_0269;
						case 7:
							zoneFriendListItem3 = ((SocialContactFriendData)(socialContactPanel._friendDataList[ExprUtility.Multiply((-1691519837), (0))])).RawData;
							if (zoneFriendListItem3 == null)
							{
								zoneFriendListItem2 = zoneFriendListItem3;
								num2 = 2;
								continue;
							}
							goto IL_0400;
						case 1:
						{
							ZoneFriendListItem zoneFriendListItem = zoneFriendListItem2;
							((YIUI_SocialContactComponent)(((SocialContactPanel)(socialContactPanel)).SocialContact)).StartChatWithFriend((ZoneFriendListItem)(zoneFriendListItem));
							((SocialContactPanel)(socialContactPanel)).RefreshChatUI();
							goto IL_0269;
						}
						case 6:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0269:
							num2 = 6;
							continue;
							IL_0275:
							num2 = 8;
							continue;
							IL_0371:
							num2 = 13;
							continue;
							IL_014b:
							num2 = 3;
							continue;
							IL_0294:
							num2 = 5;
							continue;
							IL_0400:
							zoneFriendListItem2 = zoneFriendListItem3;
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
		private struct <RefreshFriendListAfterManage>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SocialContactPanel <>4__this;

			private YIUI_SocialContactComponent <component>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SocialContactPanel socialContactPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 8);
					ETTask eTTask = default;
					ZoneFriendListItem zoneFriendListItem5 = default;
					ZoneFriendListItem zoneFriendListItem4 = default;
					YIUI_SocialContactComponent yIUI_SocialContactComponent4 = default;
					YIUI_SocialContactComponent yIUI_SocialContactComponent2 = default;
					ZoneFriendListItem zoneFriendListItem3 = default;
					ZoneFriendListItem zoneFriendListItem2 = default;
					while (true)
					{
						ZoneFriendListItem zoneFriendListItem6;
						ZoneFriendListItem zoneFriendListItem;
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 19:
							num2 = 10;
							break;
						case 16:
							socialContactPanel._selectedFriendIndex = 0;
							zoneFriendListItem6 = ((SocialContactFriendData)(socialContactPanel._friendDataList[0])).RawData;
							if (zoneFriendListItem6 == null)
							{
								zoneFriendListItem5 = zoneFriendListItem6;
								num2 = 15;
								break;
							}
							goto IL_0425;
						case 2:
						{
							zoneFriendListItem4 = zoneFriendListItem5;
							YIUI_SocialContactComponent yIUI_SocialContactComponent3 = ((SocialContactPanel)(socialContactPanel)).SocialContact;
							if (yIUI_SocialContactComponent3 == null)
							{
								yIUI_SocialContactComponent4 = yIUI_SocialContactComponent3;
								num2 = 19;
							}
							else
							{
								yIUI_SocialContactComponent4 = yIUI_SocialContactComponent3;
								num2 = 11;
							}
							break;
						}
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00da;
						case 5:
							if (socialContactPanel._selectedFriendIndex >= 0)
							{
								num2 = 20;
								break;
							}
							goto IL_02e6;
						default:
							<component>5__2 = ((SocialContactPanel)(socialContactPanel)).SocialContact;
							if (<component>5__2 != null)
							{
								num2 = 6;
								break;
							}
							goto IL_0194;
						case 18:
							((SocialContactPanel)(socialContactPanel)).RefreshFriendLoopScroll();
							if (socialContactPanel._friendDataList.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 5;
								break;
							}
							goto IL_02e6;
						case 14:
							((SocialContactPanel)(socialContactPanel)).ShowChatEmpty();
							goto end_IL_0037;
						case 10:
							((SocialContactPanel)(socialContactPanel)).RefreshChatUI();
							((SocialContactPanel)(socialContactPanel)).RefreshFriendLoopScroll();
							goto end_IL_0037;
						case 17:
							((SocialContactPanel)(socialContactPanel)).RefreshChatUI();
							goto end_IL_0037;
						case 12:
							((YIUI_SocialContactComponent)(yIUI_SocialContactComponent2)).StartChatWithFriend((ZoneFriendListItem)(zoneFriendListItem3));
							goto case 4;
						case 6:
							eTTask = ((ETTask)(((YIUI_SocialContactComponent)(<component>5__2)).RefreshFriendList())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								break;
							}
							goto IL_00da;
						case 3:
							zoneFriendListItem = ((SocialContactPanel)(socialContactPanel)).CreateZoneFriendListItem((SocialContactFriendData)(socialContactPanel._friendDataList[socialContactPanel._selectedFriendIndex]));
							goto IL_03ed;
						case 11:
							((YIUI_SocialContactComponent)(yIUI_SocialContactComponent4)).StartChatWithFriend((ZoneFriendListItem)(zoneFriendListItem4));
							goto case 19;
						case 15:
							zoneFriendListItem6 = ((SocialContactPanel)(socialContactPanel)).CreateZoneFriendListItem((SocialContactFriendData)(socialContactPanel._friendDataList[0]));
							goto IL_0425;
						case 20:
							if (socialContactPanel._selectedFriendIndex < socialContactPanel._friendDataList.Count)
							{
								num2 = 0;
								break;
							}
							goto IL_02e6;
						case 4:
							num2 = 17;
							break;
						case 13:
							num2 = ((socialContactPanel._friendDataList.Count > 0) ? 16 : 14);
							break;
						case 21:
						{
							zoneFriendListItem3 = zoneFriendListItem2;
							YIUI_SocialContactComponent yIUI_SocialContactComponent = ((SocialContactPanel)(socialContactPanel)).SocialContact;
							if (yIUI_SocialContactComponent == null)
							{
								yIUI_SocialContactComponent2 = yIUI_SocialContactComponent;
								num2 = 4;
							}
							else
							{
								yIUI_SocialContactComponent2 = yIUI_SocialContactComponent;
								num2 = 12;
							}
							break;
						}
						case 0:
							zoneFriendListItem = ((SocialContactFriendData)(socialContactPanel._friendDataList[socialContactPanel._selectedFriendIndex])).RawData;
							if (zoneFriendListItem == null)
							{
								zoneFriendListItem2 = zoneFriendListItem;
								num2 = 3;
								break;
							}
							goto IL_03ed;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								((SocialContactPanel)(socialContactPanel)).ConvertToLoopScrollData((List<ZoneFriendListItem>)(((YIUI_SocialContactComponent)(<component>5__2)).FriendList));
								goto IL_0194;
							}
							IL_02e6:
							num2 = 13;
							break;
							IL_00da:
							num2 = 9;
							break;
							IL_03ed:
							zoneFriendListItem2 = zoneFriendListItem;
							num2 = 21;
							break;
							IL_0425:
							zoneFriendListItem5 = zoneFriendListItem6;
							num2 = 2;
							break;
							IL_0194:
							num2 = 18;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<component>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<component>5__2 = null;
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
		private struct <RefreshFriendListUI>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SocialContactPanel <>4__this;

			private YIUI_SocialContactComponent <component>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SocialContactPanel socialContactPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009f;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = ((ETTask)(((YIUI_SocialContactComponent)(<component>5__2)).RefreshFriendList())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_009f;
						default:
							<component>5__2 = ((SocialContactPanel)(socialContactPanel)).SocialContact;
							if (<component>5__2 != null)
							{
								num2 = 4;
								continue;
							}
							break;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((SocialContactPanel)(socialContactPanel)).ConvertToLoopScrollData((List<ZoneFriendListItem>)(((YIUI_SocialContactComponent)(<component>5__2)).FriendList));
								((SocialContactPanel)(socialContactPanel)).RefreshFriendLoopScroll();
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
					<component>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<component>5__2 = null;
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
		private struct <RefreshRedDotState>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SocialContactPanel <>4__this;

			private YIUI_SocialContactComponent <component>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SocialContactPanel socialContactPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 4);
					ETTask eTTask = default;
					bool flag = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = ((ETTask)(((YIUI_SocialContactComponent)(<component>5__2)).RefreshRequestList())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_005b;
						case 1:
							((ETTask)(eTTask)).GetResult();
							flag = ((YIUI_SocialContactComponent)(<component>5__2)).TotalRequestCount > 0;
							if ((UnityEngine.Object)(((SocialContactPanelBase)(socialContactPanel)).u_ComRedDotRectTransform) != (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							break;
						case 3:
							((GameObject)(((UnityEngine.Component)(((SocialContactPanelBase)(socialContactPanel)).u_ComRedDotRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005b;
						default:
							<component>5__2 = ((SocialContactPanel)(socialContactPanel)).SocialContact;
							if (<component>5__2 != null)
							{
								num2 = 5;
								continue;
							}
							break;
						case 2:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_005b:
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
					<component>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<component>5__2 = null;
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
		private struct <ScrollChatToBottom>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SocialContactPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SocialContactPanel socialContactPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((SocialContactPanelBase)(socialContactPanel)).u_ComU_listChat)).normalizedPosition = (new Vector2(1913848805, 1913848805));
							break;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0126;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(((SocialContactPanelBase)(socialContactPanel)).u_ComU_listChat) != (UnityEngine.Object)(null))
							{
								num2 = 2;
								continue;
							}
							break;
						case 0:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0126;
							}
							IL_0126:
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
		private struct <SendChatMessage>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SocialContactPanel <>4__this;

			public string content;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SocialContactPanel socialContactPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 9);
					object obj2 = default;
					ETTask<ZoneChatInfoMsg> eTTask = default;
					YIUI_SocialContactComponent yIUI_SocialContactComponent = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 0:
							num2 = ((obj2 == null) ? 1 : 11);
							continue;
						case 3:
							((SocialContactPanel)(socialContactPanel)).RefreshChatUI();
							goto end_IL_0037;
						case 11:
							eTTask = ((ETTask<ZoneChatInfoMsg>)(((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).SendMessageToCurrentFriend((string)(content)))).GetAwaiter();
							if (!((ETTask<ZoneChatInfoMsg>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01f9;
						case 9:
							eTTask = (ETTask<ZoneChatInfoMsg>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f9;
						case 1:
						{
							int num5 = 0;
							int num6 = 0;
							TraceRt.ViewEnter((13416567));
							UIHelper.ShowTips((string)("请先选择聊天对象"), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 10:
							((TMP_InputField)(((SocialContactPanelBase)(socialContactPanel)).u_ComU_chatInput)).text = (string)(string.Empty);
							goto IL_02a1;
						case 5:
							if ((UnityEngine.Object)(((SocialContactPanelBase)(socialContactPanel)).u_ComU_chatInput) != (UnityEngine.Object)(null))
							{
								num2 = 10;
								continue;
							}
							goto IL_02a1;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							obj = ((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).CurrentChatFriend;
							break;
						case 2:
						{
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							int num4 = 0;
							TraceRt.ViewEnter((0x40FC05BB ^ 1586618243));
							UIHelper.ShowTips((string)("消息发送失败，请稍后重试"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 7:
							num2 = ((((ETTask<ZoneChatInfoMsg>)(eTTask)).GetResult() == null) ? 2 : 5);
							continue;
						default:
							{
								yIUI_SocialContactComponent = ((SocialContactPanel)(socialContactPanel)).SocialContact;
								if (yIUI_SocialContactComponent == null)
								{
									obj = null;
									break;
								}
								num2 = 8;
								continue;
							}
							IL_01f9:
							num2 = 7;
							continue;
							IL_02a1:
							num2 = 3;
							continue;
						}
						obj2 = obj;
						num2 = 0;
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
		private struct <SendMessageToCurrentFriend>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SocialContactPanel <>4__this;

			public string content;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SocialContactPanel socialContactPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 5);
					ETTask<ZoneChatInfoMsg> eTTask = default;
					YIUI_SocialContactComponent yIUI_SocialContactComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = ((ETTask<ZoneChatInfoMsg>)(((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).SendMessageToCurrentFriend((string)(content)))).GetAwaiter();
							if (!((ETTask<ZoneChatInfoMsg>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								break;
							}
							goto IL_01d2;
						case 5:
							eTTask = (ETTask<ZoneChatInfoMsg>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d2;
						case 8:
							((SocialContactPanel)(socialContactPanel)).RefreshChatUI();
							goto end_IL_0037;
						case 1:
						{
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((417973736));
							UIHelper.ShowTips((string)("请输入消息内容"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 6:
							num2 = ((!string.IsNullOrEmpty(content)) ? 7 : 1);
							break;
						case 4:
						{
							int num7 = 0;
							int num8 = 0;
							TraceRt.ViewEnter((32338261));
							UIHelper.ShowTips((string)("请先选择聊天对象"), (TipsMode)(num7), (num8));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 2:
							num2 = ((((ETTask<ZoneChatInfoMsg>)(eTTask)).GetResult() == null) ? 3 : 8);
							break;
						case 3:
						{
							int num5 = 0;
							int num6 = 0;
							TraceRt.ViewEnter((477766050));
							UIHelper.ShowTips((string)("消息发送失败，请稍后重试"), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						default:
							yIUI_SocialContactComponent = ((SocialContactPanel)(socialContactPanel)).SocialContact;
							num2 = ((((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).CurrentChatFriend == null) ? 4 : 6);
							break;
						case 9:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_01d2:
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

		private ZoneFriendListItem _searchResult;

		private bool _isManageMode;

		private int _selectedFriendIndex;

		private YIUILoopScroll<SocialContactFriendData, FriendListItem> _friendLoopScroll;

		private List<SocialContactFriendData> _friendDataList = new List<SocialContactFriendData>();

		private YIUILoopScroll<SocialContactChatData, Item_ChatBubble> _chatLoopScroll;

		private List<SocialContactChatData> _chatDataList = new List<SocialContactChatData>();

		private YIUI_SocialContactComponent SocialContact => ((Entity)(YIUIComponent.ClientScene)).GetComponent<YIUI_SocialContactComponent>();

		protected override void Initialize()
		{
			((SocialContactPanel)(this)).InitLoopScroll();
			((SocialContactPanel)(this)).InitChatInput();
		}

		private void InitLoopScroll()
		{
						goto __obf_state_213_default;
			__obf_state_213_3:
				if ((UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComU_listChat) != (UnityEngine.Object)(null))
				{
					goto __obf_state_213_2;
				}
				return;
			__obf_state_213_0:
				_friendLoopScroll = new YIUILoopScroll<SocialContactFriendData, FriendListItem>(((SocialContactPanelBase)(this)).u_ComU_listFriend, OnFriendItemRenderer);
				goto IL_0046;
			__obf_state_213_2:
				_chatLoopScroll = new YIUILoopScroll<SocialContactChatData, Item_ChatBubble>(((SocialContactPanelBase)(this)).u_ComU_listChat, OnChatItemRenderer);
				return;
			__obf_state_213_default:
				{
					if ((UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComU_listFriend) != (UnityEngine.Object)(null))
					{
						goto __obf_state_213_0;
					}
					goto IL_0046;
				}
			IL_0046:
				goto __obf_state_213_3;


		}

		private void InitChatInput()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComU_chatSendBtn) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((UnityEngine.Events.UnityEvent)(((Button)(((SocialContactPanelBase)(this)).u_ComU_chatSendBtn)).onClick)).AddListener((UnityAction)(new UnityAction(OnChatSendBtnClick)));
					return;
				}
				num = 0;
			}
		}

		private void OnChatItemRenderer(int index, SocialContactChatData data, Item_ChatBubble item, bool select)
		{
			if (data != null && item != null)
			{
				switch (0)
				{
				}
				((Item_ChatBubble)(item)).SetData((ZoneChatInfoMsg)(((SocialContactChatData)(data)).ChatMsg), (((SocialContactChatData)(data)).SelfPlayerId));
			}
		}

		private void OnChatSendBtnClick()
		{
			int num = 3;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					text = ((TMP_InputField)(((SocialContactPanelBase)(this)).u_ComU_chatInput)).text;
					num = ((!string.IsNullOrWhiteSpace(text)) ? 2 : 1);
					break;
				default:
					if (!(UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComU_chatInput) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 1:
				{
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((888117));
					UIHelper.ShowTips((string)("请输入消息内容"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					((ETTask)(((SocialContactPanel)(this)).SendChatMessage((string)(text)))).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<SendChatMessage>d__14))]
		private unsafe ETTask SendChatMessage(string content)
		{
			<SendChatMessage>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.content = content;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnFriendItemRenderer(int index, SocialContactFriendData data, FriendListItem item, bool select)
		{
			if (data == null || item == null)
			{
				return;
			}
			int num = 2;
			ZoneFriendListItem zoneFriendListItem2 = default;
			while (true)
			{
				ZoneFriendListItem zoneFriendListItem3;
				switch (num)
				{
				default:
					zoneFriendListItem3 = ((SocialContactFriendData)(data)).RawData;
					if (zoneFriendListItem3 == null)
					{
						zoneFriendListItem2 = zoneFriendListItem3;
						num = 0;
						break;
					}
					goto IL_0058;
				case 0:
					zoneFriendListItem3 = ((SocialContactPanel)(this)).CreateZoneFriendListItem((SocialContactFriendData)(data));
					goto IL_0058;
				case 1:
					{
						ZoneFriendListItem zoneFriendListItem = zoneFriendListItem2;
						((FriendListItem)(item)).SetData((ZoneFriendListItem)(zoneFriendListItem), (((byte)(0))) != 0, ((_isManageMode ? ((byte)1) : ((byte)0))) != 0, (Action<ZoneFriendListItem>)(new Action<ZoneFriendListItem>(OnFriendItemClicked)), (Action<ZoneFriendListItem>)(null), (Action<ZoneFriendListItem>)(null), (Action<ZoneFriendListItem>)(new Action<ZoneFriendListItem>(OnDeleteFriend)));
						((FriendListItem)(item)).SetSelected((((index == _selectedFriendIndex) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0058:
					zoneFriendListItem2 = zoneFriendListItem3;
					num = 1;
					break;
				}
			}
		}

		private ZoneFriendListItem CreateZoneFriendListItem(SocialContactFriendData data)
		{
			ZoneFriendListItem zoneFriendListItem = new ZoneFriendListItem();
			((ZoneFriendListItem)(zoneFriendListItem)).Id = (((SocialContactFriendData)(data)).Id);
			((ZoneFriendListItem)(zoneFriendListItem)).Name = (string)(((SocialContactFriendData)(data)).Name);
			return zoneFriendListItem;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnityEngine.Events.UnityEvent)(((Button)(((SocialContactPanelBase)(this)).u_ComU_chatSendBtn)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnChatSendBtnClick)));
					return;
				}
				if ((UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComU_chatSendBtn) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__21))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RefreshRedDotState>d__22))]
		private unsafe ETTask RefreshRedDotState()
		{
			<RefreshRedDotState>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			int num = 0;
			YIUI_SocialContactComponent yIUI_SocialContactComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).EndCurrentChat();
					return;
				}
				YIUI_SocialContactComponent yIUI_SocialContactComponent2 = ((SocialContactPanel)(this)).SocialContact;
				if (yIUI_SocialContactComponent2 == null)
				{
					yIUI_SocialContactComponent = yIUI_SocialContactComponent2;
					num = 2;
				}
				else
				{
					yIUI_SocialContactComponent = yIUI_SocialContactComponent2;
					num = 1;
				}
			}
		}

		private void RefreshFriendLoopScroll()
		{
			bool flag = default;
						goto __obf_state_214_default;
			__obf_state_214_4:
				if ((UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComSumTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_214_5;
				}
				goto IL_00b4;
			__obf_state_214_1:
				if ((UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComPlayerGroupRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_214_6;
				}
				goto IL_0072;
			__obf_state_214_default:
				if (_friendLoopScroll != null)
				{
					goto __obf_state_214_4;
				}
				return;
			__obf_state_214_6:
				((GameObject)(((UnityEngine.Component)(((SocialContactPanelBase)(this)).u_ComPlayerGroupRectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0072;
			__obf_state_214_7:
				flag = _friendDataList.Count == 0;
				if ((UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComEmptyPlayerRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_214_2;
				}
				goto IL_0062;
			__obf_state_214_2:
				((GameObject)(((UnityEngine.Component)(((SocialContactPanelBase)(this)).u_ComEmptyPlayerRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0062;
			__obf_state_214_5:
				((TMP_Text)(((SocialContactPanelBase)(this)).u_ComSumTextMeshProUGUI)).text = (string)($"{_friendDataList.Count}/{100}");
				goto IL_00b4;
			__obf_state_214_3:
				{
					((YIUILoopScroll<SocialContactFriendData, FriendListItem>)(_friendLoopScroll)).SetDataRefresh((IList<SocialContactFriendData>)(_friendDataList));
					return;
				}
			IL_0072:
				goto __obf_state_214_3;
			IL_0062:
				goto __obf_state_214_1;
			IL_00b4:
				goto __obf_state_214_7;


		}

		private void RefreshChatLoopScroll()
		{
						goto __obf_state_215_default;
			__obf_state_215_default:
				if (_chatLoopScroll == null)
				{
					return;
				}
				goto __obf_state_215_1;
			__obf_state_215_0:
				if ((UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComU_listChat) != (UnityEngine.Object)(null))
				{
					goto __obf_state_215_2;
				}
				return;
			__obf_state_215_1:
				((YIUILoopScroll<SocialContactChatData, Item_ChatBubble>)(_chatLoopScroll)).SetDataRefresh((IList<SocialContactChatData>)(_chatDataList));
				if (_chatDataList.Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_215_0;
				}
				return;
			__obf_state_215_2:
				((ETTask)(((SocialContactPanel)(this)).ScrollChatToBottom())).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<ScrollChatToBottom>d__26))]
		private unsafe ETTask ScrollChatToBottom()
		{
			<ScrollChatToBottom>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private ulong GetSelfPlayerId()
		{
			int num = 2;
			PlayerComponent playerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (ulong)ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return ((PlayerComponent)(playerComponent)).GID;
				}
				playerComponent = ((Entity)(YIUIComponent.ClientScene)).PlayerComp();
				num = ((playerComponent == null) ? 1 : 0);
			}
		}

		[AsyncStateMachine(typeof(<RefreshFriendListUI>d__28))]
		public unsafe ETTask RefreshFriendListUI()
		{
			<RefreshFriendListUI>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ConvertToLoopScrollData(List<ZoneFriendListItem> items)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_friendDataList.Clear();
					if (items == null)
					{
						return;
					}
					break;
				case 0:
				{
					List<ZoneFriendListItem>.Enumerator enumerator = items.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							ZoneFriendListItem current = enumerator.Current;
							SocialContactFriendData socialContactFriendData = new SocialContactFriendData();
							((SocialContactFriendData)(socialContactFriendData)).Id = (((ZoneFriendListItem)(current)).Id);
							((SocialContactFriendData)(socialContactFriendData)).Name = (string)(((ZoneFriendListItem)(current)).Name);
							((SocialContactFriendData)(socialContactFriendData)).RawData = (ZoneFriendListItem)(current);
							SocialContactFriendData item = socialContactFriendData;
							_friendDataList.Add(item);
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		private void RefreshChatUI()
		{
			int num = 15;
			List<ZoneChatInfoMsg> list = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj = default;
			YIUI_SocialContactComponent yIUI_SocialContactComponent = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			ZoneFriendListItem zoneFriendListItem2 = default;
			bool flag = default;
			ulong num2 = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			object obj3 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI4;
				object obj2;
				TextMeshProUGUI textMeshProUGUI6;
				object obj4;
				switch (num)
				{
				case 9:
					if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						continue;
					}
					break;
				case 11:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj);
					goto IL_0098;
				case 2:
					textMeshProUGUI4 = textMeshProUGUI3;
					obj2 = string.Empty;
					goto IL_02d6;
				case 12:
					if ((UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComChatRectTransform) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_0090;
				default:
					yIUI_SocialContactComponent = ((SocialContactPanel)(this)).SocialContact;
					if (yIUI_SocialContactComponent == null)
					{
						return;
					}
					num = 0;
					continue;
				case 6:
					textMeshProUGUI6 = textMeshProUGUI2;
					obj4 = ((ZoneFriendListItem)(zoneFriendListItem2)).Name;
					goto IL_02b6;
				case 7:
					((GameObject)(((UnityEngine.Component)(((SocialContactPanelBase)(this)).u_ComChatEmptyRectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_025e;
				case 13:
					_chatDataList.Clear();
					((SocialContactPanel)(this)).RefreshChatLoopScroll();
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(((SocialContactPanelBase)(this)).u_ComChatRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0090;
				case 0:
					if ((UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComU_chatPlayerName) != (UnityEngine.Object)(null))
					{
						num = 8;
						continue;
					}
					goto IL_0098;
				case 10:
					num2 = ((SocialContactPanel)(this)).GetSelfPlayerId();
					list = ((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).GetChatMessagesWithFriend((((ZoneFriendListItem)(((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).CurrentChatFriend)).Id));
					_chatDataList.Clear();
					if (list != null)
					{
						num = 9;
						continue;
					}
					break;
				case 3:
					textMeshProUGUI6 = textMeshProUGUI2;
					obj4 = null;
					goto IL_02b6;
				case 5:
					textMeshProUGUI4 = textMeshProUGUI5;
					obj2 = obj3;
					if (obj2 == null)
					{
						obj = obj2;
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 2;
						continue;
					}
					goto IL_02d6;
				case 8:
				{
					TextMeshProUGUI textMeshProUGUI = ((SocialContactPanelBase)(this)).u_ComU_chatPlayerName;
					ZoneFriendListItem zoneFriendListItem = ((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).CurrentChatFriend;
					if (zoneFriendListItem == null)
					{
						zoneFriendListItem2 = zoneFriendListItem;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 3;
					}
					else
					{
						zoneFriendListItem2 = zoneFriendListItem;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 6;
					}
					continue;
				}
				case 14:
					flag = ((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).CurrentChatFriend != null;
					if ((UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComChatEmptyRectTransform) != (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_025e;
				case 4:
					{
						List<ZoneChatInfoMsg>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0345:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_02f7;
									}
									ZoneChatInfoMsg current = enumerator.Current;
									List<SocialContactChatData> chatDataList = _chatDataList;
									SocialContactChatData socialContactChatData = new SocialContactChatData();
									((SocialContactChatData)(socialContactChatData)).ChatMsg = (ZoneChatInfoMsg)(current);
									((SocialContactChatData)(socialContactChatData)).SelfPlayerId = (num2);
									chatDataList.Add(socialContactChatData);
									goto IL_0345;
									continue;
									end_IL_02f7:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						break;
					}
					IL_0090:
					num = ((!flag) ? 13 : 10);
					continue;
					IL_0098:
					num = 14;
					continue;
					IL_025e:
					num = 12;
					continue;
					IL_02b6:
					obj3 = obj4;
					textMeshProUGUI5 = textMeshProUGUI6;
					num = 5;
					continue;
					IL_02d6:
					obj = obj2;
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 11;
					continue;
				}
				break;
			}
			switch (0)
			{
			}
			((SocialContactPanel)(this)).RefreshChatLoopScroll();
		}

		private void OnFriendItemClicked(ZoneFriendListItem data)
		{
			int num2 = default;
			<>c__DisplayClass31_0 obj = default;
						goto __obf_state_216_default;
			__obf_state_216_1:
				_selectedFriendIndex = num2;
				((SocialContactPanel)(this)).RefreshFriendLoopScroll();
				goto IL_002e;
			__obf_state_216_default:
				obj = new <>c__DisplayClass31_0();
				obj.data = data;
				num2 = _friendDataList.FindIndex(obj.<OnFriendItemClicked>b__0);
				if (num2 >= 0)
				{
					goto __obf_state_216_1;
				}
				goto IL_002e;
			__obf_state_216_0:
				{
					((YIUI_SocialContactComponent)(((SocialContactPanel)(this)).SocialContact)).StartChatWithFriend((ZoneFriendListItem)(obj.data));
					((SocialContactPanel)(this)).RefreshChatUI();
					return;
				}
			IL_002e:
				goto __obf_state_216_0;


		}

		private void OnDeleteFriend(ZoneFriendListItem data)
		{
			string text = "移除好友后，" + ((ZoneFriendListItem)(data)).Name + "将从好友列表中消失";
			Action<MessageBoxCallbackData> action = (MessageBoxCallbackData callbackData) =>
			{
				((SocialContactPanel)(this)).OnDeleteFriendConfirm((MessageBoxCallbackData)(callbackData), (ZoneFriendListItem)(data));
			};
			int num = 3;
			int num2 = 1;
			int num3 = ExprUtility.Xor((-2097817526), (-2097817525));
			int num4 = 1;
			TraceRt.ViewEnter((43639049));
			UIHelper.ShowMessageBox((string)(text), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num), (MessageBoxType)(num2), (string)("确定"), (string)("取消"), (((byte)num3)) != 0, (BtnColor)(num4), (System.Action)(null));
			TraceRt.ViewExit();
		}

		private void OnDeleteFriendConfirm(MessageBoxCallbackData callbackData, ZoneFriendListItem friendData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (callbackData.style == (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						break;
					}
					return;
				case 1:
					((ETTask)(((SocialContactPanel)(this)).DeleteFriendRequest((ZoneFriendListItem)(friendData)))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<DeleteFriendRequest>d__34))]
		private unsafe ETTask DeleteFriendRequest(ZoneFriendListItem data)
		{
			<DeleteFriendRequest>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnChatNotifyReceived(List<ZoneChatInfoMsg> chatMsgs)
		{
			int num = 0;
			YIUI_SocialContactComponent yIUI_SocialContactComponent = default;
			ZoneChatInfoMsg current = default;
			ZoneChatRoleInfoMsg zoneChatRoleInfoMsg4 = default;
			ulong? num4 = default;
			ulong? num6 = default;
			ZoneChatRoleInfoMsg zoneChatRoleInfoMsg2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					yIUI_SocialContactComponent = ((SocialContactPanel)(this)).SocialContact;
					if (yIUI_SocialContactComponent == null)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).OnChatNotifyReceived((List<ZoneChatInfoMsg>)(chatMsgs));
					if (((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).CurrentChatFriend != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					List<ZoneChatInfoMsg>.Enumerator enumerator = chatMsgs.GetEnumerator();
					try
					{
						while (true)
						{
							num = 4;
							while (true)
							{
								ulong? num2;
								ulong? num3;
								switch (num)
								{
								case 3:
								{
									ZoneChatRoleInfoMsg zoneChatRoleInfoMsg3 = ((ZoneChatInfoMsg)(current)).Sender;
									if (zoneChatRoleInfoMsg3 == null)
									{
										zoneChatRoleInfoMsg4 = zoneChatRoleInfoMsg3;
										num = 1;
									}
									else
									{
										zoneChatRoleInfoMsg4 = zoneChatRoleInfoMsg3;
										num = 5;
									}
									continue;
								}
								case 7:
									num2 = null;
									goto IL_025a;
								case 4:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 2;
									continue;
								case 9:
									if (num4 != ((ZoneFriendListItem)(((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).CurrentChatFriend)).Id)
									{
										num = 0;
										continue;
									}
									goto IL_00ff;
								case 8:
								{
									ulong? num5 = num6;
									ulong num7 = ((ZoneFriendListItem)(((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).CurrentChatFriend)).Id;
									if (ExprUtility.And(((num5.GetValueOrDefault() == num7) ? 1 : 0), (num5.HasValue ? 1 : 0)) == 0)
									{
										break;
									}
									goto IL_00ff;
								}
								case 1:
									num3 = null;
									goto IL_0230;
								case 10:
									num2 = ((ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg2)).PlayerId;
									goto IL_025a;
								case 5:
									num3 = ((ZoneChatRoleInfoMsg)(zoneChatRoleInfoMsg4)).PlayerId;
									goto IL_0230;
								case 0:
								{
									ZoneChatRoleInfoMsg zoneChatRoleInfoMsg = ((ZoneChatInfoMsg)(current)).Receiver;
									if (zoneChatRoleInfoMsg == null)
									{
										zoneChatRoleInfoMsg2 = zoneChatRoleInfoMsg;
										num = 7;
									}
									else
									{
										zoneChatRoleInfoMsg2 = zoneChatRoleInfoMsg;
										num = 10;
									}
									continue;
								}
								case 6:
									((SocialContactPanel)(this)).RefreshChatUI();
									return;
								default:
									{
										current = enumerator.Current;
										if (((ZoneChatInfoMsg)(current)).Channel == (1))
										{
											num = 3;
											continue;
										}
										break;
									}
									IL_0230:
									num4 = num3;
									num = 9;
									continue;
									IL_025a:
									num6 = num2;
									num = 8;
									continue;
									IL_00ff:
									num = 6;
									continue;
								}
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<SendMessageToCurrentFriend>d__36))]
		public unsafe ETTask SendMessageToCurrentFriend(string content)
		{
			<SendMessageToCurrentFriend>d__36 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.content = content;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public List<ZoneChatInfoMsg> GetChatMessagesWithFriend(ulong friendId)
		{
			int num = 0;
			object obj3 = default;
			object result = default;
			YIUI_SocialContactComponent yIUI_SocialContactComponent = default;
			while (true)
			{
				object obj2;
				object obj;
				switch (num)
				{
				case 5:
					obj2 = obj3;
					if (obj2 == null)
					{
						result = obj2;
						num = 2;
						break;
					}
					goto IL_0084;
				default:
				{
					YIUI_SocialContactComponent yIUI_SocialContactComponent2 = ((SocialContactPanel)(this)).SocialContact;
					if (yIUI_SocialContactComponent2 == null)
					{
						yIUI_SocialContactComponent = yIUI_SocialContactComponent2;
						num = 3;
					}
					else
					{
						yIUI_SocialContactComponent = yIUI_SocialContactComponent2;
						num = 4;
					}
					break;
				}
				case 4:
					obj = ((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).GetChatMessagesWithFriend((friendId));
					goto IL_0072;
				case 2:
					obj2 = new List<ZoneChatInfoMsg>();
					goto IL_0084;
				case 3:
					obj = null;
					goto IL_0072;
				case 1:
					{
						return (List<ZoneChatInfoMsg>)result;
					}
					IL_0072:
					obj3 = obj;
					num = 5;
					break;
					IL_0084:
					result = obj2;
					num = 1;
					break;
				}
			}
		}

		public void ClearChatMessagesWithFriend(ulong friendId)
		{
			int num = 0;
			YIUI_SocialContactComponent yIUI_SocialContactComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).ClearChatMessagesWithFriend((friendId));
					goto case 3;
				case 3:
					num = 2;
					continue;
				case 2:
					((SocialContactPanel)(this)).RefreshChatUI();
					return;
				}
				YIUI_SocialContactComponent yIUI_SocialContactComponent2 = ((SocialContactPanel)(this)).SocialContact;
				if (yIUI_SocialContactComponent2 == null)
				{
					yIUI_SocialContactComponent = yIUI_SocialContactComponent2;
					num = 3;
				}
				else
				{
					yIUI_SocialContactComponent = yIUI_SocialContactComponent2;
					num = 1;
				}
			}
		}

		public void ClearAllChatMessages()
		{
			int num = 0;
			YIUI_SocialContactComponent yIUI_SocialContactComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).ClearAllChatMessages();
					goto case 1;
				case 1:
					num = 3;
					continue;
				case 3:
					((SocialContactPanel)(this)).RefreshChatUI();
					return;
				}
				YIUI_SocialContactComponent yIUI_SocialContactComponent2 = ((SocialContactPanel)(this)).SocialContact;
				if (yIUI_SocialContactComponent2 == null)
				{
					yIUI_SocialContactComponent = yIUI_SocialContactComponent2;
					num = 1;
				}
				else
				{
					yIUI_SocialContactComponent = yIUI_SocialContactComponent2;
					num = 2;
				}
			}
		}

		public ZoneFriendListItem GetCurrentChatFriend()
		{
			int num = 0;
			YIUI_SocialContactComponent yIUI_SocialContactComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 2:
					return ((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).CurrentChatFriend;
				}
				YIUI_SocialContactComponent yIUI_SocialContactComponent2 = ((SocialContactPanel)(this)).SocialContact;
				if (yIUI_SocialContactComponent2 == null)
				{
					yIUI_SocialContactComponent = yIUI_SocialContactComponent2;
					num = 1;
				}
				else
				{
					yIUI_SocialContactComponent = yIUI_SocialContactComponent2;
					num = 2;
				}
			}
		}

		public void EndCurrentChat()
		{
			int num = 1;
			YIUI_SocialContactComponent yIUI_SocialContactComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((YIUI_SocialContactComponent)(yIUI_SocialContactComponent)).EndCurrentChat();
					return;
				}
				YIUI_SocialContactComponent yIUI_SocialContactComponent2 = ((SocialContactPanel)(this)).SocialContact;
				if (yIUI_SocialContactComponent2 == null)
				{
					yIUI_SocialContactComponent = yIUI_SocialContactComponent2;
					num = 0;
				}
				else
				{
					yIUI_SocialContactComponent = yIUI_SocialContactComponent2;
					num = 2;
				}
			}
		}

		protected override void OnEventU_FriendRequestBtnClickAction()
		{
			((SocialContactPanel)(this)).OpenFriendRequestPopup();
		}

		private void OpenFriendRequestPopup()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(new PopupData
			{
				PopupState = (CommonPopupState)2,
				Title = "好友申请",
				Style = (MessageBoxStyle)(4),
				UIType = typeof(Item_PopFriendRequest),
				ContentPrefabPath = SocialContactPanelBase.Item_PopFriendRequest,
				Callback = ClickFriendRequestCallback
			}), (EWindowOpenOption)(0)))).Coroutine();
		}

		private void ShowChatEmpty()
		{
						goto __obf_state_217_default;
			__obf_state_217_5:
				if ((UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComChatEmptyRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_217_3;
				}
				goto IL_0144;
			__obf_state_217_0:
				if ((UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComChatRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_217_4;
				}
				return;
			__obf_state_217_1:
				((TMP_Text)(((SocialContactPanelBase)(this)).u_ComU_chatPlayerName)).text = (string)(string.Empty);
				goto IL_0079;
			__obf_state_217_4:
				((GameObject)(((UnityEngine.Component)(((SocialContactPanelBase)(this)).u_ComChatRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				return;
			__obf_state_217_default:
				_chatDataList.Clear();
				((SocialContactPanel)(this)).RefreshChatLoopScroll();
				if ((UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComU_chatPlayerName) != (UnityEngine.Object)(null))
				{
					goto __obf_state_217_1;
				}
				goto IL_0079;
			__obf_state_217_3:
				{
					((GameObject)(((UnityEngine.Component)(((SocialContactPanelBase)(this)).u_ComChatEmptyRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_0144;
				}
			IL_0079:
				goto __obf_state_217_5;
			IL_0144:
				goto __obf_state_217_0;


		}

		protected override void OnEventU_FriendSetClickAction()
		{
			int num = 7;
			int num7 = default;
			UIStateBinder uIStateBinder3 = default;
			int num4 = default;
			UIStateBinder uIStateBinder = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				int num8;
				UIStateBinder uIStateBinder4;
				int num9;
				int num2;
				switch (num)
				{
				case 0:
					num8 = num7;
					uIStateBinder4 = uIStateBinder3;
					num9 = 1;
					goto IL_0118;
				case 4:
					((ETTask)(((SocialContactPanel)(this)).RefreshFriendListAfterManage())).Coroutine();
					return;
				case 6:
					num2 = num4;
					((UIStateBinder)(uIStateBinder)).ApplyState((num5));
					goto IL_0129;
				case 1:
					num8 = num7;
					uIStateBinder4 = uIStateBinder3;
					num9 = 0;
					goto IL_0118;
				case 2:
					num = ((num3 != 0) ? 4 : 3);
					break;
				case 5:
				{
					int num6 = num3;
					UIStateBinder uIStateBinder2 = ((SocialContactPanelBase)(this)).u_ComFriendSetBtn;
					if (!_isManageMode)
					{
						uIStateBinder3 = uIStateBinder2;
						num7 = num6;
						num = 0;
					}
					else
					{
						uIStateBinder3 = uIStateBinder2;
						num7 = num6;
						num = 1;
					}
					break;
				}
				default:
					num2 = (_isManageMode ? 1 : 0);
					_isManageMode = (_isManageMode ? 1 : 0) == 0;
					if ((UnityEngine.Object)(((SocialContactPanelBase)(this)).u_ComFriendSetBtn) != (UnityEngine.Object)(null))
					{
						num3 = num2;
						num = 5;
						break;
					}
					goto IL_0129;
				case 3:
					{
						((SocialContactPanel)(this)).RefreshFriendLoopScroll();
						return;
					}
					IL_0129:
					num3 = num2;
					num = 2;
					break;
					IL_0118:
					num5 = num9;
					uIStateBinder = uIStateBinder4;
					num4 = num8;
					num = 6;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RefreshFriendListAfterManage>d__46))]
		private unsafe ETTask RefreshFriendListAfterManage()
		{
			<RefreshFriendListAfterManage>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventU_AddFriendBtnClickAction()
		{
			((SocialContactPanel)(this)).OpenAddFriendPopup();
		}

		[AsyncStateMachine(typeof(<ClickFriendRequestCallback>d__48))]
		private unsafe ETTask ClickFriendRequestCallback(MessageBoxStyle style, Func<ETTask> closeAction)
		{
			<ClickFriendRequestCallback>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.style = style;
			obj.closeAction = closeAction;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ClickFriendAddCallback>d__49))]
		private unsafe ETTask ClickFriendAddCallback(MessageBoxStyle style, Func<ETTask> closeAction)
		{
			<ClickFriendAddCallback>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.style = style;
			obj.closeAction = closeAction;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OpenAddFriendPopup()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(new PopupData
			{
				PopupState = (CommonPopupState)(1),
				Title = "添加好友",
				Style = (MessageBoxStyle)(4),
				UIType = typeof(Item_PopEnterName),
				ContentPrefabPath = SocialContactPanelBase.Item_PopEnterName,
				Callback = ClickFriendAddCallback
			}), (EWindowOpenOption)(0)))).Coroutine();
		}
	}
}
