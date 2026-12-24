namespace VGame.YIUI.BattleTeamEditor
{
	public sealed class Item_Slider : Item_SliderBase
	{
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

		public void SetData(string attrName, string valueText, float fillAmount, bool isMax = false, cfg.numeric.ENumericId numericId = cfg.numeric.ENumericId.None)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 5:
					((UIStateBinder)(((Item_SliderBase)(this)).u_ComItem_SliderUIStateBinder)).ApplyState((2));
					return;
				case 7:
					((UIStateBinder)(((Item_SliderBase)(this)).u_ComItem_SliderUIStateBinder)).ApplyState((3));
					return;
				default:
					((Image)(((Item_SliderBase)(this)).u_ComFillImage)).fillAmount = (fillAmount);
					((TMP_Text)(((Item_SliderBase)(this)).u_ComTxtTextMeshProUGUI)).SetText((string)(attrName), (((byte)(1))) != 0);
					((TMP_Text)(((Item_SliderBase)(this)).u_ComTxt_1TextMeshProUGUI)).SetText((string)(valueText), (((byte)(1))) != 0);
					num = ((!isMax) ? 2 : 3);
					break;
				case 0:
					((UIStateBinder)(((Item_SliderBase)(this)).u_ComItem_SliderUIStateBinder)).ApplyState((4));
					return;
				case 1:
					((UIStateBinder)(((Item_SliderBase)(this)).u_ComItem_SliderUIStateBinder)).ApplyState((1));
					return;
				case 3:
					num = (numericId - 110) switch
					{
						cfg.numeric.ENumericId.RealGuard => 1, 
						cfg.numeric.ENumericId.None => 6, 
						(cfg.numeric.ENumericId)6 => 5, 
						(cfg.numeric.ENumericId)4 => 7, 
						_ => 0, 
					};
					break;
				case 6:
					((UIStateBinder)(((Item_SliderBase)(this)).u_ComItem_SliderUIStateBinder)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 2:
					((UIStateBinder)(((Item_SliderBase)(this)).u_ComItem_SliderUIStateBinder)).ApplyState((4));
					return;
				}
			}
		}
	}
}
