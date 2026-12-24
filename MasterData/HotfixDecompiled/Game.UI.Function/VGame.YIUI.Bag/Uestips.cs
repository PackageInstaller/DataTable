namespace VGame.YIUI.Bag
{
	public sealed class Uestips : UestipsBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClosePanel>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public Uestips <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Uestips uestips = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 4);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							awaiter = ((ETTask)(((Uestips)(uestips)).PlayBagPanelDropdownHide())).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							break;
						case 3:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 11:
							if ((UnityEngine.Object)(((UestipsBase)(uestips)).u_ComUestipsAnimator) != (UnityEngine.Object)(null))
							{
								num2 = 2;
								continue;
							}
							goto IL_01a0;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 9:
							((ETTask)(awaiter)).GetResult();
							if ((UnityEngine.Object)(((UestipsBase)(uestips)).u_ComUesTips) != (UnityEngine.Object)(null))
							{
								num2 = 10;
								continue;
							}
							goto end_IL_0037;
						case 10:
							((GameObject)(((UnityEngine.Component)(((UestipsBase)(uestips)).u_ComUesTips)).gameObject)).SetActive((((byte)(0))) != 0);
							goto end_IL_0037;
						case 5:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 7:
							((ETTask)(awaiter)).GetResult();
							goto IL_01a0;
						case 2:
							if (((Behaviour)(((UestipsBase)(uestips)).u_ComUestipsAnimator)).enabled)
							{
								num2 = 1;
								continue;
							}
							goto IL_01a0;
						default:
							num2 = ((num != (1)) ? 11 : 3);
							continue;
						case 4:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0165;
						case 1:
							{
								awaiter = ((ETTask)(((Animator)(((UestipsBase)(uestips)).u_ComUestipsAnimator)).PlayAndWaitAnimationEnd((HideAnimHash), (1913848805), (1908845755), (0)))).GetAwaiter();
								if (!((ETTask)(awaiter)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0165;
							}
							IL_0165:
							num2 = 7;
							continue;
							IL_01a0:
							num2 = 8;
							continue;
						}
						num2 = 9;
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
		private struct <PlayBagPanelDropdownHide>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private unsafe void MoveNext()
			{
				try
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
					catch
					{
						switch (0)
						{
						case 0:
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

		private static readonly int ShowAnimHash = Animator.StringToHash((string)("Show"));

		private static readonly int HideAnimHash = Animator.StringToHash((string)("Hide"));

		private int _currentItemId;

		private int _maxAvailableCount = ExprUtility.Xor((-2097817526), (-2097817525));

		protected override void Initialize()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_BagItemSelected>)(new Action<Evt_BagItemSelected>(OnUpdateTips)), (((byte)(0))) != 0);
		}

		private void OnUpdateTips(Evt_BagItemSelected selected)
		{
			int num = 14;
			TextMeshProUGUI textMeshProUGUI2 = default;
			CItemConf cItemConf = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			object obj4 = default;
			BackpackComponent backpackComponent = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				object obj;
				TextMeshProUGUI textMeshProUGUI4;
				object obj3;
				switch (num)
				{
				case 16:
					if ((UnityEngine.Object)(((UestipsBase)(this)).u_ComTxt_NumTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					goto IL_00ce;
				case 1:
					if (selected.ItemConf != null)
					{
						num = 9;
						continue;
					}
					goto IL_0124;
				case 7:
					_maxAvailableCount = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0181;
				case 15:
					textMeshProUGUI = textMeshProUGUI2;
					obj = ((CItemConf)(cItemConf)).Name;
					goto IL_02eb;
				case 0:
					((TMP_Text)(textMeshProUGUI5)).text = (string)(obj4);
					backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
					if (backpackComponent != null)
					{
						num = 8;
						continue;
					}
					goto IL_00ff;
				case 5:
					textMeshProUGUI4 = textMeshProUGUI3;
					obj3 = obj2;
					if (obj3 == null)
					{
						obj4 = obj3;
						textMeshProUGUI5 = textMeshProUGUI4;
						num = 3;
						continue;
					}
					goto IL_0309;
				case 10:
					((ETTask)(((Image)(((UestipsBase)(this)).u_ComTipsiconImage)).SetImageSpriteByIconStr((string)(((CItemConf)(selected.ItemConf)).ItemIconName), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_0124;
				case 4:
					textMeshProUGUI = textMeshProUGUI2;
					obj = null;
					goto IL_02eb;
				case 3:
					textMeshProUGUI4 = textMeshProUGUI5;
					obj3 = string.Empty;
					goto IL_0309;
				case 17:
					if (_maxAvailableCount <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 7;
						continue;
					}
					goto IL_0181;
				case 2:
					((TMP_Text)(((UestipsBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(((Uestips)(this)).FormatNumber((_maxAvailableCount)));
					goto IL_00ce;
				case 8:
					_maxAvailableCount = (int)((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((_currentItemId));
					goto IL_00ff;
				case 9:
					if (!string.IsNullOrEmpty(((CItemConf)(selected.ItemConf)).ItemIconName))
					{
						num = 10;
						continue;
					}
					goto IL_0124;
				case 6:
					if ((UnityEngine.Object)(((UestipsBase)(this)).u_ComInputFieldTMP_InputField) != (UnityEngine.Object)(null))
					{
						num = 12;
						continue;
					}
					goto IL_026d;
				case 12:
					((TMP_InputField)(((UestipsBase)(this)).u_ComInputFieldTMP_InputField)).text = (string)("1");
					goto IL_026d;
				case 13:
					if ((UnityEngine.Object)(((UestipsBase)(this)).u_ComTipsiconImage) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_0124;
				case 11:
					{
						((Uestips)(this)).PlayShowAnimation();
						return;
					}
					IL_02eb:
					obj2 = obj;
					textMeshProUGUI3 = textMeshProUGUI;
					num = 5;
					continue;
					IL_026d:
					num = 16;
					continue;
					IL_0181:
					num = 6;
					continue;
					IL_00ce:
					num = 13;
					continue;
					IL_0124:
					num = 11;
					continue;
					IL_0309:
					obj4 = obj3;
					textMeshProUGUI5 = textMeshProUGUI4;
					num = 0;
					continue;
					IL_00ff:
					num = 17;
					continue;
				}
				_currentItemId = selected.ItemId;
				TextMeshProUGUI textMeshProUGUI6 = ((UestipsBase)(this)).u_ComItemNameTextMeshProUGUI;
				CItemConf itemConf = selected.ItemConf;
				if (itemConf == null)
				{
					cItemConf = itemConf;
					textMeshProUGUI2 = textMeshProUGUI6;
					num = 4;
				}
				else
				{
					cItemConf = itemConf;
					textMeshProUGUI2 = textMeshProUGUI6;
					num = 15;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((Uestips)(this)).PlayShowAnimation();
		}

		protected override void OnDisable()
		{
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
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_BagItemSelected>)(new Action<Evt_BagItemSelected>(OnUpdateTips)));
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
			}
		}

		protected override void OnEventBtn_CancelAction()
		{
			((Uestips)(this)).ClosePanel();
		}

		protected override void OnEventBtn_CloseAction()
		{
			((Uestips)(this)).ClosePanel();
		}

		[AsyncStateMachine(typeof(<ClosePanel>d__12))]
		private void ClosePanel()
		{
			<ClosePanel>d__12 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<PlayBagPanelDropdownHide>d__13))]
		private unsafe ETTask PlayBagPanelDropdownHide()
		{
			<PlayBagPanelDropdownHide>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayShowAnimation()
		{
						goto __obf_state_1064_default;
			__obf_state_1064_2:
				if (((Behaviour)(((UestipsBase)(this)).u_ComUestipsAnimator)).enabled)
				{
					goto __obf_state_1064_1;
				}
				return;
			__obf_state_1064_1:
				((ETTask)(((Animator)(((UestipsBase)(this)).u_ComUestipsAnimator)).PlayAndWaitAnimation((ShowAnimHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).Coroutine();
				return;
			__obf_state_1064_default:
				if ((UnityEngine.Object)(((UestipsBase)(this)).u_ComUestipsAnimator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1064_2;
				}
				return;


		}

		protected override void OnEventAddBtnAction()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_InputField)(((UestipsBase)(this)).u_ComInputFieldTMP_InputField)).text = (string)("1");
					return;
				case 2:
					if (num2 < _maxAvailableCount)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					num = ((!int.TryParse(((TMP_InputField)(((UestipsBase)(this)).u_ComInputFieldTMP_InputField)).text, out num2)) ? 1 : 2);
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					((TMP_InputField)(((UestipsBase)(this)).u_ComInputFieldTMP_InputField)).text = (string)(num2.ToString());
					return;
				default:
					if ((UnityEngine.Object)(((UestipsBase)(this)).u_ComInputFieldTMP_InputField) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				}
			}
		}

		protected override void OnEventMinusBtnAction()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_InputField)(((UestipsBase)(this)).u_ComInputFieldTMP_InputField)).text = (string)("1");
					return;
				default:
					if ((UnityEngine.Object)(((UestipsBase)(this)).u_ComInputFieldTMP_InputField) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 3:
					if (num2 > ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						break;
					}
					return;
				case 4:
					num = (int.TryParse(((TMP_InputField)(((UestipsBase)(this)).u_ComInputFieldTMP_InputField)).text, out num2) ? 3 : 1);
					break;
				case 0:
					num2 -= 1;
					((TMP_InputField)(((UestipsBase)(this)).u_ComInputFieldTMP_InputField)).text = (string)(num2.ToString());
					return;
				}
			}
		}

		protected override void OnEventMaxBtnAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((UestipsBase)(this)).u_ComInputFieldTMP_InputField) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((TMP_InputField)(((UestipsBase)(this)).u_ComInputFieldTMP_InputField)).text = (string)(_maxAvailableCount.ToString());
					return;
				}
				num = 0;
			}
		}

		private string FormatNumber(long number)
		{
			int num = 2;
			int length = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (number > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					return "0";
				case 4:
					if (length <= 8)
					{
						num = 3;
						break;
					}
					goto IL_004c;
				case 0:
					if (length >= 5)
					{
						num = 4;
						break;
					}
					goto IL_004c;
				case 6:
					return number.ToString();
				case 3:
				{
					long num3 = number / 10000;
					return $"{num3}万";
				}
				case 5:
					length = number.ToString().Length;
					num = ((length > 4) ? 0 : 6);
					break;
				case 1:
					{
						long num2 = number / 100000000;
						return $"{num2}亿";
					}
					IL_004c:
					num = 1;
					break;
				}
			}
		}
	}
}
