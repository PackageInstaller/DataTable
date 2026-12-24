namespace VGame.YIUI.Common
{
	public sealed class Item_Consumables_2 : Item_Consumables_2Base
	{
		private const int Play_ui_common_click = 9999;

		private Action<int, int> _targetNumChangeCallback;

		private Func<bool> _checkCanAddCallback;

		private Func<int, int, bool> _checkCountEnoughCallback;

		private int remainNum;

		private int itemId;

		protected override void Initialize()
		{
			((UIDataValueBase<int>)(((Item_Consumables_2Base)(this)).u_DataTargetNum)).AddValueChangeAction((Action<int, int>)(new Action<int, int>(OnTargetNumChange)));
		}

		private void OnTargetNumChange(int num, int oldNum)
		{
			int num2 = 0;
			Action<int, int> action = default;
			while (true)
			{
				switch (num2)
				{
				case 2:
					num2 = 3;
					continue;
				case 1:
					action(itemId, num);
					goto case 2;
				case 3:
					((GameObject)(((UnityEngine.Component)(((Item_Consumables_2Base)(this)).u_ComImg_WarningImage)).gameObject)).SetActive((((num > remainNum) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				Action<int, int> targetNumChangeCallback = _targetNumChangeCallback;
				if (targetNumChangeCallback == null)
				{
					action = targetNumChangeCallback;
					num2 = 2;
				}
				else
				{
					action = targetNumChangeCallback;
					num2 = 1;
				}
			}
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
			_checkCountEnoughCallback = null;
			_checkCanAddCallback = null;
			_targetNumChangeCallback = null;
		}

		public void SetData(int itemId, int remainNum, int num)
		{
			this.remainNum = remainNum;
			this.itemId = itemId;
			((Item_CommonItem_1)(((Item_Consumables_2Base)(this)).u_UISlot_CommonItem_1)).UpdateData((itemId), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0, (((byte)(1))) != 0);
			((TMP_Text)(((Item_Consumables_2Base)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(remainNum.ToString()), (((byte)(1))) != 0);
			((UIDataValueBase<int>)(((Item_Consumables_2Base)(this)).u_DataTargetNum)).SetValue((num), (((byte)(0))) != 0, (((byte)(1))) != 0);
		}

		public void SetCheckCanAddCallback(Func<bool> checkCanAddCallback)
		{
			_checkCanAddCallback = checkCanAddCallback;
		}

		public void SetCheckCountEnoughCallback(Func<int, int, bool> checkCountEnoughCallback)
		{
			_checkCountEnoughCallback = checkCountEnoughCallback;
		}

		public void SetTargetNumChangeCallback(Action<int, int> targetNumChangeCallback)
		{
			_targetNumChangeCallback = targetNumChangeCallback;
		}

		protected override void OnEventAddAction()
		{
			int num2 = default;
						goto __obf_state_1241_default;
			__obf_state_1241_3:
				{
					int num5 = ExprUtility.Multiply((-1691519837), (0));
					int num6 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((523361651));
					UIHelper.ShowTips((string)("已达到最大等级"), (TipsMode)(num5), (num6));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_1241_5:
				if (_checkCanAddCallback != null)
				{
					goto __obf_state_1241_4;
				}
				goto IL_019d;
			__obf_state_1241_0:
				if (_checkCountEnoughCallback(itemId, num2))
				{
					goto __obf_state_1241_5;
				}
				goto IL_0192;
			__obf_state_1241_default:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-440005752), (-439997305))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				num2 = ((UIDataValueBase<int>)(((Item_Consumables_2Base)(this)).u_DataTargetNum)).GetValue() + ExprUtility.Xor((-2097817526), (-2097817525));
				if (_checkCountEnoughCallback != null)
				{
					goto __obf_state_1241_0;
				}
				goto IL_0192;
			__obf_state_1241_4:
				if (_checkCanAddCallback())
				{
					goto __obf_state_1241_1;
				}
				goto IL_019d;
			__obf_state_1241_6:
				{
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					int num4 = 0;
					TraceRt.ViewEnter((189478241));
					UIHelper.ShowTips((string)("道具数量不足"), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_1241_1:
				{
					((UIDataValue)(((Item_Consumables_2Base)(this)).u_DataTargetNum)).Set((num2), (((byte)(0))) != 0);
					return;
				}
			IL_0192:
				goto __obf_state_1241_6;
			IL_019d:
				goto __obf_state_1241_3;


		}

		protected override void OnEventMinusAction()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-440005752), (-439997305))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					num2 = ((UIDataValueBase<int>)(((Item_Consumables_2Base)(this)).u_DataTargetNum)).GetValue();
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 2);
					break;
				case 0:
				{
					int num3 = 0;
					int num4 = 0;
					TraceRt.ViewEnter((401974386));
					UIHelper.ShowTips((string)("数量不能小于0"), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					((UIDataValue)(((Item_Consumables_2Base)(this)).u_DataTargetNum)).Set((num2 - (1)), (((byte)(0))) != 0);
					return;
				}
			}
		}
	}
}
