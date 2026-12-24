namespace VGame.YIUI.Common
{
	public sealed class Btn_Battle_CommonSmall : Btn_Battle_CommonSmallBase
	{
		protected int defaultState;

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

		public void InitState(int state)
		{
			defaultState = state;
			((UIStateBinder)(((Btn_Battle_CommonSmallBase)(this)).u_ComBtn_Battle_CommonSmallUIStateBinder)).ApplyState((defaultState));
		}

		public void SetGray(bool bGray, bool bChangeEnable = true)
		{
			int num = 5;
			UIButton uIButton2 = default;
			UIButton uIButton3 = default;
			int num3 = default;
			while (true)
			{
				UIButton uIButton;
				int num2;
				switch (num)
				{
				case 3:
					((UIStateBinder)(((Btn_Battle_CommonSmallBase)(this)).u_ComBtn_Battle_CommonSmallUIStateBinder)).ApplyState((2));
					return;
				case 1:
					uIButton = uIButton2;
					num2 = 1;
					goto IL_00b4;
				case 2:
					uIButton = uIButton2;
					num2 = (((bChangeEnable ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00b4;
				case 0:
					((Selectable)(uIButton3)).interactable = (((byte)num3)) != 0;
					num = (bGray ? 3 : 4);
					continue;
				case 4:
					{
						((UIStateBinder)(((Btn_Battle_CommonSmallBase)(this)).u_ComBtn_Battle_CommonSmallUIStateBinder)).ApplyState((defaultState));
						return;
					}
					IL_00b4:
					num3 = num2;
					uIButton3 = uIButton;
					num = 0;
					continue;
				}
				UIButton uIButton4 = ((Btn_Battle_CommonSmallBase)(this)).u_ComClickUIButton;
				if (bGray)
				{
					uIButton2 = uIButton4;
					num = 2;
				}
				else
				{
					uIButton2 = uIButton4;
					num = 1;
				}
			}
		}

		public void SetText(string text)
		{
			((TMP_Text)(((Btn_Battle_CommonSmallBase)(this)).u_ComTxtTextMeshProUGUI)).SetText((string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}
	}
}
