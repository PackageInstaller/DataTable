namespace VGame.Mono
{
	public class UIDisplayNumber : MonoBehaviour
	{
		public Image[] digitImages;

		public Sprite[] digitSprites;

		public void DisplayNumber(int number)
		{
			int num = 5;
			int num2 = default;
			int[] array = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (number > 0)
					{
						num = 0;
						break;
					}
					goto IL_011a;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ab;
				case 2:
					array[num3] = number % (10);
					number /= 10;
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01bf;
				case 9:
					((GameObject)(((UnityEngine.Component)(digitImages[num2])).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_01d5;
				case 0:
					if (num3 >= array.Length)
					{
						goto IL_011a;
					}
					num = 2;
					break;
				case 7:
					num = ((num2 < num3) ? 3 : 9);
					break;
				case 6:
					if (num2 >= digitImages.Length)
					{
						return;
					}
					num = 7;
					break;
				default:
					array = new int[digitImages.Length];
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01bf;
				case 3:
					((Image)(digitImages[num2])).sprite = (Sprite)(digitSprites[array[num2]]);
					((GameObject)(((UnityEngine.Component)(digitImages[num2])).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_01d5;
				case 4:
					{
						num2 = 0;
						goto IL_00ab;
					}
					IL_00ab:
					num = 6;
					break;
					IL_011a:
					num = 4;
					break;
					IL_01d5:
					num = 8;
					break;
					IL_01bf:
					num = 1;
					break;
				}
			}
		}
	}
}
