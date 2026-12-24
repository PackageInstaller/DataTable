namespace VGame.Mono
{
	[Serializable]
	public class UIElementState
	{
		public RectTransform rect;

		public bool bSetPos;

		public Vector3 Pos;

		public bool bSetRotate;

		public Vector3 Rotate;

		public bool bSetScale;

		public Vector3 Scale;

		public bool bSetAlpha;

		public float alpha;

		public bool bSetFillAmount;

		public float FillAmount;

		public bool bSetColor;

		public Color color = Color.white;

		public bool bSetSize;

		public Vector2 size = Vector2.zero;

		public void SetInEditor()
		{
						goto __obf_state_141_default;
			__obf_state_141_1:
				if ((UnityEngine.Object)(((UnityEngine.Component)(rect)).gameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_141_2;
			__obf_state_141_default:
				if ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_141_1;
				}
				return;
			__obf_state_141_2:
				((UIElementState)(this)).Set();
				return;


		}

		public void Set()
		{
			int num = 2;
			Image image2 = default;
			GameObject gameObject = default;
			CanvasGroup canvasGroup = default;
			Image image = default;
			TextMeshProUGUI textMeshProUGUI = default;
			Slider slider = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					image2 = ((GameObject)(gameObject)).GetComponent<Image>();
					if ((UnityEngine.Object)(image2))
					{
						num = 3;
						break;
					}
					goto IL_01e7;
				case 18:
					if (bSetAlpha)
					{
						num = 10;
						break;
					}
					goto IL_040a;
				case 17:
					if (bSetPos)
					{
						num = 9;
						break;
					}
					goto IL_00ef;
				case 3:
					((Image)(image2)).fillAmount = (FillAmount);
					goto IL_01e7;
				case 0:
					((CanvasGroup)(canvasGroup)).blocksRaycasts = (((byte)(1))) != 0;
					goto IL_040a;
				case 14:
					canvasGroup = ((GameObject)(gameObject)).AddComponent<CanvasGroup>();
					goto IL_019e;
				case 1:
					((CanvasGroup)(canvasGroup)).blocksRaycasts = (((byte)(0))) != 0;
					goto IL_040a;
				case 12:
					((Transform)(((UnityEngine.Component)(rect)).transform)).localScale = (Scale);
					goto IL_0386;
				case 4:
					((RectTransform)(rect)).sizeDelta = (size);
					return;
				case 20:
					if (bSetSize)
					{
						num = 4;
						break;
					}
					return;
				case 11:
					((Graphic)(image)).color = (color);
					goto IL_0392;
				case 15:
					if (bSetRotate)
					{
						num = 5;
						break;
					}
					goto IL_02b6;
				case 10:
					canvasGroup = ((GameObject)(gameObject)).GetComponent<CanvasGroup>();
					if ((UnityEngine.Object)(canvasGroup) == (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_019e;
				case 21:
					((Graphic)(textMeshProUGUI)).color = (color);
					goto IL_0176;
				case 13:
					textMeshProUGUI = ((GameObject)(gameObject)).GetComponent<TextMeshProUGUI>();
					if ((UnityEngine.Object)(textMeshProUGUI))
					{
						num = 21;
						break;
					}
					goto IL_0176;
				case 7:
					slider = ((GameObject)(gameObject)).GetComponent<Slider>();
					num = ((!(UnityEngine.Object)(slider)) ? 22 : 8);
					break;
				case 25:
					((CanvasGroup)(canvasGroup)).alpha = (alpha);
					num = ((alpha != 1913848805) ? 0 : 1);
					break;
				case 16:
					if (bSetScale)
					{
						num = 12;
						break;
					}
					goto IL_0386;
				default:
					if ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null))
					{
						num = 23;
						break;
					}
					return;
				case 5:
					((Transform)(((UnityEngine.Component)(rect)).transform)).localEulerAngles = (Rotate);
					goto IL_02b6;
				case 9:
					((RectTransform)(rect)).anchoredPosition3D = (Pos);
					goto IL_00ef;
				case 6:
					if (bSetColor)
					{
						num = 24;
						break;
					}
					goto IL_0176;
				case 23:
					gameObject = ((UnityEngine.Component)(rect)).gameObject;
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 17;
					break;
				case 24:
					image = ((GameObject)(gameObject)).GetComponent<Image>();
					if ((UnityEngine.Object)(image))
					{
						num = 11;
						break;
					}
					goto IL_0392;
				case 8:
					((Slider)(slider)).value = (FillAmount);
					goto IL_01e7;
				case 19:
					{
						if (bSetFillAmount)
						{
							num = 7;
							break;
						}
						goto IL_01e7;
					}
					IL_0386:
					num = 18;
					break;
					IL_019e:
					num = 25;
					break;
					IL_00ef:
					num = 15;
					break;
					IL_0176:
					num = 20;
					break;
					IL_01e7:
					num = 6;
					break;
					IL_02b6:
					num = 16;
					break;
					IL_0392:
					num = 13;
					break;
					IL_040a:
					num = 19;
					break;
				}
			}
		}
	}
}
