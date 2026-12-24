namespace VGame.YIUI.Common
{
	public sealed class Item_CommonItem_1 : Item_CommonItem_1Base, IUIBasePoolable, IHideAnimatable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadItemIconWithValidation>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_CommonItem_1 <>4__this;

			private int <snapshotItemId>5__2;

			private string <snapshotIconName>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_CommonItem_1 item_CommonItem_ = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0106;
					}
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((Item_CommonItem_1)(item_CommonItem_)).ClearIconImage();
							goto end_IL_0034;
						case 2:
							num2 = ((((Item_CommonItem_1)(item_CommonItem_)).GetValidIconConfig() != null) ? 1 : 4);
							continue;
						case 1:
							<snapshotItemId>5__2 = ((CItemConf)(item_CommonItem_._data)).Id;
							<snapshotIconName>5__3 = ((CItemConf)(item_CommonItem_._data)).ItemIconName;
							break;
						case 3:
							if (item_CommonItem_._data != null)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0034;
						default:
							if (!(UnityEngine.Object)(((Item_CommonItem_1Base)(item_CommonItem_)).u_ComImg_ItemImage) == (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0034;
						}
						goto IL_0106;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_0106:
					try
					{
						num2 = ((num == 0) ? 1 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0151;
							case 4:
								((ETTask)(eTTask)).GetResult();
								if (!((Item_CommonItem_1)(item_CommonItem_)).IsDataStillValid((<snapshotItemId>5__2), (string)(<snapshotIconName>5__3)))
								{
									num2 = 0;
									break;
								}
								goto end_IL_0112;
							case 0:
								((Item_CommonItem_1)(item_CommonItem_)).ClearIconImage();
								goto end_IL_0112;
							default:
								((Item_CommonItem_1)(item_CommonItem_)).ClearIconImage();
								eTTask = ((ETTask)(((Image)(((Item_CommonItem_1Base)(item_CommonItem_)).u_ComImg_ItemImage)).SetImageSpriteByIconStr((string)(<snapshotIconName>5__3), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									break;
								}
								goto IL_0151;
							case 2:
								{
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								}
								IL_0151:
								num2 = 4;
								break;
							}
							continue;
							end_IL_0112:
							break;
						}
					}
					catch (Exception)
					{
						switch (0)
						{
						default:
							((Item_CommonItem_1)(item_CommonItem_)).ClearIconImage();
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<snapshotIconName>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private const string HideAnimName = "UI_Item_CommonItem_1_Hide";

		private static readonly int ShowAnimHash = Animator.StringToHash((string)("UI_Item_CommonItem_1_Show"));

		private BagItemData _bagItemData;

		private CItemConf _data;

		private bool _isSelected;

		private bool _showTips = (byte)(1) != 0;

		private bool _supportSelect = (byte)(1) != 0;

		private static Item_CommonItem_1 _currentSelectedItem;

		private Action<CItemConf, Item_CommonItem_1> _onSelectedCallback;

		private System.Action _clickOverride;

		private bool _hideCornerMark;

		public void SetClickOverride(System.Action action)
		{
			_clickOverride = action;
		}

		public void UpdateBagData(BagItemData bagItemData, bool showTips = false)
		{
			int num = 5;
			Item_CommonItem_1 item_CommonItem_2 = default;
			Item_CommonItem_1 item_CommonItem_3 = default;
			object data = default;
			while (true)
			{
				Item_CommonItem_1 item_CommonItem_;
				object obj;
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_0189;
				case 2:
					((Item_CommonItem_1)(this)).ClearIconImage();
					if ((UnityEngine.Object)(((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_0114;
				case 9:
					((ETTask)(((Item_CommonItem_1)(this)).LoadItemIconWithValidation())).Coroutine();
					((UIStateBinder)(((Item_CommonItem_1Base)(this)).u_ComIsUnknown)).ApplyState((((((CItemConf)(_data)).Id == 1101000009) ? ((byte)1) : ((byte)0))) != 0);
					((Item_CommonItem_1)(this)).SetQualityColor(((int)((CItemConf)(_data)).Quality));
					return;
				case 3:
					item_CommonItem_ = item_CommonItem_2;
					obj = ((BagItemData)(bagItemData)).ItemConf;
					goto IL_01ec;
				case 6:
					item_CommonItem_3._data = (CItemConf)data;
					num = ((_data != null) ? 0 : 2);
					continue;
				case 4:
					((TMP_Text)(((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)("");
					goto IL_0114;
				case 1:
					item_CommonItem_ = item_CommonItem_2;
					obj = null;
					goto IL_01ec;
				case 7:
					((TMP_Text)(((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)($"{((BagItemData)(bagItemData)).DisplayCount}");
					goto IL_0189;
				case 8:
					{
						((Item_CommonItem_1)(this)).SetQualityColor((1));
						return;
					}
					IL_0189:
					num = 9;
					continue;
					IL_0114:
					num = 8;
					continue;
					IL_01ec:
					data = obj;
					item_CommonItem_3 = item_CommonItem_;
					num = 6;
					continue;
				}
				_showTips = showTips;
				((Item_CommonItem_1)(this)).SetSelected((((byte)(0))) != 0);
				_bagItemData = bagItemData;
				if (bagItemData == null)
				{
					item_CommonItem_2 = this;
					num = 1;
				}
				else
				{
					item_CommonItem_2 = this;
					num = 3;
				}
			}
		}

		public void UpdateData(int itemId, int count, bool isSelected = false, bool supportSelect = true, bool showTips = true, bool showTotalCount = true)
		{
			int num = 4;
			long num3 = default;
			GameObject gameObject4 = default;
			GameObject gameObject3 = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			CItemConf cItemConf = default;
			TextMeshProUGUI textMeshProUGUI7 = default;
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj = default;
			BackpackComponent backpackComponent = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject2;
				int num4;
				TextMeshProUGUI textMeshProUGUI4;
				string text2;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				switch (num)
				{
				case 16:
					num = ((count > num3) ? 13 : 17);
					break;
				case 7:
					gameObject2 = gameObject4;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0333;
				case 3:
					gameObject2 = gameObject3;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0333;
				case 5:
					textMeshProUGUI4 = textMeshProUGUI5;
					text2 = "";
					goto IL_0385;
				case 8:
				{
					GameObject gameObject5 = gameObject4;
					if (num3 > 0)
					{
						gameObject3 = gameObject5;
						num = 9;
					}
					else
					{
						gameObject3 = gameObject5;
						num = 3;
					}
					break;
				}
				case 9:
					gameObject2 = gameObject3;
					num4 = ((num3 < count) ? 1 : 0);
					goto IL_0333;
				case 18:
				{
					TextMeshProUGUI textMeshProUGUI8 = ((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI;
					if (((CItemConf)(cItemConf)).Type != (EItemType)5)
					{
						textMeshProUGUI5 = textMeshProUGUI8;
						num = 14;
					}
					else
					{
						textMeshProUGUI5 = textMeshProUGUI8;
						num = 5;
					}
					break;
				}
				case 10:
					((TMP_Text)(textMeshProUGUI7)).text = (string)(obj2);
					goto IL_02ca;
				case 17:
				{
					TextMeshProUGUI textMeshProUGUI6 = ((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI;
					if (!showTotalCount)
					{
						textMeshProUGUI2 = textMeshProUGUI6;
						num = 0;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI6;
						num = 1;
					}
					break;
				}
				case 14:
					textMeshProUGUI4 = textMeshProUGUI5;
					text2 = ZString.Format((string)("<color=#FF0000>0</color>/{0}"), (count));
					goto IL_0385;
				case 11:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj);
					goto IL_02ca;
				case 6:
				{
					_supportSelect = supportSelect;
					num3 = ((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((itemId));
					GameObject gameObject6 = ((UnityEngine.Component)(((Item_CommonItem_1Base)(this)).u_ComRedPointRectTransform)).gameObject;
					if (((CItemConf)(cItemConf)).Type == (EItemType)5)
					{
						gameObject4 = gameObject6;
						num = 7;
					}
					else
					{
						gameObject4 = gameObject6;
						num = 8;
					}
					break;
				}
				case 1:
					textMeshProUGUI = textMeshProUGUI2;
					text = ZString.Format((string)("{0}/{1}"), (num3), (count));
					goto IL_035c;
				case 12:
					_data = cItemConf;
					backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
					if (backpackComponent == null)
					{
						return;
					}
					num = 6;
					break;
				default:
					_showTips = showTips;
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).Get((itemId));
					if (cItemConf == null)
					{
						return;
					}
					num = 12;
					break;
				case 13:
					((TMP_Text)(((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("<color=#FF0000>{0}</color>/{1}"), (num3), (count)));
					goto IL_02ca;
				case 2:
					((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
					((ETTask)(((Image)(((Item_CommonItem_1Base)(this)).u_ComImg_ItemImage)).SetImageSpriteByIconStr((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					num = ((num3 > ExprUtility.Multiply((-1691519837), (0))) ? 16 : 18);
					break;
				case 0:
					textMeshProUGUI = textMeshProUGUI2;
					text = ZString.Format((string)("{0}"), (count));
					goto IL_035c;
				case 15:
					{
						((Item_CommonItem_1)(this)).SetQualityColor(((int)((CItemConf)(cItemConf)).Quality));
						((GameObject)(((UnityEngine.Component)(((Item_CommonItem_1Base)(this)).u_ComSelectedImage)).gameObject)).SetActive(((isSelected ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_035c:
					obj = text;
					textMeshProUGUI3 = textMeshProUGUI;
					num = 11;
					break;
					IL_0333:
					num2 = num4;
					gameObject = gameObject2;
					num = 2;
					break;
					IL_0385:
					obj2 = text2;
					textMeshProUGUI7 = textMeshProUGUI4;
					num = 10;
					break;
					IL_02ca:
					num = 15;
					break;
				}
			}
		}

		public void UpdateRewardData(int itemId, int count)
		{
			int num = 4;
			TextMeshProUGUI textMeshProUGUI3 = default;
			CItemConf cItemConf = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = count.ToString();
					goto IL_011c;
				case 0:
				{
					_data = cItemConf;
					((ETTask)(((Image)(((Item_CommonItem_1Base)(this)).u_ComImg_ItemImage)).SetImageSpriteByIconStr((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					TextMeshProUGUI textMeshProUGUI4 = ((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI;
					if (((CItemConf)(cItemConf)).Type != (EItemType)5)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 3;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 1;
					}
					break;
				}
				default:
					_showTips = (byte)(1) != 0;
					_supportSelect = (byte)(0) != 0;
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
					if (cItemConf == null)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_011c;
				case 2:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((GameObject)(((UnityEngine.Component)(((Item_CommonItem_1Base)(this)).u_ComSelectedImage)).gameObject)).SetActive((((byte)(0))) != 0);
						((GameObject)(((UnityEngine.Component)(((Item_CommonItem_1Base)(this)).u_ComRedPointRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						((Item_CommonItem_1)(this)).SetQualityColor(((int)((CItemConf)(cItemConf)).Quality));
						return;
					}
					IL_011c:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 2;
					break;
				}
			}
		}

		public void UpdateDormFavorData(int itemId, int count, bool showTips = true, bool supportSelect = false)
		{
			int num = 0;
			CItemConf cItemConf = default;
			while (true)
			{
				switch (num)
				{
				default:
					_showTips = showTips;
					_supportSelect = supportSelect;
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).Get((itemId));
					if (cItemConf == null)
					{
						return;
					}
					break;
				case 1:
					_data = cItemConf;
					((ETTask)(((Image)(((Item_CommonItem_1Base)(this)).u_ComImg_ItemImage)).SetImageSpriteByIconStr((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					((TMP_Text)(((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(count.ToString());
					((Item_CommonItem_1)(this)).SetQualityColor(((int)((CItemConf)(cItemConf)).Quality));
					return;
				}
				num = 1;
			}
		}

		public void HideDormRewardMarks()
		{
			_hideCornerMark = (byte)(1) != 0;
			((Item_CommonItem_1)(this)).ApplyCornerMark();
		}

		private void ApplyCornerMark()
		{
			int num = 4;
			Transform transform = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					transform = (Transform)obj;
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				case 7:
					((GameObject)(((UnityEngine.Component)(((Item_CommonItem_1Base)(this)).u_ComRedPointRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_017b;
				case 3:
					obj2 = ((Transform)(OwnerRectTransform)).Find((string)("Deco"));
					break;
				case 8:
					if ((UnityEngine.Object)(((Item_CommonItem_1Base)(this)).u_ComRedPointRectTransform) != (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_017b;
				case 2:
					if (!(UnityEngine.Object)(OwnerRectTransform) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						break;
					}
					num = 3;
					continue;
				case 0:
					((GameObject)(((UnityEngine.Component)(((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_008c;
				default:
					if (_hideCornerMark)
					{
						num = 6;
						continue;
					}
					return;
				case 6:
					if ((UnityEngine.Object)(((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_008c;
				case 1:
					{
						((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_008c:
					num = 8;
					continue;
					IL_017b:
					num = 2;
					continue;
				}
				obj = obj2;
				num = 5;
			}
		}

		public void UpdateDormStyleData(int itemId, bool showTips = false)
		{
			int num = 1;
			CItemConf cItemConf = default;
			while (true)
			{
				switch (num)
				{
				default:
					_showTips = showTips;
					_supportSelect = (byte)(0) != 0;
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
					if (cItemConf == null)
					{
						return;
					}
					break;
				case 0:
					_data = cItemConf;
					((ETTask)(((Image)(((Item_CommonItem_1Base)(this)).u_ComImg_ItemImage)).SetImageSpriteByIconStr((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					((GameObject)(((UnityEngine.Component)(((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((Item_CommonItem_1)(this)).SetQualityColor(((int)((CItemConf)(cItemConf)).Quality));
					return;
				}
				num = 0;
			}
		}

		public void HideRedPoint()
		{
			int num = 1;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
				RectTransform rectTransform2 = ((Item_CommonItem_1Base)(this)).u_ComRedPointRectTransform;
				if ((object)rectTransform2 == null)
				{
					rectTransform = rectTransform2;
					num = 0;
				}
				else
				{
					rectTransform = rectTransform2;
					num = 2;
				}
			}
		}

		private void SetQualityColor(int qualityValue)
		{
			int num2 = default;
						goto __obf_state_1227_default;
			__obf_state_1227_2:
				if (num2 <= 4)
				{
					goto IL_0073;
				}
				goto IL_007b;
			__obf_state_1227_default:
				if ((UnityEngine.Object)(((Item_CommonItem_1Base)(this)).u_ComItemRarity) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1227_4;
			__obf_state_1227_1:
				num2 = 0;
				goto IL_0073;
			__obf_state_1227_4:
				num2 = qualityValue - (1);
				if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1227_2;
				}
				goto IL_007b;
			__obf_state_1227_3:
				{
					((UIStateBinder)(((Item_CommonItem_1Base)(this)).u_ComItemRarity)).ApplyState((num2));
					return;
				}
			IL_007b:
				goto __obf_state_1227_1;
			IL_0073:
				goto __obf_state_1227_3;


		}

		public void ShowItemTips()
		{
			((Item_CommonItem_1)(this)).OpenTips();
		}

		private void OpenTips()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_data == null)
					{
						return;
					}
					break;
				case 1:
					UITipsPanelHelper.ShowItemTips((RectTransform)(OwnerRectTransform), (((CItemConf)(_data)).Id), (TipsAlignCorner)(1), (TipsAlignDir)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (default));
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<LoadItemIconWithValidation>d__23))]
		private unsafe ETTask LoadItemIconWithValidation()
		{
			<LoadItemIconWithValidation>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private Icon GetValidIconConfig()
		{
			int num = 3;
			CItemConf cItemConf = default;
			string text = default;
			object obj2 = default;
			Icon icon = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_00c6;
				case 4:
					obj = ((CItemConf)(cItemConf)).ItemIconName;
					goto IL_00c6;
				case 1:
					text = (string)obj2;
					if (string.IsNullOrEmpty(text))
					{
						return null;
					}
					num = 5;
					continue;
				case 5:
					icon = ((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).GetByName((string)(text));
					if (icon != null)
					{
						num = 2;
						continue;
					}
					goto IL_0044;
				case 2:
					{
						if (string.IsNullOrEmpty(((Icon)(icon)).Path))
						{
							goto IL_0044;
						}
						return icon;
					}
					IL_0044:
					return null;
					IL_00c6:
					obj2 = obj;
					num = 1;
					continue;
				}
				CItemConf data = _data;
				if (data == null)
				{
					cItemConf = data;
					num = 0;
				}
				else
				{
					cItemConf = data;
					num = 4;
				}
			}
		}

		private bool IsDataStillValid(int expectedItemId, string expectedIconName)
		{
						goto __obf_state_1228_default;
			__obf_state_1228_2:
				if (_data != null)
				{
					goto __obf_state_1228_0;
				}
				goto IL_0075;
			__obf_state_1228_default:
				if ((UnityEngine.Object)(((Item_CommonItem_1Base)(this)).u_ComImg_ItemImage) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1228_2;
				}
				goto IL_0075;
			__obf_state_1228_4:
				return ((CItemConf)(_data)).ItemIconName == expectedIconName;
			__obf_state_1228_0:
				if (((CItemConf)(_data)).Id == expectedItemId)
				{
					goto __obf_state_1228_4;
				}
				goto IL_0075;
			__obf_state_1228_3:
				{
					return (byte)(0) != 0;
				}
			IL_0075:
				goto __obf_state_1228_3;


		}

		private void ClearIconImage()
		{
						goto __obf_state_1229_default;
			__obf_state_1229_2:
				if ((UnityEngine.Object)(((Image)(((Item_CommonItem_1Base)(this)).u_ComImg_ItemImage)).sprite) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1229_1;
				}
				return;
			__obf_state_1229_1:
				((Image)(((Item_CommonItem_1Base)(this)).u_ComImg_ItemImage)).sprite = (Sprite)(null);
				return;
			__obf_state_1229_default:
				if ((UnityEngine.Object)(((Item_CommonItem_1Base)(this)).u_ComImg_ItemImage) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1229_2;
				}
				return;


		}

		public void SetSelected(bool selected)
		{
						goto __obf_state_1230_default;
			__obf_state_1230_3:
				((Item_CommonItem_1)(_currentSelectedItem)).SetSelected((((byte)(0))) != 0);
				goto IL_0068;
			__obf_state_1230_5:
				if (_currentSelectedItem == this)
				{
					_currentSelectedItem = null;
				}
				return;
			__obf_state_1230_1:
				if (_currentSelectedItem != this)
				{
					goto __obf_state_1230_3;
				}
				goto IL_0068;
			__obf_state_1230_default:
				if ((UnityEngine.Object)(OwnerRectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1230_4;
			__obf_state_1230_2:
				_currentSelectedItem = this;
				return;
			__obf_state_1230_4:
				if ((UnityEngine.Object)(((UnityEngine.Component)(OwnerRectTransform)).gameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1230_6;
			__obf_state_1230_6:
				{
					_isSelected = selected;
					((Item_CommonItem_1)(this)).UpdateBorderUI();
					if (selected)
					{
						if (_currentSelectedItem != null)
						{
							goto __obf_state_1230_1;
						}
						goto IL_0068;
					}
					goto __obf_state_1230_5;
				}
			IL_0068:
				goto __obf_state_1230_2;


		}

		public int GetItemId()
		{
			int num = 0;
			CItemConf cItemConf = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return ((CItemConf)(cItemConf)).Id;
				}
				CItemConf data = _data;
				if (data == null)
				{
					cItemConf = data;
					num = 2;
				}
				else
				{
					cItemConf = data;
					num = 1;
				}
			}
		}

		private void UpdateBorderUI()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_CommonItem_1Base)(this)).u_ComSelectedImage) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(((Item_CommonItem_1Base)(this)).u_ComSelectedImage)).gameObject)).SetActive(((_isSelected ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		protected override void Initialize()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_CommonItem_1Base)(this)).u_ComSelectedImage) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Item_CommonItem_1Base)(this)).u_ComSelectedImage)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
						goto __obf_state_1231_default;
			__obf_state_1231_0:
				((Behaviour)(((Item_CommonItem_1Base)(this)).u_ComItem_CommonItem_1Animator)).enabled = (((byte)(1))) != 0;
				((Animator)(((Item_CommonItem_1Base)(this)).u_ComItem_CommonItem_1Animator)).Rebind();
				((Animator)(((Item_CommonItem_1Base)(this)).u_ComItem_CommonItem_1Animator)).Update((1913848805));
				goto IL_0095;
			__obf_state_1231_default:
				if ((UnityEngine.Object)(((Item_CommonItem_1Base)(this)).u_ComItem_CommonItem_1Animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1231_0;
				}
				goto IL_0095;
			__obf_state_1231_2:
				{
					((Item_CommonItem_1)(this)).ApplyCornerMark();
					return;
				}
			IL_0095:
				goto __obf_state_1231_2;


		}

		protected override void OnDisable()
		{
						goto __obf_state_1232_default;
			__obf_state_1232_1:
				((Item_CommonItem_1)(this)).SetSelected((((byte)(0))) != 0);
				_onSelectedCallback = null;
				_clickOverride = null;
				if ((UnityEngine.Object)(((Item_CommonItem_1Base)(this)).u_ComItem_CommonItem_1Animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1232_2;
				}
				return;
			__obf_state_1232_default:
				if (_currentSelectedItem == this)
				{
					_currentSelectedItem = null;
				}
				goto __obf_state_1232_1;
			__obf_state_1232_2:
				((Animator)(((Item_CommonItem_1Base)(this)).u_ComItem_CommonItem_1Animator)).Rebind();
				((Animator)(((Item_CommonItem_1Base)(this)).u_ComItem_CommonItem_1Animator)).Update((1913848805));
				return;


		}

		public void OnRelease()
		{
			int num = 0;
			Transform transform = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					_bagItemData = null;
					_data = null;
					_isSelected = (byte)(0) != 0;
					_onSelectedCallback = null;
					_clickOverride = null;
					_hideCornerMark = (byte)(0) != 0;
					if ((UnityEngine.Object)(((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00eb;
				case 2:
					obj = ((Transform)(OwnerRectTransform)).Find((string)("Deco"));
					goto IL_0182;
				case 6:
					((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_015c;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((Item_CommonItem_1Base)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)("");
					goto IL_00eb;
				case 5:
					transform = (Transform)obj2;
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_015c;
				case 3:
					if ((UnityEngine.Object)(OwnerRectTransform) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					obj = null;
					goto IL_0182;
				case 4:
					{
						((Item_CommonItem_1)(this)).ClearIconImage();
						((Item_CommonItem_1)(this)).SetSelected((((byte)(0))) != 0);
						((Item_CommonItem_1)(this)).SetQualityColor((1));
						return;
					}
					IL_0182:
					obj2 = obj;
					num = 5;
					break;
					IL_00eb:
					num = 3;
					break;
					IL_015c:
					num = 4;
					break;
				}
			}
		}

		public void SnapShowAnimation()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_CommonItem_1Base)(this)).u_ComItem_CommonItem_1Animator) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((Animator)(((Item_CommonItem_1Base)(this)).u_ComItem_CommonItem_1Animator)).Play((ShowAnimHash), (0), (1908845755));
					((Animator)(((Item_CommonItem_1Base)(this)).u_ComItem_CommonItem_1Animator)).Update((1913848805));
					return;
				}
				num = 0;
			}
		}

		public void PlayHideAnimation()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_CommonItem_1Base)(this)).u_ComItem_CommonItem_1Animator) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((Animator)(((Item_CommonItem_1Base)(this)).u_ComItem_CommonItem_1Animator)).PlayAnimation((string)("UI_Item_CommonItem_1_Hide"));
					return;
				}
				num = 1;
			}
		}

		protected override void OnEventLongPressAction()
		{
		}

		protected override void OnEventImg_ItemBtnAction()
		{
			int num = 10;
			Action<CItemConf, Item_CommonItem_1> action = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					_clickOverride();
					return;
				case 8:
					action(_data, this);
					goto case 3;
				case 2:
					if (!_supportSelect)
					{
						return;
					}
					num = 11;
					break;
				case 5:
				{
					Action<CItemConf, Item_CommonItem_1> onSelectedCallback = _onSelectedCallback;
					if (onSelectedCallback == null)
					{
						action = onSelectedCallback;
						num = 3;
					}
					else
					{
						action = onSelectedCallback;
						num = 8;
					}
					break;
				}
				case 3:
					num = 0;
					break;
				case 6:
					((Item_CommonItem_1)(this)).OpenTips();
					goto IL_01e0;
				case 11:
					if (_currentSelectedItem != this)
					{
						if (_currentSelectedItem != null)
						{
							num = 4;
							break;
						}
						goto IL_00a6;
					}
					return;
				default:
					num = ((_clickOverride == null) ? 7 : 9);
					break;
				case 0:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_BagItemSelected
					{
						ItemConf = _data,
						ItemId = ((CItemConf)(_data)).Id,
						Pos = ((BagItemData)(_bagItemData)).Pos,
						FromClick = ((byte)(1) != 0)
					}));
					return;
				case 4:
					((Item_CommonItem_1)(_currentSelectedItem)).SetSelected((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00a6;
				case 1:
					((Item_CommonItem_1)(this)).SetSelected((((byte)(1))) != 0);
					_currentSelectedItem = this;
					if (_data != null)
					{
						num = 5;
						break;
					}
					return;
				case 7:
					{
						if (_showTips)
						{
							num = 6;
							break;
						}
						goto IL_01e0;
					}
					IL_01e0:
					num = 2;
					break;
					IL_00a6:
					num = 1;
					break;
				}
			}
		}
	}
}
