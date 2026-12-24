namespace VGame.YIUI.Bag
{
	[PanelEvent]
	public sealed class BagPanel : BagPanelBase, IYIUIOpen<int>, IYIUIOpen
	{
		private enum ButtonType
		{
			All,
			Recent,
			Consumable,
			Package
		}

		private enum SortType
		{
			Default,
			Quality
		}

		private enum SortOrder
		{
			Ascending,
			Descending
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<(ItemData itemData, CItemConf itemConf)> <>9__42_0;

			internal int <LoadRecentBagItemsFromLocal>b__42_0((ItemData itemData, CItemConf itemConf) a, (ItemData itemData, CItemConf itemConf) b)
			{
				return ((ItemData)(a.itemData)).Pos.CompareTo(((ItemData)(b.itemData)).Pos);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadItemIconWithValidation>d__64 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BagPanel <>4__this;

			public CItemConf itemConf;

			public int expectedItemId;

			private string <iconName>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BagPanel bagPanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_01ac;
					}
					int num2 = 2;
					Icon icon = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((UnityEngine.Object)(((BagPanelBase)(bagPanel)).u_ComIconImage) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							num2 = 4;
							continue;
						case 6:
							<iconName>5__2 = ((CItemConf)(itemConf)).ItemIconName;
							num2 = (string.IsNullOrEmpty(<iconName>5__2) ? 8 : 1);
							continue;
						case 8:
							((BagPanel)(bagPanel)).ClearIconImage((string)(null));
							goto end_IL_0037;
						case 3:
							((BagPanel)(bagPanel)).ClearIconImage((string)(null));
							goto end_IL_0037;
						case 4:
							num2 = ((itemConf != null) ? 6 : 7);
							continue;
						case 0:
							if (string.IsNullOrEmpty(((Icon)(icon)).Path))
							{
								num2 = 3;
								continue;
							}
							break;
						case 1:
							icon = ((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).GetByName((string)(<iconName>5__2));
							num2 = ((icon == null) ? 5 : 0);
							continue;
						case 5:
							((BagPanel)(bagPanel)).ClearIconImage((string)(null));
							goto end_IL_0037;
						case 7:
							((BagPanel)(bagPanel)).ClearIconImage((string)(null));
							goto end_IL_0037;
						}
						goto IL_01ac;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_01ac:
					try
					{
						num2 = ((num != 0) ? 2 : 1);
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
							default:
								((BagPanel)(bagPanel)).ClearIconImage((string)(null));
								eTTask = ((ETTask)(((Image)(((BagPanelBase)(bagPanel)).u_ComIconImage)).SetImageSpriteByIconStr((string)(<iconName>5__2), (((byte)(0))) != 0, (((byte)(1))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_02bd;
							case 4:
								((BagPanel)(bagPanel)).ClearIconImage((string)(null));
								break;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02bd;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									if (!((BagPanel)(bagPanel)).IsValidItemSelection((expectedItemId), (string)(<iconName>5__2)))
									{
										num2 = 4;
										continue;
									}
									break;
								}
								IL_02bd:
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
						{
							Exception ex2 = ex;
							Log.LogError((string)("[BagPanel] 加载图标失败: " + ex2.Message));
							((BagPanel)(bagPanel)).ClearIconImage((string)(null));
							break;
						}
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					<iconName>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<iconName>5__2 = null;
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
		private struct <OnOpen>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BagPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BagPanel bagPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask<BagUIView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							bagPanel._isRecentTabClicked = (byte)(0) != 0;
							((HashSet<int>)(bagPanel._viewedRecentPosList)).Clear();
							bagPanel._currentItemConf = null;
							bagPanel._currentItemData = null;
							bagPanel._bagItemConfigs = ((BagPanel)(bagPanel)).LoadInitialBagItemsFromLocal();
							((VGameToggleGroup)(((BagPanelBase)(bagPanel)).u_ComPanel_BtnGroupVGameToggleGroup)).SetSelectedIndex((0));
							eTTask = ((ETTask<BagUIView>)(((BasePanel)(bagPanel)).OpenViewAsync<BagUIView>())).GetAwaiter();
							if (!((ETTask<BagUIView>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_015c;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask<BagUIView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015c;
						case 2:
							{
								BagUIView uiBagUIView = ((ETTask<BagUIView>)(eTTask)).GetResult();
								bagPanel._uiBagUIView = uiBagUIView;
								((BagPanel)(bagPanel)).ApplySortAndRefresh((((byte)(0))) != 0);
								flag = (byte)(1) != 0;
								break;
							}
							IL_015c:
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
		private struct <OnOpen>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BagPanel <>4__this;

			public int p1;

			private ButtonType <buttonType>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BagPanel bagPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask<BagUIView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<BagUIView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e0;
						default:
							bagPanel._isRecentTabClicked = (byte)(0) != 0;
							((HashSet<int>)(bagPanel._viewedRecentPosList)).Clear();
							bagPanel._currentItemConf = null;
							bagPanel._currentItemData = null;
							<buttonType>5__2 = ((BagPanel)(bagPanel)).GetButtonType((p1));
							eTTask = ((ETTask<BagUIView>)(((BasePanel)(bagPanel)).OpenViewAsync<BagUIView>())).GetAwaiter();
							if (!((ETTask<BagUIView>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00e0;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								BagUIView uiBagUIView = ((ETTask<BagUIView>)(eTTask)).GetResult();
								bagPanel._uiBagUIView = uiBagUIView;
								bagPanel._bagItemConfigs = ((BagPanel)(bagPanel)).LoadBagItemsByTypeFromLocal((BagPanel.ButtonType)((int)<buttonType>5__2));
								((VGameToggleGroup)(((BagPanelBase)(bagPanel)).u_ComPanel_BtnGroupVGameToggleGroup)).SetSelectedIndex((p1));
								((BagPanel)(bagPanel)).ApplySortAndRefresh((((byte)(0))) != 0);
								flag = (byte)(1) != 0;
								break;
							}
							IL_00e0:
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
		private struct <PlayItemSelectAnimation>d__68 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BagPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BagPanel bagPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIBase)(bagPanel)).PlayByCustomAnimEvent((string)("UI_BagPanel_change")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00ee;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ee;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ee:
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
		private struct <PlayTabSwitchAnimation>d__67 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BagPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BagPanel bagPanel = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						bagPanel._tabSwitchAnimPlaying = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					try
					{
						int num2 = ((num != 0) ? 1 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(((UIBase)(bagPanel)).PlayByCustomAnimEvent((string)("UI_BagPanel_change02")))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_008e;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_008e;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_008e:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								bagPanel._tabSwitchAnimPlaying = (byte)(0) != 0;
								break;
							default:
								if (num < 0)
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
		private struct <RequestNetworkAsync>d__24 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 3 : 4);
					ETTask<NetworkResult<ZoneItemListResp>> eTTask = default;
					NetworkResult<ZoneItemListResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							Log.LogError((string)("[BagPanel][Network] 请求背包物品列表失败"));
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneItemListResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneItemListResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 1 : 5);
							continue;
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneItemListResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019d;
						default:
						{
							ZoneItemListReq zoneItemListReq = new ZoneItemListReq();
							((ZoneItemListReq)(zoneItemListReq)).BagType = (1);
							ZoneItemListReq zoneItemListReq2 = zoneItemListReq;
							eTTask = ((ETTask<NetworkResult<ZoneItemListResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneItemListResp>(((uint)(51392515)), (IMsg)(zoneItemListReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneItemListResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_019d;
						}
						case 5:
							{
								((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).SyncItemList((RepeatedField<ItemMsg>)(((ZoneItemListResp)(((NetworkResult<ZoneItemListResp>*)((nint)(&networkResult)))->Data)).VirtualItemList), (RepeatedField<ItemMsg>)(((ZoneItemListResp)(((NetworkResult<ZoneItemListResp>*)((nint)(&networkResult)))->Data)).ItemList));
								break;
							}
							IL_019d:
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
		private struct <RestoreSelectedItemDelayed>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BagPanel <>4__this;

			public bool rebuilt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BagPanel bagPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f1;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00f1;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((BagPanel)(bagPanel)).RestoreSelectedItem(((rebuilt ? ((byte)1) : ((byte)0))) != 0);
								break;
							}
							IL_00f1:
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
		private struct <SelectFirstItemDelayed>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BagPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BagPanel bagPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((BagPanel)(bagPanel)).SelectFirstItem();
								break;
							}
							IL_0050:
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
		private struct <SendZoneItemClearRecentReq>d__73 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<int> posList;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask<NetworkResult<ZoneItemClearRecentResp>> eTTask = default;
					ZoneItemClearRecentReq zoneItemClearRecentReq = default;
					BackpackComponent backpackComponent2 = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
						{
							NetworkResult<ZoneItemClearRecentResp> networkResult = ((ETTask<NetworkResult<ZoneItemClearRecentResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneItemClearRecentResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 9 : 2);
							continue;
						}
						default:
							Log.Info((string)("[BagPanel] SendZoneItemClearRecentReq"));
							zoneItemClearRecentReq = new ZoneItemClearRecentReq();
							if (posList != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_01fd;
						case 4:
							((RepeatedField<int>)(((ZoneItemClearRecentReq)(zoneItemClearRecentReq)).PosList)).AddRange((IEnumerable<int>)(posList));
							goto IL_01fd;
						case 9:
							Log.Error((string)("[BagPanel] 清除最近获得物品失败"));
							break;
						case 8:
							num2 = 10;
							continue;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((BackpackComponent)(backpackComponent2)).ClearRecentState((ICollection<int>)(posList));
							goto case 8;
						case 2:
						{
							BackpackComponent backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
							if (backpackComponent == null)
							{
								backpackComponent2 = backpackComponent;
								num2 = 8;
							}
							else
							{
								backpackComponent2 = backpackComponent;
								num2 = 5;
							}
							continue;
						}
						case 0:
							eTTask = ((ETTask<NetworkResult<ZoneItemClearRecentResp>>)(((NetworkComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<NetworkComponent>())).SendAsync<ZoneItemClearRecentResp>(((uint)51392513), (IMsg)(zoneItemClearRecentReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneItemClearRecentResp>>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00a9;
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneItemClearRecentResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a9;
						case 10:
							{
								RedDotHelper.RefreshBagRecentRedPoint();
								break;
							}
							IL_00a9:
							num2 = 6;
							continue;
							IL_01fd:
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

		private const string TabSwitchAnim = "UI_BagPanel_change02";

		private const string ItemSelectAnim = "UI_BagPanel_change";

		private CItemConf _currentItemConf;

		private BagUIView _uiBagUIView;

		private ItemData _currentItemData;

		private List<CItemConf> _bagItemConfigs = new List<CItemConf>();

		private ButtonType _currentSelectedButton;

		private SortType _currentSortType;

		private SortOrder _currentSortOrder;

		private BackpackComponent _backpackComponent;

		private EventDispatcherComponent _eventDispatcher;

		private Panel_FilterData _panelFilterData = new Panel_FilterData();

		private bool _tabSwitchAnimPlaying;

		private bool _isRecentTabClicked;

		private readonly HashSet<int> _viewedRecentPosList = new HashSet<int>();

		private const int SfxItemSelect = 30040;

		private const int SfxCurrencyAdd = 30015;

		private const int SfxConfirm = 30008;

		private const int CannotUseTextID = 300799;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((BagPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_CommonItem_1.prefab");
		}

		protected override void Initialize()
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent2)).RegisterEvent((Action<Evt_BagItemSelected>)(new Action<Evt_BagItemSelected>(OnItemSelected)), (((byte)(0))) != 0);
					goto case 6;
				case 0:
				{
					EventDispatcherComponent eventDispatcher2 = _eventDispatcher;
					if (eventDispatcher2 == null)
					{
						eventDispatcherComponent = eventDispatcher2;
						num = 2;
					}
					else
					{
						eventDispatcherComponent = eventDispatcher2;
						num = 5;
					}
					break;
				}
				default:
				{
					_eventDispatcher = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					EventDispatcherComponent eventDispatcher = _eventDispatcher;
					if (eventDispatcher == null)
					{
						eventDispatcherComponent2 = eventDispatcher;
						num = 6;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcher;
						num = 1;
					}
					break;
				}
				case 5:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_BackpackDataUpdated>)(new Action<Evt_BackpackDataUpdated>(OnBackpackDataUpdated)), (((byte)(0))) != 0);
					goto case 2;
				case 2:
					num = 4;
					break;
				case 6:
					num = 0;
					break;
				case 4:
				{
					_backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
					_currentSelectedButton = (ButtonType)(0);
					((BagPanel)(this)).UpdateBagCapacityVisibility((BagPanel.ButtonType)(0));
					((VGameToggleGroup)(((BagPanelBase)(this)).u_ComPanel_BtnGroupVGameToggleGroup)).OnSelectionChanged((Action<int>)(new Action<int>(OnToggleButtonClick)));
					List<FilterOptions> defaultValue = new List<FilterOptions>
					{
						new FilterOptions
						{
							id = 0,
							name = "默认",
							isSelect = new BindableProperty<bool>((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
						},
						new FilterOptions
						{
							id = ExprUtility.Xor((-2097817526), (-2097817525)),
							name = "稀有度"
						}
					};
					_panelFilterData.FilterOptionsBP = (BindableProperty<List<FilterOptions>>)(new BindableProperty<List<FilterOptions>>(defaultValue));
					_panelFilterData.MaxSelectCount = 1;
					_panelFilterData.MinSelectCount = 1;
					_panelFilterData.NeedClearBtn = (byte)(0) != 0;
					((Panel_Filter)(((BagPanelBase)(this)).u_UIPanel_Filter)).Init((Panel_FilterData)(_panelFilterData));
					((BindableProperty<List<FilterOptions>>)(_panelFilterData.SelectOptionsBP)).Register((Action<List<FilterOptions>>)(new Action<List<FilterOptions>>(OnFilterOptionsChange)));
					((BindableProperty<int>)(_panelFilterData.SortBy)).Register((Action<int>)(new Action<int>(OnSortByChange)));
					((Btn_Big)(((BagPanelBase)(this)).u_UIUse_Btn)).AddClickListener((UnityAction)(new UnityAction(OnEventUse_BtnAction)));
					return;
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<RequestNetworkAsync>d__24))]
		public unsafe override ETTask RequestNetworkAsync()
		{
			<RequestNetworkAsync>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Panel_Filter)(((BagPanelBase)(this)).u_UIPanel_Filter)).InitSort();
					return;
				}
				if (((BagPanelBase)(this)).u_UIPanel_Filter != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(12));
		}

		protected override void OnOpenTweenEnd()
		{
			_bagItemConfigs = ((BagPanel)(this)).LoadBagItemsByTypeFromLocal((BagPanel.ButtonType)((int)_currentSelectedButton));
			((BagPanel)(this)).ApplySortAndRefresh((((byte)(1))) != 0);
			((BasePanel)(this)).OnOpenTweenEnd();
		}

		protected override void OnClose()
		{
			int num = 2;
			int num3 = default;
			List<int> list = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					num2 = num3;
					if (((HashSet<int>)(_viewedRecentPosList)).Count > 0)
					{
						num3 = num2;
						num = 3;
						break;
					}
					goto IL_00e7;
				case 5:
				{
					int num4 = num3;
					((HashSet<int>)(_viewedRecentPosList)).Clear();
					if (num4 != 0 || list != null)
					{
						num = 4;
						break;
					}
					goto IL_00bf;
				}
				case 4:
					((ETTask)(((BagPanel)(this)).SendZoneItemClearRecentReq((List<int>)(list)))).Coroutine();
					goto IL_00bf;
				case 3:
					num2 = num3;
					list = new List<int>(_viewedRecentPosList);
					goto IL_00e7;
				default:
					num2 = (_isRecentTabClicked ? 1 : 0);
					_isRecentTabClicked = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					list = null;
					if (num2 == 0)
					{
						num3 = num2;
						num = 0;
						break;
					}
					goto IL_00e7;
				case 1:
					{
						((BaseWindow)(this)).OnClose();
						return;
					}
					IL_00e7:
					num3 = num2;
					num = 5;
					break;
					IL_00bf:
					num = 1;
					break;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					EventDispatcherComponent eventDispatcher2 = _eventDispatcher;
					if (eventDispatcher2 == null)
					{
						eventDispatcherComponent2 = eventDispatcher2;
						num = 3;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcher2;
						num = 0;
					}
					break;
				}
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_BagItemSelected>)(new Action<Evt_BagItemSelected>(OnItemSelected)));
					goto case 3;
				case 3:
					num = 2;
					break;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_BackpackDataUpdated>)(new Action<Evt_BackpackDataUpdated>(OnBackpackDataUpdated)));
					goto case 5;
				case 2:
				{
					EventDispatcherComponent eventDispatcher = _eventDispatcher;
					if (eventDispatcher == null)
					{
						eventDispatcherComponent = eventDispatcher;
						num = 5;
					}
					else
					{
						eventDispatcherComponent = eventDispatcher;
						num = 4;
					}
					break;
				}
				case 5:
					num = 6;
					break;
				case 6:
					((Btn_Big)(((BagPanelBase)(this)).u_UIUse_Btn)).RemoveClickListener((UnityAction)(new UnityAction(OnEventUse_BtnAction)));
					return;
				}
			}
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(12));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__31))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__32))]
		public unsafe ETTask<bool> OnOpen(int p1)
		{
			<OnOpen>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnToggleButtonClick(int index)
		{
			ButtonType buttonType = default;
						goto __obf_state_1051_default;
			__obf_state_1051_0:
				if (_currentSelectedButton == buttonType)
				{
					return;
				}
				goto __obf_state_1051_3;
			__obf_state_1051_default:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30043), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				buttonType = (ButtonType)index;
				if (buttonType == (ButtonType)(1))
				{
					goto __obf_state_1051_1;
				}
				goto IL_00b0;
			__obf_state_1051_1:
				_isRecentTabClicked = (byte)(1) != 0;
				RedDotHelper.SetCount((ERedDot)(16), (0));
				goto IL_00b0;
			__obf_state_1051_3:
				{
					_bagItemConfigs = ((BagPanel)(this)).LoadBagItemsByTypeFromLocal((BagPanel.ButtonType)((int)buttonType));
					((BagPanel)(this)).UpdateButtonSelectedState((BagPanel.ButtonType)((int)buttonType));
					((BagPanel)(this)).ApplySortAndRefresh((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((BagPanel)(this)).SelectFirstItem();
					((ETTask)(((BagPanel)(this)).PlayTabSwitchAnimation())).Coroutine();
					return;
				}
			IL_00b0:
				goto __obf_state_1051_0;


		}

		private void OnBackpackDataUpdated(Evt_BackpackDataUpdated evt)
		{
						goto __obf_state_1052_default;
			__obf_state_1052_2:
				if (_backpackComponent != null)
				{
					goto __obf_state_1052_0;
				}
				goto IL_002e;
			__obf_state_1052_default:
				if (!((UIBase)(this)).ActiveSelf)
				{
					return;
				}
				goto __obf_state_1052_4;
			__obf_state_1052_3:
				_bagItemConfigs = ((BagPanel)(this)).LoadBagItemsByTypeFromLocal((BagPanel.ButtonType)((int)_currentSelectedButton));
				if (_currentItemData != null)
				{
					goto __obf_state_1052_2;
				}
				goto IL_002e;
			__obf_state_1052_4:
				if (_uiBagUIView != null)
				{
					goto __obf_state_1052_3;
				}
				return;
			__obf_state_1052_0:
				_currentItemData = ((BackpackComponent)(_backpackComponent)).GetBagItemByPos((((ItemData)(_currentItemData)).Pos));
				goto IL_002e;
			__obf_state_1052_5:
				{
					((BagPanel)(this)).ApplySortAndRefresh((((byte)(1))) != 0);
					return;
				}
			IL_002e:
				goto __obf_state_1052_5;


		}

		private void OnItemSelected(Evt_BagItemSelected selected)
		{
			int num = 2;
			BagUIView bagUIView = default;
			Btn_Big btn_Big = default;
			object obj = default;
			Btn_Big btn_Big3 = default;
			CItemFuncConf cItemFuncConf = default;
			while (true)
			{
				Btn_Big btn_Big4;
				string text;
				switch (num)
				{
				case 1:
					((BagUIView)(bagUIView)).MarkItemSelected((selected.ItemId));
					goto case 7;
				case 15:
				{
					_currentItemConf = selected.ItemConf;
					BagUIView uiBagUIView = _uiBagUIView;
					if (uiBagUIView == null)
					{
						bagUIView = uiBagUIView;
						num = 7;
					}
					else
					{
						bagUIView = uiBagUIView;
						num = 1;
					}
					break;
				}
				case 6:
					if (!_tabSwitchAnimPlaying)
					{
						num = 11;
						break;
					}
					goto IL_02ad;
				case 3:
					((Btn_Big)(btn_Big)).SetBtnName((string)(obj));
					((UIBase)(((BagPanelBase)(this)).u_UIUse_Btn)).SetActive((((byte)(1))) != 0);
					goto IL_018d;
				default:
					if (selected.ItemConf == null)
					{
						return;
					}
					num = 15;
					break;
				case 10:
					((BagPanel)(this)).UpdateItemDetailUI((selected));
					((ETTask)(((BagPanel)(this)).LoadItemIconWithValidation((CItemConf)(selected.ItemConf), (selected.ItemId)))).Coroutine();
					if (selected.FromClick)
					{
						num = 6;
						break;
					}
					goto IL_02ad;
				case 16:
					btn_Big4 = btn_Big3;
					text = "前往使用";
					goto IL_02f3;
				case 9:
					((UIBase)(((BagPanelBase)(this)).u_UIUse_Btn)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_018d;
				case 13:
					((HashSet<int>)(_viewedRecentPosList)).Add((selected.Pos));
					goto IL_0198;
				case 7:
					num = 14;
					break;
				case 4:
					btn_Big4 = btn_Big3;
					text = "使用";
					goto IL_02f3;
				case 11:
					((ETTask)(((BagPanel)(this)).PlayItemSelectAnimation())).Coroutine();
					goto IL_02ad;
				case 8:
					if (BitwiseOpHelper.IsBitSet((((ItemData)(_currentItemData)).State), (1)))
					{
						num = 13;
						break;
					}
					goto IL_0198;
				case 0:
					_currentItemData = ((BackpackComponent)(_backpackComponent)).GetBagItemByPos((selected.Pos));
					if (_currentItemData != null)
					{
						num = 8;
						break;
					}
					goto IL_0198;
				case 12:
				{
					Btn_Big btn_Big2 = ((BagPanelBase)(this)).u_UIUse_Btn;
					if (((CItemFuncConf)(cItemFuncConf)).FuncType != (EFuncType)3)
					{
						btn_Big3 = btn_Big2;
						num = 4;
					}
					else
					{
						btn_Big3 = btn_Big2;
						num = 16;
					}
					break;
				}
				case 14:
					cItemFuncConf = ((TbItemFuncConf)(((Tables)(CfgManager.tables)).TbItemFuncConf)).GetOrDefault((((CItemConf)(_currentItemConf)).FuncId));
					num = ((cItemFuncConf == null) ? 9 : 12);
					break;
				case 5:
					{
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30040), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
						return;
					}
					IL_018d:
					num = 0;
					break;
					IL_02ad:
					num = 5;
					break;
					IL_0198:
					num = 10;
					break;
					IL_02f3:
					obj = text;
					btn_Big = btn_Big4;
					num = 3;
					break;
				}
			}
		}

		private void OnFilterOptionsChange(List<FilterOptions> filterOptions)
		{
			if (filterOptions == null)
			{
				return;
			}
			int num = 1;
			FilterOptions current = default;
			while (true)
			{
				FilterOptions filterOptions2;
				switch (num)
				{
				default:
					if (filterOptions.Count == 0)
					{
						return;
					}
					break;
				case 0:
					{
						filterOptions2 = null;
						List<FilterOptions>.Enumerator enumerator = filterOptions.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0065:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 4:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0049;
										}
										num = 3;
										continue;
									case 1:
										if (current.isSelect != null)
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										filterOptions2 = current;
										goto end_IL_0049;
									case 0:
										if (((BindableProperty<bool>)(current.isSelect)).Value)
										{
											num = 2;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_0065;
									continue;
									end_IL_0049:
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
						if (filterOptions2 == null)
						{
							num = 1;
							goto IL_0101;
						}
						goto IL_0119;
					}
					IL_0101:
					while (true)
					{
						switch (num)
						{
						case 3:
							_currentSortOrder = (SortOrder)(0);
							goto IL_011f;
						case 2:
							_currentSortType = (SortType)filterOptions2.id;
							if (_currentSortType == SortType.Default)
							{
								num = 3;
								continue;
							}
							goto IL_011f;
						case 0:
							{
								((BagPanel)(this)).ApplySortAndRefresh((((byte)(0))) != 0);
								return;
							}
							IL_011f:
							num = 0;
							continue;
						}
						break;
					}
					filterOptions2 = filterOptions[0];
					goto IL_0119;
					IL_0119:
					if (filterOptions2 == null)
					{
						return;
					}
					num = 2;
					goto IL_0101;
				}
				num = 0;
			}
		}

		private void OnSortByChange(int sortBy)
		{
			int num = 2;
			BagPanel bagPanel3 = default;
			BagPanel bagPanel = default;
			int currentSortOrder = default;
			while (true)
			{
				BagPanel bagPanel2;
				int num2;
				switch (num)
				{
				case 1:
					bagPanel2 = bagPanel3;
					num2 = 1;
					goto IL_005a;
				case 3:
					bagPanel2 = bagPanel3;
					num2 = 0;
					goto IL_005a;
				case 0:
					{
						bagPanel._currentSortOrder = (SortOrder)currentSortOrder;
						((BagPanel)(this)).ApplySortAndRefresh((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_005a:
					currentSortOrder = num2;
					bagPanel = bagPanel2;
					num = 0;
					continue;
				}
				if (sortBy != 0)
				{
					bagPanel3 = this;
					num = 3;
				}
				else
				{
					bagPanel3 = this;
					num = 1;
				}
			}
		}

		public static bool ShouldAddToBag(CItemConf itemConf)
		{
			int num = ((itemConf == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
				{
					EItemType eItemType = ((CItemConf)(itemConf)).Type;
					switch (eItemType - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					case EItemType.NONE:
					case EItemType.COLLECTION_SHOW:
					case EItemType.COLLECTION_NOSHOW:
						num = 3;
						break;
					default:
						num = 2;
						break;
					}
					break;
				}
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				}
			}
		}

		private ButtonType GetButtonType(int p1)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (Enum.IsDefined(typeof(ButtonType), p1))
					{
						return (ButtonType)p1;
					}
					break;
				case 0:
					return (ButtonType)(0);
				}
				num = 0;
			}
		}

		private List<CItemConf> LoadBagItemsByTypeFromLocal(ButtonType buttonType)
		{
			return (buttonType switch
			{
				ButtonType.All => 3, 
				ButtonType.Package => 1, 
				ButtonType.Recent => 0, 
				ButtonType.Consumable => 4, 
				_ => 2, 
			}) switch
			{
				2 => ((BagPanel)(this)).LoadInitialBagItemsFromLocal(), 
				4 => ((BagPanel)(this)).LoadConsumableBagItemsFromLocal(), 
				0 => ((BagPanel)(this)).LoadRecentBagItemsFromLocal(), 
				1 => ((BagPanel)(this)).LoadPackageBagItemsFromLocal(), 
				_ => ((BagPanel)(this)).LoadInitialBagItemsFromLocal(), 
			};
		}

		private List<CItemConf> LoadInitialBagItemsFromLocal()
		{
			switch (0)
			{
			default:
			{
				List<CItemConf> list = new List<CItemConf>();
				List<int>.Enumerator enumerator = ((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetBagItemIDs().GetEnumerator();
				try
				{
					CItemConf cItemConf = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (BagPanel.ShouldAddToBag((CItemConf)(cItemConf)))
								{
									num = 3;
									continue;
								}
								break;
							default:
							{
								int current = enumerator.Current;
								cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((current));
								if (cItemConf != null)
								{
									num = 1;
									continue;
								}
								break;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return list;
							case 3:
								list.Add(cItemConf);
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

		private List<CItemConf> LoadRecentBagItemsFromLocal()
		{
			int num = 2;
			List<CItemConf> list3 = default;
			BackpackComponent backpackComponent = default;
			CItemConf cItemConf = default;
			ItemData current = default;
			(ItemData, CItemConf) value = default;
			List<(ItemData, CItemConf)> list2 = default;
			Comparison<(ItemData, CItemConf)> comparison = default;
			while (true)
			{
				switch (num)
				{
				default:
					list3 = new List<CItemConf>();
					backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
					if (backpackComponent != null)
					{
						num = 0;
						break;
					}
					goto IL_0025;
				case 0:
					if (((BackpackComponent)(backpackComponent)).GetBagItems() != null)
					{
						num = 1;
						break;
					}
					goto IL_0025;
				case 1:
					{
						Dictionary<int, (ItemData, CItemConf)> dictionary = new Dictionary<int, (ItemData, CItemConf)>();
						List<ItemData>.Enumerator enumerator = ((BackpackComponent)(backpackComponent)).GetBagItems().GetEnumerator();
						try
						{
							while (true)
							{
								IL_0109:
								num = 8;
								while (true)
								{
									switch (num)
									{
									case 5:
										if (BagPanel.ShouldAddToBag((CItemConf)(cItemConf)))
										{
											num = 2;
											continue;
										}
										break;
									case 8:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0084;
										}
										num = 6;
										continue;
									case 4:
										if (((ItemData)(current)).Pos < ((ItemData)(value.Item1)).Pos)
										{
											num = 0;
											continue;
										}
										break;
									case 3:
										dictionary[((ItemData)(current)).ItemID] = (current, cItemConf);
										break;
									case 0:
										dictionary[((ItemData)(current)).ItemID] = (current, cItemConf);
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										if (((ItemData)(current)).ItemID > 0)
										{
											num = 9;
											continue;
										}
										break;
									case 9:
										if (((ItemData)(current)).Count > 0)
										{
											num = 7;
											continue;
										}
										break;
									case 2:
										num = (dictionary.TryGetValue(((ItemData)(current)).ItemID, out value) ? 4 : 3);
										continue;
									case 7:
										if (BitwiseOpHelper.IsBitSet((((ItemData)(current)).State), (ExprUtility.Xor((-2097817526), (-2097817525)))))
										{
											num = 10;
											continue;
										}
										break;
									case 10:
										cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((((ItemData)(current)).ItemID));
										if (cItemConf != null)
										{
											num = 5;
											continue;
										}
										break;
									}
									goto IL_0109;
									continue;
									end_IL_0084:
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
							List<(ItemData, CItemConf)> list = new List<(ItemData, CItemConf)>();
							Dictionary<int, (ItemData, CItemConf)>.ValueCollection.Enumerator enumerator2 = dictionary.Values.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0321:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (enumerator2.MoveNext())
											{
												num = 1;
												continue;
											}
											goto end_IL_02fd;
										}
										(ItemData, CItemConf) current2 = enumerator2.Current;
										list.Add(current2);
										goto IL_0321;
										continue;
										end_IL_02fd:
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
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							num = 1;
							while (true)
							{
								List<(ItemData, CItemConf)> list4;
								Comparison<(ItemData itemData, CItemConf itemConf)> comparison2;
								switch (num)
								{
								case 2:
									list4 = list2;
									comparison2 = (<>c.<>9__42_0 = ((ItemData itemData, CItemConf itemConf) a, (ItemData itemData, CItemConf itemConf) b) => ((ItemData)(a.itemData)).Pos.CompareTo(((ItemData)(b.itemData)).Pos));
									goto IL_03c7;
								default:
									list4 = list;
									comparison2 = <>c.<>9__42_0;
									if (comparison2 == null)
									{
										comparison = comparison2;
										list2 = list4;
										num = 2;
										break;
									}
									goto IL_03c7;
								case 0:
									{
										list2.Sort(comparison);
										List<(ItemData, CItemConf)>.Enumerator enumerator3 = list.GetEnumerator();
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
														if (enumerator3.MoveNext())
														{
															num = 1;
															continue;
														}
														return list3;
													}
													break;
												}
												CItemConf item = enumerator3.Current.Item2;
												list3.Add(item);
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
									}
									IL_03c7:
									comparison = comparison2;
									list2 = list4;
									num = 0;
									break;
								}
							}
						}
						}
					}
					IL_0025:
					return list3;
				}
			}
		}

		private List<CItemConf> LoadConsumableBagItemsFromLocal()
		{
			switch (0)
			{
			default:
			{
				List<CItemConf> list = new List<CItemConf>();
				List<ItemData>.Enumerator enumerator = ((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetBagItemsGroupedByItemID().GetEnumerator();
				try
				{
					CItemConf cItemConf = default;
					while (true)
					{
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 3:
								list.Add(cItemConf);
								break;
							case 0:
								if (ItemHelper.IsConsumableTabShowType((EItemShowType)((int)((CItemConf)(cItemConf)).ShowType)))
								{
									num = 1;
									continue;
								}
								break;
							case 4:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return list;
							case 1:
								if (BagPanel.ShouldAddToBag((CItemConf)(cItemConf)))
								{
									num = 3;
									continue;
								}
								break;
							default:
							{
								ItemData current = enumerator.Current;
								cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((((ItemData)(current)).ItemID));
								if (cItemConf != null)
								{
									num = 0;
									continue;
								}
								break;
							}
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

		private List<CItemConf> LoadPackageBagItemsFromLocal()
		{
			switch (0)
			{
			default:
			{
				List<CItemConf> list = new List<CItemConf>();
				List<ItemData>.Enumerator enumerator = ((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetBagItemsGroupedByItemID().GetEnumerator();
				try
				{
					CItemConf cItemConf = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								ItemData current = enumerator.Current;
								cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((((ItemData)(current)).ItemID));
								if (cItemConf != null)
								{
									num = 4;
									continue;
								}
								break;
							}
							case 1:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return list;
							case 4:
								if (((CItemConf)(cItemConf)).ShowType == (EItemShowType)2)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								if (BagPanel.ShouldAddToBag((CItemConf)(cItemConf)))
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								list.Add(cItemConf);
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

		private void ApplySortAndRefresh(bool keepSelection = false)
		{
			bool flag = default;
			BagUIView bagUIView = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					_bagItemConfigs = new List<CItemConf>();
					goto IL_0042;
				default:
					if (_bagItemConfigs == null)
					{
						num = 5;
						break;
					}
					goto IL_0042;
				case 2:
					num = 7;
					break;
				case 4:
					((BagPanel)(this)).SortByQuality();
					goto IL_004a;
				case 9:
					flag = ((BagPanel)(this)).RefreshUI();
					num = ((!keepSelection) ? 6 : 8);
					break;
				case 11:
				{
					BagUIView uiBagUIView = _uiBagUIView;
					if (uiBagUIView == null)
					{
						bagUIView = uiBagUIView;
						num = 2;
					}
					else
					{
						bagUIView = uiBagUIView;
						num = 1;
					}
					break;
				}
				case 10:
					if (_bagItemConfigs.Count == 0)
					{
						num = 12;
						break;
					}
					if (!keepSelection)
					{
						num = 11;
						break;
					}
					goto case 2;
				case 0:
					((BagPanel)(this)).SortByDefault();
					goto IL_004a;
				case 12:
					((BagPanel)(this)).RefreshUI();
					return;
				case 8:
					((ETTask)(((BagPanel)(this)).RestoreSelectedItemDelayed(((flag ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					return;
				case 1:
					((BagUIView)(bagUIView)).ClearAllItemSelection();
					goto case 2;
				case 7:
					num = ((_currentSortType != (SortType)(1)) ? 0 : 4);
					break;
				case 6:
					{
						((ETTask)(((BagPanel)(this)).SelectFirstItemDelayed())).Coroutine();
						return;
					}
					IL_0042:
					num = 10;
					break;
					IL_004a:
					num = 9;
					break;
				}
			}
		}

		private void SortByDefault()
		{
			_bagItemConfigs.Sort((CItemConf a, CItemConf b) =>
			{
				int num = ((a != null && b != null) ? 1 : 2);
				int num3 = default;
				int num2 = default;
								goto __obf_state_1053_3;
				__obf_state_1053_default:
					return 0;
				__obf_state_1053_1:
					{
						int num4 = BagPanel.GetDefaultCategoryOrder((CItemConf)(a));
						int value = BagPanel.GetDefaultCategoryOrder((CItemConf)(b));
						num3 = num4.CompareTo(value);
						if (_currentSortOrder == (SortOrder)(1))
						{
							goto __obf_state_1053_0;
						}
						goto IL_00e9;
					}
				__obf_state_1053_0:
					num3 = -num3;
					goto IL_00e9;
				__obf_state_1053_3:
					num2 = ((CItemConf)(a)).Id.CompareTo(((CItemConf)(b)).Id);
					if (_currentSortOrder != (SortOrder)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return num2;
					}
					goto __obf_state_1053_4;
				__obf_state_1053_4:
					{
						return -num2;
					}
				IL_00e9:
					if (num3 != 0)
					{
						return num3;
					}
					goto __obf_state_1053_3;


			});
		}

		private static int GetDefaultCategoryOrder(CItemConf itemConf)
		{
			int num = ((itemConf != null) ? 4 : 3);
			CItemFuncConf cItemFuncConf = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((CItemConf)(itemConf)).FuncId > 0)
					{
						num = 7;
						break;
					}
					goto IL_011b;
				case 2:
					return 1;
				case 6:
				{
					EItemShowType eItemShowType = ((CItemConf)(itemConf)).ShowType;
					switch (eItemShowType - (1))
					{
					case EItemShowType.SKIN:
					case EItemShowType.VTYPE:
					case EItemShowType.PROTOCOLCARD:
						return 3;
					case EItemShowType.MISC:
						num = 2;
						break;
					default:
						num = 1;
						break;
					case EItemShowType.CONSUMABLE:
						return 2;
					}
					break;
				}
				case 7:
					cItemFuncConf = ((TbItemFuncConf)(((Tables)(CfgManager.tables)).TbItemFuncConf)).GetOrDefault((((CItemConf)(itemConf)).FuncId));
					if (cItemFuncConf != null)
					{
						num = 5;
						break;
					}
					goto IL_011b;
				default:
					return 2147483647;
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 5:
					if (((CItemFuncConf)(cItemFuncConf)).FuncType == (EFuncType)(1))
					{
						num = 0;
						break;
					}
					goto IL_011b;
				case 1:
					{
						return 4;
					}
					IL_011b:
					num = 6;
					break;
				}
			}
		}

		private void SortByQuality()
		{
						goto __obf_state_1054_default;
			__obf_state_1054_2:
				if (_bagItemConfigs.Count == 0)
				{
					return;
				}
				goto __obf_state_1054_1;
			__obf_state_1054_default:
				if (_bagItemConfigs == null)
				{
					return;
				}
				goto __obf_state_1054_2;
			__obf_state_1054_1:
				_bagItemConfigs.Sort(CompareQualityThenId);
				return;


		}

		private int CompareQualityThenId(CItemConf a, CItemConf b)
		{
			int num = ((a != null && b != null) ? 4 : 1);
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					int num4 = BagPanel.GetQualityOrder((CItemConf)(a));
					int value = BagPanel.GetQualityOrder((CItemConf)(b));
					num2 = num4.CompareTo(value);
					if (_currentSortOrder == (SortOrder)(1))
					{
						num = 3;
						continue;
					}
					goto IL_00e2;
				}
				case 2:
					num3 = ((CItemConf)(a)).Id.CompareTo(((CItemConf)(b)).Id);
					if (_currentSortOrder == (SortOrder)(1))
					{
						num = 0;
						continue;
					}
					break;
				default:
					return ExprUtility.Multiply((-1691519837), (0));
				case 0:
					num3 = ExprUtility.Negate((num3));
					break;
				case 3:
					{
						num2 = ExprUtility.Negate((num2));
						goto IL_00e2;
					}
					IL_00e2:
					if (num2 != 0)
					{
						return num2;
					}
					num = 2;
					continue;
				}
				break;
			}
			return num3;
		}

		private static int GetQualityOrder(CItemConf conf)
		{
			int num = ((conf != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 6:
					return 5;
				case 1:
					return 1;
				case 4:
					return ExprUtility.Add((2018297415), (-2018297411));
				default:
					return 2147483647;
				case 2:
					return 2;
				case 5:
					return 3;
				case 3:
				{
					EItemQualityType eItemQualityType = ((CItemConf)(conf)).Quality;
					switch (ExprUtility.Subtract(((int)eItemQualityType), (1)))
					{
					case 2:
						num = 5;
						break;
					case 3:
						num = 4;
						break;
					default:
						return 999;
					case 4:
						num = 6;
						break;
					case 1:
						num = 2;
						break;
					case 0:
						num = 1;
						break;
					}
					break;
				}
				}
			}
		}

		private bool RefreshUI()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					_bagItemConfigs = new List<CItemConf>();
					goto IL_004b;
				default:
					num = ((_uiBagUIView != null) ? 3 : 1);
					break;
				case 3:
					if (_bagItemConfigs == null)
					{
						num = 2;
						break;
					}
					goto IL_004b;
				case 0:
					{
						bool result = ((BagUIView)(_uiBagUIView)).SetBagData((List<CItemConf>)(_bagItemConfigs));
						((BagPanel)(this)).UpdateItemCount();
						return result;
					}
					IL_004b:
					num = 0;
					break;
				}
			}
		}

		private void UpdateItemCount()
		{
			int num = 4;
			TextMeshProUGUI textMeshProUGUI4 = default;
			List<CItemConf> list = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			object obj3 = default;
			object obj2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI6;
				object obj4;
				TextMeshProUGUI textMeshProUGUI3;
				object obj;
				switch (num)
				{
				case 1:
					textMeshProUGUI6 = textMeshProUGUI4;
					obj4 = "0";
					goto IL_0167;
				case 8:
				{
					TextMeshProUGUI textMeshProUGUI = ((BagPanelBase)(this)).u_ComBagnum;
					List<CItemConf> bagItemConfigs = _bagItemConfigs;
					if (bagItemConfigs == null)
					{
						list = bagItemConfigs;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 7;
					}
					else
					{
						list = bagItemConfigs;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 3;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(((BagPanelBase)(this)).u_ComBagnum) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0117;
				case 5:
					textMeshProUGUI6 = textMeshProUGUI5;
					obj4 = obj3;
					if (obj4 == null)
					{
						obj2 = obj4;
						textMeshProUGUI4 = textMeshProUGUI6;
						num = 1;
						break;
					}
					goto IL_0167;
				case 7:
					textMeshProUGUI3 = textMeshProUGUI2;
					obj = null;
					goto IL_0149;
				case 0:
					((TMP_Text)(textMeshProUGUI4)).text = (string)(obj2);
					goto IL_0117;
				case 3:
					textMeshProUGUI3 = textMeshProUGUI2;
					obj = list.Count.ToString();
					goto IL_0149;
				case 2:
					((GameObject)(((UnityEngine.Component)(((BagPanelBase)(this)).u_ComItemEmptyRectTransform)).gameObject)).SetActive((((_bagItemConfigs.Count == 0) ? ((byte)1) : ((byte)0))) != 0);
					if (_bagItemConfigs.Count == 0)
					{
						num = 6;
						break;
					}
					return;
				case 6:
					{
						((BagPanel)(this)).SelectFirstItem();
						return;
					}
					IL_0149:
					obj3 = obj;
					textMeshProUGUI5 = textMeshProUGUI3;
					num = 5;
					break;
					IL_0167:
					obj2 = obj4;
					textMeshProUGUI4 = textMeshProUGUI6;
					num = 0;
					break;
					IL_0117:
					num = 2;
					break;
				}
			}
		}

		private void SelectFirstItem()
		{
			int num = 8;
			CItemConf cItemConf = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((GameObject)(((UnityEngine.Component)(((BagPanelBase)(this)).u_ComDetails_itemRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_00db;
				default:
					if (_bagItemConfigs != null)
					{
						num = 7;
						break;
					}
					goto IL_0172;
				case 11:
					((GameObject)(((UnityEngine.Component)(((BagPanelBase)(this)).u_ComDetails_itemRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_019f;
				case 3:
					((BagPanel)(this)).ClearDetailsItem();
					if ((UnityEngine.Object)(((BagPanelBase)(this)).u_ComDetails_itemRectTransform) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00db;
				case 10:
					((BagUIView)(_uiBagUIView)).ClearAllItemSelection();
					return;
				case 9:
					((BagPanel)(this)).ClearDetailsItem();
					if (_uiBagUIView == null)
					{
						return;
					}
					num = 6;
					break;
				case 1:
					if ((UnityEngine.Object)(((BagPanelBase)(this)).u_ComDetails_itemRectTransform) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_019f;
				case 0:
					((BagPanel)(this)).FireItemSelectedEvent((CItemConf)(cItemConf));
					if (_uiBagUIView != null)
					{
						num = 2;
						break;
					}
					return;
				case 5:
					if (_uiBagUIView == null)
					{
						return;
					}
					num = 10;
					break;
				case 12:
					cItemConf = _bagItemConfigs[ExprUtility.Multiply((-1691519837), (0))];
					num = ((cItemConf != null) ? 1 : 3);
					break;
				case 7:
					if (_bagItemConfigs.Count != 0)
					{
						num = 12;
						break;
					}
					goto IL_0172;
				case 6:
					((BagUIView)(_uiBagUIView)).ClearAllItemSelection();
					return;
				case 2:
					{
						((BagUIView)(_uiBagUIView)).SetItemSelected((((CItemConf)(cItemConf)).Id), (((byte)(1))) != 0);
						return;
					}
					IL_019f:
					num = 0;
					break;
					IL_00db:
					num = 5;
					break;
					IL_0172:
					num = 9;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<SelectFirstItemDelayed>d__54))]
		private unsafe ETTask SelectFirstItemDelayed()
		{
			<SelectFirstItemDelayed>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RestoreSelectedItemDelayed>d__55))]
		private unsafe ETTask RestoreSelectedItemDelayed(bool rebuilt)
		{
			<RestoreSelectedItemDelayed>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.rebuilt = rebuilt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RestoreSelectedItem(bool rebuilt)
		{
			int num = 3;
			BagUIView bagUIView2 = default;
			BagUIView bagUIView = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((BackpackComponent)(_backpackComponent)).GetBagItemCountByItemID((((CItemConf)(_currentItemConf)).Id)) <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_0102;
					}
					if (rebuilt)
					{
						num = 9;
						break;
					}
					goto case 6;
				case 9:
				{
					BagUIView uiBagUIView2 = _uiBagUIView;
					if (uiBagUIView2 == null)
					{
						bagUIView2 = uiBagUIView2;
						num = 6;
					}
					else
					{
						bagUIView2 = uiBagUIView2;
						num = 1;
					}
					break;
				}
				case 10:
					num = 8;
					break;
				case 1:
					((BagUIView)(bagUIView2)).ScrollToItemId((((CItemConf)(_currentItemConf)).Id));
					goto case 6;
				case 0:
					if (_bagItemConfigs.Exists((CItemConf conf) => ((conf != null) ? 0 : 1) switch
					{
						1 => (byte)(0) != 0, 
						_ => ((CItemConf)(conf)).Id == ((CItemConf)(_currentItemConf)).Id, 
					}))
					{
						num = 4;
						break;
					}
					goto IL_0102;
				default:
					if (_currentItemConf != null)
					{
						num = 0;
						break;
					}
					goto IL_0102;
				case 5:
					((BagUIView)(bagUIView)).SetItemSelected((((CItemConf)(_currentItemConf)).Id), (((byte)(1))) != 0);
					goto case 10;
				case 2:
				{
					BagUIView uiBagUIView = _uiBagUIView;
					if (uiBagUIView == null)
					{
						bagUIView = uiBagUIView;
						num = 10;
					}
					else
					{
						bagUIView = uiBagUIView;
						num = 5;
					}
					break;
				}
				case 6:
					num = 2;
					break;
				case 7:
					((BagPanel)(this)).SelectFirstItem();
					return;
				case 8:
					{
						((BagPanel)(this)).FireItemSelectedEvent((CItemConf)(_currentItemConf));
						return;
					}
					IL_0102:
					num = 7;
					break;
				}
			}
		}

		private void ClearDetailsItem()
		{
			((TMP_Text)(((BagPanelBase)(this)).u_ComMingzi)).text = (string)(string.Empty);
			((TMP_Text)(((BagPanelBase)(this)).u_ComItemdesc)).text = (string)(string.Empty);
			((TMP_Text)(((BagPanelBase)(this)).u_ComNum)).text = (string)(string.Empty);
			((GameObject)(((UnityEngine.Component)(((BagPanelBase)(this)).u_ComDetails_itemRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((BagPanel)(this)).UpdateUseButtonVisibility((CItemConf)(null));
			((BagPanel)(this)).ClearIconImage((string)(null));
			_currentItemConf = null;
			_currentItemData = null;
		}

		private void UpdateItemDetailUI(Evt_BagItemSelected selected)
		{
			int num = 10;
			object obj = default;
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text2;
				string text;
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(((BagPanelBase)(this)).u_ComMingzi) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_012d;
				case 1:
				{
					string text3 = (string)obj;
					((TMP_Text)(((BagPanelBase)(this)).u_ComItemdesc)).SetTextWithStyle((ETextStyle)(2), (string)(Lang.ConvertPAndHTags((string)(text3))), (((byte)(1))) != 0);
					goto IL_0157;
				}
				case 9:
					textMeshProUGUI2 = ((BagPanelBase)(this)).u_ComMingzi;
					text2 = ((CItemConf)(selected.ItemConf)).Name;
					if (text2 == null)
					{
						obj2 = text2;
						textMeshProUGUI = textMeshProUGUI2;
						num = 3;
						break;
					}
					goto IL_01ea;
				case 5:
					((TMP_Text)(((BagPanelBase)(this)).u_ComNum)).text = (string)(((BackpackComponent)(_backpackComponent)).GetBagItemCountByItemID((selected.ItemId)).ToString());
					goto IL_0122;
				case 0:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj2);
					goto IL_012d;
				case 8:
					if (selected.ItemConf != null)
					{
						num = 11;
						break;
					}
					goto IL_0157;
				case 6:
					if (selected.ItemConf != null)
					{
						num = 9;
						break;
					}
					goto IL_012d;
				case 3:
					textMeshProUGUI2 = textMeshProUGUI;
					text2 = string.Empty;
					goto IL_01ea;
				case 4:
					if ((UnityEngine.Object)(((BagPanelBase)(this)).u_ComItemdesc) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0157;
				case 11:
					text = ((CItemConf)(selected.ItemConf)).Desc;
					if (text == null)
					{
						obj = text;
						num = 12;
						break;
					}
					goto IL_0205;
				case 12:
					text = string.Empty;
					goto IL_0205;
				default:
					if ((UnityEngine.Object)(((BagPanelBase)(this)).u_ComNum) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0122;
				case 7:
					{
						((BagPanel)(this)).UpdateUseButtonVisibility((CItemConf)(selected.ItemConf));
						return;
					}
					IL_012d:
					num = 4;
					break;
					IL_01ea:
					obj2 = text2;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					break;
					IL_0205:
					obj = text;
					num = 1;
					break;
					IL_0157:
					num = 7;
					break;
					IL_0122:
					num = 2;
					break;
				}
			}
		}

		private void UpdateUseButtonVisibility(CItemConf itemConf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0086;
				case 0:
					num3 = ((((CItemConf)(itemConf)).FuncId > 0) ? 1 : 0);
					goto IL_0086;
				case 2:
					{
						bool flag = (byte)num2 != 0;
						((GameObject)(((UnityEngine.Component)(((BagPanelBase)(this)).u_ComUse_BtnRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0086:
					num2 = num3;
					num = 2;
					continue;
				}
				if ((UnityEngine.Object)(((BagPanelBase)(this)).u_ComUse_BtnRectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = ((itemConf == null) ? 3 : 0);
			}
		}

		private void UpdateButtonSelectedState(ButtonType buttonType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_currentSelectedButton == buttonType)
					{
						return;
					}
					break;
				case 1:
					_currentSelectedButton = buttonType;
					((BagPanel)(this)).UpdateBagCapacityVisibility((BagPanel.ButtonType)((int)buttonType));
					return;
				}
				num = 1;
			}
		}

		private void UpdateBagCapacityVisibility(ButtonType buttonType)
		{
			bool flag = default;
						goto __obf_state_1055_default;
			__obf_state_1055_2:
				if ((UnityEngine.Object)(((UnityEngine.Component)(((BagPanelBase)(this)).u_ComTitleRectTransform)).gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1055_0;
				}
				return;
			__obf_state_1055_default:
				flag = buttonType == (ButtonType)(0);
				if ((UnityEngine.Object)(((BagPanelBase)(this)).u_ComBagnum) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1055_5;
				}
				goto IL_0089;
			__obf_state_1055_4:
				if ((UnityEngine.Object)(((BagPanelBase)(this)).u_ComTitleRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1055_2;
				}
				return;
			__obf_state_1055_5:
				if ((UnityEngine.Object)(((UnityEngine.Component)(((BagPanelBase)(this)).u_ComBagnum)).gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1055_3;
				}
				goto IL_0089;
			__obf_state_1055_3:
				((GameObject)(((UnityEngine.Component)(((BagPanelBase)(this)).u_ComBagnum)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0089;
			__obf_state_1055_0:
				{
					((GameObject)(((UnityEngine.Component)(((BagPanelBase)(this)).u_ComTitleRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0089:
				goto __obf_state_1055_4;


		}

		private void FireItemSelectedEvent(CItemConf itemConf)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_eventDispatcher == null || itemConf == null)
					{
						return;
					}
					break;
				case 0:
				{
					List<ItemData> item = ((BackpackComponent)(_backpackComponent)).GetBagItemsAndCountByItemID((((CItemConf)(itemConf)).Id)).Item1;
					((EventDispatcherComponent)(_eventDispatcher)).FireEvent((new Evt_BagItemSelected
					{
						ItemConf = itemConf,
						ItemId = ((CItemConf)(itemConf)).Id,
						Pos = ((ItemData)(item[ExprUtility.Multiply((-1691519837), (0))])).Pos
					}));
					return;
				}
				}
				num = 0;
			}
		}

		public void CloseView()
		{
			((ETTask<bool>)(((BasePanel)(this)).CloseViewAsync<BatchUIView>((((byte)(1))) != 0))).Coroutine();
		}

		[AsyncStateMachine(typeof(<LoadItemIconWithValidation>d__64))]
		private unsafe ETTask LoadItemIconWithValidation(CItemConf itemConf, int expectedItemId)
		{
			<LoadItemIconWithValidation>d__64 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.itemConf = itemConf;
			obj.expectedItemId = expectedItemId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ClearIconImage(string logMessage)
		{
						goto __obf_state_1056_default;
			__obf_state_1056_default:
				if ((UnityEngine.Object)(((BagPanelBase)(this)).u_ComIconImage) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1056_0;
				}
				goto IL_0072;
			__obf_state_1056_1:
				if (!string.IsNullOrEmpty(logMessage))
				{
					goto __obf_state_1056_2;
				}
				return;
			__obf_state_1056_0:
				((Image)(((BagPanelBase)(this)).u_ComIconImage)).sprite = (Sprite)(null);
				goto IL_0072;
			__obf_state_1056_2:
				{
					Log.Warning((string)(logMessage));
					return;
				}
			IL_0072:
				goto __obf_state_1056_1;


		}

		private bool IsValidItemSelection(int expectedItemId, string expectedIconName)
		{
						goto __obf_state_1057_default;
			__obf_state_1057_default:
				if (_currentItemConf != null)
				{
					goto __obf_state_1057_3;
				}
				goto IL_0026;
			__obf_state_1057_2:
				return ((CItemConf)(_currentItemConf)).ItemIconName == expectedIconName;
			__obf_state_1057_3:
				if (((CItemConf)(_currentItemConf)).Id == expectedItemId)
				{
					goto __obf_state_1057_2;
				}
				goto IL_0026;
			__obf_state_1057_0:
				{
					return (byte)(0) != 0;
				}
			IL_0026:
				goto __obf_state_1057_0;


		}

		[AsyncStateMachine(typeof(<PlayTabSwitchAnimation>d__67))]
		private unsafe ETTask PlayTabSwitchAnimation()
		{
			<PlayTabSwitchAnimation>d__67 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayItemSelectAnimation>d__68))]
		private unsafe ETTask PlayItemSelectAnimation()
		{
			<PlayItemSelectAnimation>d__68 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventUse_BtnAction()
		{
			int num = 5;
			int num3 = default;
			CItemFuncConf cItemFuncConf = default;
			CItemConf cItemConf = default;
			bool flag = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 8:
					if (BagPanel.GetItemFuncType((CItemConf)(_currentItemConf)) == (EFuncType)3)
					{
						num = 0;
						continue;
					}
					return;
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30008), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					if (_currentItemConf == null)
					{
						return;
					}
					num = 7;
					continue;
				case 0:
					((BagPanel)(this)).HandleRedirectItem((CItemConf)(_currentItemConf));
					return;
				case 3:
					num2 = num3;
					if (((CItemFuncConf)(cItemFuncConf)).FuncType == (EFuncType)2)
					{
						num3 = num2;
						num = 13;
						continue;
					}
					break;
				case 7:
					num = ((((BackpackComponent)(_backpackComponent)).GetBagItemCountByItemID((((ItemData)(_currentItemData)).ItemID)) <= 0) ? 10 : 4);
					continue;
				case 10:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).Get((((ItemData)(_currentItemData)).ItemID));
					if (cItemConf == null)
					{
						return;
					}
					num = 2;
					continue;
				case 6:
					((ETTask<bool>)(((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).RequestItemUse((ItemData)(_currentItemData), (1)))).Coroutine();
					return;
				case 13:
					num2 = num3;
					flag = (byte)(1) != 0;
					break;
				case 11:
					num = ((((uint)num3 | (flag ? 1u : 0u)) != 0) ? 6 : 8);
					continue;
				case 2:
				{
					string text = ZString.Format((string)("{0}不足"), (string)(((CItemConf)(cItemConf)).Name));
					int num4 = ExprUtility.Multiply((-1691519837), (0));
					int num5 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((322770267));
					UIHelper.ShowTips((string)(text), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					num2 = num3;
					cItemFuncConf = ((TbItemFuncConf)(((Tables)(CfgManager.tables)).TbItemFuncConf)).GetOrDefault((((CItemConf)(_currentItemConf)).FuncId));
					if (cItemFuncConf != null)
					{
						num3 = num2;
						num = 3;
						continue;
					}
					break;
				case 12:
					((BagPanel)(this)).FireItemSelectedEvent((CItemConf)(_currentItemConf));
					((ETTask<BatchUIView>)(((BasePanel)(this)).OpenViewAsync<BatchUIView, ItemData>((ItemData)(_currentItemData)))).Coroutine();
					return;
				case 4:
					num = ((((CItemConf)(_currentItemConf)).BatchUse == (1)) ? 12 : 9);
					continue;
				case 9:
					num2 = ((((CItemConf)(_currentItemConf)).ShowType == (EItemShowType)2) ? 1 : 0);
					flag = (byte)(0) != 0;
					if (((CItemConf)(_currentItemConf)).FuncId > 0)
					{
						num3 = num2;
						num = 1;
						continue;
					}
					break;
				}
				num3 = num2;
				num = 11;
			}
		}

		private bool TryJumpToPanel(CItemConf itemConf, List<int> intParamList)
		{
			int num;
			if (itemConf == null)
			{
				num = 3;
			}
			else
			{
				if (intParamList == null)
				{
					goto IL_0058;
				}
				num = 1;
			}
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
				{
					int num2 = intParamList[ExprUtility.Multiply((-1691519837), (0))];
					if (((TbSystemJump)(((Tables)(CfgManager.tables)).TbSystemJump)).GetOrDefault((num2)) != null)
					{
						try
						{
							return 0 switch
							{
								_ => PanelOpenHelper.OpenPanel((num2)), 
							};
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
							{
								Exception ex2 = ex;
								Log.Error((string)("[BagPanel] 执行物品跳转时出错: " + ex2.Message));
								return (byte)(0) != 0;
							}
							}
						}
					}
					switch (0)
					{
					default:
						Log.Error((string)($"[BagPanel] 未找到跳转配置，JumpId: {num2}"));
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
				}
				if (intParamList.Count == 0)
				{
					break;
				}
				num = 0;
			}
			goto IL_0058;
			IL_0058:
			num = 2;
			goto IL_0008;
		}

		private static EFuncType GetItemFuncType(CItemConf itemConf)
		{
			int num;
			if (itemConf != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00b0;
			IL_00b0:
			num = 3;
			goto IL_0008;
			IL_0008:
			CItemFuncConf cItemFuncConf = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					CItemFuncConf cItemFuncConf2 = ((TbItemFuncConf)(((Tables)(CfgManager.tables)).TbItemFuncConf)).GetOrDefault((((CItemConf)(itemConf)).FuncId));
					if (cItemFuncConf2 == null)
					{
						cItemFuncConf = cItemFuncConf2;
						num = 2;
					}
					else
					{
						cItemFuncConf = cItemFuncConf2;
						num = 0;
					}
					continue;
				}
				case 2:
					return (EFuncType)ExprUtility.Multiply((-1691519837), (0));
				case 3:
					return (EFuncType)ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return ((CItemFuncConf)(cItemFuncConf)).FuncType;
				}
				if (((CItemConf)(itemConf)).FuncId <= 0)
				{
					break;
				}
				num = 4;
			}
			goto IL_00b0;
		}

		private void HandleRedirectItem(CItemConf itemConf)
		{
			int num = 1;
			List<int> list = default;
			CItemFuncConf cItemFuncConf = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
					if (list.Count == 0)
					{
						goto IL_0043;
					}
					num = 3;
					break;
				case 0:
					obj2 = ((CItemFuncConf)(cItemFuncConf)).IntParamList;
					goto IL_0171;
				case 2:
					obj2 = null;
					goto IL_0171;
				case 3:
					if (((BagPanel)(this)).TryJumpToPanel((CItemConf)(itemConf), (List<int>)(list)))
					{
						return;
					}
					num = 5;
					break;
				case 4:
				{
					Log.Error((string)($"[BagPanel] 客户端跳转类道具未配置跳转参数，ItemID: {((CItemConf)(itemConf)).Id}，FuncId: {((CItemConf)(itemConf)).FuncId}"));
					string text2 = Lang.GetText((300799), (((byte)(0))) != 0);
					int num4 = 0;
					int num5 = 0;
					TraceRt.ViewEnter((113789374));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
				default:
				{
					CItemFuncConf cItemFuncConf2 = ((TbItemFuncConf)(((Tables)(CfgManager.tables)).TbItemFuncConf)).GetOrDefault((((CItemConf)(itemConf)).FuncId));
					if (cItemFuncConf2 == null)
					{
						cItemFuncConf = cItemFuncConf2;
						num = 2;
					}
					else
					{
						cItemFuncConf = cItemFuncConf2;
						num = 0;
					}
					break;
				}
				case 7:
					list = (List<int>)obj;
					if (list != null)
					{
						num = 6;
						break;
					}
					goto IL_0043;
				case 5:
					{
						Log.Error((string)($"[BagPanel] 客户端跳转类道具跳转失败，ItemID: {((CItemConf)(itemConf)).Id}，FuncId: {((CItemConf)(itemConf)).FuncId}，JumpId: {list[ExprUtility.Multiply((-1691519837), (0))]}"));
						string text = Lang.GetText((300799), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						int num2 = ExprUtility.Multiply((-1691519837), (0));
						int num3 = 0;
						TraceRt.ViewEnter((433838343));
						UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
						TraceRt.ViewExit();
						return;
					}
					IL_0171:
					obj = obj2;
					num = 7;
					break;
					IL_0043:
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<SendZoneItemClearRecentReq>d__73))]
		private unsafe ETTask SendZoneItemClearRecentReq(List<int> posList)
		{
			<SendZoneItemClearRecentReq>d__73 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.posList = posList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
