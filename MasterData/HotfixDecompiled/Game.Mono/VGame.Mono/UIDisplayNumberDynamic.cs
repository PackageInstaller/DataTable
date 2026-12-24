namespace VGame.Mono
{
	public class UIDisplayNumberDynamic : MonoBehaviour
	{
		[SerializeField]
		private Sprite[] symbolSprites;

		[SerializeField]
		private List<Image> _allDigitImages = new List<Image>();

		[SerializeField]
		private Image symbolImage;

		[SerializeField]
		private Sprite[] digitSprites;

		private List<int> digits = new List<int>(8)
		{
			ExprUtility.Multiply((-1691519837), (0)),
			0,
			ExprUtility.Multiply((-1691519837), (0)),
			ExprUtility.Multiply((-1691519837), (0)),
			0,
			0,
			ExprUtility.Multiply((-1691519837), (0)),
			0
		};

		public void DisplayNumber(int number)
		{
			int num = 0;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((GameObject)(((UnityEngine.Component)(symbolImage)).gameObject)).activeSelf)
					{
						num = 19;
						break;
					}
					goto IL_017d;
				case 12:
					((GameObject)(((UnityEngine.Component)(_allDigitImages[num2])).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_00c5;
				case 3:
					if (!((GameObject)(((UnityEngine.Component)(_allDigitImages[num4])).gameObject)).activeSelf)
					{
						num = 2;
						break;
					}
					goto IL_0346;
				case 8:
					num = ((number >= ExprUtility.Multiply((-1691519837), (0))) ? 7 : 4);
					break;
				case 20:
					if (((GameObject)(((UnityEngine.Component)(_allDigitImages[num2])).gameObject)).activeSelf)
					{
						num = 12;
						break;
					}
					goto IL_00c5;
				case 5:
					if (num4 < num3)
					{
						num = 3;
						break;
					}
					return;
				default:
					if ((UnityEngine.Object)(symbolImage))
					{
						num = 8;
						break;
					}
					goto IL_017d;
				case 10:
				{
					int index = num3 - (1) - num4;
					int num5 = digits[index];
					((Image)(_allDigitImages[num4])).sprite = (Sprite)(digitSprites[num5]);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00dd;
				}
				case 13:
					num = ((_allDigitImages.Count >= num3) ? 9 : 18);
					break;
				case 15:
					digits[num3] = number % (10);
					number = ExprUtility.Divide((number), (10));
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0168;
				case 2:
					((GameObject)(((UnityEngine.Component)(_allDigitImages[num4])).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0346;
				case 14:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					number = Mathf.Abs((number));
					goto IL_0168;
				case 1:
					if (num2 < num3)
					{
						goto IL_006b;
					}
					num = 20;
					break;
				case 21:
					if (number > 0)
					{
						num = 11;
						break;
					}
					goto IL_0189;
				case 19:
					((GameObject)(((UnityEngine.Component)(symbolImage)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_017d;
				case 17:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0229;
				case 9:
					if (_allDigitImages.Count > num3)
					{
						num = 6;
						break;
					}
					goto IL_006b;
				case 16:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00dd;
				case 18:
				{
					Image image = _allDigitImages[0];
					Image item = UnityEngine.Object.Instantiate((Image)(image), (Transform)(((Transform)(((UnityEngine.Component)(image)).transform)).parent));
					_allDigitImages.Add(item);
					goto IL_0189;
				}
				case 11:
					if (num3 < digits.Count)
					{
						num = 15;
						break;
					}
					goto IL_0189;
				case 4:
					((Image)(symbolImage)).sprite = (Sprite)(symbolSprites[0]);
					((GameObject)(((UnityEngine.Component)(symbolImage)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_017d;
				case 6:
					{
						num2 = _allDigitImages.Count - (1);
						goto IL_0229;
					}
					IL_0229:
					num = 1;
					break;
					IL_0189:
					num = 13;
					break;
					IL_006b:
					num = 16;
					break;
					IL_00c5:
					num = 17;
					break;
					IL_0168:
					num = 21;
					break;
					IL_00dd:
					num = 5;
					break;
					IL_017d:
					num = 14;
					break;
					IL_0346:
					num = 10;
					break;
				}
			}
		}
	}
}
