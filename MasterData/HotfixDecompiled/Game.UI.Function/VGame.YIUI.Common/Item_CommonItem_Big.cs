namespace VGame.YIUI.Common
{
	public sealed class Item_CommonItem_Big : Item_CommonItem_BigBase
	{
		private const int Play_ui_common_click = 9999;

		public Action<int, int> OnTargetNumChange;

		public Func<bool> CheckCanAdd;

		private CItemConf _itemConf;

		private int _itemId;

		private int _ownedCount;

		private int _selectedCount;

		private int _itemClickSoundId;

		protected override void Initialize()
		{
			((GameObject)(((UnityEngine.Component)(((Item_CommonItem_BigBase)(this)).u_ComSelectedRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_CommonItem_BigBase)(this)).u_ComRedPointRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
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
			OnTargetNumChange = null;
			CheckCanAdd = null;
		}

		protected override void OnEventBtnItemAction()
		{
						goto __obf_state_1239_default;
			__obf_state_1239_default:
				if (_itemConf == null)
				{
					return;
				}
				goto __obf_state_1239_1;
			__obf_state_1239_1:
				if (_itemClickSoundId != 0)
				{
					goto __obf_state_1239_2;
				}
				goto IL_001f;
			__obf_state_1239_2:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((_itemClickSoundId), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				goto IL_001f;
			__obf_state_1239_3:
				{
					UITipsPanelHelper.ShowItemTips((RectTransform)(OwnerRectTransform), (((CItemConf)(_itemConf)).Id), (TipsAlignCorner)(ExprUtility.Xor((-2097817526), (-2097817525))), (TipsAlignDir)(0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (default));
					return;
				}
			IL_001f:
				goto __obf_state_1239_3;


		}

		protected override void OnEventBtnAddAction()
		{
			int num = 1;
			Action<int, int> action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					int num4 = ExprUtility.Multiply((-1691519837), (0));
					int num5 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Multiply((-28462129), (567301899))));
					UIHelper.ShowTips((string)("已达到最大等级"), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
				case 0:
				{
					((Item_CommonItem_Big)(this)).RefreshNum((_selectedCount + ExprUtility.Xor((-2097817526), (-2097817525))));
					Action<int, int> onTargetNumChange = OnTargetNumChange;
					if (onTargetNumChange == null)
					{
						action = onTargetNumChange;
						num = 5;
					}
					else
					{
						action = onTargetNumChange;
						num = 7;
					}
					break;
				}
				case 5:
					return;
				case 6:
				{
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((360856503));
					UIHelper.ShowTips((string)("道具数量不足"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					if (CheckCanAdd != null)
					{
						num = 4;
						break;
					}
					goto IL_0031;
				case 4:
					if (!CheckCanAdd())
					{
						num = 3;
						break;
					}
					goto IL_0031;
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					num = ((_selectedCount >= _ownedCount) ? 6 : 2);
					break;
				case 7:
					{
						action(_itemId, _selectedCount);
						return;
					}
					IL_0031:
					num = 0;
					break;
				}
			}
		}

		protected override void OnEventBtnMinusAction()
		{
			int num = 3;
			Action<int, int> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					if (_selectedCount <= 0)
					{
						return;
					}
					num = 0;
					break;
				case 0:
				{
					((Item_CommonItem_Big)(this)).RefreshNum((_selectedCount - (1)));
					Action<int, int> onTargetNumChange = OnTargetNumChange;
					if (onTargetNumChange == null)
					{
						action = onTargetNumChange;
						num = 2;
					}
					else
					{
						action = onTargetNumChange;
						num = 1;
					}
					break;
				}
				case 2:
					return;
				case 1:
					action(_itemId, _selectedCount);
					return;
				}
			}
		}

		public void SetItemClickSoundId(int soundId)
		{
			_itemClickSoundId = soundId;
		}

		public void SetData(int itemId, int ownedCount, int selectedCount)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					_itemId = itemId;
					_ownedCount = ownedCount;
					_itemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
					if (_itemConf == null)
					{
						return;
					}
					break;
				case 1:
				{
					((ETTask)(((Image)(((Item_CommonItem_BigBase)(this)).u_ComBtn_ItemImage)).SetImageSpriteByIconStr((string)(((CItemConf)(_itemConf)).ItemIconName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					((TMP_Text)(((Item_CommonItem_BigBase)(this)).u_ComTxt_NewTextMeshProUGUI)).text = (string)(((CItemConf)(_itemConf)).Name);
					int num2 = ExprUtility.Subtract(((int)((CItemConf)(_itemConf)).Quality), (ExprUtility.Xor((-2097817526), (-2097817525))));
					((Item_CommonItem_BigBase)(this)).ApplyStateItemRarity((Item_CommonItem_BigBase.EItemRarity)(Mathf.Clamp((num2), (0), (ExprUtility.Add((2018297415), (-2018297411))))));
					((Item_CommonItem_Big)(this)).RefreshNum((selectedCount));
					return;
				}
				}
				num = 1;
			}
		}

		public void RefreshNum(int selectedCount)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					num3 = (CheckCanAdd() ? 1 : 0);
					goto IL_0102;
				case 2:
					num3 = 1;
					goto IL_0102;
				case 1:
					num = ((CheckCanAdd != null) ? 4 : 2);
					break;
				default:
					_selectedCount = Mathf.Clamp((selectedCount), (ExprUtility.Multiply((-1691519837), (0))), (_ownedCount));
					((TMP_Text)(((Item_CommonItem_BigBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (_selectedCount), (_ownedCount)));
					num = ((_selectedCount >= _ownedCount) ? 3 : 1);
					break;
				case 3:
					num3 = 0;
					goto IL_0102;
				case 5:
					{
						bool flag = (byte)num2 != 0;
						bool flag2 = _selectedCount > 0;
						((Item_CommonItem_Big)(this)).SetAddState(((flag ? ((byte)1) : ((byte)0))) != 0);
						((Item_CommonItem_Big)(this)).SetMinusState(((flag2 ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0102:
					num2 = num3;
					num = 5;
					break;
				}
			}
		}

		public int GetSelectedCount()
		{
			return _selectedCount;
		}

		public void RefreshState()
		{
			((Item_CommonItem_Big)(this)).RefreshNum((_selectedCount));
		}

		private void SetAddState(bool interactable)
		{
			int num = 3;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				switch (num)
				{
				case 2:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_0064;
				case 1:
					uIStateBinder2 = uIStateBinder3;
					num3 = 1;
					goto IL_0064;
				case 0:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_0064:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 0;
					continue;
				}
				UIStateBinder uIStateBinder4 = ((Item_CommonItem_BigBase)(this)).u_ComBtn_AddUIStateBinder;
				if (!interactable)
				{
					uIStateBinder3 = uIStateBinder4;
					num = 1;
				}
				else
				{
					uIStateBinder3 = uIStateBinder4;
					num = 2;
				}
			}
		}

		private void SetMinusState(bool interactable)
		{
			int num = 1;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				switch (num)
				{
				case 2:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_006d;
				case 3:
					uIStateBinder2 = uIStateBinder3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006d;
				case 0:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_006d:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 0;
					continue;
				}
				UIStateBinder uIStateBinder4 = ((Item_CommonItem_BigBase)(this)).u_ComBtn_MinusUIStateBinder;
				if (!interactable)
				{
					uIStateBinder3 = uIStateBinder4;
					num = 3;
				}
				else
				{
					uIStateBinder3 = uIStateBinder4;
					num = 2;
				}
			}
		}
	}
}
