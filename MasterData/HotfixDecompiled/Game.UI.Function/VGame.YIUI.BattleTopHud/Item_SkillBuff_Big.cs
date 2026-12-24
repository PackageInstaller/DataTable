namespace VGame.YIUI.BattleTopHud
{
	public sealed class Item_SkillBuff_Big : Item_SkillBuff_BigBase, IUIElement<Item_SkillBuff_BigData>
	{
		private Item_SkillBuff_BigData _data;

		private bool hasRegister;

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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((BindableProperty<int>)(_data.num)).UnRegister((Action<int>)(new Action<int>(OnTokenCountChange)));
					return;
				case 1:
					if (hasRegister)
					{
						num = 2;
						break;
					}
					return;
				default:
					if (_data != null)
					{
						num = 1;
						break;
					}
					return;
				}
			}
		}

		private void OnTokenCountChange(int tokenCount)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TMP_Text)(((Item_SkillBuff_BigBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(string.Empty), (((byte)(1))) != 0);
					return;
				default:
					num = ((tokenCount <= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 1);
					break;
				case 1:
					((TMP_Text)(((Item_SkillBuff_BigBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(tokenCount.ToString()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			}
		}

		public void SetData(Item_SkillBuff_BigData data, int idx)
		{
			if (data == null)
			{
				return;
			}
			int num = 2;
			CToken cToken = default;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				switch (num)
				{
				case 4:
					((ETTask)(((Image)(((Item_SkillBuff_BigBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CToken)(cToken)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					if (_data != null)
					{
						num = 3;
						break;
					}
					goto IL_00ff;
				case 1:
				{
					((BindableProperty<int>)(data.num)).RegisterWithInitValue((Action<int>)(new Action<int>(OnTokenCountChange)));
					_data = data;
					hasRegister = (byte)(1) != 0;
					UIStateBinder uIStateBinder4 = ((Item_SkillBuff_BigBase)(this)).u_ComIsStyleToken;
					if (!data.IsMyTeam)
					{
						uIStateBinder3 = uIStateBinder4;
						num = 0;
					}
					else
					{
						uIStateBinder3 = uIStateBinder4;
						num = 5;
					}
					break;
				}
				case 5:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_01a4;
				case 0:
					uIStateBinder2 = uIStateBinder3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01a4;
				case 6:
					((BindableProperty<int>)(_data.num)).UnRegister((Action<int>)(new Action<int>(OnTokenCountChange)));
					goto IL_00ff;
				default:
					cToken = ((ETokenType)((int)data.token)).GetTokenCfg((0));
					if (cToken != null)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					if (hasRegister)
					{
						num = 6;
						break;
					}
					goto IL_00ff;
				case 7:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_00ff:
					num = 1;
					break;
					IL_01a4:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 7;
					break;
				}
			}
		}
	}
}
