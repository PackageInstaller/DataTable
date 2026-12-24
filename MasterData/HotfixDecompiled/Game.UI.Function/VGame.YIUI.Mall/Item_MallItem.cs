namespace VGame.YIUI.Mall
{
	public sealed class Item_MallItem : Item_MallItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BuyItemThroughRequestGMCmd>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int currencyType;

			public Item_MallItem <>4__this;

			public int itemId;

			public int count;

			public int price;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_MallItem item_MallItem = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						2 => 17, 
						0 => 16, 
						1 => 11, 
						_ => 19, 
					};
					ETTask<bool> eTTask = default;
					BackpackComponent backpackComponent = default;
					int num3 = default;
					bool flag2 = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 9 : 5);
							continue;
						case 1:
						{
							int num6 = 0;
							int num7 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((0x1E894C04 ^ 56742959));
							UIHelper.ShowTips((string)("指针不足，购买失败"), (TipsMode)(num6), (num7));
							TraceRt.ViewExit();
							flag = (byte)(0) != 0;
							break;
						}
						case 20:
						{
							int num4 = 0;
							int num5 = 0;
							TraceRt.ViewEnter((252624179));
							UIHelper.ShowTips((string)("维币不足，购买失败"), (TipsMode)(num4), (num5));
							TraceRt.ViewExit();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
						default:
							backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
							num3 = currencyType;
							num2 = ((num3 == 0) ? 2 : 14);
							continue;
						case 0:
							num3 = 1001000002;
							eTTask = ((ETTask<bool>)(((Item_MallItem)(item_MallItem)).RequestGMCmd((string)(ZString.Concat((string)("gm:ItemDel({"), (string)(num3.ToString()), (string)(", "), (string)(price.ToString()), (string)("}, 1)")))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_01e1;
						case 11:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						case 7:
							flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							goto IL_029f;
						case 15:
							flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							goto IL_029f;
						case 12:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							if (((BackpackComponent)(backpackComponent)).GetWeiBiCount() < ((CMall)(item_MallItem.m_data)).Price)
							{
								num2 = 20;
								continue;
							}
							goto IL_0097;
						case 18:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_055c;
						case 10:
							flag = flag2;
							break;
						case 2:
							if (((BackpackComponent)(backpackComponent)).GetZhiZhenCount() < ((CMall)(item_MallItem.m_data)).Price)
							{
								num2 = 1;
								continue;
							}
							goto IL_0097;
						case 14:
							if (num3 == ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 4;
								continue;
							}
							goto IL_0097;
						case 5:
							flag2 = (byte)(1) != 0;
							num3 = currencyType;
							switch (num3)
							{
							case 1:
								num2 = 0;
								continue;
							case 0:
								num2 = 13;
								continue;
							}
							goto IL_029f;
						case 6:
						{
							string text = ZString.Concat((string)("gm:ItemAdd({"), (string)(itemId.ToString()), (string)(", "), (string)(count.ToString()), (string)("}, 1)"));
							eTTask = ((ETTask<bool>)(((Item_MallItem)(item_MallItem)).RequestGMCmd((string)(text)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_055c;
						}
						case 13:
							num3 = 1001000001;
							eTTask = ((ETTask<bool>)(((Item_MallItem)(item_MallItem)).RequestGMCmd((string)(ZString.Concat((string)("gm:ItemDel({"), (string)(num3.ToString()), (string)(", "), (string)(price.ToString()), (string)("}, 1)")))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_00df;
						case 17:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e1;
						case 9:
							{
								flag = (byte)(0) != 0;
								break;
							}
							IL_01e1:
							num2 = 7;
							continue;
							IL_055c:
							num2 = 3;
							continue;
							IL_0097:
							num2 = 6;
							continue;
							IL_029f:
							num2 = 10;
							continue;
							IL_00df:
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
		private struct <ClickCallback>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MessageBoxStyle style;

			public Item_MallItem <>4__this;

			public Func<ETTask> closeAction;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_MallItem item_MallItem = <>4__this;
				try
				{
					switch (0)
					{
					default:
						_ = 2;
						try
						{
							int num2 = num switch
							{
								2 => 10, 
								1 => 1, 
								0 => 9, 
								_ => 12, 
							};
							ETTask eTTask = default;
							ETTask<bool> eTTask2 = default;
							while (true)
							{
								switch (num2)
								{
								case 10:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_00bc;
								case 6:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								default:
									num2 = ((style != (MessageBoxStyle)(1)) ? 11 : 5);
									continue;
								case 11:
									eTTask = ((ETTask)(closeAction())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 8;
										continue;
									}
									goto IL_00bc;
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0100;
								case 3:
									((ETTask)(eTTask)).GetResult();
									break;
								case 5:
									((Entity)(YIUIComponent.ClientScene)).BackpackComp();
									eTTask2 = ((ETTask<bool>)(((Item_MallItem)(item_MallItem)).BuyItemThroughRequestGMCmd((((CMall)(item_MallItem.m_data)).ItemID), (((CMall)(item_MallItem.m_data)).ItemNum), (((CMall)(item_MallItem.m_data)).CurrencyType), (((CMall)(item_MallItem.m_data)).Price)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask2)).IsCompleted)
									{
										num2 = 6;
										continue;
									}
									goto IL_019f;
								case 0:
									if (((ETTask<bool>)(eTTask2)).GetResult())
									{
										num2 = 4;
										continue;
									}
									break;
								case 4:
								{
									int num3 = 0;
									int num4 = 0;
									TraceRt.ViewEnter((485220283));
									UIHelper.ShowTips((string)("购买成功"), (TipsMode)(num3), (num4));
									TraceRt.ViewExit();
									eTTask = ((ETTask)(closeAction())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 7;
										continue;
									}
									goto IL_0100;
								}
								case 9:
									eTTask2 = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_019f;
								case 8:
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 7:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 2:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_00bc:
									num2 = 2;
									continue;
									IL_019f:
									num2 = 0;
									continue;
									IL_0100:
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
		private struct <PlayPurchaseAnimation>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_PurchaseContent purchaseContent;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFramesAsync((8), (ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00c0;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c0;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((UIBase)(purchaseContent)).SetActive((((byte)(1))) != 0);
								((Item_PurchaseContent)(purchaseContent)).PlayShowAnimation();
								break;
							}
							IL_00c0:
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
		private struct <RequestGMCmd>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public string cmd;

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
					int num2 = ((num != 0) ? 7 : 9);
					NetworkResult<ZoneGmCmdResp> networkResult = default;
					ETTask<NetworkResult<ZoneGmCmdResp>> eTTask = default;
					ETTask eTTask2 = default;
					string text = default;
					IResp resp = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num2 = ((!((NetworkResult<ZoneGmCmdResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 1 : 5);
							continue;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0069;
						case 11:
							text = ((RetInfo)(((IResp)(resp)).RetInfo)).RetMsg;
							num3 = ((RetInfo)(((IResp)(resp)).RetInfo)).RetCode;
							goto IL_0383;
						default:
							num2 = ((num == (1)) ? 3 : 10);
							continue;
						case 6:
							networkResult = ((ETTask<NetworkResult<ZoneGmCmdResp>>)(eTTask)).GetResult();
							num3 = 0;
							text = string.Empty;
							resp = ((NetworkResult<ZoneGmCmdResp>*)((nint)(&networkResult)))->Data;
							if (resp != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0383;
						case 2:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 5:
						{
							Log.Info((string)(ZString.Format((string)("GM指令发送成功，RetCode: {0}，RetMsg：{1}"), (num3), (string)(text))));
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowAwardNotifyUI evt_ShowAwardNotifyUI = new Evt_ShowAwardNotifyUI
							{
								AwardItems = ((AwardNotify)(((ZoneGmCmdResp)(((NetworkResult<ZoneGmCmdResp>*)((nint)(&networkResult)))->Data)).AwardNotify)).AwardItem
							};
							TraceRt.ViewEnter((ExprUtility.Xor((74618374), (282216283))));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowAwardNotifyUI));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0069;
						}
						case 0:
							((ETTask)(eTTask2)).GetResult();
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 10:
						{
							ZoneGmCmdReq zoneGmCmdReq = new ZoneGmCmdReq();
							((ZoneGmCmdReq)(zoneGmCmdReq)).LuaString = (string)(cmd);
							ZoneGmCmdReq zoneGmCmdReq2 = zoneGmCmdReq;
							eTTask = ((ETTask<NetworkResult<ZoneGmCmdResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneGmCmdResp>(((uint)(51384325)), (IMsg)(zoneGmCmdReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneGmCmdResp>>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00e4;
						}
						case 9:
							eTTask = (ETTask<NetworkResult<ZoneGmCmdResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e4;
						case 1:
							{
								Log.Error((string)(ZString.Format((string)("GM指令发送失败，RetCode: {0}，RetMsg：{1}"), (num3), (string)(text))));
								flag = (byte)(0) != 0;
								break;
							}
							IL_0383:
							num2 = 4;
							continue;
							IL_00e4:
							num2 = 6;
							continue;
							IL_0069:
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
		private struct <UpdateData>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CMall data;

			public Item_MallItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_MallItem item_MallItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 9 : 1);
					int num3 = default;
					CItemConf cItemConf = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num3 = (int)(((CItemConf)(cItemConf)).Quality - (1));
							if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 8;
								continue;
							}
							goto IL_0151;
						case 4:
							((UIStateBinder)(((Item_MallItemBase)(item_MallItem)).u_ComItemRarity)).ApplyState((num3));
							((UIStateBinder)(((Item_MallItemBase)(item_MallItem)).u_ComItemStates)).ApplyState((0));
							((UIStateBinder)(((Item_MallItemBase)(item_MallItem)).u_ComCurrency)).ApplyState((((CMall)(data)).CurrencyType));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_02d2;
						case 2:
							item_MallItem.m_data = data;
							item_MallItem.m_itemConf = cItemConf;
							((ETTask)(((Image)(((Item_MallItemBase)(item_MallItem)).u_ComImg_ItemImage)).SetImageSpriteByIconStr((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
							((TMP_Text)(((Item_MallItemBase)(item_MallItem)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((CMall)(data)).CommodityName);
							((TMP_Text)(((Item_MallItemBase)(item_MallItem)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(((CMall)(data)).ItemNum.ToString());
							((TMP_Text)(((Item_MallItemBase)(item_MallItem)).u_ComTxt_PriceTextMeshProUGUI)).text = (string)(((CMall)(data)).Price.ToString());
							((TMP_Text)(((Item_MallItemBase)(item_MallItem)).u_ComTxt_DescTextMeshProUGUI)).text = (string)(((CMall)(data)).CommodityDesc);
							num2 = ((((CMall)(data)).PurchaseLimit > 0) ? 10 : 6);
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02d2;
						case 6:
							((TMP_Text)(((Item_MallItemBase)(item_MallItem)).u_ComTxt_LimitTextMeshProUGUI)).text = (string)("");
							goto IL_0418;
						case 10:
							((TMP_Text)(((Item_MallItemBase)(item_MallItem)).u_ComTxt_LimitTextMeshProUGUI)).text = (string)($"限购: {((CMall)(data)).PurchaseLimit}");
							goto IL_0418;
						case 8:
							if (num3 > 4)
							{
								goto IL_0151;
							}
							goto IL_03d2;
						case 3:
							num3 = 0;
							goto IL_03d2;
						case 11:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (data != null)
							{
								num2 = 5;
								continue;
							}
							break;
						case 5:
							cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((((CMall)(data)).ItemID));
							if (cItemConf == null)
							{
								break;
							}
							num2 = 2;
							continue;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Item_MallItemBase)(item_MallItem)).u_ComPriceGroupRectTransform));
								break;
							}
							IL_0151:
							num2 = 3;
							continue;
							IL_03d2:
							num2 = 4;
							continue;
							IL_0418:
							num2 = 0;
							continue;
							IL_02d2:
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

		private CMall m_data;

		private CItemConf m_itemConf;

		[AsyncStateMachine(typeof(<UpdateData>d__2))]
		public unsafe ETTask UpdateData(CMall data)
		{
			<UpdateData>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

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

		[AsyncStateMachine(typeof(<RequestGMCmd>d__8))]
		private unsafe ETTask<bool> RequestGMCmd(string cmd)
		{
			<RequestGMCmd>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.cmd = cmd;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BuyItemThroughRequestGMCmd>d__9))]
		private unsafe ETTask<bool> BuyItemThroughRequestGMCmd(int itemId, int count, int currencyType, int price)
		{
			<BuyItemThroughRequestGMCmd>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.itemId = itemId;
			obj.count = count;
			obj.currencyType = currencyType;
			obj.price = price;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ClickCallback>d__10))]
		private unsafe ETTask ClickCallback(MessageBoxStyle style, Func<ETTask> closeAction)
		{
			<ClickCallback>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.style = style;
			obj.closeAction = closeAction;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayPurchaseAnimation>d__11))]
		private unsafe ETTask PlayPurchaseAnimation(Item_PurchaseContent purchaseContent)
		{
			<PlayPurchaseAnimation>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.purchaseContent = purchaseContent;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(new PopupData
			{
				PopupState = (CommonPopupState)(1),
				Title = "购买商品",
				Style = (MessageBoxStyle)3,
				OkLabel = "购买",
				UIType = typeof(Item_PurchaseContent),
				ContentPrefabPath = "VGameUI/Mall/Prefabs/DependentRes/Item_PurchaseContent.prefab",
				SetupUIAction = (object ui) =>
				{
					Item_PurchaseContent item_PurchaseContent = default;
										goto __obf_state_549_default;
					__obf_state_549_1:
						((Item_PurchaseContent)(item_PurchaseContent)).SetData((CMall)(m_data), (CItemConf)(m_itemConf));
						((UIBase)(item_PurchaseContent)).SetActive((((byte)(0))) != 0);
						((ETTask)(((Item_MallItem)(this)).PlayPurchaseAnimation((Item_PurchaseContent)(item_PurchaseContent)))).Coroutine();
						return;
					__obf_state_549_default:
						item_PurchaseContent = ui as Item_PurchaseContent;
						if (item_PurchaseContent == null)
						{
							return;
						}
						goto __obf_state_549_1;


				},
				Callback = ClickCallback
			}), (EWindowOpenOption)(0)))).Coroutine();
		}
	}
}
