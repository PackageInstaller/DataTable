namespace VGame.YIUI.RubbingAssist
{
	[PanelEvent]
	public sealed class RubbingAssistPanel : RubbingAssistPanelBase, IYIUIBack, IYIUIOpen<RubbingAssistOpenParam>, IYIUIOpen
	{
		private enum ESortField
		{
			Rarity,
			Capacity
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass37_0
		{
			public Item_AssistCardData cardData;

			internal bool <UpdateRubbingDataList>b__0(CAssistStarCfg x)
			{
				return ((CAssistStarCfg)(x)).Star == cardData.star;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClickCallback>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MessageBoxStyle style;

			public RubbingAssistPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RubbingAssistPanel rubbingAssistPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel<PopupPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016e;
						default:
							num2 = ((style == (MessageBoxStyle)(1)) ? 2 : 4);
							continue;
						case 2:
							eTTask = ((ETTask)(((RubbingAssistPanel)(rubbingAssistPanel)).OnComfirmPopUp())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_016e;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_016e:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DoBackAdd>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public RubbingAssistPanel <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RubbingAssistPanel rubbingAssistPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						default:
							awaiter = ((ETTask)(((BasePanel)(rubbingAssistPanel)).RequestNetworkAsync())).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ab;
						case 3:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ab;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 1:
							{
								((ETTask)(awaiter)).GetResult();
								((YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>)(rubbingAssistPanel._loopScroll)).ClearSelect((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								((YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>)(rubbingAssistPanel._loopScroll)).SetDataRefresh((IList<RubbingAssistCardData>)(rubbingAssistPanel.validCardDataList));
								((RubbingAssistPanel)(rubbingAssistPanel)).UpdateScrollHint();
								((RubbingAssistPanel)(rubbingAssistPanel)).UpdateRubbingCountView((((byte)(0))) != 0);
								break;
							}
							IL_00ab:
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
		private struct <OnClicku_ComRubbingAddButtonYIUIButton>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RubbingAssistPanel <>4__this;

			private int <targetEnergyCount>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RubbingAssistPanel rubbingAssistPanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0118;
					}
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 3:
							rubbingAssistPanel._addSlotRequesting = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 2:
						{
							int num3 = ExprUtility.Add((1943620627), (-1943618627));
							int num4 = 0;
							TraceRt.ViewEnter((30867609));
							UIHelper.ShowCommonTips((string)("容量点已达上限"), (num3), (string)(""), (CommonTipsPanelType)(num4));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 0:
							num2 = ((rubbingAssistPanel.eneryTotal >= rubbingAssistPanel.MaxSlotCount) ? 2 : 3);
							continue;
						default:
							if (!rubbingAssistPanel._addSlotRequesting)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0037;
						}
						goto IL_0118;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_0118:
					try
					{
						num2 = ((num != 0) ? 2 : 8);
						RepeatedField<ItemMsg> repeatedField = default;
						NetworkResult<ZoneAssistCardUnlokcEnergyCostResp> networkResult = default;
						ETTask<NetworkResult<ZoneAssistCardUnlokcEnergyCostResp>> eTTask = default;
						ZoneAssistCardUnlokcEnergyCostResp zoneAssistCardUnlokcEnergyCostResp2 = default;
						object obj = default;
						ItemMsg current = default;
						while (true)
						{
							object obj2;
							switch (num2)
							{
							case 9:
								repeatedField = ((ZoneAssistCardUnlokcEnergyCostResp)(((NetworkResult<ZoneAssistCardUnlokcEnergyCostResp>*)((nint)(&networkResult)))->Data)).UnlockEnergyCost;
								if (repeatedField != null)
								{
									num2 = 6;
									continue;
								}
								goto IL_01c1;
							case 7:
								obj2 = null;
								goto IL_04c0;
							case 8:
								eTTask = (ETTask<NetworkResult<ZoneAssistCardUnlokcEnergyCostResp>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0428;
							case 4:
							{
								Log.Error((string)("[拓印协助] 服务器返回数据为空"));
								int num7 = 2000;
								int num8 = 0;
								TraceRt.ViewEnter((29111523));
								UIHelper.ShowCommonTips((string)("扩容信息请求失败，请稍后重试"), (num7), (string)(""), (CommonTipsPanelType)(num8));
								TraceRt.ViewExit();
								break;
							}
							case 12:
								networkResult = ((ETTask<NetworkResult<ZoneAssistCardUnlokcEnergyCostResp>>)(eTTask)).GetResult();
								num2 = ((!((NetworkResult<ZoneAssistCardUnlokcEnergyCostResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 0 : 11);
								continue;
							case 11:
								num2 = ((((NetworkResult<ZoneAssistCardUnlokcEnergyCostResp>*)((nint)(&networkResult)))->Data != null) ? 9 : 4);
								continue;
							case 13:
								obj2 = ((ZoneAssistCardUnlokcEnergyCostResp)(zoneAssistCardUnlokcEnergyCostResp2)).RetInfo;
								goto IL_04c0;
							case 10:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
							{
								RetInfo arg = (RetInfo)obj;
								Log.Error((string)($"[拓印协助] 查询解锁背景层花费失败, 错误码: {arg}"));
								int num9 = 2000;
								int num10 = 0;
								TraceRt.ViewEnter((4187115));
								UIHelper.ShowCommonTips((string)("扩容信息请求失败，请稍后重试"), (num9), (string)(""), (CommonTipsPanelType)(num10));
								TraceRt.ViewExit();
								break;
							}
							default:
							{
								<targetEnergyCount>5__2 = rubbingAssistPanel.eneryTotal + (1);
								ZoneAssistCardUnlokcEnergyCostReq zoneAssistCardUnlokcEnergyCostReq = new ZoneAssistCardUnlokcEnergyCostReq();
								((ZoneAssistCardUnlokcEnergyCostReq)(zoneAssistCardUnlokcEnergyCostReq)).TargetEnergyCount = (<targetEnergyCount>5__2);
								ZoneAssistCardUnlokcEnergyCostReq zoneAssistCardUnlokcEnergyCostReq2 = zoneAssistCardUnlokcEnergyCostReq;
								eTTask = ((ETTask<NetworkResult<ZoneAssistCardUnlokcEnergyCostResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneAssistCardUnlokcEnergyCostResp>(((uint)ExprUtility.Multiply((30165177), (629027126))), (IMsg)(zoneAssistCardUnlokcEnergyCostReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
								if (!((ETTask<NetworkResult<ZoneAssistCardUnlokcEnergyCostResp>>)(eTTask)).IsCompleted)
								{
									num2 = 10;
									continue;
								}
								goto IL_0428;
							}
							case 0:
							{
								ZoneAssistCardUnlokcEnergyCostResp zoneAssistCardUnlokcEnergyCostResp = ((NetworkResult<ZoneAssistCardUnlokcEnergyCostResp>*)((nint)(&networkResult)))->Data;
								if (zoneAssistCardUnlokcEnergyCostResp == null)
								{
									zoneAssistCardUnlokcEnergyCostResp2 = zoneAssistCardUnlokcEnergyCostResp;
									num2 = 7;
								}
								else
								{
									zoneAssistCardUnlokcEnergyCostResp2 = zoneAssistCardUnlokcEnergyCostResp;
									num2 = 13;
								}
								continue;
							}
							case 6:
								if (((RepeatedField<ItemMsg>)(repeatedField)).Count == 0)
								{
									goto IL_01c1;
								}
								num2 = 5;
								continue;
							case 3:
							{
								Log.Warning((string)($"[拓印协助] 没有花费数据, 目标容量: {<targetEnergyCount>5__2}"));
								int num5 = ExprUtility.Add((1943620627), (-1943618627));
								int num6 = 0;
								TraceRt.ViewEnter((285993137));
								UIHelper.ShowCommonTips((string)("暂时无法增加容量"), (num5), (string)(""), (CommonTipsPanelType)(num6));
								TraceRt.ViewExit();
								break;
							}
							case 5:
								{
									rubbingAssistPanel.addSlotCostItemDatas.Clear();
									IEnumerator<ItemMsg> enumerator = repeatedField.GetEnumerator();
									try
									{
										while (true)
										{
											IL_059a:
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												default:
													current = enumerator.Current;
													if (((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).Get((((ItemMsg)(current)).Id)) != null)
													{
														num2 = 1;
														continue;
													}
													break;
												case 1:
													rubbingAssistPanel.addSlotCostItemDatas.Add(new NeedGoodsItemData
													{
														ItemId = ((ItemMsg)(current)).Id,
														NeedCount = (int)((ItemMsg)(current)).Count
													});
													break;
												case 0:
													if (enumerator.MoveNext())
													{
														num2 = 2;
														continue;
													}
													goto end_IL_04eb;
												}
												goto IL_059a;
												continue;
												end_IL_04eb:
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
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												enumerator?.Dispose();
											}
											break;
										}
									}
									switch (0)
									{
									default:
										NeedGoodsPopupHelper.ShowNeedGoodsPopup((string)("是否消耗扩容模块来增加技能容量？"), (IReadOnlyList<NeedGoodsItemData>)(rubbingAssistPanel.addSlotCostItemDatas), (Func<MessageBoxStyle, Func<ETTask>, ETTask>)(new Func<MessageBoxStyle, Func<ETTask>, ETTask>(rubbingAssistPanel.ClickCallback)), (string)("提示"), (string)("确定"), (string)("取消"), (CommonPopupState)(1));
										break;
									}
									break;
								}
								IL_01c1:
								num2 = 3;
								continue;
								IL_0428:
								num2 = 12;
								continue;
								IL_04c0:
								obj = obj2;
								num2 = 1;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_069e;
								}
								break;
							case 1:
								rubbingAssistPanel._addSlotRequesting = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							break;
							IL_069e:
							num2 = 1;
						}
					}
					end_IL_002b:;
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
		private struct <OnComfirmPopUp>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RubbingAssistPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RubbingAssistPanel rubbingAssistPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel<PopupPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
							goto end_IL_0037;
						case 3:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 1;
								break;
							}
							goto end_IL_0037;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((RubbingAssistPanel)(rubbingAssistPanel)).RequestUnlockSlot())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_00ac;
						case 2:
							{
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00ac;
							}
							IL_00ac:
							num2 = 3;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public RubbingAssistPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RubbingAssistPanel rubbingAssistPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(((RubbingAssistPanel)(rubbingAssistPanel)).OnOpen((RubbingAssistOpenParam)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_007f;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007f;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_007f:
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
		private struct <OnOpen>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public RubbingAssistOpenParam param;

			public RubbingAssistPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RubbingAssistPanel rubbingAssistPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 3);
					ETTask eTTask = default;
					RubbingAssistPanel rubbingAssistPanel4 = default;
					object obj2 = default;
					RubbingAssistOpenParam rubbingAssistOpenParam = default;
					RubbingAssistPanel rubbingAssistPanel3 = default;
					while (true)
					{
						RubbingAssistPanel rubbingAssistPanel2;
						object obj;
						switch (num2)
						{
						case 5:
							((TMP_Text)(((RubbingAssistPanelBase)(rubbingAssistPanel)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)("协议技能装备详情");
							goto IL_0328;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0221;
						case 9:
							((TMP_Text)(((RubbingAssistPanelBase)(rubbingAssistPanel)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)("可装备协议技能");
							goto IL_0328;
						case 11:
							((RubbingAssistPanel)(rubbingAssistPanel4)).SetBoardEquipped((List<Item_AssistCardData>)(obj2));
							if (rubbingAssistPanel._lastInfo != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0348;
						case 6:
							((UIStateBinder)(((RubbingAssistPanelBase)(rubbingAssistPanel)).u_ComListStates)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
							((RubbingAssistPanel)(rubbingAssistPanel)).ApplyBoardModeView();
							flag = (byte)(1) != 0;
							break;
						case 7:
							((UIStateBinder)(((RubbingAssistPanelBase)(rubbingAssistPanel)).u_ComListStates)).ApplyState((1));
							((RubbingAssistPanel)(rubbingAssistPanel)).ApplyBoardModeView();
							((VGameToggleGroup)(((RubbingAssistPanelBase)(rubbingAssistPanel)).u_ComToggleGruopVGameToggleGroup)).SetSelectedIndex((_sortField));
							((RubbingAssistPanel)(rubbingAssistPanel)).RefreshSortArrow();
							((RubbingAssistPanel)(rubbingAssistPanel)).SortCards();
							((YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>)(rubbingAssistPanel._loopScroll)).ClearSelect((((byte)(1))) != 0);
							((YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>)(rubbingAssistPanel._loopScroll)).SetDataRefresh((IList<RubbingAssistCardData>)(rubbingAssistPanel.validCardDataList));
							((RubbingAssistPanel)(rubbingAssistPanel)).UpdateScrollHint();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_0221;
						case 2:
						{
							RubbingAssistOpenParam rubbingAssistOpenParam2 = param;
							if (rubbingAssistOpenParam2 == null)
							{
								rubbingAssistOpenParam = rubbingAssistOpenParam2;
								rubbingAssistPanel3 = rubbingAssistPanel;
								num2 = 4;
							}
							else
							{
								rubbingAssistOpenParam = rubbingAssistOpenParam2;
								rubbingAssistPanel3 = rubbingAssistPanel;
								num2 = 10;
							}
							continue;
						}
						case 14:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((param == null) ? 9 : 5);
							continue;
						case 12:
							if (rubbingAssistPanel.validCardDataList.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 7;
								continue;
							}
							goto IL_038a;
						case 13:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((2079233401), (-761470057))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
							((RubbingAssistPanel)(rubbingAssistPanel)).UpdateRubbingCountView((((byte)(0))) != 0);
							if (rubbingAssistPanel.validCardDataList != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_038a;
						case 10:
							rubbingAssistPanel2 = rubbingAssistPanel3;
							obj = rubbingAssistOpenParam.BoardEquippedCards;
							goto IL_03ca;
						case 1:
							((RubbingAssistPanel)(rubbingAssistPanel)).RefreshData((ZoneAssistCardInfo)(rubbingAssistPanel._lastInfo));
							goto IL_0348;
						case 4:
							rubbingAssistPanel2 = rubbingAssistPanel3;
							obj = null;
							goto IL_03ca;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_03ca:
							obj2 = obj;
							rubbingAssistPanel4 = rubbingAssistPanel2;
							num2 = 11;
							continue;
							IL_038a:
							num2 = 6;
							continue;
							IL_0328:
							num2 = 2;
							continue;
							IL_0348:
							num2 = 13;
							continue;
							IL_0221:
							num2 = 8;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RubbingAssistPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RubbingAssistPanel rubbingAssistPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30046), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							((ETTask)(((YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>)(rubbingAssistPanel._loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).Coroutine();
							eTTask = ((ETTask)(((RubbingAssistPanel)(rubbingAssistPanel)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f4;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f4;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f4:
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
		private struct <RequestNetworkAsync>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RubbingAssistPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RubbingAssistPanel rubbingAssistPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 6);
					ETTask<NetworkResult<ZoneAssistCardInfoResp>> eTTask = default;
					NetworkResult<ZoneAssistCardInfoResp> networkResult = default;
					ZoneAssistCardInfoResp zoneAssistCardInfoResp = default;
					object obj4 = default;
					object[] array6 = default;
					object[] array8 = default;
					int num7 = default;
					object obj8 = default;
					object[] array11 = default;
					object[] array10 = default;
					int num10 = default;
					int? num9 = default;
					RetInfo retInfo = default;
					object obj10 = default;
					object[] array13 = default;
					object[] array12 = default;
					int num11 = default;
					object obj9 = default;
					object obj2 = default;
					object[] array2 = default;
					object[] array4 = default;
					int num4 = default;
					object obj6 = default;
					while (true)
					{
						object obj3;
						object[] array5;
						object[] array7;
						int num6;
						object obj5;
						object obj7;
						object obj;
						object[] array;
						object[] array3;
						int num3;
						int? num5;
						switch (num2)
						{
						default:
						{
							ZoneAssistCardInfoReq zoneAssistCardInfoReq = new ZoneAssistCardInfoReq();
							((ZoneAssistCardInfoReq)(zoneAssistCardInfoReq)).Source = (2);
							ZoneAssistCardInfoReq zoneAssistCardInfoReq2 = zoneAssistCardInfoReq;
							eTTask = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneAssistCardInfoResp>(((uint)(51429377)), (IMsg)(zoneAssistCardInfoReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_01c4;
						}
						case 9:
						{
							ZoneAssistCardInfoResp zoneAssistCardInfoResp2 = ((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneAssistCardInfoResp2 == null)
							{
								zoneAssistCardInfoResp = zoneAssistCardInfoResp2;
								num2 = 7;
							}
							else
							{
								zoneAssistCardInfoResp = zoneAssistCardInfoResp2;
								num2 = 3;
							}
							continue;
						}
						case 13:
							obj3 = obj4;
							array5 = array6;
							array7 = array8;
							num6 = num7;
							obj5 = null;
							goto IL_0378;
						case 8:
						{
							object obj11 = obj8;
							object[] array14 = array11;
							array10[num10] = num9;
							int num12 = 3;
							if (retInfo == null)
							{
								num7 = num12;
								array8 = array14;
								array6 = array14;
								obj4 = obj11;
								num2 = 13;
							}
							else
							{
								num7 = num12;
								array8 = array14;
								array6 = array14;
								obj4 = obj11;
								num2 = 1;
							}
							continue;
						}
						case 14:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
						{
							object format = obj10;
							object[] args = array13;
							array12[num11] = obj9;
							Log.Error((string)(string.Format((string)format, args)));
							break;
						}
						case 7:
							obj7 = null;
							goto IL_0304;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 9 : 12);
							continue;
						case 10:
							obj = obj2;
							array = array2;
							array3 = array4;
							num3 = num4;
							num5 = ((RetInfo)(retInfo)).RetCode;
							goto IL_033a;
						case 3:
							obj7 = ((IResp)(zoneAssistCardInfoResp)).RetInfo;
							goto IL_0304;
						case 6:
							eTTask = (ETTask<NetworkResult<ZoneAssistCardInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c4;
						case 5:
						{
							retInfo = (RetInfo)obj6;
							object[] array9 = new object[4];
							array9[0] = ((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->ErrorCode;
							array9[ExprUtility.Xor((-2097817526), (-2097817525))] = ((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data != null;
							int num8 = 2;
							if (retInfo == null)
							{
								num4 = num8;
								array4 = array9;
								array2 = array9;
								obj2 = "[RubbingAssist] 请求协助卡背包数据失败 ErrorCode={0} HasData={1} RetCode={2} RetMsg={3}";
								num2 = 11;
							}
							else
							{
								num4 = num8;
								array4 = array9;
								array2 = array9;
								obj2 = "[RubbingAssist] 请求协助卡背包数据失败 ErrorCode={0} HasData={1} RetCode={2} RetMsg={3}";
								num2 = 10;
							}
							continue;
						}
						case 1:
							obj3 = obj4;
							array5 = array6;
							array7 = array8;
							num6 = num7;
							obj5 = ((RetInfo)(retInfo)).RetMsg;
							goto IL_0378;
						case 11:
							obj = obj2;
							array = array2;
							array3 = array4;
							num3 = num4;
							num5 = null;
							goto IL_033a;
						case 12:
							{
								ZoneAssistCardInfo zoneAssistCardInfo = ((ZoneAssistCardInfoResp)(((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data)).Info;
								rubbingAssistPanel._newCardIds = RubbingAssistRedPointHelper.SnapshotNewCardIds();
								((RubbingAssistPanel)(rubbingAssistPanel)).RefreshData((ZoneAssistCardInfo)(zoneAssistCardInfo));
								RubbingAssistRedPointHelper.ClearAllNewLocal();
								break;
							}
							IL_01c4:
							num2 = 0;
							continue;
							IL_033a:
							num9 = num5;
							num10 = num3;
							array10 = array3;
							array11 = array;
							obj8 = obj;
							num2 = 8;
							continue;
							IL_0378:
							obj9 = obj5;
							num11 = num6;
							array12 = array7;
							array13 = array5;
							obj10 = obj3;
							num2 = 2;
							continue;
							IL_0304:
							obj6 = obj7;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestRubbing>d__72 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RubbingAssistPanel <>4__this;

			private bool <needEquip>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RubbingAssistPanel rubbingAssistPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 18 : 9);
					ETTask<bool> eTTask = default;
					RubbingAssistCardData rubbingAssistCardData2 = default;
					ref <RequestRubbing>d__72 reference2 = default;
					ref <RequestRubbing>d__72 reference3 = default;
					int num4 = default;
					RubbingAssistCardData rubbingAssistCardData = default;
					int equipState = default;
					while (true)
					{
						RubbingAssistCardData rubbingAssistCardData3;
						int num7;
						ref <RequestRubbing>d__72 reference;
						int num3;
						switch (num2)
						{
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							rubbingAssistCardData3 = rubbingAssistCardData2;
							num7 = 1;
							goto IL_0423;
						case 5:
							num2 = ((rubbingAssistPanel.m_CurrentCardData.EquipState == (EEquipState)(1)) ? 2 : 16);
							continue;
						case 11:
						{
							int num8 = 0;
							int num9 = 0;
							TraceRt.ViewEnter((ExprUtility.Multiply((-2096581403), (-588363126))));
							UIHelper.ShowTips((string)("剩余技能容量不足"), (TipsMode)(num8), (num9));
							TraceRt.ViewExit();
							break;
						}
						case 15:
							if (rubbingAssistPanel.m_CurrentCardData.EquipState == EEquipState.UnEquipped)
							{
								num2 = 10;
								continue;
							}
							goto IL_0097;
						case 19:
						{
							int num5 = 0;
							int num6 = 0;
							TraceRt.ViewEnter((ExprUtility.Multiply((79727503), (-2061218764))));
							UIHelper.ShowTips((string)("请先选择一张卡牌"), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							break;
						}
						case 18:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ff;
						case 7:
							reference = ref reference2;
							num3 = 1;
							goto IL_03f7;
						default:
							num2 = ((rubbingAssistPanel.m_CurrentCardData != null) ? 3 : 19);
							continue;
						case 3:
							if (rubbingAssistPanel.m_CurrentCardData.EquipState != (EEquipState)(1))
							{
								reference2 = ref this;
								num2 = 7;
							}
							else
							{
								reference2 = ref this;
								num2 = 0;
							}
							continue;
						case 16:
							if (((RubbingAssistPanel)(rubbingAssistPanel)).CalcLeftEnergy((rubbingAssistPanel.energyLeft), (rubbingAssistPanel.eneryTotal)) < rubbingAssistPanel.m_CurrentCardData.Expend)
							{
								num2 = 11;
								continue;
							}
							goto IL_0097;
						case 2:
							Log.Warning((string)("该卡牌已拓印"));
							break;
						case 12:
							rubbingAssistCardData3 = rubbingAssistCardData2;
							num7 = 0;
							goto IL_0423;
						case 14:
						{
							RubbingAssistCardData currentCardData = rubbingAssistPanel.m_CurrentCardData;
							if (!<needEquip>5__2)
							{
								rubbingAssistCardData2 = currentCardData;
								num2 = 12;
							}
							else
							{
								rubbingAssistCardData2 = currentCardData;
								num2 = 8;
							}
							continue;
						}
						case 6:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 14 : 13);
							continue;
						case 20:
							reference3.<needEquip>5__2 = (byte)num4 != 0;
							num2 = (<needEquip>5__2 ? 5 : 15);
							continue;
						case 10:
							Log.Warning((string)("该卡牌未拓印"));
							break;
						case 13:
							Log.Warning((string)("[拓印协助] 服务器同步失败，取消拓印操作"));
							break;
						case 0:
							reference = ref reference2;
							num3 = 0;
							goto IL_03f7;
						case 1:
							eTTask = ((ETTask<bool>)(((RubbingAssistPanel)(rubbingAssistPanel)).SyncRubbingToServer((rubbingAssistPanel.m_CurrentCardData.Id), ((<needEquip>5__2 ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01ff;
						case 17:
							{
								rubbingAssistCardData.EquipState = (EEquipState)equipState;
								Item_AssistCardData item_AssistCardData = RubbingAssistPanel.ToItemAssistCardData((RubbingAssistCardData)(rubbingAssistPanel.m_CurrentCardData));
								((Item_AssistCard_Big)(((RubbingAssistPanelBase)(rubbingAssistPanel)).u_UIItem_AssistCard_Big)).UpdateData((Item_AssistCardData)(item_AssistCardData));
								((RubbingAssistPanel)(rubbingAssistPanel)).UpdateCenterInfo((RubbingAssistCardData)(rubbingAssistPanel.m_CurrentCardData));
								break;
							}
							IL_03f7:
							num4 = num3;
							reference3 = ref reference;
							num2 = 20;
							continue;
							IL_01ff:
							num2 = 6;
							continue;
							IL_0097:
							num2 = 1;
							continue;
							IL_0423:
							equipState = num7;
							rubbingAssistCardData = rubbingAssistCardData3;
							num2 = 17;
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
		private struct <RequestUnlockSlot>d__73 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public RubbingAssistPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RubbingAssistPanel rubbingAssistPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 8 : 7);
					ZoneAssistCardUnlokcEnergyCountResp zoneAssistCardUnlokcEnergyCountResp2 = default;
					ETTask<NetworkResult<ZoneAssistCardUnlokcEnergyCountResp>> eTTask = default;
					NetworkResult<ZoneAssistCardUnlokcEnergyCountResp> networkResult = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 0:
						{
							int num3 = 0;
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((372236608));
							UIHelper.ShowTips((string)("扩容模块不足，增加技能容量失败"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
						case 10:
							obj = ((ZoneAssistCardUnlokcEnergyCountResp)(zoneAssistCardUnlokcEnergyCountResp2)).RetInfo;
							goto IL_0406;
						case 7:
							eTTask = (ETTask<NetworkResult<ZoneAssistCardUnlokcEnergyCountResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03de;
						case 4:
						{
							Log.Error((string)("[拓印协助] 解锁返回数据为空"));
							int num5 = 2000;
							int num6 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((ExprUtility.Multiply((1566734905), (1575205558))));
							UIHelper.ShowCommonTips((string)("增加技能容量失败，请稍后重试"), (num5), (string)(""), (CommonTipsPanelType)(num6));
							TraceRt.ViewExit();
							flag = (byte)(0) != 0;
							break;
						}
						case 12:
							num2 = ((((NetworkResult<ZoneAssistCardUnlokcEnergyCountResp>*)((nint)(&networkResult)))->Data == null) ? 4 : 5);
							continue;
						case 11:
							networkResult = ((ETTask<NetworkResult<ZoneAssistCardUnlokcEnergyCountResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneAssistCardUnlokcEnergyCountResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 12 : 3);
							continue;
						case 2:
						{
							RetInfo arg = (RetInfo)obj2;
							Log.Error((string)($"[拓印协助] 解锁背景层失败, 错误码: {arg}"));
							int num8 = ExprUtility.Add((1943620627), (-1943618627));
							int num9 = 0;
							TraceRt.ViewEnter((ExprUtility.Multiply((1694188905), (724902886))));
							UIHelper.ShowCommonTips((string)("增加技能容量失败，请稍后重试"), (num8), (string)(""), (CommonTipsPanelType)(num9));
							TraceRt.ViewExit();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
						case 1:
						{
							int num7 = ExprUtility.Add((rubbingAssistPanel.eneryTotal), (1));
							ZoneAssistCardUnlockEnergyCountReq zoneAssistCardUnlockEnergyCountReq = new ZoneAssistCardUnlockEnergyCountReq();
							((ZoneAssistCardUnlockEnergyCountReq)(zoneAssistCardUnlockEnergyCountReq)).TargetEnergyCount = (num7);
							((ZoneAssistCardUnlockEnergyCountReq)(zoneAssistCardUnlockEnergyCountReq)).ReqType = (1);
							eTTask = ((ETTask<NetworkResult<ZoneAssistCardUnlokcEnergyCountResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneAssistCardUnlokcEnergyCountResp>(((uint)ExprUtility.Multiply((436594159), (522898763))), (IMsg)(zoneAssistCardUnlockEnergyCountReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAssistCardUnlokcEnergyCountResp>>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_03de;
						}
						case 3:
						{
							ZoneAssistCardUnlokcEnergyCountResp zoneAssistCardUnlokcEnergyCountResp = ((NetworkResult<ZoneAssistCardUnlokcEnergyCountResp>*)((nint)(&networkResult)))->Data;
							if (zoneAssistCardUnlokcEnergyCountResp == null)
							{
								zoneAssistCardUnlokcEnergyCountResp2 = zoneAssistCardUnlokcEnergyCountResp;
								num2 = 9;
							}
							else
							{
								zoneAssistCardUnlokcEnergyCountResp2 = zoneAssistCardUnlokcEnergyCountResp;
								num2 = 10;
							}
							continue;
						}
						default:
							num2 = (((RubbingAssistPanel)(rubbingAssistPanel)).CheckItemEnough() ? 1 : 0);
							continue;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							obj = null;
							goto IL_0406;
						case 5:
							{
								int eneryTotal = ((ZoneAssistCardUnlokcEnergyCountResp)(((NetworkResult<ZoneAssistCardUnlokcEnergyCountResp>*)((nint)(&networkResult)))->Data)).NowEnergyCount;
								rubbingAssistPanel.energyLeft += 1;
								rubbingAssistPanel.eneryTotal = eneryTotal;
								((RubbingAssistPanel)(rubbingAssistPanel)).UpdateRubbingCountView((((byte)(1))) != 0);
								EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
								Evt_AssistCardChange evt_AssistCardChange = default;
								ZoneAssistCardInfo zoneAssistCardInfo = new ZoneAssistCardInfo();
								((ZoneAssistCardInfo)(zoneAssistCardInfo)).EneryLeft = (rubbingAssistPanel.energyLeft);
								((ZoneAssistCardInfo)(zoneAssistCardInfo)).EneryTotal = (rubbingAssistPanel.eneryTotal);
								((ZoneAssistCardInfo)(zoneAssistCardInfo)).EneryPrivilege = (rubbingAssistPanel.eneryPrivilege);
								evt_AssistCardChange.Info = zoneAssistCardInfo;
								((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_AssistCardChange));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0406:
							obj2 = obj;
							num2 = 2;
							continue;
							IL_03de:
							num2 = 11;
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
		private struct <SyncRubbingToServer>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int cardId;

			public bool isRubbing;

			public RubbingAssistPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RubbingAssistPanel rubbingAssistPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 11 : 14);
					ETTask<NetworkResult<ZoneAssistCardEquipResp>> eTTask = default;
					NetworkResult<ZoneAssistCardEquipResp> networkResult = default;
					ZoneAssistCardEquipReq zoneAssistCardEquipReq4 = default;
					ZoneAssistCardEquipReq zoneAssistCardEquipReq = default;
					int num4 = default;
					ZoneAssistCardEquipReq zoneAssistCardEquipReq2 = default;
					int num6 = default;
					int num7 = default;
					RubbingAssistCardData currentCardData = default;
					ZoneAssistCardInfo zoneAssistCardInfo = default;
					while (true)
					{
						ZoneAssistCardEquipReq zoneAssistCardEquipReq5;
						int num5;
						int num3;
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							eTTask = (ETTask<NetworkResult<ZoneAssistCardEquipResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_024d;
						case 10:
							if (((ZoneAssistCardInfo)(((ZoneAssistCardEquipResp)(((NetworkResult<ZoneAssistCardEquipResp>*)((nint)(&networkResult)))->Data)).Info)).CardList != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_013b;
						case 6:
							zoneAssistCardEquipReq5 = zoneAssistCardEquipReq4;
							num5 = 1;
							goto IL_0454;
						case 13:
							((ZoneAssistCardEquipReq)(zoneAssistCardEquipReq)).EquipType = (num4);
							eTTask = ((ETTask<NetworkResult<ZoneAssistCardEquipResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneAssistCardEquipResp>(((uint)ExprUtility.Xor((1933379143), (1882048067))), (IMsg)(zoneAssistCardEquipReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAssistCardEquipResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_024d;
						case 9:
							num6 = num7;
							((YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>)(rubbingAssistPanel._loopScroll)).ClearSelect((((byte)(1))) != 0);
							rubbingAssistPanel.m_CurrentCardData = currentCardData;
							if (num6 >= ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 4;
								continue;
							}
							goto IL_0241;
						case 8:
							if (((ZoneAssistCardEquipResp)(((NetworkResult<ZoneAssistCardEquipResp>*)((nint)(&networkResult)))->Data)).Info != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_013b;
						case 15:
							flag = (byte)(0) != 0;
							break;
						case 5:
							num3 = rubbingAssistPanel.validCardDataList.IndexOf(currentCardData);
							goto IL_0464;
						case 3:
							zoneAssistCardEquipReq5 = zoneAssistCardEquipReq4;
							num5 = 0;
							goto IL_0454;
						case 1:
							networkResult = ((ETTask<NetworkResult<ZoneAssistCardEquipResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneAssistCardEquipResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 0 : 15);
							continue;
						case 4:
							((YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>)(rubbingAssistPanel._loopScroll)).SetDefaultSelectItem((num6));
							goto IL_0241;
						case 12:
							Log.Error((string)("[拓印协助] 服务器返回数据为空"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						default:
						{
							zoneAssistCardEquipReq2 = new ZoneAssistCardEquipReq();
							((RepeatedField<int>)(((ZoneAssistCardEquipReq)(zoneAssistCardEquipReq2)).AssistId)).Add((cardId));
							ZoneAssistCardEquipReq zoneAssistCardEquipReq3 = zoneAssistCardEquipReq2;
							if (!isRubbing)
							{
								zoneAssistCardEquipReq4 = zoneAssistCardEquipReq3;
								num2 = 6;
							}
							else
							{
								zoneAssistCardEquipReq4 = zoneAssistCardEquipReq3;
								num2 = 3;
							}
							continue;
						}
						case 7:
							((YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>)(rubbingAssistPanel._loopScroll)).SetDataRefresh((IList<RubbingAssistCardData>)(rubbingAssistPanel.validCardDataList));
							((RubbingAssistPanel)(rubbingAssistPanel)).UpdateScrollHint();
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_AssistCardChange
							{
								Info = zoneAssistCardInfo
							}));
							goto IL_013b;
						case 16:
							zoneAssistCardInfo = ((ZoneAssistCardEquipResp)(((NetworkResult<ZoneAssistCardEquipResp>*)((nint)(&networkResult)))->Data)).Info;
							currentCardData = rubbingAssistPanel.m_CurrentCardData;
							((RubbingAssistPanel)(rubbingAssistPanel)).RefreshData((ZoneAssistCardInfo)(zoneAssistCardInfo));
							((RubbingAssistPanel)(rubbingAssistPanel)).UpdateRubbingCountView((((byte)(0))) != 0);
							if (currentCardData != null)
							{
								num2 = 5;
								continue;
							}
							num3 = -1;
							goto IL_0464;
						case 0:
							num2 = ((((NetworkResult<ZoneAssistCardEquipResp>*)((nint)(&networkResult)))->Data != null) ? 8 : 12);
							continue;
						case 17:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_0241:
							num2 = 7;
							continue;
							IL_024d:
							num2 = 1;
							continue;
							IL_0454:
							num4 = num5;
							zoneAssistCardEquipReq = zoneAssistCardEquipReq5;
							num2 = 13;
							continue;
							IL_0464:
							num7 = num3;
							num2 = 9;
							continue;
							IL_013b:
							num2 = 17;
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

		private RubbingAssistCardData m_CurrentCardData;

		private Dictionary<int, Item_AssistCardData> _boardEquipped;

		private List<RubbingAssistCardData> validCardDataList = new List<RubbingAssistCardData>();

		public static List<RubbingAssistCardData> GMCardDataList;

		private int energyLeft;

		private int eneryTotal;

		private int eneryPrivilege;

		private YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist> _loopScroll;

		private int _finallyEquipAssistCardId;

		private bool _isOverLoad;

		private HashSet<int> _newCardIds;

		private const int SortFieldCount = 2;

		private static int _sortField = 0;

		private static bool _sortDescending = (byte)(1) != 0;

		private const float SortArrowAlphaOn = 1f;

		private const float SortArrowAlphaOff = 0.298f;

		public const string GuideCompleteKey_EquipBtn = "AssistSkill_equipBtn_click";

		public const string GuideCompleteKey_AddSlotBtn = "AssistSkill_addSlotBtn_click";

		private List<NeedGoodsItemData> addSlotCostItemDatas = new List<NeedGoodsItemData>();

		private int MaxSlotCount;

		private bool _addSlotRequesting;

		private ZoneAssistCardInfo _lastInfo;

		private const int Play_ui_system_common_interface_expansion = 30047;

		private bool IsBoardMode => _boardEquipped != null;

		private static void FireGuideComplete(string key)
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
			{
				Key = key
			}));
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((RubbingAssistPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_CommonItem_1_Big.prefab");
		}

		[AsyncStateMachine(typeof(<RequestNetworkAsync>d__25))]
		public unsafe override ETTask RequestNetworkAsync()
		{
			<RequestNetworkAsync>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyEquipState(ZoneAssistCardInfo info, List<Item_AssistCardData> cards)
		{
			int num = 1;
			Item_AssistCardData current2 = default;
			Item_AssistCardData value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((ZoneAssistCardInfo)(info)).EquipAssistId != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (((RepeatedField<int>)(((ZoneAssistCardInfo)(info)).EquipAssistId)).Count != 0)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
				{
					HashSet<int> hashSet = new HashSet<int>(((ZoneAssistCardInfo)(info)).EquipAssistId);
					List<Item_AssistCardData>.Enumerator enumerator = cards.GetEnumerator();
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
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								break;
							}
							Item_AssistCardData current = enumerator.Current;
							current.isOn = ((HashSet<int>)(hashSet)).Contains((current.id));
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
				if (!((RubbingAssistPanel)(this)).IsBoardMode)
				{
					num = 0;
					continue;
				}
				switch (0)
				{
				default:
				{
					List<Item_AssistCardData>.Enumerator enumerator = cards.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									current2.level = value.level;
									current2.star = value.star;
									current2.exp = value.exp;
									break;
								default:
									current2 = enumerator.Current;
									current2.isOn = _boardEquipped.TryGetValue(current2.id, out value);
									if (current2.isOn)
									{
										num = 2;
										continue;
									}
									break;
								case 1:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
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

		private void SetBoardEquipped(List<Item_AssistCardData> cards)
		{
			switch ((cards != null) ? 1 : 0)
			{
			default:
				_boardEquipped = null;
				break;
			case 1:
			{
				_boardEquipped = new Dictionary<int, Item_AssistCardData>(cards.Count);
				List<Item_AssistCardData>.Enumerator enumerator = cards.GetEnumerator();
				try
				{
					Item_AssistCardData current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								_boardEquipped[current.id] = current;
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								if (current.id != 0)
								{
									num = 0;
									continue;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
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

		private static Item_AssistCardData ConvertCardInfo(ZoneAssistCardCardInfo cardInfo)
		{
			return new Item_AssistCardData
			{
				id = ((ZoneAssistCardCardInfo)(cardInfo)).Id,
				level = ((ZoneAssistCardCardInfo)(cardInfo)).Level,
				exp = ((ZoneAssistCardCardInfo)(cardInfo)).Exp,
				star = ((ZoneAssistCardCardInfo)(cardInfo)).Star,
				isHave = ((byte)(1) != 0)
			};
		}

		private void UpdateRubbingCountView(bool isPlayNewSlotEffect = false)
		{
			int num = eneryTotal + eneryPrivilege;
			int num2 = ((RubbingAssistPanel)(this)).CalcEquippedExpend();
			((SetImgRubb)(((RubbingAssistPanelBase)(this)).u_UISetImgRubb)).UpdateRubbingSlots((Mathf.Min((num2), (num))), (num), ((isPlayNewSlotEffect ? ((byte)1) : ((byte)0))) != 0);
			((TMP_Text)(((RubbingAssistPanelBase)(this)).u_ComTxt_scheduleTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (num2), (num)));
			((SetImgRubb)(((RubbingAssistPanelBase)(this)).u_UISetImgRubb)).SetAddButtonClickable((((eneryTotal < MaxSlotCount) ? ((byte)1) : ((byte)0))) != 0);
		}

		private int CalcLeftEnergy(int serverLeft, int baseTotal)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Add((serverLeft), (eneryPrivilege));
				case 2:
					return Mathf.Max((0), (baseTotal + eneryPrivilege - ((RubbingAssistPanel)(this)).CalcEquippedExpend()));
				}
				num = ((serverLeft > 0) ? 1 : 2);
			}
		}

		private int CalcEquippedExpend()
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				List<RubbingAssistCardData>.Enumerator enumerator = validCardDataList.GetEnumerator();
				try
				{
					RubbingAssistCardData current = default;
					while (true)
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = ExprUtility.Add((num), (current.Expend));
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num2 = 2;
									continue;
								}
								return num;
							default:
								current = enumerator.Current;
								if (current.EquipState == (EEquipState)(1))
								{
									num2 = 1;
									continue;
								}
								break;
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

		private unsafe void UpdateScrollHint()
		{
			int num = 1;
			bool flag = default;
			RectTransform rectTransform = default;
			UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect = default;
			float num4 = default;
			float num2 = default;
			while (true)
			{
				Rect rect;
				float num3;
				switch (num)
				{
				case 0:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					rectTransform = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopVerticalScrollRect)).content;
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00bb;
				case 7:
					num4 = num2;
					if (num4 <= 1913848805)
					{
						return;
					}
					num = 0;
					break;
				case 4:
					rect = ((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopVerticalScrollRect)).viewport)).rect;
					num3 = ((Rect*)((nint)(&rect)))->height;
					goto IL_01a3;
				default:
					loopVerticalScrollRect = ((RubbingAssistPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect;
					if (!(UnityEngine.Object)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopVerticalScrollRect)).viewport) != (UnityEngine.Object)(null))
					{
						num3 = 1913848805;
						goto IL_01a3;
					}
					num = 4;
					break;
				case 2:
					rect = ((RectTransform)(((Transform)(rectTransform)).GetChild((0)) as RectTransform)).rect;
					flag = ExprUtility.Multiply((((Rect*)((nint)(&rect)))->height), (validCardDataList.Count)) > num4;
					goto IL_00bb;
				case 5:
					if (validCardDataList != null)
					{
						num = 2;
						break;
					}
					goto IL_00bb;
				case 6:
					if (((Transform)(rectTransform)).childCount > 0)
					{
						num = 5;
						break;
					}
					goto IL_00bb;
				case 3:
					{
						((GameObject)(((UnityEngine.Component)(((RubbingAssistPanelBase)(this)).u_ComBottm_LineRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_01a3:
					num2 = num3;
					num = 7;
					break;
					IL_00bb:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<SyncRubbingToServer>d__34))]
		private unsafe ETTask<bool> SyncRubbingToServer(int cardId, bool isRubbing)
		{
			<SyncRubbingToServer>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.cardId = cardId;
			obj.isRubbing = isRubbing;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshData(ZoneAssistCardInfo info)
		{
			_lastInfo = info;
			List<Item_AssistCardData> list = ServerDataConverter.ToList((IEnumerable<ZoneAssistCardCardInfo>)(((ZoneAssistCardInfo)(info)).CardList), (Func<ZoneAssistCardCardInfo, Item_AssistCardData>)(new Func<ZoneAssistCardCardInfo, Item_AssistCardData>(ConvertCardInfo)));
			((RubbingAssistPanel)(this)).ApplyEquipState((ZoneAssistCardInfo)(info), (List<Item_AssistCardData>)(list));
			((RubbingAssistPanel)(this)).UpdateRubbingDataList((List<Item_AssistCardData>)(list));
			((RubbingAssistPanel)(this)).SortCards();
			eneryPrivilege = ((ZoneAssistCardInfo)(info)).EneryPrivilege;
			eneryTotal = ((ZoneAssistCardInfo)(info)).EneryTotal;
			energyLeft = ((ZoneAssistCardInfo)(info)).EneryLeft;
			((RubbingAssistPanel)(this)).JudgeRubbingAssistCardOverLoad((RepeatedField<int>)(((ZoneAssistCardInfo)(info)).EquipAssistId));
		}

		private void JudgeRubbingAssistCardOverLoad(RepeatedField<int> equipAssistIds)
		{
			int num = 3;
			RubbingAssistPanel rubbingAssistPanel = default;
			RubbingAssistPanel rubbingAssistPanel2 = default;
			int finallyEquipAssistCardId = default;
			while (true)
			{
				RubbingAssistPanel rubbingAssistPanel3;
				int num3;
				switch (num)
				{
				case 7:
					if (((RepeatedField<int>)(equipAssistIds)).Count <= 0)
					{
						rubbingAssistPanel = this;
						num = 5;
					}
					else
					{
						rubbingAssistPanel = this;
						num = 4;
					}
					break;
				case 1:
					_isOverLoad = (byte)(0) != 0;
					_finallyEquipAssistCardId = ExprUtility.Multiply((-1691519837), (0));
					return;
				default:
					num = ((!((RubbingAssistPanel)(this)).IsBoardMode) ? 2 : 1);
					break;
				case 5:
					rubbingAssistPanel3 = rubbingAssistPanel;
					num3 = 0;
					goto IL_014d;
				case 4:
					rubbingAssistPanel3 = rubbingAssistPanel;
					num3 = ((RepeatedField<int>)(equipAssistIds))[(ExprUtility.Subtract((((RepeatedField<int>)(equipAssistIds)).Count), (1)))];
					goto IL_014d;
				case 0:
					rubbingAssistPanel2._finallyEquipAssistCardId = finallyEquipAssistCardId;
					return;
				case 2:
				{
					int num2 = ((RubbingAssistPanel)(this)).CalcEquippedExpend();
					_isOverLoad = num2 > eneryTotal + eneryPrivilege;
					num = (_isOverLoad ? 7 : 6);
					break;
				}
				case 6:
					{
						_finallyEquipAssistCardId = 0;
						return;
					}
					IL_014d:
					finallyEquipAssistCardId = num3;
					rubbingAssistPanel2 = rubbingAssistPanel3;
					num = 0;
					break;
				}
			}
		}

		private unsafe void UpdateRubbingDataList(List<Item_AssistCardData> allCardDatas)
		{
			if (allCardDatas == null)
			{
				return;
			}
			int num = 0;
			Dictionary<int, RubbingAssistCardData> dictionary = default;
			List<CAssistStarCfg> list = default;
			<>c__DisplayClass37_0 obj = default;
			CAssistConf cAssistConf = default;
			int num2 = default;
			CAssistStarCfg cAssistStarCfg = default;
			string text = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (allCardDatas.Count == 0)
					{
						return;
					}
					break;
				case 1:
				{
					VGame.Core.Pool.PooledObject<Dictionary<int, RubbingAssistCardData>> pooledObject = VGame.Core.Pool.DictionaryPool<int, RubbingAssistCardData>.Get(out dictionary);
					try
					{
						switch (0)
						{
						default:
						{
							List<RubbingAssistCardData>.Enumerator enumerator = validCardDataList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_008c:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_007b;
											}
											num = 0;
											continue;
										}
										RubbingAssistCardData current = enumerator.Current;
										dictionary.Add(current.Id, current);
										goto IL_008c;
										continue;
										end_IL_007b:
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
							switch (0)
							{
							default:
							{
								List<Item_AssistCardData>.Enumerator enumerator2 = allCardDatas.GetEnumerator();
								try
								{
									while (true)
									{
										num = 4;
										while (true)
										{
											object obj3;
											switch (num)
											{
											case 3:
												obj3 = list.Find(obj.<UpdateRubbingDataList>b__0);
												goto IL_032a;
											default:
												obj = new <>c__DisplayClass37_0();
												obj.cardData = enumerator2.Current;
												cAssistConf = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((obj.cardData.id));
												if (cAssistConf != null)
												{
													num = 9;
													continue;
												}
												break;
											case 9:
												if (obj.cardData.level >= ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).AssistCardEquipLevel)
												{
													num = 1;
													continue;
												}
												break;
											case 0:
											{
												RubbingAssistCardData rubbingAssistCardData2 = new RubbingAssistCardData();
												validCardDataList.Add(rubbingAssistCardData2);
												dictionary.Add(obj.cardData.id, rubbingAssistCardData2);
												goto IL_024a;
											}
											case 1:
											{
												List<CAssistStarCfg> list2 = ((CAssistConf)(cAssistConf)).AssistStarList;
												if (list2 == null)
												{
													list = list2;
													num = 2;
												}
												else
												{
													list = list2;
													num = 3;
												}
												continue;
											}
											case 8:
												num2 = ((CAssistStarCfg)(cAssistStarCfg)).EquipCostEnergy;
												text = AssistCardCfgHelper.GetMainEffectDescription((CAssistConf)(cAssistConf), (obj.cardData.level));
												if (!dictionary.ContainsKey(obj.cardData.id))
												{
													num = 0;
													continue;
												}
												goto IL_024a;
											case 2:
												obj3 = null;
												goto IL_032a;
											case 4:
												if (enumerator2.MoveNext())
												{
													num = 6;
													continue;
												}
												return;
											case 7:
												cAssistStarCfg = (CAssistStarCfg)obj2;
												if (cAssistStarCfg != null)
												{
													num = 8;
													continue;
												}
												break;
											case 5:
												{
													RubbingAssistCardData rubbingAssistCardData = dictionary[obj.cardData.id];
													((RubbingAssistPanel)(this)).SetRubbingAssistCardData((RubbingAssistCardData)(rubbingAssistCardData), (Item_AssistCardData)(obj.cardData), (CAssistConf)(cAssistConf), (string)(text), (num2));
													break;
												}
												IL_024a:
												num = 5;
												continue;
												IL_032a:
												obj2 = obj3;
												num = 7;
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							}
						}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private void SetRubbingAssistCardData(RubbingAssistCardData rubbingAssistCardData, Item_AssistCardData assistCardData, CAssistConf cfg, string firstEffectDesc, int energyCount)
		{
			int num = 1;
			RubbingAssistCardData rubbingAssistCardData6 = default;
			RubbingAssistCardData rubbingAssistCardData4 = default;
			RubbingAssistCardData rubbingAssistCardData5 = default;
			int equipState = default;
			RubbingAssistCardData rubbingAssistCardData2 = default;
			int isNew = default;
			while (true)
			{
				RubbingAssistCardData rubbingAssistCardData7;
				int num3;
				RubbingAssistCardData rubbingAssistCardData3;
				int num2;
				switch (num)
				{
				case 5:
					rubbingAssistCardData7 = rubbingAssistCardData6;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0144;
				case 4:
					rubbingAssistCardData3 = rubbingAssistCardData4;
					num2 = 1;
					goto IL_011d;
				default:
					rubbingAssistCardData.Id = assistCardData.id;
					if (!assistCardData.isOn)
					{
						rubbingAssistCardData4 = rubbingAssistCardData;
						num = 2;
					}
					else
					{
						rubbingAssistCardData4 = rubbingAssistCardData;
						num = 4;
					}
					break;
				case 0:
					rubbingAssistCardData7 = rubbingAssistCardData6;
					num3 = (((HashSet<int>)(_newCardIds)).Contains((assistCardData.id)) ? 1 : 0);
					goto IL_0144;
				case 3:
					rubbingAssistCardData5.EquipState = (EEquipState)equipState;
					rubbingAssistCardData.Rarity = ((CAssistConf)(cfg)).Rarity;
					rubbingAssistCardData.StarLevel = assistCardData.star;
					rubbingAssistCardData.CardName = ((CAssistConf)(cfg)).Name;
					rubbingAssistCardData.Level = assistCardData.level;
					rubbingAssistCardData.Describe = firstEffectDesc;
					rubbingAssistCardData.Expend = energyCount;
					if (_newCardIds != null)
					{
						rubbingAssistCardData6 = rubbingAssistCardData;
						num = 0;
					}
					else
					{
						rubbingAssistCardData6 = rubbingAssistCardData;
						num = 5;
					}
					break;
				case 2:
					rubbingAssistCardData3 = rubbingAssistCardData4;
					num2 = 0;
					goto IL_011d;
				case 6:
					{
						rubbingAssistCardData2.IsNew = (byte)isNew != 0;
						return;
					}
					IL_011d:
					equipState = num2;
					rubbingAssistCardData5 = rubbingAssistCardData3;
					num = 3;
					break;
					IL_0144:
					isNew = num3;
					rubbingAssistCardData2 = rubbingAssistCardData7;
					num = 6;
					break;
				}
			}
		}

		protected override void Initialize()
		{
						goto __obf_state_264_default;
			__obf_state_264_2:
				validCardDataList = GMCardDataList;
				GMCardDataList = null;
				goto IL_0035;
			__obf_state_264_default:
				MaxSlotCount = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).ASSISTMAXSKILLENERGY;
				((Item_AssistCard_Big)(((RubbingAssistPanelBase)(this)).u_UIItem_AssistCard_Big)).PlayStarAnimOnShowHide = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				if (GMCardDataList != null)
				{
					goto __obf_state_264_2;
				}
				goto IL_0035;
			__obf_state_264_1:
				{
					_loopScroll = new YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>(((RubbingAssistPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, ItemRenderer);
					((YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>)(_loopScroll)).SetOnClickInfo((string)("u_EventSelect"), (YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>.OnClickItemEvent)(new YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>.OnClickItemEvent(OnItemClicked)));
					((YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>)(_loopScroll)).ChangeMaxClickCount((1), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>)(_loopScroll)).ChangeRepetitionCancel((((byte)(1))) != 0);
					((Btn_Common_Mid)(((RubbingAssistPanelBase)(this)).u_UIBtn_Common_Mid)).SetBtnAction((UnityAction)(new UnityAction(OnClickBigBtnAction)));
					((Btn_Common_Mid)(((RubbingAssistPanelBase)(this)).u_UIBtn_Common_Mid)).SetBtnName((string)("装备"));
					((SetImgRubb)(((RubbingAssistPanelBase)(this)).u_UISetImgRubb)).SetClickAddRubbCallback((System.Action)(new System.Action(OnCLickRubbingAddButtonYIUIButton)));
					((SetImgRubb)(((RubbingAssistPanelBase)(this)).u_UISetImgRubb)).SetAddBtnAudio((30008));
					((TMP_Text)(((RubbingAssistPanelBase)(this)).u_ComTxt_UpTextMeshProUGUI)).AddListenClickLink((Action<string>)(new Action<string>(OnClickContent)));
					((RubbingAssistPanel)(this)).InitSortToggles();
					((RubbingAssistPanelBase)(this)).ApplyStateIsOverload((RubbingAssistPanelBase.EIsOverload)(ExprUtility.Multiply((-1691519837), (0))));
					((RubbingAssistPanel)(this)).ClearCenterInfo();
					return;
				}
			IL_0035:
				goto __obf_state_264_1;


		}

		private void OnClickContent(string linkValue)
		{
			UITipsPanelHelper.ShowLinkTips((string)(linkValue), (RectTransform)(((TMP_Text)(((RubbingAssistPanelBase)(this)).u_ComTxt_UpTextMeshProUGUI)).rectTransform));
		}

		private void ItemRenderer(int index, RubbingAssistCardData cardData, Itme_RubbAssist item, bool select)
		{
			if (item == null || cardData == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Itme_RubbAssist)(item)).SetOverLoad((_finallyEquipAssistCardId));
					return;
				case 0:
					if (_finallyEquipAssistCardId != 0)
					{
						num = 2;
						continue;
					}
					return;
				}
				((Itme_RubbAssist)(item)).SetData((RubbingAssistCardData)(cardData));
				((Itme_RubbAssist)(item)).SetGuideEquipOrder((((RubbingAssistPanel)(this)).GetGuideEquippableOrder((index))));
				((Itme_RubbAssist)(item)).SetSelect(((select ? ((byte)1) : ((byte)0))) != 0);
				if (_isOverLoad)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private int GetGuideEquippableOrder(int index)
		{
			int num = 6;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((RubbingAssistPanel)(this)).IsGuideEquippable((RubbingAssistCardData)(validCardDataList[num3])))
					{
						num = 4;
						break;
					}
					goto IL_013f;
				case 3:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00da;
				case 5:
					if (index >= validCardDataList.Count)
					{
						goto IL_0129;
					}
					num = 0;
					break;
				case 0:
					num = ((!((RubbingAssistPanel)(this)).IsGuideEquippable((RubbingAssistCardData)(validCardDataList[index]))) ? 9 : 8);
					break;
				case 9:
					return 0;
				case 7:
					if (num3 <= index)
					{
						num = 1;
						break;
					}
					return num2;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_013f;
				case 2:
					return 0;
				default:
					if (index >= 0)
					{
						num = 5;
						break;
					}
					goto IL_0129;
				case 8:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						num3 = 0;
						goto IL_00da;
					}
					IL_0129:
					num = 2;
					break;
					IL_013f:
					num = 3;
					break;
					IL_00da:
					num = 7;
					break;
				}
			}
		}

		private bool IsGuideEquippable(RubbingAssistCardData card)
		{
			return ((card != null) ? 0 : 1) switch
			{
				1 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				_ => card.EquipState == (EEquipState)(0), 
			};
		}

		private void OnCLickRubbingAddButtonYIUIButton()
		{
			RubbingAssistPanel.FireGuideComplete((string)("AssistSkill_addSlotBtn_click"));
			((ETTask)(((RubbingAssistPanel)(this)).OnClicku_ComRubbingAddButtonYIUIButton())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnClicku_ComRubbingAddButtonYIUIButton>d__46))]
		private unsafe ETTask OnClicku_ComRubbingAddButtonYIUIButton()
		{
			<OnClicku_ComRubbingAddButtonYIUIButton>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnComfirmPopUp>d__47))]
		private unsafe ETTask OnComfirmPopUp()
		{
			<OnComfirmPopUp>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ClickCallback>d__48))]
		private unsafe ETTask ClickCallback(MessageBoxStyle style, Func<ETTask> closeAction)
		{
			<ClickCallback>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.style = style;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__49))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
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

		[AsyncStateMachine(typeof(<OnOpen>d__54))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__55))]
		public unsafe ETTask<bool> OnOpen(RubbingAssistOpenParam param)
		{
			<OnOpen>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.param = param;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnItemClicked(int index, RubbingAssistCardData data, Itme_RubbAssist item, bool select)
		{
			if (item == null)
			{
				return;
			}
			int num = 7;
			HashSet<int> hashSet = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					data.IsNew = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					HashSet<int> newCardIds = _newCardIds;
					if (newCardIds == null)
					{
						hashSet = newCardIds;
						num = 2;
					}
					else
					{
						hashSet = newCardIds;
						num = 6;
					}
					break;
				}
				case 8:
					num2 = ((RubbingAssistPanel)(this)).GetGuideEquippableOrder((index));
					if (num2 > 0)
					{
						num = 1;
						break;
					}
					goto IL_00dc;
				case 6:
					((HashSet<int>)(hashSet)).Remove((data.Id));
					goto case 2;
				case 3:
					m_CurrentCardData = ((Itme_RubbAssist)(item)).cardData;
					((Itme_RubbAssist)(item)).SetSelect(((select ? ((byte)1) : ((byte)0))) != 0);
					num = ((!select) ? 4 : 10);
					break;
				case 2:
					num = 5;
					break;
				case 10:
					if (data.IsNew)
					{
						num = 0;
						break;
					}
					goto IL_00aa;
				case 4:
					((RubbingAssistPanel)(this)).ClearCenterInfo();
					return;
				case 5:
					((Itme_RubbAssist)(item)).SetNew((((byte)(0))) != 0);
					RubbingAssistRedPointHelper.ClearCardNewLocal((data.Id));
					goto IL_00aa;
				case 1:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "RubbingCardInList" + num2
					}));
					goto IL_00dc;
				default:
					if (((Itme_RubbAssist)(item)).cardData != null)
					{
						num = 3;
						break;
					}
					return;
				case 9:
					{
						Item_AssistCardData item_AssistCardData = RubbingAssistPanel.ToItemAssistCardData((RubbingAssistCardData)(data));
						((Item_AssistCard_Big)(((RubbingAssistPanelBase)(this)).u_UIItem_AssistCard_Big)).UpdateData((Item_AssistCardData)(item_AssistCardData));
						((RubbingAssistPanel)(this)).UpdateCenterInfo((RubbingAssistCardData)(data));
						return;
					}
					IL_00aa:
					num = 8;
					break;
					IL_00dc:
					num = 9;
					break;
				}
			}
		}

		private static Item_AssistCardData ToItemAssistCardData(RubbingAssistCardData data)
		{
			return new Item_AssistCardData
			{
				id = data.Id,
				level = data.Level,
				exp = 0,
				star = data.StarLevel,
				isHave = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
		}

		private void UpdateCenterInfo(RubbingAssistCardData cardData)
		{
			if (cardData != null)
			{
				switch (0)
				{
				}
				m_CurrentCardData = cardData;
				((UIStateBinder)(((RubbingAssistPanelBase)(this)).u_ComContentStates)).ApplyState((1));
				((UIBase)(((RubbingAssistPanelBase)(this)).u_UIBtn_Common_Mid)).SetActive((((byte)(1))) != 0);
				((TMP_Text)(((RubbingAssistPanelBase)(this)).u_ComTxt_UpTextMeshProUGUI)).text = (string)(cardData.Describe);
				((TMP_Text)(((RubbingAssistPanelBase)(this)).u_ComTxt_scheduleTextMeshProUGUI_1)).text = (string)(cardData.Expend.ToString());
				((RubbingAssistPanel)(this)).RefreshMidBtn((RubbingAssistCardData)(cardData));
			}
		}

		private void RefreshMidBtn(RubbingAssistCardData cardData)
		{
			int num = ((cardData == null) ? 10 : 16);
			Btn_Common_Mid btn_Common_Mid4 = default;
			Btn_Common_Mid btn_Common_Mid10 = default;
			Btn_Common_Mid btn_Common_Mid8 = default;
			int num5 = default;
			bool flag = default;
			Btn_Common_Mid btn_Common_Mid14 = default;
			Btn_Common_Mid btn_Common_Mid12 = default;
			int num6 = default;
			Btn_Common_Mid btn_Common_Mid6 = default;
			int num4 = default;
			Btn_Common_Mid btn_Common_Mid2 = default;
			object obj2 = default;
			Btn_Common_Mid btn_Common_Mid = default;
			object obj = default;
			while (true)
			{
				Btn_Common_Mid btn_Common_Mid3;
				int num2;
				Btn_Common_Mid btn_Common_Mid16;
				string text2;
				int num7;
				Btn_Common_Mid btn_Common_Mid7;
				string text;
				Btn_Common_Mid btn_Common_Mid5;
				int num3;
				switch (num)
				{
				case 14:
					btn_Common_Mid3 = btn_Common_Mid4;
					num2 = 1;
					goto IL_021e;
				case 12:
					btn_Common_Mid16 = btn_Common_Mid10;
					text2 = "未装备";
					goto IL_01f5;
				case 10:
					num7 = 0;
					goto IL_01a8;
				case 6:
				{
					((Btn_Common_Mid)(btn_Common_Mid8)).SetBtnState((Btn_Common_MidBase.Etype)(num5));
					Btn_Common_Mid btn_Common_Mid9 = ((RubbingAssistPanelBase)(this)).u_UIBtn_Common_Mid;
					if (!flag)
					{
						btn_Common_Mid10 = btn_Common_Mid9;
						num = 12;
					}
					else
					{
						btn_Common_Mid10 = btn_Common_Mid9;
						num = 2;
					}
					break;
				}
				case 4:
					btn_Common_Mid7 = btn_Common_Mid14;
					text = "装备";
					goto IL_0247;
				case 2:
					btn_Common_Mid16 = btn_Common_Mid10;
					text2 = "已装备";
					goto IL_01f5;
				case 13:
				{
					Btn_Common_Mid btn_Common_Mid15 = ((RubbingAssistPanelBase)(this)).u_UIBtn_Common_Mid;
					if (!flag)
					{
						btn_Common_Mid4 = btn_Common_Mid15;
						num = 0;
					}
					else
					{
						btn_Common_Mid4 = btn_Common_Mid15;
						num = 14;
					}
					break;
				}
				case 7:
					btn_Common_Mid7 = btn_Common_Mid14;
					text = "解除";
					goto IL_0247;
				case 1:
				{
					((Btn_Common_Mid)(btn_Common_Mid12)).SetBtnState((Btn_Common_MidBase.Etype)(num6));
					Btn_Common_Mid btn_Common_Mid13 = ((RubbingAssistPanelBase)(this)).u_UIBtn_Common_Mid;
					if (!flag)
					{
						btn_Common_Mid14 = btn_Common_Mid13;
						num = 4;
					}
					else
					{
						btn_Common_Mid14 = btn_Common_Mid13;
						num = 7;
					}
					break;
				}
				default:
					num7 = ((cardData.EquipState == (EEquipState)(1)) ? 1 : 0);
					goto IL_01a8;
				case 3:
					btn_Common_Mid5 = btn_Common_Mid6;
					num3 = 2;
					goto IL_01cc;
				case 15:
				{
					Btn_Common_Mid btn_Common_Mid11 = ((RubbingAssistPanelBase)(this)).u_UIBtn_Common_Mid;
					if (!flag)
					{
						btn_Common_Mid6 = btn_Common_Mid11;
						num = 3;
					}
					else
					{
						btn_Common_Mid6 = btn_Common_Mid11;
						num = 8;
					}
					break;
				}
				case 11:
					flag = (byte)num4 != 0;
					num = (((RubbingAssistPanel)(this)).IsBoardMode ? 15 : 13);
					break;
				case 8:
					btn_Common_Mid5 = btn_Common_Mid6;
					num3 = 3;
					goto IL_01cc;
				case 0:
					btn_Common_Mid3 = btn_Common_Mid4;
					num2 = 0;
					goto IL_021e;
				case 9:
					((Btn_Common_Mid)(btn_Common_Mid2)).SetBtnName((string)(obj2));
					return;
				case 5:
					{
						((Btn_Common_Mid)(btn_Common_Mid)).SetBtnName((string)(obj));
						return;
					}
					IL_0247:
					obj = text;
					btn_Common_Mid = btn_Common_Mid7;
					num = 5;
					break;
					IL_021e:
					num6 = num2;
					btn_Common_Mid12 = btn_Common_Mid3;
					num = 1;
					break;
					IL_01cc:
					num5 = num3;
					btn_Common_Mid8 = btn_Common_Mid5;
					num = 6;
					break;
					IL_01a8:
					num4 = num7;
					num = 11;
					break;
					IL_01f5:
					obj2 = text2;
					btn_Common_Mid2 = btn_Common_Mid16;
					num = 9;
					break;
				}
			}
		}

		private void ApplyBoardModeView()
		{
			bool flag = default;
						goto __obf_state_265_default;
			__obf_state_265_default:
				flag = (((RubbingAssistPanel)(this)).IsBoardMode ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				if (!flag)
				{
					goto __obf_state_265_1;
				}
				goto IL_0097;
			__obf_state_265_1:
				((GameObject)(((UnityEngine.Component)(((RubbingAssistPanelBase)(this)).u_ComExamineUPButton)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((RubbingAssistPanelBase)(this)).u_ComNoneUIButton)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_0097;
			__obf_state_265_2:
				{
					((SetImgRubb)(((RubbingAssistPanelBase)(this)).u_UISetImgRubb)).SetAddButtonVisible(((flag ? ((byte)1) : ((byte)0))) != 0);
					((Selectable)(((Btn_Common_MidBase)(((RubbingAssistPanelBase)(this)).u_UIBtn_Common_Mid)).u_ComClickUIButton)).interactable = ((flag ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
			IL_0097:
				goto __obf_state_265_2;


		}

		private void ClearCenterInfo()
		{
			((TMP_Text)(((RubbingAssistPanelBase)(this)).u_ComTxt_UpTextMeshProUGUI)).SetText((string)(string.Empty), (((byte)(1))) != 0);
			((UIStateBinder)(((RubbingAssistPanelBase)(this)).u_ComContentStates)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
			((Btn_Common_Mid)(((RubbingAssistPanelBase)(this)).u_UIBtn_Common_Mid)).SetBtnName((string)("装备"));
			((TMP_Text)(((RubbingAssistPanelBase)(this)).u_ComTxt_scheduleTextMeshProUGUI_1)).SetText((string)(string.Empty), (((byte)(1))) != 0);
			((UIBase)(((RubbingAssistPanelBase)(this)).u_UIBtn_Common_Mid)).SetActive((((byte)(0))) != 0);
		}

		private void InitSortToggles()
		{
			int num = 11;
			VGameToggleGroup vGameToggleGroup = default;
			List<VGameToggle> list = default;
			object format = default;
			int num3 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				int num2;
				switch (num)
				{
				case 2:
					Log.Error((string)("[拓印协助] 排序控件缺失：u_ComToggleGruopVGameToggleGroup 未绑定"));
					return;
				default:
					vGameToggleGroup = ((RubbingAssistPanelBase)(this)).u_ComToggleGruopVGameToggleGroup;
					num = ((!(UnityEngine.Object)(vGameToggleGroup) == (UnityEngine.Object)(null)) ? 0 : 2);
					break;
				case 3:
					((VGameToggleGroup)(vGameToggleGroup)).RefreshButtons();
					goto IL_0152;
				case 9:
					if (list.Count >= 2)
					{
						num = 8;
						break;
					}
					goto IL_00e9;
				case 6:
					if (((VGameToggleGroup)(vGameToggleGroup)).VGameToggles.Count < 2)
					{
						goto IL_0127;
					}
					goto IL_0152;
				case 10:
					Log.Error((string)(string.Format((string)format, num3, 2)));
					return;
				case 5:
					obj2 = obj;
					num2 = -1;
					goto IL_01a3;
				case 7:
					list = ((VGameToggleGroup)(vGameToggleGroup)).VGameToggles;
					if (list != null)
					{
						num = 9;
						break;
					}
					goto IL_00e9;
				case 4:
					obj2 = obj;
					num2 = list.Count;
					goto IL_01a3;
				case 1:
					if (list != null)
					{
						obj = "[拓印协助] 排序 Toggle 数量异常：{0}，期望 {1}";
						num = 4;
					}
					else
					{
						obj = "[拓印协助] 排序 Toggle 数量异常：{0}，期望 {1}";
						num = 5;
					}
					break;
				case 0:
					((VGameToggleGroup)(vGameToggleGroup)).allowSwitchOff = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					if (((VGameToggleGroup)(vGameToggleGroup)).VGameToggles != null)
					{
						num = 6;
						break;
					}
					goto IL_0127;
				case 8:
					{
						((VGameToggleGroup)(vGameToggleGroup)).OnSelectionChanged((Action<int>)(new Action<int>(OnSortSelectionChanged)));
						((VGameToggleGroup)(vGameToggleGroup)).SetSelectedIndex((_sortField));
						((RubbingAssistPanel)(this)).RefreshSortArrow();
						return;
					}
					IL_0152:
					num = 7;
					break;
					IL_01a3:
					num3 = num2;
					format = obj2;
					num = 10;
					break;
					IL_0127:
					num = 3;
					break;
					IL_00e9:
					num = 1;
					break;
				}
			}
		}

		private void OnSortSelectionChanged(int index)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30043), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					_sortDescending = (_sortDescending ? 1 : 0) == 0;
					((VGameToggleGroup)(((RubbingAssistPanelBase)(this)).u_ComToggleGruopVGameToggleGroup)).SetSelectedIndex((_sortField));
					((RubbingAssistPanel)(this)).ApplySortAndRefresh();
					return;
				default:
					num = ((index >= 0) ? 1 : 3);
					break;
				case 1:
					if (index == _sortField)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30043), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					_sortField = index;
					((RubbingAssistPanel)(this)).ApplySortAndRefresh();
					return;
				}
			}
		}

		private void RefreshSortArrow()
		{
			int num = 6;
			Image image7 = default;
			bool flag2 = default;
			Image image3 = default;
			Image image4 = default;
			int num4 = default;
			bool flag = default;
			Image image = default;
			int num2 = default;
			while (true)
			{
				Image image6;
				int num5;
				Image image2;
				int num3;
				switch (num)
				{
				case 1:
					image6 = image7;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0148;
				case 3:
					image6 = image7;
					num5 = (((flag2 ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0148;
				case 4:
					image2 = image3;
					num3 = (((flag2 ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0171;
				case 0:
				{
					RubbingAssistPanel.SetSortArrowAlpha((Image)(image4), (((byte)num4)) != 0);
					RubbingAssistPanel.SetSortArrowAlpha((Image)(((RubbingAssistPanelBase)(this)).u_ComCapacityArrowUpImage), (((((flag ? 1 : 0) == 0) & flag2) ? ((byte)1) : ((byte)0))) != 0);
					Image image5 = ((RubbingAssistPanelBase)(this)).u_ComCapacityArrowDownImage;
					if (!flag)
					{
						image3 = image5;
						num = 4;
					}
					else
					{
						image3 = image5;
						num = 5;
					}
					continue;
				}
				case 5:
					image2 = image3;
					num3 = 0;
					goto IL_0171;
				case 2:
					{
						RubbingAssistPanel.SetSortArrowAlpha((Image)(image), (((byte)num2)) != 0);
						return;
					}
					IL_0171:
					num2 = num3;
					image = image2;
					num = 2;
					continue;
					IL_0148:
					num4 = num5;
					image4 = image6;
					num = 0;
					continue;
				}
				flag = _sortField == ExprUtility.Multiply((-1691519837), (0));
				flag2 = (_sortDescending ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				RubbingAssistPanel.SetSortArrowAlpha((Image)(((RubbingAssistPanelBase)(this)).u_ComRarityArrowUpImage), (((byte)ExprUtility.And((flag ? 1 : 0), (flag2 ? 1 : 0)))) != 0);
				Image image8 = ((RubbingAssistPanelBase)(this)).u_ComRarityArrowDownImage;
				if (flag)
				{
					image7 = image8;
					num = 3;
				}
				else
				{
					image7 = image8;
					num = 1;
				}
			}
		}

		private static void SetSortArrowAlpha(Image arrow, bool active)
		{
			int num = 3;
			ref Color reference3 = default;
			ref Color reference = default;
			float a = default;
			Color color = default;
			while (true)
			{
				ref Color reference2;
				float num2;
				switch (num)
				{
				case 1:
					reference2 = ref reference3;
					num2 = 1908845755;
					goto IL_005b;
				case 2:
					reference2 = ref reference3;
					num2 = -299179918;
					goto IL_005b;
				case 0:
					{
						reference.a = a;
						((Graphic)(arrow)).color = (color);
						return;
					}
					IL_005b:
					a = num2;
					reference = ref reference2;
					num = 0;
					continue;
				}
				color = ((Graphic)(arrow)).color;
				if (!active)
				{
					reference3 = ref color;
					num = 2;
				}
				else
				{
					reference3 = ref color;
					num = 1;
				}
			}
		}

		private void ApplySortAndRefresh()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((RubbingAssistPanel)(this)).RefreshSortArrow();
					((RubbingAssistPanel)(this)).SortCards();
					if (_loopScroll == null)
					{
						return;
					}
					break;
				case 0:
					((YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>)(_loopScroll)).ClearSelect((((byte)(1))) != 0);
					m_CurrentCardData = null;
					((RubbingAssistPanel)(this)).ClearCenterInfo();
					((YIUILoopScroll<RubbingAssistCardData, Itme_RubbAssist>)(_loopScroll)).SetDataRefresh((IList<RubbingAssistCardData>)(validCardDataList));
					return;
				}
				num = 0;
			}
		}

		private void SortCards()
		{
						goto __obf_state_266_default;
			__obf_state_266_default:
				if (validCardDataList == null)
				{
					return;
				}
				goto __obf_state_266_0;
			__obf_state_266_0:
				if (validCardDataList.Count > ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_266_1;
				}
				return;
			__obf_state_266_1:
				validCardDataList.Sort(CompareCard);
				return;


		}

		private int CompareCard(RubbingAssistCardData a, RubbingAssistCardData b)
		{
			int num = ((a != null && b != null) ? 4 : 7);
			bool flag = default;
			int num2 = default;
			int num6 = default;
			int num4 = default;
			while (true)
			{
				int num5;
				int num7;
				switch (num)
				{
				case 8:
					num5 = b.Expend.CompareTo(a.Expend);
					goto IL_01a5;
				case 4:
					num = ((a.EquipState == b.EquipState) ? 11 : 1);
					break;
				case 10:
					num7 = b.Rarity.CompareTo(a.Rarity);
					goto IL_01b2;
				case 6:
					num5 = b.Rarity.CompareTo(a.Rarity);
					goto IL_01a5;
				case 1:
					return b.EquipState.CompareTo(a.EquipState);
				case 11:
					flag = _sortField == (1);
					num = ((!flag) ? 6 : 8);
					break;
				case 9:
					num7 = b.Expend.CompareTo(a.Expend);
					goto IL_01b2;
				default:
					return 0;
				case 2:
					num2 = num6;
					if (num2 != 0)
					{
						if (_sortDescending)
						{
							return num2;
						}
						num = 0;
					}
					else
					{
						num = (flag ? 10 : 9);
					}
					break;
				case 5:
				{
					int num3 = num4;
					if (num3 != 0)
					{
						return num3;
					}
					num = 3;
					break;
				}
				case 0:
					return -num2;
				case 3:
					{
						return a.Id.CompareTo(b.Id);
					}
					IL_01a5:
					num6 = num5;
					num = 2;
					break;
					IL_01b2:
					num4 = num7;
					num = 5;
					break;
				}
			}
		}

		protected override void OnEventU_ComExamineUPButtonAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<AssistCardPanel>((EWindowOpenOption)(0)))).Coroutine();
		}

		private void OnClickBigBtnAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((RubbingAssistPanel)(this)).IsBoardMode)
					{
						return;
					}
					break;
				case 1:
					RubbingAssistPanel.FireGuideComplete((string)("AssistSkill_equipBtn_click"));
					((ETTask)(((RubbingAssistPanel)(this)).RequestRubbing())).Coroutine();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<RequestRubbing>d__72))]
		private unsafe ETTask RequestRubbing()
		{
			<RequestRubbing>d__72 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestUnlockSlot>d__73))]
		private unsafe ETTask<bool> RequestUnlockSlot()
		{
			<RequestUnlockSlot>d__73 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool CheckItemEnough()
		{
			int num = 3;
			int num2 = default;
			BackpackComponent backpackComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00d3;
				default:
					backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
					num2 = 0;
					goto IL_00d3;
				case 0:
				{
					NeedGoodsItemData needGoodsItemData = addSlotCostItemDatas[num2];
					num = ((((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((needGoodsItemData.ItemId)) < needGoodsItemData.NeedCount) ? 5 : 2);
					break;
				}
				case 1:
					num = ((num2 >= addSlotCostItemDatas.Count) ? 4 : 0);
					break;
				case 4:
					{
						return (byte)(1) != 0;
					}
					IL_00d3:
					num = 1;
					break;
				}
			}
		}

		protected override void OnEventU_ComRubbingBtnButtonAction()
		{
		}

		public void DoBackClose(PanelInfo info)
		{
		}

		[AsyncStateMachine(typeof(<DoBackAdd>d__77))]
		public void DoBackAdd(PanelInfo info)
		{
			<DoBackAdd>d__77 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		public void DoBackHome(PanelInfo info)
		{
		}
	}
}
