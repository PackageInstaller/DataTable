namespace VGame.YIUI.EnergyRecover
{
	[PanelEvent]
	public sealed class EnergyRecoverPanel : EnergyRecoverPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchPropAwardItems>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public EnergyRecoverPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EnergyRecoverPanel energyRecoverPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0058;
						case 1:
							if (((PooledUIElementCollection<Item_PropAwardItem>)(energyRecoverPanel._itemList)).Count != 0)
							{
								num2 = 3;
								continue;
							}
							break;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed)
							{
								break;
							}
							num2 = 1;
							continue;
						default:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<CommonItemData>)(energyRecoverPanel._itemDatas), (PooledUIElementCollection<Item_PropAwardItem>)(energyRecoverPanel._itemList), (Action<CommonItemData, Item_PropAwardItem, int>)(new Action<CommonItemData, Item_PropAwardItem, int>(energyRecoverPanel.SetDataAction)), (RectTransform)(((EnergyRecoverPanelBase)(energyRecoverPanel)).u_ComSlot_ContentYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0058;
						case 3:
							{
								((EnergyRecoverPanel)(energyRecoverPanel)).ItemSelected((Item_PropAwardItem)(((PooledUIElementCollection<Item_PropAwardItem>)(energyRecoverPanel._itemList))[(0)]));
								break;
							}
							IL_0058:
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
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public EnergyRecoverPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EnergyRecoverPanel energyRecoverPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00df;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								energyRecoverPanel._cycleSeconds = EnergyRecoverTimeUtil.GetRecoverCycleSeconds();
								((EnergyRecoverPanel)(energyRecoverPanel)).RefreshUpperLimit();
								energyRecoverPanel._energyNum = ((VGame.Model.PlayerPhysicalInfo)(((PlayerComponent)(energyRecoverPanel._playerComp)).PlayerPhysicalInfo)).Physical;
								((EnergyRecoverPanel)(energyRecoverPanel)).CheckEnergyNum((energyRecoverPanel._energyNum));
								((EnergyRecoverPanel)(energyRecoverPanel)).UpdateNextPhysicalTime();
								((EnergyRecoverPanel)(energyRecoverPanel)).BuildDataList();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00df:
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

		private int _nextTime;

		private int _cycleSeconds;

		private int _upperLimit;

		private long _energyNum;

		private PlayerComponent _playerComp;

		private const string nextRecoverPrefix = "下次恢复{0}";

		private const string allRecoverPrefix = "全部恢复{0}";

		private float _timeSinceLastCheck;

		private float _checkInterval = 1908845755;

		private PooledUIElementCollection<Item_PropAwardItem> _itemList;

		private List<CommonItemData> _itemDatas = new List<CommonItemData>();

		private Item_PropAwardItem currentItem;

		protected override void Initialize()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 2;
					continue;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent<Evt_UI_UpdateEnergy>((System.Action)(new System.Action(OnEnergyUpdated)), (((byte)(0))) != 0);
					goto case 3;
				case 2:
					((EnergyRecoverPanel)(this)).CheckEnergyNum((_energyNum));
					return;
				}
				_cycleSeconds = EnergyRecoverTimeUtil.GetRecoverCycleSeconds();
				_playerComp = ((Entity)(YIUIComponent.ClientScene)).PlayerComp();
				((EnergyRecoverPanel)(this)).RefreshUpperLimit();
				_energyNum = ((VGame.Model.PlayerPhysicalInfo)(((PlayerComponent)(_playerComp)).PlayerPhysicalInfo)).Physical;
				_itemList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_PropAwardItem>((UIBase)(this));
				((EnergyRecoverPanel)(this)).BindButton();
				YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 3;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent<Evt_UI_UpdateEnergy>((System.Action)(new System.Action(OnEnergyUpdated)));
					return;
				}
				((EnergyRecoverPanel)(this)).UnbindButton();
				YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}

		private void OnEnergyUpdated()
		{
			((EnergyRecoverPanel)(this)).UpdateNextPhysicalTime();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30038), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		private void RefreshUpperLimit()
		{
			_upperLimit = EnergyRecoverTimeUtil.GetDisplayUpperLimit();
		}

		private void OnConfirm()
		{
			int num = 1;
			ItemData itemData = default;
			CItemConf cItemConf = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					((ETTask<bool>)(((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).RequestItemUse((ItemData)(itemData), (1)))).Coroutine();
					return;
				case 3:
					itemData = ((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetFirstBagItemByItemID((((Item_PropAwardItem)(currentItem)).ItemData.ItemId));
					num = ((itemData == null) ? 4 : 0);
					break;
				case 2:
				{
					string text = ZString.Format((string)("{0}不足"), (string)(((CItemConf)(cItemConf)).Name));
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((389962412));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 4:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).Get((((Item_PropAwardItem)(currentItem)).ItemData.ItemId));
					if (cItemConf == null)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (currentItem != null)
					{
						num = 3;
						break;
					}
					return;
				}
			}
		}

		private void OnCancel()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
		}

		private void BindButton()
		{
			((Btn_Common_Mid)(((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_1)).SetBtnName((string)("取消"));
			((Btn_Common_Mid)(((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_1)).SetBtnAction((UnityAction)(new UnityAction(OnCancel)));
			((Btn_Common_Mid)(((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_1)).SetBtnState((Btn_Common_MidBase.Etype)(3));
			((Btn_Common_Mid)(((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_2)).SetBtnName((string)("确认"));
			((Btn_Common_Mid)(((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_2)).SetBtnAction((UnityAction)(new UnityAction(OnConfirm)));
			((Btn_Common_Mid)(((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_2)).SetBtnState((Btn_Common_MidBase.Etype)(0));
		}

		private void UnbindButton()
		{
			((Btn_Common_Mid)(((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_1)).RemoveBtnAction((UnityAction)(new UnityAction(OnCancel)));
			((Btn_Common_Mid)(((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_2)).RemoveBtnAction((UnityAction)(new UnityAction(OnConfirm)));
		}

		private void BuildDataList()
		{
			int num = 2;
			CItemConf cItemConf = default;
			BackpackComponent backpackComponent = default;
			CEnergyOption current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					_itemDatas = new List<CommonItemData>();
					goto IL_0043;
				default:
					currentItem = null;
					if (_itemDatas == null)
					{
						num = 1;
						break;
					}
					goto IL_0043;
				case 0:
					{
						_itemDatas.Clear();
						List<CEnergyOption>.Enumerator enumerator = ((TbEnergyOption)(((Tables)(CfgManager.tables)).TbEnergyOption)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00ab:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 3:
									{
										CommonItemData item = new CommonItemData
										{
											ItemId = ((CItemConf)(cItemConf)).Id,
											Name = ((CItemConf)(cItemConf)).Name,
											Desc = ((CItemConf)(cItemConf)).Desc,
											Icon = ((CItemConf)(cItemConf)).ItemIconName
										};
										long num2 = ((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((((CItemConf)(cItemConf)).Id));
										item.Value = (int)num2;
										_itemDatas.Add(item);
										break;
									}
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_008d;
										}
										num = 0;
										continue;
									case 1:
										Log.Error((string)(ZString.Format((string)("[EnergyRecoverPanel] id not found{0}"), (((CEnergyOption)(current)).ObjID))));
										break;
									default:
										current = enumerator.Current;
										cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).Get((((CEnergyOption)(current)).ObjID));
										backpackComponent = ((Entity)(YIUIComponent.Instance)).BackpackComp();
										num = ((cItemConf != null) ? 3 : 1);
										continue;
									}
									goto IL_00ab;
									continue;
									end_IL_008d:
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
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((ETTask)(((EnergyRecoverPanel)(this)).MatchPropAwardItems())).Coroutine();
								return;
							}
							_itemDatas.Sort((CommonItemData a, CommonItemData b) =>
							{
								int num3 = 0;
								int num4 = default;
								int num5 = default;
								while (true)
								{
									switch (num3)
									{
									default:
									{
										int num6 = ExprUtility.Multiply((-1691519837), (0));
										num4 = ((EnergyRecoverPanel)(this)).GetIndex((a.ItemId));
										num5 = ((EnergyRecoverPanel)(this)).GetIndex((b.ItemId));
										num3 = ((num4 > num5) ? 1 : 2);
										break;
									}
									case 1:
										return -1;
									case 3:
										return 1;
									case 2:
										num3 = ((num4 < num5) ? 3 : 4);
										break;
									case 4:
										return ExprUtility.Multiply((-1691519837), (0));
									}
								}
							});
							if (_itemDatas.Count > 0)
							{
								num = 1;
								continue;
							}
							return;
						}
					}
					IL_0043:
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<MatchPropAwardItems>d__23))]
		private unsafe ETTask MatchPropAwardItems()
		{
			<MatchPropAwardItems>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int GetIndex(int itemID)
		{
			switch (0)
			{
			default:
			{
				List<CEnergyOption>.Enumerator enumerator = ((TbEnergyOption)(((Tables)(CfgManager.tables)).TbEnergyOption)).DataList.GetEnumerator();
				try
				{
					CEnergyOption current = default;
					while (true)
					{
						IL_0082:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								return ((CEnergyOption)(current)).IndexID;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0046;
							}
							current = enumerator.Current;
							if (((CEnergyOption)(current)).ObjID == itemID)
							{
								num = 0;
								continue;
							}
							goto IL_0082;
							continue;
							end_IL_0046:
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
				return -1;
			}
			}
		}

		private void ItemSelected(Item_PropAwardItem item)
		{
			int num = 3;
			Item_PropAwardItem item_PropAwardItem2 = default;
			Item_PropAwardItem item_PropAwardItem3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Item_PropAwardItem)(item_PropAwardItem2)).UpdateSelected((((byte)(0))) != 0);
					goto case 1;
				case 5:
					num = 4;
					break;
				case 4:
					if (currentItem != null)
					{
						num = 7;
						break;
					}
					return;
				case 7:
					((EnergyRecoverPanel)(this)).UpdateRecoverNum();
					((EnergyRecoverPanel)(this)).RefreshConfirmBtn();
					return;
				case 1:
					num = 6;
					break;
				case 6:
				{
					currentItem = item;
					Item_PropAwardItem item_PropAwardItem4 = currentItem;
					if (item_PropAwardItem4 == null)
					{
						item_PropAwardItem3 = item_PropAwardItem4;
						num = 5;
					}
					else
					{
						item_PropAwardItem3 = item_PropAwardItem4;
						num = 0;
					}
					break;
				}
				case 0:
					((Item_PropAwardItem)(item_PropAwardItem3)).UpdateSelected((((byte)(1))) != 0);
					goto case 5;
				default:
				{
					Item_PropAwardItem item_PropAwardItem = currentItem;
					if (item_PropAwardItem == null)
					{
						item_PropAwardItem2 = item_PropAwardItem;
						num = 1;
					}
					else
					{
						item_PropAwardItem2 = item_PropAwardItem;
						num = 2;
					}
					break;
				}
				}
			}
		}

		private void RefreshConfirmBtn()
		{
			int num = 3;
			Btn_Common_Mid btn_Common_Mid3 = default;
			bool flag = default;
			Btn_Common_Mid btn_Common_Mid = default;
			int num2 = default;
			while (true)
			{
				Btn_Common_Mid btn_Common_Mid2;
				int num3;
				switch (num)
				{
				case 0:
					btn_Common_Mid2 = btn_Common_Mid3;
					num3 = 2;
					goto IL_00be;
				case 2:
				{
					flag = ((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetBagItemCountByItemID((((Item_PropAwardItem)(currentItem)).ItemData.ItemId)) > 0;
					Btn_Common_Mid btn_Common_Mid4 = ((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_2;
					if (!flag)
					{
						btn_Common_Mid3 = btn_Common_Mid4;
						num = 0;
					}
					else
					{
						btn_Common_Mid3 = btn_Common_Mid4;
						num = 1;
					}
					break;
				}
				case 1:
					btn_Common_Mid2 = btn_Common_Mid3;
					num3 = 0;
					goto IL_00be;
				default:
					if (currentItem == null)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					{
						((Btn_Common_Mid)(btn_Common_Mid)).SetBtnState((Btn_Common_MidBase.Etype)(num2));
						((Selectable)(((Btn_Common_MidBase)(((EnergyRecoverPanelBase)(this)).u_UIBtn_Common_Mid_2)).u_ComClickUIButton)).interactable = ((flag ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_00be:
					num2 = num3;
					btn_Common_Mid = btn_Common_Mid2;
					num = 4;
					break;
				}
			}
		}

		private void SetDataAction(CommonItemData itemData, Item_PropAwardItem item, int arg)
		{
			((Item_PropAwardItem)(item)).Update((itemData), (Action<Item_PropAwardItem>)(new Action<Item_PropAwardItem>(ItemSelected)));
			((Item_PropAwardItem)(item)).UpdateSelected((((byte)(0))) != 0);
		}

		private void UpdateRecoverNum()
		{
			CItemFuncConf cItemFuncConf = default;
			CItemConf cItemConf = default;
						goto __obf_state_633_default;
			__obf_state_633_2:
				cItemFuncConf = ((TbItemFuncConf)(((Tables)(CfgManager.tables)).TbItemFuncConf)).GetOrDefault((((CItemConf)(cItemConf)).FuncId));
				if (cItemFuncConf == null)
				{
					return;
				}
				goto __obf_state_633_0;
			__obf_state_633_default:
				cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((((Item_PropAwardItem)(currentItem)).ItemData.ItemId));
				if (cItemConf == null)
				{
					return;
				}
				goto __obf_state_633_2;
			__obf_state_633_0:
				{
					int num2 = ((CItemFuncConf)(cItemFuncConf)).IntParamList[ExprUtility.Multiply((-1691519837), (0))];
					((TMP_Text)(((EnergyRecoverPanelBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(num2.ToString());
					return;
				}


		}

		private void Update()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_timeSinceLastCheck = ExprUtility.Subtract((_timeSinceLastCheck), (_checkInterval));
					((EnergyRecoverPanel)(this)).UpdateNextPhysicalTime();
					return;
				}
				_timeSinceLastCheck += Time.deltaTime;
				if (_timeSinceLastCheck >= _checkInterval)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private unsafe void UpdateNextPhysicalTime()
		{
			int num = 0;
			long num2 = default;
			long num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(((EnergyRecoverPanelBase)(this)).u_ComTxt_Recover_NextTextMeshProUGUI)).text = (string)(TimeSpan.FromSeconds(1124146265).ToString());
					((TMP_Text)(((EnergyRecoverPanelBase)(this)).u_ComTxt_Recover_AllTextMeshProUGUI)).text = (string)(TimeSpan.FromSeconds(1124146265).ToString());
					return;
				case 2:
					((TMP_Text)(((EnergyRecoverPanelBase)(this)).u_ComTxt_Recover_NextTextMeshProUGUI)).text = (string)(ZString.Format((string)("下次恢复{0}"), (string)(TimeSpan.FromSeconds(num2).ToString())));
					((TMP_Text)(((EnergyRecoverPanelBase)(this)).u_ComTxt_Recover_AllTextMeshProUGUI)).text = (string)(ZString.Format((string)("全部恢复{0}"), (string)(TimeSpan.FromSeconds(num3).ToString())));
					return;
				}
				_cycleSeconds = EnergyRecoverTimeUtil.GetRecoverCycleSeconds();
				((EnergyRecoverPanel)(this)).RefreshUpperLimit();
				long num4 = ((VGame.Model.PlayerPhysicalInfo)(((PlayerComponent)(_playerComp)).PlayerPhysicalInfo)).Physical;
				long num5 = ((VGame.Model.PlayerPhysicalInfo)(((PlayerComponent)(_playerComp)).PlayerPhysicalInfo)).LastPhysicalTime;
				long num6 = ServerTimeUtil.GetCurrentUnixSeconds();
				EnergyRecoverTimeUtil.CalcRecoverRemain((num4), (num5), (num6), (_cycleSeconds), (_upperLimit), out _energyNum, out num2, out num3);
				((EnergyRecoverPanel)(this)).CheckEnergyNum((_energyNum));
				num = ((_energyNum >= _upperLimit) ? 1 : 2);
			}
		}

		private void CheckEnergyNum(long currentEnergy)
		{
			((GameObject)(((UnityEngine.Component)(((EnergyRecoverPanelBase)(this)).u_ComNode_TimerRecoverRectTransfrom)).gameObject)).SetActive((((currentEnergy < _upperLimit) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((EnergyRecoverPanelBase)(this)).u_ComNode_TimerOverRectTransform)).gameObject)).SetActive((((((currentEnergy < _upperLimit) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
