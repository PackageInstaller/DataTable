namespace VGame.YIUI.Common
{
	public sealed class Item_CommonItem_2_Big : Item_CommonItem_2_BigBase
	{
		private int _itemId;

		private bool _selected;

		private bool _showtips = (byte)(1) != 0;

		private Action<int> _action;

		private ReceiveRewardItemData _itemData;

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

		protected override void OnEventImg_ItemBtnAction()
		{
			int num = 1;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_itemData == null)
					{
						return;
					}
					num = 2;
					continue;
				case 4:
					if (!_showtips)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					num = 4;
					continue;
				case 5:
					action(_itemId);
					goto case 3;
				case 2:
					((Item_CommonItem_2_Big)(this)).OpenTips();
					return;
				}
				Action<int> action2 = _action;
				if (action2 == null)
				{
					action = action2;
					num = 3;
				}
				else
				{
					action = action2;
					num = 5;
				}
			}
		}

		protected override void OnEventLongPressAction()
		{
		}

		public void UpdateInfoAndDesc(int itemId, string name, string icon, int value, string des, bool showTips = true, Action<int> action = null)
		{
						goto __obf_state_1237_default;
			__obf_state_1237_default:
				_itemId = itemId;
				((TMP_Text)(((Item_CommonItem_2_BigBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(name);
				((ETTask)(((Image)(((Item_CommonItem_2_BigBase)(this)).u_ComImg_ItemImage)).SetImageSpriteByIconStr((string)(icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
				((TMP_Text)(((Item_CommonItem_2_BigBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(value.ToString());
				_showtips = showTips;
				((Item_CommonItem_2_Big)(this)).SetQualityColor((itemId));
				if (_itemData == null)
				{
					goto __obf_state_1237_0;
				}
				goto IL_001a;
			__obf_state_1237_0:
				_itemData = new ReceiveRewardItemData();
				goto IL_001a;
			__obf_state_1237_2:
				{
					_itemData.RewardID = itemId;
					_itemData.RewardName = name;
					_itemData.RewardDesc = des;
					return;
				}
			IL_001a:
				goto __obf_state_1237_2;


		}

		public void OnRelease()
		{
			_action = null;
		}

		public void PlayHideAnimation()
		{
			((Animator)(((Item_CommonItem_2_BigBase)(this)).u_ComItem_CommonItem_1Animator)).PlayAnimation((string)(UIAnimNameDefine.Hide));
		}

		public void UpdateSelect(int itemId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Item_CommonItem_2_Big)(this)).OnSetSelectedState();
					return;
				default:
					num = ((_itemId == itemId) ? 0 : 2);
					break;
				case 2:
					((Item_CommonItem_2_Big)(this)).OnSetNormalState();
					return;
				}
			}
		}

		private void OnSetNormalState()
		{
			_selected = (byte)(0) != 0;
			((GameObject)(((UnityEngine.Component)(((Item_CommonItem_2_BigBase)(this)).u_ComSelectedRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void OnSetSelectedState()
		{
			_selected = (byte)(1) != 0;
			((GameObject)(((UnityEngine.Component)(((Item_CommonItem_2_BigBase)(this)).u_ComSelectedRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
		}

		private void SetQualityColor(int itemId)
		{
			int num2 = default;
			CItemConf cItemConf = default;
						goto __obf_state_1238_default;
			__obf_state_1238_0:
				if (num2 <= 4)
				{
					goto IL_003a;
				}
				goto IL_0084;
			__obf_state_1238_default:
				cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
				if (!(UnityEngine.Object)(((Item_CommonItem_2_BigBase)(this)).u_ComItemRarity) == (UnityEngine.Object)(null) && cItemConf != null)
				{
					goto __obf_state_1238_1;
				}
				return;
			__obf_state_1238_2:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_003a;
			__obf_state_1238_1:
				num2 = (int)(((CItemConf)(cItemConf)).Quality - (1));
				if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1238_0;
				}
				goto IL_0084;
			__obf_state_1238_4:
				{
					((UIStateBinder)(((Item_CommonItem_2_BigBase)(this)).u_ComItemRarity)).ApplyState((num2));
					return;
				}
			IL_0084:
				goto __obf_state_1238_2;
			IL_003a:
				goto __obf_state_1238_4;


		}

		private void OpenTips()
		{
			int num = 0;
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
				case 1:
					UITipsPanelHelper.ShowItemTips((RectTransform)(OwnerRectTransform), (_itemData.RewardID), (string)(_itemData.RewardName), (string)(_itemData.RewardDesc), (TipsAlignCorner)(1), (TipsAlignDir)(0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (default));
					return;
				}
				num = 1;
			}
		}
	}
}
