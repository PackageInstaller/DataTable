namespace VGame.YIUI.Bag
{
	public sealed class ForsaleTips : ForsaleTipsBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClosePanel>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public ForsaleTips <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ForsaleTips forsaleTips = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 1);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							if (((Behaviour)(((ForsaleTipsBase)(forsaleTips)).u_ComForsaleTipsAnimator)).enabled)
							{
								num2 = 0;
								break;
							}
							goto IL_027b;
						case 1:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010d;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 11:
							if ((UnityEngine.Object)(forsaleTips.OwnerGameObject) != (UnityEngine.Object)(null))
							{
								num2 = 13;
								break;
							}
							goto end_IL_0037;
						case 13:
							((GameObject)(forsaleTips.OwnerGameObject)).SetActive((((byte)(0))) != 0);
							goto end_IL_0037;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 6:
							if ((UnityEngine.Object)(((ForsaleTipsBase)(forsaleTips)).u_ComForsaleTipsAnimator) != (UnityEngine.Object)(null))
							{
								num2 = 5;
								break;
							}
							goto IL_027b;
						case 2:
							((ETTask)(awaiter)).GetResult();
							num2 = ((!(UnityEngine.Object)(((ForsaleTipsBase)(forsaleTips)).u_ComBackForsaleTips) != (UnityEngine.Object)(null)) ? 11 : 10);
							break;
						case 12:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cb;
						case 4:
							awaiter = ((ETTask)(((ForsaleTips)(forsaleTips)).PlayBagPanelDropdownHide())).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 3;
								break;
							}
							goto IL_00cb;
						case 7:
							((ETTask)(awaiter)).GetResult();
							goto IL_027b;
						default:
							num2 = ((num == (1)) ? 12 : 6);
							break;
						case 10:
							((GameObject)(((UnityEngine.Component)(((ForsaleTipsBase)(forsaleTips)).u_ComBackForsaleTips)).gameObject)).SetActive((((byte)(0))) != 0);
							goto end_IL_0037;
						case 0:
							{
								awaiter = ((ETTask)(((Animator)(((ForsaleTipsBase)(forsaleTips)).u_ComForsaleTipsAnimator)).PlayAndWaitAnimationEnd((HideAnimHash), (1913848805), (1908845755), (0)))).GetAwaiter();
								if (!((ETTask)(awaiter)).IsCompleted)
								{
									num2 = 9;
									break;
								}
								goto IL_010d;
							}
							IL_027b:
							num2 = 4;
							break;
							IL_00cb:
							num2 = 2;
							break;
							IL_010d:
							num2 = 7;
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
		private struct <PlayBagPanelDropdownHide>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private unsafe void MoveNext()
			{
				try
				{
					switch (0)
					{
					default:
						((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<BagPanel>();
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

		private static readonly int ShowAnimHash = Animator.StringToHash((string)("Show"));

		private static readonly int HideAnimHash = Animator.StringToHash((string)("Hide"));

		private CItemConf _itemConf;

		private int _currentItemId;

		private int _currentCount = 1;

		private int _maxAvailableCount = ExprUtility.Xor((-2097817526), (-2097817525));

		private int _sellToItemId;

		private int _sellItemCount;

		private string _currencyIconName;

		protected override void Initialize()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BagItemSelected>)(new Action<Evt_BagItemSelected>(OnUpdateForsaleTips)), (((byte)(0))) != 0);
					if ((UnityEngine.Object)(((ForsaleTipsBase)(this)).u_ComInputforsale) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((InputField)(((ForsaleTipsBase)(this)).u_ComInputforsale)).contentType = (InputField.ContentType)(2);
					((UnityEvent<string>)(((InputField)(((ForsaleTipsBase)(this)).u_ComInputforsale)).onValueChanged)).AddListener((UnityAction<string>)(new UnityAction<string>(OnInputValueChanged)));
					return;
				}
				num = 0;
			}
		}

		private void OnUpdateForsaleTips(Evt_BagItemSelected selected)
		{
			int num = 7;
			CItemConf cItemConf2 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			TextMeshProUGUI textMeshProUGUI6 = default;
			object obj4 = default;
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			CItemConf cItemConf = default;
			BackpackComponent backpackComponent = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI5;
				object obj3;
				TextMeshProUGUI textMeshProUGUI;
				object obj;
				switch (num)
				{
				case 3:
					_currencyIconName = ((CItemConf)(cItemConf2)).CurrencySmallIconName;
					goto IL_0256;
				case 6:
					textMeshProUGUI5 = textMeshProUGUI4;
					obj3 = string.Empty;
					goto IL_0359;
				case 9:
					textMeshProUGUI5 = textMeshProUGUI6;
					obj3 = obj4;
					if (obj3 == null)
					{
						obj2 = obj3;
						textMeshProUGUI4 = textMeshProUGUI5;
						num = 6;
						break;
					}
					goto IL_0359;
				case 0:
					if (_currentItemId > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 17;
						break;
					}
					goto IL_02a6;
				default:
					_itemConf = selected.ItemConf;
					_currentItemId = selected.ItemId;
					if ((UnityEngine.Object)(((ForsaleTipsBase)(this)).u_ComForsalename) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0169;
				case 18:
					_sellToItemId = ((CItemConf)(_itemConf)).SellToItemid;
					_sellItemCount = ((CItemConf)(_itemConf)).SellItemCount;
					cItemConf2 = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).Get((_sellToItemId));
					if (cItemConf2 != null)
					{
						num = 3;
						break;
					}
					goto IL_0256;
				case 1:
					((TMP_Text)(textMeshProUGUI4)).text = (string)(obj2);
					goto IL_0169;
				case 10:
					textMeshProUGUI = textMeshProUGUI2;
					obj = ((CItemConf)(cItemConf)).Name;
					goto IL_033b;
				case 15:
					if (((CItemConf)(_itemConf)).SellItemCount > 0)
					{
						num = 18;
						break;
					}
					goto IL_0256;
				case 2:
					_maxAvailableCount = 1;
					goto IL_014e;
				case 16:
					_sellToItemId = 0;
					_sellItemCount = 0;
					_currencyIconName = string.Empty;
					if (_itemConf != null)
					{
						num = 13;
						break;
					}
					goto IL_0256;
				case 5:
					if (_maxAvailableCount <= 0)
					{
						num = 2;
						break;
					}
					goto IL_014e;
				case 4:
					if (((CItemConf)(_itemConf)).SellToItemid > 0)
					{
						num = 15;
						break;
					}
					goto IL_0256;
				case 12:
					backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
					if (backpackComponent != null)
					{
						num = 0;
						break;
					}
					goto IL_02a6;
				case 13:
					if (((CItemConf)(_itemConf)).CanSell == (1))
					{
						num = 4;
						break;
					}
					goto IL_0256;
				case 11:
				{
					TextMeshProUGUI textMeshProUGUI3 = ((ForsaleTipsBase)(this)).u_ComForsalename;
					CItemConf itemConf = selected.ItemConf;
					if (itemConf == null)
					{
						cItemConf = itemConf;
						textMeshProUGUI2 = textMeshProUGUI3;
						num = 14;
					}
					else
					{
						cItemConf = itemConf;
						textMeshProUGUI2 = textMeshProUGUI3;
						num = 10;
					}
					break;
				}
				case 17:
					_maxAvailableCount = (int)((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((_currentItemId));
					goto IL_02a6;
				case 14:
					textMeshProUGUI = textMeshProUGUI2;
					obj = null;
					goto IL_033b;
				case 8:
					{
						_currentCount = ExprUtility.Xor((-2097817526), (-2097817525));
						((ForsaleTips)(this)).UpdateCountInput();
						((ForsaleTips)(this)).UpdateCurrencyDisplay();
						((ForsaleTips)(this)).PlayShowAnimation();
						return;
					}
					IL_0359:
					obj2 = obj3;
					textMeshProUGUI4 = textMeshProUGUI5;
					num = 1;
					break;
					IL_0169:
					num = 12;
					break;
					IL_02a6:
					num = 5;
					break;
					IL_014e:
					num = 16;
					break;
					IL_0256:
					num = 8;
					break;
					IL_033b:
					obj4 = obj;
					textMeshProUGUI6 = textMeshProUGUI;
					num = 9;
					break;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_BagItemSelected>)(new Action<Evt_BagItemSelected>(OnUpdateForsaleTips)));
					goto case 4;
				case 3:
					if ((UnityEngine.Object)(((ForsaleTipsBase)(this)).u_ComInputforsale) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((UnityEvent<string>)(((InputField)(((ForsaleTipsBase)(this)).u_ComInputforsale)).onValueChanged)).RemoveListener((UnityAction<string>)(new UnityAction<string>(OnInputValueChanged)));
					return;
				case 4:
					num = 3;
					continue;
				}
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 4;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
			}
		}

		protected override void OnEventBtn_CloseAction()
		{
			((ForsaleTips)(this)).ClosePanel();
		}

		protected override void OnEventBtn_CancelAction()
		{
			((ForsaleTips)(this)).ClosePanel();
		}

		protected override void OnEventSubtractButtonAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_currentCount > (1))
					{
						break;
					}
					return;
				case 1:
					_currentCount -= 1;
					((ForsaleTips)(this)).UpdateCountInput();
					((ForsaleTips)(this)).UpdateCurrencyDisplay();
					return;
				}
				num = 1;
			}
		}

		protected override void OnEventAddButtonAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_currentCount < _maxAvailableCount)
					{
						break;
					}
					return;
				case 0:
					_currentCount += ExprUtility.Xor((-2097817526), (-2097817525));
					((ForsaleTips)(this)).UpdateCountInput();
					((ForsaleTips)(this)).UpdateCurrencyDisplay();
					return;
				}
				num = 0;
			}
		}

		protected override void OnEventLargestBtnAction()
		{
			_currentCount = _maxAvailableCount;
			((ForsaleTips)(this)).UpdateCountInput();
			((ForsaleTips)(this)).UpdateCurrencyDisplay();
		}

		private void OnInputValueChanged(string value)
		{
			int num = 0;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (int.TryParse(value, out result) ? 1 : 3);
					continue;
				case 1:
					_currentCount = Mathf.Clamp((result), (1), (_maxAvailableCount));
					((ForsaleTips)(this)).UpdateCountInput();
					((ForsaleTips)(this)).UpdateCurrencyDisplay();
					return;
				case 3:
					_currentCount = 1;
					((ForsaleTips)(this)).UpdateCountInput();
					((ForsaleTips)(this)).UpdateCurrencyDisplay();
					return;
				}
				if (string.IsNullOrEmpty(value))
				{
					return;
				}
				num = 2;
			}
		}

		private void UpdateCountInput()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((ForsaleTipsBase)(this)).u_ComInputforsale) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((InputField)(((ForsaleTipsBase)(this)).u_ComInputforsale)).text = (string)(_currentCount.ToString());
					return;
				}
				num = 0;
			}
		}

		private void UpdateCurrencyDisplay()
		{
			long num2 = default;
						goto __obf_state_1062_default;
			__obf_state_1062_3:
				((TMP_Text)(((ForsaleTipsBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(((ForsaleTips)(this)).FormatNumber((num2)));
				goto IL_002a;
			__obf_state_1062_default:
				num2 = (long)_currentCount * (long)_sellItemCount;
				if ((UnityEngine.Object)(((ForsaleTipsBase)(this)).u_ComTxt_NumTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1062_3;
				}
				goto IL_002a;
			__obf_state_1062_1:
				if (!string.IsNullOrEmpty(_currencyIconName))
				{
					goto __obf_state_1062_0;
				}
				return;
			__obf_state_1062_0:
				((ETTask)(((Image)(((ForsaleTipsBase)(this)).u_ComImageImage)).SetImageSpriteByIconStr((string)(_currencyIconName), (((byte)(1))) != 0, (((byte)(1))) != 0))).Coroutine();
				return;
			__obf_state_1062_2:
				{
					if ((UnityEngine.Object)(((ForsaleTipsBase)(this)).u_ComImageImage) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1062_1;
					}
					return;
				}
			IL_002a:
				goto __obf_state_1062_2;


		}

		[AsyncStateMachine(typeof(<ClosePanel>d__20))]
		private void ClosePanel()
		{
			<ClosePanel>d__20 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<PlayBagPanelDropdownHide>d__21))]
		private unsafe ETTask PlayBagPanelDropdownHide()
		{
			<PlayBagPanelDropdownHide>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayShowAnimation()
		{
						goto __obf_state_1063_default;
			__obf_state_1063_1:
				((ETTask)(((Animator)(((ForsaleTipsBase)(this)).u_ComForsaleTipsAnimator)).PlayAndWaitAnimation((ShowAnimHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).Coroutine();
				return;
			__obf_state_1063_0:
				if (((Behaviour)(((ForsaleTipsBase)(this)).u_ComForsaleTipsAnimator)).enabled)
				{
					goto __obf_state_1063_1;
				}
				return;
			__obf_state_1063_default:
				if ((UnityEngine.Object)(((ForsaleTipsBase)(this)).u_ComForsaleTipsAnimator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1063_0;
				}
				return;


		}

		private string FormatNumber(long number)
		{
			int num = 0;
			int length = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (number <= 0)
					{
						return "0";
					}
					num = 1;
					break;
				case 5:
					return number.ToString();
				case 4:
					if (length <= 8)
					{
						num = 6;
						break;
					}
					goto IL_0051;
				case 1:
					length = number.ToString().Length;
					num = ((length > 4) ? 2 : 5);
					break;
				case 6:
				{
					long num3 = number / 10000;
					return $"{num3}万";
				}
				case 2:
					if (length >= 5)
					{
						num = 4;
						break;
					}
					goto IL_0051;
				case 3:
					{
						long num2 = number / 100000000;
						return $"{num2}亿";
					}
					IL_0051:
					num = 3;
					break;
				}
			}
		}
	}
}
