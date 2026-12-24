namespace VGame.Mono
{
	[Serializable]
	public class UITweenElement
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass21_0
		{
			public CanvasGroup gc;

			internal void <PlayTween>b__0()
			{
				((CanvasGroup)(gc)).blocksRaycasts = (((byte)(0))) != 0;
			}

			internal void <PlayTween>b__1()
			{
				((CanvasGroup)(gc)).blocksRaycasts = (((byte)(1))) != 0;
			}
		}

		public RectTransform rect;

		public UIDOTweenTypeEx type;

		public string desc;

		public float duraton = 1908845755;

		public float delay;

		[FormerlySerializedAs("Ease")]
		public Ease ease;

		public float amplitude = -835656912;

		public float period;

		public float overshot = -835656912;

		public Vector3 toPos;

		public float toPosX;

		public float toPosY;

		public Vector3 toScale;

		public float a;

		public Vector3 toRotate;

		public bool bDynFillAmount;

		public float toFillAmount;

		public Color toColor = Color.white;

		public Vector2 toSize;

		private Tweener curTweener;

		public void Kill()
		{
						goto __obf_state_142_default;
			__obf_state_142_2:
				((DG.Tweening.Tween)(curTweener)).Kill((((byte)(0))) != 0);
				return;
			__obf_state_142_default:
				if (curTweener != null)
				{
					goto __obf_state_142_1;
				}
				return;
			__obf_state_142_1:
				if (((DG.Tweening.Tween)(curTweener)).active)
				{
					goto __obf_state_142_2;
				}
				return;


		}

		public Tweener PlayTween(float targetFillAmount = -1f)
		{
			int num = 12;
			TextMeshProUGUI textMeshProUGUI = default;
			<>c__DisplayClass21_0 obj = default;
			Image image2 = default;
			Slider slider = default;
			Image image = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					if (ease != (Ease)32)
					{
						num = 3;
						break;
					}
					goto IL_03bc;
				case 40:
					curTweener = ((RectTransform)(rect)).DOAnchorPos3DX((toPosX), (duraton), (((byte)(0))) != 0);
					goto IL_023e;
				case 3:
					if (ease != (Ease)ExprUtility.Add((-1712765078), (1712765111)))
					{
						num = 35;
						break;
					}
					goto IL_03bc;
				case 25:
					curTweener = ((Graphic)(textMeshProUGUI)).DOColor((toColor), (duraton));
					goto IL_023e;
				case 14:
					curTweener = ((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(obj.gc)).DOFade((a), (duraton)))).OnComplete((TweenCallback)(new TweenCallback(obj.<PlayTween>b__1)));
					goto IL_023e;
				case 11:
					if (ease != (Ease)ExprUtility.Xor((1715253908), (1715253903)))
					{
						num = 10;
						break;
					}
					goto IL_042b;
				case 42:
					curTweener = ((Transform)(rect)).DORotate((toRotate), (duraton), (RotateMode)(0));
					goto IL_023e;
				case 8:
					image2 = ((GameObject)(((UnityEngine.Component)(rect)).gameObject)).GetComponent<Image>();
					num = ((UnityEngine.Object)(image2) != (UnityEngine.Object)(null) ? 13 : 5);
					break;
				case 37:
					slider = ((GameObject)(((UnityEngine.Component)(rect)).gameObject)).GetComponent<Slider>();
					num = ((!(UnityEngine.Object)(slider)) ? 26 : 41);
					break;
				case 30:
					if (targetFillAmount >= 1913848805)
					{
						num = 31;
						break;
					}
					goto IL_064e;
				case 34:
					obj.gc = ((GameObject)(((UnityEngine.Component)(rect)).gameObject)).AddComponent<CanvasGroup>();
					goto IL_035c;
				case 6:
					curTweener = ((Image)(image)).DOFillAmount((targetFillAmount), (duraton));
					goto IL_023e;
				case 1:
					curTweener = ((TweenerCore<float, float, FloatOptions>)(((CanvasGroup)(obj.gc)).DOFade((a), (duraton)))).OnComplete((TweenCallback)(new TweenCallback(obj.<PlayTween>b__0)));
					goto IL_023e;
				case 35:
					if (ease != (Ease)34)
					{
						num = 36;
						break;
					}
					goto IL_03bc;
				case 23:
					num = ((a != 1913848805) ? 14 : 1);
					break;
				case 36:
					if (ease == (Ease)(35))
					{
						goto IL_03bc;
					}
					num = 15;
					break;
				case 15:
					if (ease != (Ease)ExprUtility.Add((2138361805), (-2138361779)))
					{
						num = 11;
						break;
					}
					goto IL_042b;
				case 18:
					curTweener = ((Slider)(slider)).DOValue((toFillAmount), (duraton), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_023e;
				case 31:
					curTweener = ((Slider)(slider)).DOValue((targetFillAmount), (duraton), (((byte)(0))) != 0);
					goto IL_023e;
				case 19:
					curTweener = ((Image)(image)).DOFillAmount((toFillAmount), (duraton));
					goto IL_023e;
				case 4:
					if (targetFillAmount >= 1913848805)
					{
						num = 6;
						break;
					}
					goto IL_073d;
				case 39:
					if (ease != (Ease)23)
					{
						num = 43;
						break;
					}
					goto IL_03bc;
				case 38:
					((Tweener)(curTweener)).SetEase((Ease)((int)ease));
					goto IL_03c8;
				case 28:
					if (ease != (Ease)ExprUtility.Xor((1470916642), (1470916667)))
					{
						num = 16;
						break;
					}
					goto IL_03bc;
				case 26:
					image = ((GameObject)(((UnityEngine.Component)(rect)).gameObject)).GetComponent<Image>();
					if ((UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						num = 32;
						break;
					}
					goto IL_023e;
				case 22:
					((UITweenElement)(this)).Kill();
					goto IL_01d3;
				case 7:
					((Tweener)(curTweener)).SetEase((Ease)((int)ease), (overshot));
					goto IL_03c8;
				case 27:
					return curTweener;
				case 10:
					if (ease != (Ease)28)
					{
						num = 38;
						break;
					}
					goto IL_042b;
				case 13:
					curTweener = ((Image)(image2)).DOColor((toColor), (duraton));
					goto IL_023e;
				case 32:
					if (bDynFillAmount)
					{
						num = 4;
						break;
					}
					goto IL_073d;
				case 9:
					num = ((curTweener == null) ? 27 : 39);
					break;
				case 33:
					curTweener = ((RectTransform)(rect)).DOAnchorPos3DY((toPosY), (duraton), (((byte)(0))) != 0);
					goto IL_023e;
				case 24:
					curTweener = ((RectTransform)(rect)).DOSizeDelta((toSize), (duraton), (((byte)(0))) != 0);
					goto IL_023e;
				case 5:
					textMeshProUGUI = ((GameObject)(((UnityEngine.Component)(rect)).gameObject)).GetComponent<TextMeshProUGUI>();
					if ((UnityEngine.Object)(textMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 25;
						break;
					}
					goto IL_023e;
				case 43:
					if (ease != (Ease)(24))
					{
						num = 28;
						break;
					}
					goto IL_03bc;
				case 17:
					obj.gc = ((GameObject)(((UnityEngine.Component)(rect)).gameObject)).GetComponent<CanvasGroup>();
					if ((UnityEngine.Object)(obj.gc) == (UnityEngine.Object)(null))
					{
						num = 34;
						break;
					}
					goto IL_035c;
				case 29:
					curTweener = ((RectTransform)(rect)).DOAnchorPos3D((toPos), (duraton), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_023e;
				case 2:
					((Tweener)(curTweener)).SetEase((Ease)((int)ease), (amplitude), (period));
					goto IL_03c8;
				case 21:
					curTweener = null;
					obj = new <>c__DisplayClass21_0();
					switch (type)
					{
					case UIDOTweenTypeEx.MoveX:
						num = 40;
						goto end_IL_0009;
					case UIDOTweenTypeEx.Size:
						num = 24;
						goto end_IL_0009;
					case UIDOTweenTypeEx.Fade:
						num = 17;
						goto end_IL_0009;
					case UIDOTweenTypeEx.Scale:
						num = 0;
						goto end_IL_0009;
					case UIDOTweenTypeEx.MoveY:
						num = 33;
						goto end_IL_0009;
					case UIDOTweenTypeEx.Color:
						num = 8;
						goto end_IL_0009;
					case UIDOTweenTypeEx.FillAmount:
						num = 37;
						goto end_IL_0009;
					case UIDOTweenTypeEx.Move:
						num = 29;
						goto end_IL_0009;
					case UIDOTweenTypeEx.Rotate:
						num = 42;
						goto end_IL_0009;
					}
					goto IL_023e;
				default:
					if (curTweener != null)
					{
						num = 22;
						break;
					}
					goto IL_01d3;
				case 41:
					if (bDynFillAmount)
					{
						num = 30;
						break;
					}
					goto IL_064e;
				case 0:
					curTweener = ((Transform)(rect)).DOScale((toScale), (duraton));
					goto IL_023e;
				case 20:
					{
						((Tweener)(curTweener)).SetUpdate((UpdateType)(0), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return curTweener;
					}
					IL_035c:
					num = 23;
					break;
					IL_064e:
					num = 18;
					break;
					IL_01d3:
					num = 21;
					break;
					IL_03bc:
					num = 2;
					break;
					IL_03c8:
					num = 20;
					break;
					IL_023e:
					num = 9;
					break;
					IL_073d:
					num = 19;
					break;
					IL_042b:
					num = 7;
					break;
					end_IL_0009:
					break;
				}
			}
		}
	}
}
