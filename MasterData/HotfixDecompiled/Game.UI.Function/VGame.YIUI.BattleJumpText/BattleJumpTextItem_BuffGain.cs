namespace VGame.YIUI.BattleJumpText
{
	public class BattleJumpTextItem_BuffGain : BattleJumpTextItem
	{
		[SerializeField]
		private Transform BuffGroupParent;

		[SerializeField]
		private Transform BuffItem;

		[SerializeField]
		private TextMeshProUGUI TextSymbol;

		[SerializeField]
		private Image TitleBg;

		private List<Transform> buffItemList = new List<Transform>();

		[SerializeField]
		private TextMeshProUGUI TextCountSymbol;

		private new void Awake()
		{
			buffItemList.Add(BuffItem);
		}

		public override void OnShowJumpText(JumpTextData data)
		{
			int num = 14;
			CBuffView cBuffView = default;
			int num2 = default;
			bool flag = default;
			int buffCount = default;
			int count = default;
			int num4 = default;
			string text2 = default;
			int num3 = default;
			BattleSkillItemBelong battleSkillItemBelong = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					cBuffView = ((TbBuffView)(((Tables)(CfgManager.tables)).TbBuffView)).Get((data.BuffId), (data.BuffLevel));
					if (cBuffView != null)
					{
						num = 6;
						break;
					}
					goto IL_023e;
				case 7:
					((GameObject)(((UnityEngine.Component)(buffItemList[num2])).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_023e;
				case 1:
					((GameObject)(((UnityEngine.Component)(textValue)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 2;
						break;
					}
					goto IL_0316;
				case 16:
					buffCount = data.BuffCount;
					count = buffItemList.Count;
					num4 = ((buffCount <= count) ? count : buffCount);
					num = 0;
					break;
				case 18:
					num = ((num2 >= buffCount) ? 7 : 15);
					break;
				case 11:
					((GameObject)(((UnityEngine.Component)(buffItemList[num2])).gameObject)).SetActive((((byte)(1))) != 0);
					((Image)(((UnityEngine.Component)(buffItemList[num2])).GetComponentInChildren<Image>())).SetImageSpriteByIconStr((string)(text2), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_023e;
				case 2:
					((TMP_Text)(textValue)).text = (string)(ZString.Format((string)("{0}"), (data.BuffCount)));
					goto IL_0316;
				case 5:
					num = ((num2 < num3) ? 18 : 13);
					break;
				case 6:
					text2 = ((CBuffView)(cBuffView)).Icon;
					if (!string.IsNullOrWhiteSpace(text2))
					{
						num = 11;
						break;
					}
					goto IL_023e;
				case 12:
					if ((UnityEngine.Object)(TextCountSymbol))
					{
						num = 3;
						break;
					}
					goto IL_013c;
				case 19:
					if (num2 >= count)
					{
						num = 17;
						break;
					}
					goto IL_030a;
				case 0:
					num3 = num4;
					battleSkillItemBelong = UIItemBelongHelper.DetermineBattleSkillItemBelong((data.FollowLogicId));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0220;
				case 3:
					((GameObject)(((UnityEngine.Component)(TextCountSymbol)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_013c;
				default:
					num = ((data.BuffCount <= 0) ? 10 : 9);
					break;
				case 8:
					num2 += 1;
					goto IL_0220;
				case 9:
					flag = data.BuffCount > (1);
					if ((UnityEngine.Object)(textValue))
					{
						num = 1;
						break;
					}
					goto IL_0316;
				case 10:
					((GameObject)(((UnityEngine.Component)(textValue)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 17:
				{
					GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(BuffItem)).gameObject));
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(BuffGroupParent), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					buffItemList.Add(((GameObject)(gameObject)).transform);
					goto IL_030a;
				}
				case 15:
					if (num2 <= 0)
					{
						num = 19;
						break;
					}
					goto IL_023e;
				case 13:
					{
						string text = ZString.Format((string)("BattleJumpText/zdpz_buff{0}.png"), ((int)battleSkillItemBelong));
						((Image)(TitleBg)).SetImageSprite((string)(text), (((byte)(0))) != 0, (((byte)(1))) != 0);
						return;
					}
					IL_0220:
					num = 5;
					break;
					IL_023e:
					num = 8;
					break;
					IL_030a:
					num = 4;
					break;
					IL_013c:
					num = 16;
					break;
					IL_0316:
					num = 12;
					break;
				}
			}
		}
	}
}
