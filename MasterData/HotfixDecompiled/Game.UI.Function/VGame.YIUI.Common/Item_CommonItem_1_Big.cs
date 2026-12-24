namespace VGame.YIUI.Common
{
	public sealed class Item_CommonItem_1_Big : Item_CommonItem_1_BigBase, IUIBasePoolable
	{
		private CItemConf _itemConf;

		private System.Action _itemClick;

		public void SetItemClick(System.Action action)
		{
			_itemClick = action;
		}

		public void OnRelease()
		{
			Behaviour[] array = default;
			int num2 = default;
						goto __obf_state_1233_default;
			__obf_state_1233_1:
				((Behaviour)(array[num2])).enabled = (((byte)(1))) != 0;
				goto IL_0026;
			__obf_state_1233_2:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0072;
			__obf_state_1233_4:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_1233_3;
			__obf_state_1233_default:
				_itemClick = null;
				_itemConf = null;
				array = ((GameObject)(OwnerGameObject)).GetComponents<Behaviour>();
				num2 = 0;
				goto IL_0072;
			__obf_state_1233_3:
				if ((UnityEngine.Object)(array[num2]) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1233_5;
				}
				goto IL_0026;
			__obf_state_1233_5:
				{
					if (!((Behaviour)(array[num2])).enabled)
					{
						goto __obf_state_1233_1;
					}
					goto IL_0026;
				}
			IL_0072:
				goto __obf_state_1233_4;
			IL_0026:
				goto __obf_state_1233_2;


		}

		public void SetClickSoundId(int soundId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Item_CommonItem_1_BigBase)(this)).u_ComItem_CommonItem_1UIButton.btnAudioId = soundId;
					return;
				}
				if ((UnityEngine.Object)(((Item_CommonItem_1_BigBase)(this)).u_ComItem_CommonItem_1UIButton) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void UpdateRewardData(int itemId, int count)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_itemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
					if (_itemConf == null)
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((Image)(((Item_CommonItem_1_BigBase)(this)).u_ComImg_ItemImage)).SetImageSpriteByIconStr((string)(((CItemConf)(_itemConf)).ItemIconName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					((TMP_Text)(((Item_CommonItem_1_BigBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(count.ToString());
					((Item_CommonItem_1_Big)(this)).SetQualityColor(((int)((CItemConf)(_itemConf)).Quality));
					((GameObject)(((UnityEngine.Component)(((Item_CommonItem_1_BigBase)(this)).u_ComSelectedImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_CommonItem_1_BigBase)(this)).u_ComRedPointRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void SetCommissionReward(int itemId, int count)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_itemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
					if (_itemConf == null)
					{
						return;
					}
					break;
				case 0:
				{
					((ETTask)(((Image)(((Item_CommonItem_1_BigBase)(this)).u_ComImg_ItemImage)).SetImageSpriteByIconStr((string)(((CItemConf)(_itemConf)).ItemIconName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((TMP_Text)(((Item_CommonItem_1_BigBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(count.ToString());
					((GameObject)(((UnityEngine.Component)(((Item_CommonItem_1_BigBase)(this)).u_ComSelectedImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_CommonItem_1_BigBase)(this)).u_ComRedPointRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					int num2 = (int)(((CItemConf)(_itemConf)).Quality - (1));
					((UIStateBinder)(((Item_CommonItem_1_BigBase)(this)).u_ComItemRarity)).ApplyState((num2));
					return;
				}
				}
				num = 0;
			}
		}

		public void SetData(int itemId, int needCount)
		{
			int num = 0;
			int num2 = default;
			BackpackComponent backpackComponent = default;
			Scene scene = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				object obj2;
				TextMeshProUGUI textMeshProUGUI4;
				string text;
				switch (num)
				{
				case 7:
					num2 = (int)((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((itemId));
					goto IL_0039;
				case 2:
					obj2 = null;
					goto IL_01a6;
				case 3:
				{
					((ETTask)(((Image)(((Item_CommonItem_1_BigBase)(this)).u_ComImg_ItemImage)).SetImageSpriteByIconStr((string)(((CItemConf)(_itemConf)).ItemIconName), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((Item_CommonItem_1_Big)(this)).SetQualityColor(((int)((CItemConf)(_itemConf)).Quality));
					num2 = 0;
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 2;
					}
					else
					{
						scene = clientScene;
						num = 6;
					}
					break;
				}
				case 1:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = ZString.Format((string)("<color=#FF0000>{0}</color>/{1}"), (num2), (needCount));
					goto IL_01cd;
				case 6:
					obj2 = ((Entity)(scene)).BackpackComp();
					goto IL_01a6;
				case 5:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = ZString.Format((string)("{0}/{1}"), (num2), (needCount));
					goto IL_01cd;
				case 8:
					backpackComponent = (BackpackComponent)obj3;
					if (backpackComponent != null)
					{
						num = 7;
						break;
					}
					goto IL_0039;
				case 4:
				{
					TextMeshProUGUI textMeshProUGUI2 = ((Item_CommonItem_1_BigBase)(this)).u_ComTxt_NumTextMeshProUGUI;
					if (num2 < needCount)
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 1;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 5;
					}
					break;
				}
				default:
					_itemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
					if (_itemConf == null)
					{
						return;
					}
					num = 3;
					break;
				case 9:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((GameObject)(((UnityEngine.Component)(((Item_CommonItem_1_BigBase)(this)).u_ComSelectedImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((GameObject)(((UnityEngine.Component)(((Item_CommonItem_1_BigBase)(this)).u_ComRedPointRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_0039:
					num = 4;
					break;
					IL_01a6:
					obj3 = obj2;
					num = 8;
					break;
					IL_01cd:
					obj = text;
					textMeshProUGUI = textMeshProUGUI4;
					num = 9;
					break;
				}
			}
		}

		public bool IsCountEnough(int needCount)
		{
			int num = 6;
			Scene scene = default;
			BackpackComponent backpackComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 0:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 5;
					}
					else
					{
						scene = clientScene;
						num = 3;
					}
					break;
				}
				case 2:
					backpackComponent = (BackpackComponent)obj2;
					num = ((backpackComponent == null) ? 7 : 1);
					break;
				case 5:
					obj = null;
					goto IL_00b9;
				default:
					num = ((_itemConf != null) ? 0 : 4);
					break;
				case 3:
					obj = ((Entity)(scene)).BackpackComp();
					goto IL_00b9;
				case 7:
					return (byte)(0) != 0;
				case 1:
					{
						return ((((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((((CItemConf)(_itemConf)).Id)) < needCount) ? 1 : 0) == 0;
					}
					IL_00b9:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}

		protected override void OnEventImg_ItemBtnAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_itemConf == null)
					{
						return;
					}
					num = 3;
					break;
				case 2:
					_itemClick();
					return;
				default:
					num = ((_itemClick != null) ? 2 : 1);
					break;
				case 3:
					UITipsPanelHelper.ShowItemTips((RectTransform)(OwnerRectTransform), (((CItemConf)(_itemConf)).Id), (TipsAlignCorner)(1), (TipsAlignDir)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (default));
					return;
				}
			}
		}

		protected override void OnEventLongPressAction()
		{
		}

		public void UpdateDormFavorData(int itemId, int count)
		{
			int num = 0;
			CItemConf cItemConf = default;
			while (true)
			{
				switch (num)
				{
				default:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).Get((itemId));
					if (cItemConf == null)
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((Image)(((Item_CommonItem_1_BigBase)(this)).u_ComImg_ItemImage)).SetImageSpriteByIconStr((string)(((CItemConf)(cItemConf)).ItemIconName), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					((TMP_Text)(((Item_CommonItem_1_BigBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(count.ToString());
					((Item_CommonItem_1_Big)(this)).SetQualityColor(((int)((CItemConf)(cItemConf)).Quality));
					return;
				}
				num = 1;
			}
		}

		private void SetQualityColor(int qualityValue)
		{
			int num2 = default;
						goto __obf_state_1234_default;
			__obf_state_1234_default:
				if (!(UnityEngine.Object)(((Item_CommonItem_1_BigBase)(this)).u_ComItemRarity) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1234_0;
				}
				return;
			__obf_state_1234_3:
				if (num2 <= 4)
				{
					goto IL_002a;
				}
				goto IL_0073;
			__obf_state_1234_2:
				num2 = 0;
				goto IL_002a;
			__obf_state_1234_0:
				num2 = ExprUtility.Subtract((qualityValue), (1));
				if (num2 >= 0)
				{
					goto __obf_state_1234_3;
				}
				goto IL_0073;
			__obf_state_1234_1:
				{
					((UIStateBinder)(((Item_CommonItem_1_BigBase)(this)).u_ComItemRarity)).ApplyState((num2));
					return;
				}
			IL_0073:
				goto __obf_state_1234_2;
			IL_002a:
				goto __obf_state_1234_1;


		}
	}
}
