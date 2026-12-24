namespace VGame.YIUI.BattleTopHud
{
	public sealed class Item_SkillBuff_Small : Item_SkillBuff_SmallBase
	{
		private List<ETokenType> _tokens;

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

		public void SetBuff(List<ETokenType> tokens)
		{
			int num;
			if (tokens != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(((Item_SkillBuff_SmallBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(string.Empty), (((byte)(1))) != 0);
					return;
				case 2:
				{
					_tokens = tokens;
					string text = ((CToken)(((ETokenType)((int)tokens[ExprUtility.Multiply((-1691519837), (0))])).GetTokenCfg((0)))).Icon;
					((ETTask)(((Image)(((Item_SkillBuff_SmallBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(text), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				}
				}
				if (tokens.Count <= ExprUtility.Multiply((-1691519837), (0)))
				{
					break;
				}
				num = 2;
			}
			goto IL_001c;
		}

		public void UpdateNum(ETokenType type, int num)
		{
			int num2 = 5;
			while (true)
			{
				switch (num2)
				{
				case 1:
					if (_tokens.Count <= 0)
					{
						goto IL_00dc;
					}
					num2 = 2;
					break;
				case 6:
					((TMP_Text)(((Item_SkillBuff_SmallBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(string.Empty), (((byte)(1))) != 0);
					return;
				default:
					if (_tokens != null)
					{
						num2 = 1;
						break;
					}
					goto IL_00dc;
				case 2:
					if (_tokens.Contains(type))
					{
						num2 = ((num != 0) ? 4 : 0);
					}
					else
					{
						num2 = 6;
					}
					break;
				case 0:
					((TMP_Text)(((Item_SkillBuff_SmallBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(string.Empty), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 3:
					((TMP_Text)(((Item_SkillBuff_SmallBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(string.Empty), (((byte)(1))) != 0);
					return;
				case 4:
					{
						((TMP_Text)(((Item_SkillBuff_SmallBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(ZString.Concat((num))), (((byte)(1))) != 0);
						return;
					}
					IL_00dc:
					num2 = 3;
					break;
				}
			}
		}
	}
}
