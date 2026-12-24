namespace VGame.YIUI.Bag
{
	public sealed class BatchUIView : BatchUIViewBase, IYIUIOpen<ItemData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadItemIconWithValidation>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BatchUIView <>4__this;

			private int <snapshotItemId>5__2;

			private string <snapshotIconName>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BatchUIView batchUIView = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0100;
					}
					int num2 = 4;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (batchUIView._itemCfg == null)
							{
								goto end_IL_0034;
							}
							num2 = 3;
							continue;
						default:
							if (!(UnityEngine.Object)(((BatchUIViewBase)(batchUIView)).u_ComImg_ItemIconImage) == (UnityEngine.Object)(null))
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0034;
						case 3:
							num2 = ((((BatchUIView)(batchUIView)).GetValidIconConfig() != null) ? 1 : 0);
							continue;
						case 1:
							<snapshotItemId>5__2 = ((CItemConf)(batchUIView._itemCfg)).Id;
							<snapshotIconName>5__3 = ((CItemConf)(batchUIView._itemCfg)).ItemIconName;
							break;
						case 0:
							((BatchUIView)(batchUIView)).ClearIconImage();
							goto end_IL_0034;
						}
						goto IL_0100;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_0100:
					try
					{
						num2 = ((num == 0) ? 4 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((BatchUIView)(batchUIView)).ClearIconImage();
								break;
							default:
								((BatchUIView)(batchUIView)).ClearIconImage();
								eTTask = ((ETTask)(((Image)(((BatchUIViewBase)(batchUIView)).u_ComImg_ItemIconImage)).SetImageSpriteByIconStr((string)(<snapshotIconName>5__3), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_01d4;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01d4;
							case 3:
								((ETTask)(eTTask)).GetResult();
								if (!((BatchUIView)(batchUIView)).IsDataStillValid((<snapshotItemId>5__2), (string)(<snapshotIconName>5__3)))
								{
									num2 = 1;
									continue;
								}
								break;
							case 0:
								{
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								}
								IL_01d4:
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
							((BatchUIView)(batchUIView)).ClearIconImage();
							break;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					<snapshotIconName>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<snapshotIconName>5__3 = null;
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
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d8;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d8;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00d8:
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
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BatchUIView <>4__this;

			public ItemData itemData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BatchUIView batchUIView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_007d;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								batchUIView._itemData = itemData;
								((BatchUIView)(batchUIView)).SetData();
								flag = (byte)(1) != 0;
								break;
							}
							IL_007d:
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
		private struct <SendUseItemReq>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BatchUIView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BatchUIView batchUIView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).RequestItemUse((ItemData)(batchUIView._itemData), (batchUIView._curCount)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0101;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0101;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								((BatchUIView)(batchUIView)).CloseView();
								break;
							}
							IL_0101:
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

		private long _maxCount;

		private readonly int _minCount = ExprUtility.Xor((-2097817526), (-2097817525));

		private int _curCount;

		private ItemData _itemData;

		private CItemConf _itemCfg;

		private BackpackComponent _backpackComponent;

		protected override void Initialize()
		{
			_backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
			((UnityEvent<float>)(((UnityEngine.UI.Slider)(((BatchUIViewBase)(this)).u_ComSliderSlider)).onValueChanged)).AddListener((UnityAction<float>)(new UnityAction<float>(OnSliderValueChanged)));
			((UnityEngine.Events.UnityEvent)(((Button)(((BatchUIViewBase)(this)).u_ComBtn_SubtractUIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
			{
				((BatchUIView)(this)).ChangeUseItemCount((-1));
			})));
			((UnityEngine.Events.UnityEvent)(((Button)(((BatchUIViewBase)(this)).u_ComBtn_AddUIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
			{
				((BatchUIView)(this)).ChangeUseItemCount((1));
			})));
			((Popup_CommonContent_1)(((BatchUIViewBase)(this)).u_UIPopup_CommonContent_1)).SetData((string)("批量使用"), (UnityAction)(null), (UnityAction)(new UnityAction(UseItem)), (string)(""), (string)("确认"), (BtnPopupStyle)(3), (BtnPopupStyle)(0), (((byte)(1))) != 0, (UnityAction)(new UnityAction(CloseView)));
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

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		public unsafe ETTask<bool> OnOpen(ItemData itemData)
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.itemData = itemData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CloseView()
		{
			int num = 1;
			BagPanel bagPanel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BagPanel)(bagPanel)).CloseView();
					return;
				}
				bagPanel = ((BaseView)(this)).Owner as BagPanel;
				if (bagPanel != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void UseItem()
		{
			((ETTask)(((BatchUIView)(this)).SendUseItemReq())).Coroutine();
		}

		[AsyncStateMachine(typeof(<SendUseItemReq>d__15))]
		private unsafe ETTask SendUseItemReq()
		{
			<SendUseItemReq>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ChangeUseItemCount(int count)
		{
			int num = 6;
			BatchUIView batchUIView5 = default;
			BatchUIView batchUIView6 = default;
			int num5 = default;
			BatchUIView batchUIView3 = default;
			BatchUIView batchUIView = default;
			int num2 = default;
			while (true)
			{
				BatchUIView batchUIView4;
				int num4;
				BatchUIView batchUIView2;
				int num3;
				switch (num)
				{
				default:
					_curCount = ExprUtility.Add((_curCount), (count));
					if (_curCount <= _minCount)
					{
						num = 7;
						break;
					}
					goto IL_00f4;
				case 3:
					if (_curCount >= _maxCount)
					{
						num = 1;
						break;
					}
					goto IL_009b;
				case 10:
					batchUIView4 = batchUIView5;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0233;
				case 2:
					((BatchUIViewBase)(batchUIView6)).ApplyStateClickSubtract((BatchUIViewBase.EClickSubtract)(num5));
					if (_curCount < _maxCount)
					{
						batchUIView5 = this;
						num = 10;
					}
					else
					{
						batchUIView5 = this;
						num = 0;
					}
					break;
				case 4:
					batchUIView2 = batchUIView3;
					num3 = 1;
					goto IL_020c;
				case 7:
					_curCount = _minCount;
					goto IL_00f4;
				case 0:
					batchUIView4 = batchUIView5;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0233;
				case 8:
					((Selectable)(((BatchUIViewBase)(this)).u_ComBtn_SubtractUIButton)).interactable = (((_curCount > _minCount) ? ((byte)1) : ((byte)0))) != 0;
					((Selectable)(((BatchUIViewBase)(this)).u_ComBtn_AddUIButton)).interactable = (((_curCount < _maxCount) ? ((byte)1) : ((byte)0))) != 0;
					((UnityEngine.UI.Slider)(((BatchUIViewBase)(this)).u_ComSliderSlider)).value = ((float)_curCount / (float)_maxCount);
					((TMP_Text)(((BatchUIViewBase)(this)).u_ComCount_Text_3TextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (_curCount)));
					if (_curCount > _minCount)
					{
						batchUIView3 = this;
						num = 4;
					}
					else
					{
						batchUIView3 = this;
						num = 9;
					}
					break;
				case 1:
					_curCount = (int)_maxCount;
					goto IL_009b;
				case 9:
					batchUIView2 = batchUIView3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_020c;
				case 5:
					{
						((BatchUIViewBase)(batchUIView)).ApplyStateClickAdd((BatchUIViewBase.EClickAdd)(num2));
						return;
					}
					IL_00f4:
					num = 3;
					break;
					IL_020c:
					num5 = num3;
					batchUIView6 = batchUIView2;
					num = 2;
					break;
					IL_009b:
					num = 8;
					break;
					IL_0233:
					num2 = num4;
					batchUIView = batchUIView4;
					num = 5;
					break;
				}
			}
		}

		private void SetData()
		{
			int num = 5;
			BatchUIView batchUIView4 = default;
			BatchUIView batchUIView3 = default;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			object obj2 = default;
			BatchUIView batchUIView2 = default;
			int num3 = default;
			BatchUIView batchUIView = default;
			int num2 = default;
			while (true)
			{
				BatchUIView batchUIView5;
				int num4;
				BatchUIView batchUIView6;
				int num5;
				string text3;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				switch (num)
				{
				case 9:
					batchUIView5 = batchUIView4;
					num4 = 1;
					goto IL_02da;
				case 2:
					batchUIView6 = batchUIView3;
					num5 = 0;
					goto IL_0303;
				case 10:
				{
					string text2 = (string)obj;
					((TMP_Text)(((BatchUIViewBase)(this)).u_ComContentTextTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(ExprUtility.Xor((-2097817526), (-2097817525))), (string)(Lang.ConvertPAndHTags((string)(text2))), (((byte)(1))) != 0);
					_maxCount = ((BackpackComponent)(_backpackComponent)).GetBagItemCountByItemID((((ItemData)(_itemData)).ItemID));
					_curCount = _minCount;
					((Selectable)(((BatchUIViewBase)(this)).u_ComBtn_SubtractUIButton)).interactable = (((_curCount > _minCount) ? ((byte)1) : ((byte)0))) != 0;
					((Selectable)(((BatchUIViewBase)(this)).u_ComBtn_AddUIButton)).interactable = (((_curCount < _maxCount) ? ((byte)1) : ((byte)0))) != 0;
					((Selectable)(((BatchUIViewBase)(this)).u_ComSliderSlider)).interactable = (((((_maxCount == _minCount) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0;
					if (_curCount != _minCount)
					{
						batchUIView4 = this;
						num = 9;
					}
					else
					{
						batchUIView4 = this;
						num = 6;
					}
					break;
				}
				case 0:
					((TMP_Text)(textMeshProUGUI2)).text = (string)(obj2);
					text3 = ((CItemConf)(_itemCfg)).Desc;
					if (text3 == null)
					{
						obj = text3;
						num = 4;
						break;
					}
					goto IL_02b3;
				case 7:
					batchUIView6 = batchUIView3;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0303;
				case 8:
					((ETTask)(((BatchUIView)(this)).LoadItemIconWithValidation())).Coroutine();
					textMeshProUGUI = ((BatchUIViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI;
					text = ((CItemConf)(_itemCfg)).Name;
					if (text == null)
					{
						obj2 = text;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 3;
						break;
					}
					goto IL_0299;
				case 4:
					text3 = string.Empty;
					goto IL_02b3;
				case 6:
					batchUIView5 = batchUIView4;
					num4 = 0;
					goto IL_02da;
				default:
					_itemCfg = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((((ItemData)(_itemData)).ItemID));
					if (_itemCfg != null)
					{
						num = 8;
						break;
					}
					return;
				case 11:
					((BatchUIViewBase)(batchUIView2)).ApplyStateClickSubtract((BatchUIViewBase.EClickSubtract)(num3));
					if (_maxCount == _minCount)
					{
						batchUIView3 = this;
						num = 2;
					}
					else
					{
						batchUIView3 = this;
						num = 7;
					}
					break;
				case 3:
					textMeshProUGUI = textMeshProUGUI2;
					text = string.Empty;
					goto IL_0299;
				case 1:
					{
						((BatchUIViewBase)(batchUIView)).ApplyStateClickAdd((BatchUIViewBase.EClickAdd)(num2));
						((UnityEngine.UI.Slider)(((BatchUIViewBase)(this)).u_ComSliderSlider)).value = ((float)_curCount / (float)_maxCount);
						((TMP_Text)(((BatchUIViewBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (_maxCount)));
						((TMP_Text)(((BatchUIViewBase)(this)).u_ComCount_Text_3TextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (_minCount)));
						((TMP_Text)(((BatchUIViewBase)(this)).u_ComTxt_NewTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (_minCount)));
						((TMP_Text)(((BatchUIViewBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (_maxCount)));
						return;
					}
					IL_02da:
					num3 = num4;
					batchUIView2 = batchUIView5;
					num = 11;
					break;
					IL_0299:
					obj2 = text;
					textMeshProUGUI2 = textMeshProUGUI;
					num = 0;
					break;
					IL_0303:
					num2 = num5;
					batchUIView = batchUIView6;
					num = 1;
					break;
					IL_02b3:
					obj = text3;
					num = 10;
					break;
				}
			}
		}

		private void OnSliderValueChanged(float value)
		{
			int num = 4;
			BatchUIView batchUIView4 = default;
			int num4 = default;
			BatchUIView batchUIView3 = default;
			BatchUIView batchUIView6 = default;
			BatchUIView batchUIView = default;
			int num2 = default;
			while (true)
			{
				BatchUIView batchUIView5;
				int num5;
				BatchUIView batchUIView2;
				int num3;
				switch (num)
				{
				case 1:
					((BatchUIViewBase)(batchUIView4)).ApplyStateClickSubtract((BatchUIViewBase.EClickSubtract)(num4));
					if (_curCount < _maxCount)
					{
						batchUIView3 = this;
						num = 6;
					}
					else
					{
						batchUIView3 = this;
						num = 5;
					}
					break;
				case 7:
					((UnityEngine.UI.Slider)(((BatchUIViewBase)(this)).u_ComSliderSlider)).value = (value);
					goto IL_0149;
				case 3:
					((TMP_Text)(((BatchUIViewBase)(this)).u_ComCount_Text_3TextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (_curCount)));
					((Selectable)(((BatchUIViewBase)(this)).u_ComBtn_SubtractUIButton)).interactable = (((_curCount > _minCount) ? ((byte)1) : ((byte)0))) != 0;
					((Selectable)(((BatchUIViewBase)(this)).u_ComBtn_AddUIButton)).interactable = (((_curCount < _maxCount) ? ((byte)1) : ((byte)0))) != 0;
					if (_curCount > _minCount)
					{
						batchUIView6 = this;
						num = 9;
					}
					else
					{
						batchUIView6 = this;
						num = 2;
					}
					break;
				case 2:
					batchUIView5 = batchUIView6;
					num5 = 0;
					goto IL_01fb;
				case 9:
					batchUIView5 = batchUIView6;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01fb;
				default:
					_curCount = Mathf.RoundToInt((ExprUtility.Multiply((value), (_maxCount))));
					num = ((_curCount > 0) ? 7 : 0);
					break;
				case 0:
					_curCount = 1;
					((UnityEngine.UI.Slider)(((BatchUIViewBase)(this)).u_ComSliderSlider)).value = ((float)_curCount / (float)_maxCount);
					goto IL_0149;
				case 5:
					batchUIView2 = batchUIView3;
					num3 = 0;
					goto IL_0222;
				case 6:
					batchUIView2 = batchUIView3;
					num3 = 1;
					goto IL_0222;
				case 8:
					{
						((BatchUIViewBase)(batchUIView)).ApplyStateClickAdd((BatchUIViewBase.EClickAdd)(num2));
						return;
					}
					IL_0222:
					num2 = num3;
					batchUIView = batchUIView2;
					num = 8;
					break;
					IL_01fb:
					num4 = num5;
					batchUIView4 = batchUIView5;
					num = 1;
					break;
					IL_0149:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadItemIconWithValidation>d__19))]
		private unsafe ETTask LoadItemIconWithValidation()
		{
			<LoadItemIconWithValidation>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private Icon GetValidIconConfig()
		{
			int num = 3;
			Icon icon = default;
			string text = default;
			object obj2 = default;
			CItemConf cItemConf = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					if (string.IsNullOrEmpty(((Icon)(icon)).Path))
					{
						goto IL_00ac;
					}
					return icon;
				case 0:
					obj = null;
					goto IL_00c6;
				case 1:
					text = (string)obj2;
					if (string.IsNullOrEmpty(text))
					{
						return null;
					}
					num = 2;
					continue;
				case 2:
					icon = ((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).GetByName((string)(text));
					if (icon != null)
					{
						num = 4;
						continue;
					}
					goto IL_00ac;
				case 5:
					{
						obj = ((CItemConf)(cItemConf)).ItemIconName;
						goto IL_00c6;
					}
					IL_00ac:
					return null;
					IL_00c6:
					obj2 = obj;
					num = 1;
					continue;
				}
				CItemConf itemCfg = _itemCfg;
				if (itemCfg == null)
				{
					cItemConf = itemCfg;
					num = 0;
				}
				else
				{
					cItemConf = itemCfg;
					num = 5;
				}
			}
		}

		private void ClearIconImage()
		{
						goto __obf_state_1060_default;
			__obf_state_1060_0:
				((Image)(((BatchUIViewBase)(this)).u_ComImg_ItemIconImage)).sprite = (Sprite)(null);
				return;
			__obf_state_1060_default:
				if ((UnityEngine.Object)(((BatchUIViewBase)(this)).u_ComImg_ItemIconImage) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1060_1;
				}
				return;
			__obf_state_1060_1:
				if ((UnityEngine.Object)(((Image)(((BatchUIViewBase)(this)).u_ComImg_ItemIconImage)).sprite) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1060_0;
				}
				return;


		}

		private bool IsDataStillValid(int expectedItemId, string expectedIconName)
		{
						goto __obf_state_1061_default;
			__obf_state_1061_0:
				if (_itemCfg != null)
				{
					goto __obf_state_1061_1;
				}
				goto IL_0063;
			__obf_state_1061_1:
				if (((CItemConf)(_itemCfg)).Id == expectedItemId)
				{
					goto __obf_state_1061_3;
				}
				goto IL_0063;
			__obf_state_1061_default:
				if ((UnityEngine.Object)(((BatchUIViewBase)(this)).u_ComImg_ItemIconImage) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1061_0;
				}
				goto IL_0063;
			__obf_state_1061_3:
				return ((CItemConf)(_itemCfg)).ItemIconName == expectedIconName;
			__obf_state_1061_4:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0063:
				goto __obf_state_1061_4;


		}
	}
}
