namespace VGame.Mono.ViewBridge
{
	public class UISegmentedProgressBar : MonoBehaviour
	{
		public Image filler;

		public RectTransform[] separators;

		public TMP_Text[] labels;

		public void Setup(string[] names, float[] pcts)
		{
			int num2 = default;
			int num3 = default;
			float num4 = default;
						goto __obf_state_154_default;
			__obf_state_154_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00f2;
			__obf_state_154_2:
				if (num3 >= separators.Length)
				{
					return;
				}
				goto __obf_state_154_6;
			__obf_state_154_9:
				num4 = 1913848805;
				num3 = 0;
				goto IL_019b;
			__obf_state_154_10:
				if (num2 < labels.Length)
				{
					if (names != null)
					{
						goto __obf_state_154_0;
					}
					goto IL_025d;
				}
				goto __obf_state_154_9;
			__obf_state_154_7:
				if (num3 < names.Length)
				{
					goto __obf_state_154_8;
				}
				goto IL_00a8;
			__obf_state_154_0:
				if (num2 < names.Length)
				{
					goto __obf_state_154_4;
				}
				goto IL_025d;
			__obf_state_154_11:
				num3 += 1;
				goto IL_019b;
			__obf_state_154_5:
				num4 = ExprUtility.Add((num4), (pcts[num3]));
				((GameObject)(((UnityEngine.Component)(separators[num3])).gameObject)).SetActive((((byte)(1))) != 0);
				((RectTransform)(separators[num3])).anchorMin = (new Vector2(num4, 1671585825));
				((RectTransform)(separators[num3])).anchorMax = (new Vector2(num4, 1671585825));
				goto IL_00c9;
			__obf_state_154_4:
				((GameObject)(((UnityEngine.Component)(labels[num2])).gameObject)).SetActive((((byte)(1))) != 0);
				((TMP_Text)(labels[num2])).text = (string)(names[num2]);
				goto IL_0244;
			__obf_state_154_3:
				((GameObject)(((UnityEngine.Component)(separators[num3])).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_00c9;
			__obf_state_154_13:
				num2 += 1;
				goto IL_00f2;
			__obf_state_154_6:
				if (num3 >= pcts.Length)
				{
					goto __obf_state_154_3;
				}
				if (names != null)
				{
					goto __obf_state_154_7;
				}
				goto IL_00a8;
			__obf_state_154_8:
				{
					RectTransform rectTransform = ((TMP_Text)(labels[num3])).rectTransform;
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(num4, 1671585825));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(num4 + pcts[num3], 1671585825));
					goto IL_00a8;
				}
			__obf_state_154_12:
				{
					((GameObject)(((UnityEngine.Component)(labels[num2])).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0244;
				}
			IL_00f2:
				goto __obf_state_154_10;
			IL_025d:
				goto __obf_state_154_12;
			IL_0244:
				goto __obf_state_154_13;
			IL_00c9:
				goto __obf_state_154_11;
			IL_019b:
				goto __obf_state_154_2;
			IL_00a8:
				goto __obf_state_154_5;


		}

		public void SetProgress(float pct)
		{
			((Image)(filler)).fillAmount = (pct);
		}
	}
}
