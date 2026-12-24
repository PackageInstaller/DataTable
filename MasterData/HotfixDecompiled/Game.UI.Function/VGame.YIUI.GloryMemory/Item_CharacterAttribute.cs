namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_CharacterAttribute : Item_CharacterAttributeBase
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

		public void SetData(string title, string value, cfg.numeric.ENumericId numericId, bool isMax)
		{
			int num = 1;
			Item_CharacterAttribute item_CharacterAttribute3 = default;
			Item_CharacterAttribute item_CharacterAttribute = default;
			int num2 = default;
			while (true)
			{
				Item_CharacterAttribute item_CharacterAttribute2;
				int num3;
				switch (num)
				{
				case 0:
					item_CharacterAttribute2 = item_CharacterAttribute3;
					num3 = 4;
					goto IL_008b;
				case 2:
					item_CharacterAttribute2 = item_CharacterAttribute3;
					num3 = (int)((Item_CharacterAttribute)(this)).GetColorByNumeric((cfg.numeric.ENumericId)((int)numericId));
					goto IL_008b;
				case 3:
					{
						((Item_CharacterAttributeBase)(item_CharacterAttribute)).ApplyStateColors((Item_CharacterAttributeBase.EColors)(num2));
						return;
					}
					IL_008b:
					num2 = num3;
					item_CharacterAttribute = item_CharacterAttribute2;
					num = 3;
					continue;
				}
				((TMP_Text)(((Item_CharacterAttributeBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(title);
				((TMP_Text)(((Item_CharacterAttributeBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(value);
				if (!isMax)
				{
					item_CharacterAttribute3 = this;
					num = 0;
				}
				else
				{
					item_CharacterAttribute3 = this;
					num = 2;
				}
			}
		}

		private EColors GetColorByNumeric(cfg.numeric.ENumericId numericId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (EColors)ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return (EColors)(1);
				case 2:
					return (EColors)ExprUtility.Add((2018297415), (-2018297411));
				}
				switch (numericId - 110)
				{
				case cfg.numeric.ENumericId.RealGuard:
					return (EColors)3;
				case cfg.numeric.ENumericId.None:
					return (EColors)2;
				default:
					num = 2;
					break;
				case (cfg.numeric.ENumericId)4:
					num = 3;
					break;
				case (cfg.numeric.ENumericId)6:
					num = 0;
					break;
				}
			}
		}
	}
}
