namespace VGame.YIUI.BattleJumpText
{
	public class BattleJumpTextItem_TokenGain : BattleJumpTextItem
	{
		[SerializeField]
		private Transform BuffGroupParent;

		[SerializeField]
		private JumpTextGainTokenItem BuffItem;

		[SerializeField]
		private TextMeshProUGUI TextSymbol;

		[SerializeField]
		private Image TitleBg;

		private List<JumpTextGainTokenItem> buffItemList = new List<JumpTextGainTokenItem>();

		private new void Awake()
		{
			buffItemList.Add(BuffItem);
		}

		public override void OnShowJumpText(JumpTextData data)
		{
			int num = 20;
			TextMeshProUGUI textMeshProUGUI3 = default;
			int num4 = default;
			int num3 = default;
			BattleSkillItemBelong battleSkillItemBelong = default;
			int num2 = default;
			CToken cToken = default;
			int count = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj2 = default;
			int tokenCount = default;
			string text2 = default;
			object obj3 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text3;
				object obj;
				switch (num)
				{
				case 5:
					((GameObject)(((UnityEngine.Component)(textValue)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 14:
					textMeshProUGUI2 = textMeshProUGUI3;
					text3 = "-";
					goto IL_03e9;
				default:
				{
					TextMeshProUGUI textSymbol = TextSymbol;
					if (data.Value <= 0)
					{
						textMeshProUGUI3 = textSymbol;
						num = 14;
					}
					else
					{
						textMeshProUGUI3 = textSymbol;
						num = 16;
					}
					break;
				}
				case 16:
					textMeshProUGUI2 = textMeshProUGUI3;
					text3 = "+";
					goto IL_03e9;
				case 1:
					num4 = num3;
					battleSkillItemBelong = UIItemBelongHelper.DetermineBattleSkillItemBelong((data.FollowLogicId));
					num2 = 0;
					goto IL_0093;
				case 11:
					obj = ((CToken)(cToken)).Icon;
					goto IL_0407;
				case 0:
					if (num2 <= 0)
					{
						num = 12;
						break;
					}
					goto IL_03be;
				case 3:
					cToken = ((ETokenType)(data.TokenValue)).GetTokenCfg((data.TokenState));
					if (cToken != null)
					{
						num = 11;
						break;
					}
					obj = null;
					goto IL_0407;
				case 13:
					((GameObject)(((UnityEngine.Component)(textValue)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(textValue)).text = (string)(ZString.Format((string)("{0}"), (data.TokenCount)));
					goto IL_03a3;
				case 9:
					num = ((num2 < num4) ? 6 : 19);
					break;
				case 8:
					((GameObject)(((UnityEngine.Component)(buffItemList[num2])).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_03be;
				case 17:
					if ((UnityEngine.Object)(textValue))
					{
						num = 13;
						break;
					}
					goto IL_03a3;
				case 12:
					if (num2 >= count)
					{
						num = 4;
						break;
					}
					goto IL_00cc;
				case 10:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj2);
					num = ((data.TokenCount > 0) ? 17 : 5);
					break;
				case 4:
				{
					JumpTextGainTokenItem jumpTextGainTokenItem = UnityEngine.Object.Instantiate((JumpTextGainTokenItem)(BuffItem));
					((Transform)(((UnityEngine.Component)(jumpTextGainTokenItem)).transform)).SetParent((Transform)(BuffGroupParent), (((byte)(0))) != 0);
					buffItemList.Add(jumpTextGainTokenItem);
					goto IL_00cc;
				}
				case 7:
					num2 += 1;
					goto IL_0093;
				case 15:
					tokenCount = data.TokenCount;
					count = buffItemList.Count;
					num3 = ((tokenCount > count) ? tokenCount : count);
					num = 1;
					break;
				case 2:
					text2 = (string)obj3;
					if (!string.IsNullOrWhiteSpace(text2))
					{
						num = 18;
						break;
					}
					goto IL_03be;
				case 6:
					num = ((num2 >= tokenCount) ? 8 : 0);
					break;
				case 18:
					((GameObject)(((UnityEngine.Component)(buffItemList[num2])).gameObject)).SetActive((((byte)(1))) != 0);
					((JumpTextGainTokenItem)(buffItemList[num2])).Refresh((string)(text2), (BattleSkillItemBelong)((int)battleSkillItemBelong));
					goto IL_03be;
				case 19:
					{
						string text = ZString.Format((string)("BattleJumpText/zdpz_buff{0}.png"), ((int)battleSkillItemBelong));
						((Image)(TitleBg)).SetImageSprite((string)(text), (((byte)(0))) != 0, (((byte)(1))) != 0);
						return;
					}
					IL_03e9:
					obj2 = text3;
					textMeshProUGUI = textMeshProUGUI2;
					num = 10;
					break;
					IL_03be:
					num = 7;
					break;
					IL_0407:
					obj3 = obj;
					num = 2;
					break;
					IL_00cc:
					num = 3;
					break;
					IL_0093:
					num = 9;
					break;
					IL_03a3:
					num = 15;
					break;
				}
			}
		}
	}
}
