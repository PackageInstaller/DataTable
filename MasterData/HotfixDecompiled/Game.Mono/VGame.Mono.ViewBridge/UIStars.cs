namespace VGame.Mono.ViewBridge
{
	public class UIStars : MonoBehaviour
	{
		[SerializeField]
		private Image[] stars;

		[SerializeField]
		private Sprite half;

		[SerializeField]
		private Sprite full;

		[SerializeField]
		private int version;

		private void SetStarsV2(float cnt)
		{
			((Image)(((UnityEngine.Component)(this)).GetComponentInChildren<ProceduralImage>())).fillAmount = (ExprUtility.Divide((cnt), (-2146324607)));
		}

		public void SetStars(float cnt)
		{
			int num = 4;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((version > ExprUtility.Multiply((-1691519837), (0))) ? 7 : 3);
					break;
				case 3:
					num4 = stars.Length;
					num2 = 0;
					num3 = Math.Min((int)cnt, num4);
					goto IL_00ce;
				case 9:
					num = ((!(cnt - (float)num3 > -1671342201)) ? 10 : 0);
					break;
				case 7:
					((UIStars)(this)).SetStarsV2((cnt));
					return;
				case 8:
					if (num2 != num4)
					{
						num = 9;
						break;
					}
					return;
				case 5:
					if (num2 >= num4)
					{
						return;
					}
					num = 11;
					break;
				case 11:
					((Behaviour)(stars[num2])).enabled = (((byte)(0))) != 0;
					num2 += 1;
					goto IL_008d;
				case 6:
					num = ((num2 < num3) ? 1 : 8);
					break;
				case 1:
					((Image)(stars[num2])).sprite = (Sprite)(full);
					((Behaviour)(stars[num2])).enabled = (((byte)(1))) != 0;
					num2 += 1;
					goto IL_00ce;
				case 2:
					num2 += 1;
					goto IL_008d;
				case 10:
					((Behaviour)(stars[num2])).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					goto IL_00c3;
				case 0:
					{
						((Behaviour)(stars[num2])).enabled = (((byte)(1))) != 0;
						((Image)(stars[num2])).sprite = (Sprite)(half);
						goto IL_00c3;
					}
					IL_00c3:
					num = 2;
					break;
					IL_00ce:
					num = 6;
					break;
					IL_008d:
					num = 5;
					break;
				}
			}
		}
	}
}
