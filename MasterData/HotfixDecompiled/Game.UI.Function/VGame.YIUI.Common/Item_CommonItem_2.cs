namespace VGame.YIUI.Common
{
	public sealed class Item_CommonItem_2 : Item_CommonItem_2Base, IUIBasePoolable, IHideAnimatable
	{
		private int _itemId;

		private bool _selected;

		private bool _showtips = (byte)(1) != 0;

		private Action<int> _action;

		private ReceiveRewardItemData _itemData;

		protected override void Initialize()
		{
		}

		public void UpdateInfoAndDesc(int itemId, string name, string icon, int value, string des, bool showTips = true, Action<int> action = null)
		{
						goto __obf_state_1235_default;
			__obf_state_1235_default:
				_itemId = itemId;
				((TMP_Text)(((Item_CommonItem_2Base)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(name);
				((ETTask)(((Image)(((Item_CommonItem_2Base)(this)).u_ComImg_ItemImage)).SetImageSpriteByIconStr((string)(icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
				((TMP_Text)(((Item_CommonItem_2Base)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(value.ToString());
				_showtips = showTips;
				((Item_CommonItem_2)(this)).SetQualityColor((itemId));
				if (_itemData == null)
				{
					goto __obf_state_1235_1;
				}
				goto IL_00d3;
			__obf_state_1235_1:
				_itemData = new ReceiveRewardItemData();
				goto IL_00d3;
			__obf_state_1235_2:
				{
					_itemData.RewardID = itemId;
					_itemData.RewardName = name;
					_itemData.RewardDesc = des;
					return;
				}
			IL_00d3:
				goto __obf_state_1235_2;


		}

		public void UpdateSelect(int itemId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_itemId == itemId) ? 1 : 2);
					break;
				case 1:
					((Item_CommonItem_2)(this)).OnSetSelectedState();
					return;
				case 2:
					((Item_CommonItem_2)(this)).OnSetNormalState();
					return;
				}
			}
		}

		private void OnSetNormalState()
		{
			_selected = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((GameObject)(((UnityEngine.Component)(((Item_CommonItem_2Base)(this)).u_ComSelectedRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		private void OnSetSelectedState()
		{
			_selected = (byte)(1) != 0;
			((GameObject)(((UnityEngine.Component)(((Item_CommonItem_2Base)(this)).u_ComSelectedRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void SetQualityColor(int itemId)
		{
			int num2 = default;
			CItemConf cItemConf = default;
						goto __obf_state_1236_default;
			__obf_state_1236_0:
				if (num2 <= 4)
				{
					goto IL_003a;
				}
				goto IL_00da;
			__obf_state_1236_3:
				num2 = (int)(((CItemConf)(cItemConf)).Quality - (1));
				if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1236_0;
				}
				goto IL_00da;
			__obf_state_1236_default:
				cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
				if ((UnityEngine.Object)(((Item_CommonItem_2Base)(this)).u_ComItemRarity) == (UnityEngine.Object)(null) || cItemConf == null)
				{
					return;
				}
				goto __obf_state_1236_3;
			__obf_state_1236_2:
				num2 = 0;
				goto IL_003a;
			__obf_state_1236_4:
				{
					((UIStateBinder)(((Item_CommonItem_2Base)(this)).u_ComItemRarity)).ApplyState((num2));
					return;
				}
			IL_00da:
				goto __obf_state_1236_2;
			IL_003a:
				goto __obf_state_1236_4;


		}

		public void OnRelease()
		{
			_action = null;
		}

		public void PlayHideAnimation()
		{
			((Animator)(((Item_CommonItem_2Base)(this)).u_ComItem_CommonItem_2Animator)).PlayAnimation((string)(UIAnimNameDefine.Hide));
		}

		private void OpenTips()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_itemData == null)
					{
						return;
					}
					break;
				case 0:
					UITipsPanelHelper.ShowItemTips((RectTransform)(OwnerRectTransform), (_itemData.RewardID), (string)(_itemData.RewardName), (string)(_itemData.RewardDesc), (TipsAlignCorner)(1), (TipsAlignDir)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (default));
					return;
				}
				num = 0;
			}
		}

		protected override void OnEventSelectAction()
		{
			int num = 5;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_itemData != null)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					num = 3;
					continue;
				case 3:
					if (!_showtips)
					{
						return;
					}
					num = 0;
					continue;
				case 1:
					action(_itemId);
					goto case 4;
				case 2:
					((Item_CommonItem_2)(this)).OpenTips();
					return;
				}
				Action<int> action2 = _action;
				if (action2 == null)
				{
					action = action2;
					num = 4;
				}
				else
				{
					action = action2;
					num = 1;
				}
			}
		}

		protected override void OnEventLongPressAction()
		{
		}
	}
}
