namespace VGame.Mono
{
	public class UITipsItem : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public Action<UITipsItem> callback;

			public UITipsItem <>4__this;

			internal void <MultiFade>b__0()
			{
				callback(<>4__this);
			}
		}

		[SerializeField]
		private TextMeshProUGUI content;

		[SerializeField]
		private CanvasGroup canvasGroup;

		public int curStep;

		private Sequence singleSequence;

		private Sequence multipleSequence;

		public const float DefaultHoldTime = 1f;

		private void SingleFade(float holdTime)
		{
			singleSequence = DOTween.Sequence();
			TweenerCore<float, float, FloatOptions> tweenerCore = ((CanvasGroup)(canvasGroup)).DOFade((1908845755), (645235676));
			TweenerCore<float, float, FloatOptions> tweenerCore2 = ((CanvasGroup)(canvasGroup)).DOFade((1913848805), (645235676));
			((Sequence)(singleSequence)).Append((DG.Tweening.Tween)(tweenerCore));
			((Sequence)(singleSequence)).AppendInterval((holdTime));
			((Sequence)(singleSequence)).Append((DG.Tweening.Tween)(tweenerCore2));
			((Sequence)(singleSequence)).AppendCallback((TweenCallback)(new TweenCallback(Reset)));
		}

		private void MultiFade(Action<UITipsItem> callback, float holdTime)
		{
			<>c__DisplayClass7_0 obj = default;
						goto __obf_state_148_default;
			__obf_state_148_0:
				((Transform)(((UnityEngine.Component)(this)).transform)).DOLocalMoveY(((curStep + (1)) * (70)), (645235676), (((byte)(0))) != 0);
				return;
			__obf_state_148_2:
				{
					Vector3 vector = ((Transform)(((UnityEngine.Component)(this)).transform)).localPosition;
					ref float y = ref vector.y;
					y = ExprUtility.Add((y), (-381586132));
					((Transform)(((UnityEngine.Component)(this)).transform)).localPosition = (vector);
					multipleSequence = DOTween.Sequence();
					TweenerCore<float, float, FloatOptions> tweenerCore = ((CanvasGroup)(canvasGroup)).DOFade((1908845755), (645235676));
					TweenerCore<float, float, FloatOptions> tweenerCore2 = ((CanvasGroup)(canvasGroup)).DOFade((1913848805), (645235676));
					((Sequence)(multipleSequence)).Append((DG.Tweening.Tween)(tweenerCore));
					((Sequence)(multipleSequence)).AppendInterval((holdTime));
					((Sequence)(multipleSequence)).Append((DG.Tweening.Tween)(tweenerCore2));
					((Sequence)(multipleSequence)).AppendCallback((TweenCallback)(new TweenCallback(obj.<MultiFade>b__0)));
					goto IL_008b;
				}
			__obf_state_148_3:
				if (curStep > 0)
				{
					goto __obf_state_148_0;
				}
				return;
			__obf_state_148_default:
				{
					obj = new <>c__DisplayClass7_0();
					obj.callback = callback;
					obj.<>4__this = this;
					if (curStep == 0)
					{
						goto __obf_state_148_2;
					}
					goto IL_008b;
				}
			IL_008b:
				goto __obf_state_148_3;


		}

		public void Reset()
		{
			int num = 1;
			Sequence sequence = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 3:
					((DG.Tweening.Tween)(sequence)).Kill((((byte)(0))) != 0);
					goto case 0;
				case 2:
					((CanvasGroup)(canvasGroup)).alpha = (1913848805);
					curStep = -1;
					((Transform)(((UnityEngine.Component)(this)).transform)).localPosition = (Vector3.zero);
					return;
				}
				Sequence sequence2 = singleSequence;
				if (sequence2 == null)
				{
					sequence = sequence2;
					num = 0;
				}
				else
				{
					sequence = sequence2;
					num = 3;
				}
			}
		}

		public void ShowStatic(string text, float holdTime = 1f)
		{
			int num = 3;
			UITipsItem uITipsItem3 = default;
			UITipsItem uITipsItem = default;
			float num2 = default;
			while (true)
			{
				UITipsItem uITipsItem2;
				float num3;
				switch (num)
				{
				case 2:
					uITipsItem2 = uITipsItem3;
					num3 = holdTime;
					goto IL_006b;
				case 1:
					uITipsItem2 = uITipsItem3;
					num3 = 1908845755;
					goto IL_006b;
				case 0:
					{
						((UITipsItem)(uITipsItem)).SingleFade((num2));
						TweenExtensions.Play((Sequence)(singleSequence));
						return;
					}
					IL_006b:
					num2 = num3;
					uITipsItem = uITipsItem2;
					num = 0;
					continue;
				}
				((TMP_Text)(content)).text = (string)(text);
				((UITipsItem)(this)).Reset();
				if (!(holdTime > 1913848805))
				{
					uITipsItem3 = this;
					num = 1;
				}
				else
				{
					uITipsItem3 = this;
					num = 2;
				}
			}
		}

		public void ShowBubble(string text, Action<UITipsItem> callback, float holdTime = 1f)
		{
			((TMP_Text)(content)).text = (string)(text);
			((UITipsItem)(this)).MoveUp((Action<UITipsItem>)(callback), (holdTime));
		}

		public void MoveUp(Action<UITipsItem> callback = null, float holdTime = 1f)
		{
			int num = 4;
			UITipsItem uITipsItem3 = default;
			Action<UITipsItem> action3 = default;
			UITipsItem uITipsItem = default;
			Action<UITipsItem> action = default;
			float num2 = default;
			while (true)
			{
				UITipsItem uITipsItem2;
				Action<UITipsItem> action2;
				float num3;
				switch (num)
				{
				case 0:
					uITipsItem2 = uITipsItem3;
					action2 = action3;
					num3 = 1908845755;
					goto IL_0091;
				default:
					curStep += 1;
					if (curStep >= 4)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					if (!(holdTime > 1913848805))
					{
						action3 = callback;
						uITipsItem3 = this;
						num = 0;
					}
					else
					{
						action3 = callback;
						uITipsItem3 = this;
						num = 1;
					}
					break;
				case 1:
					uITipsItem2 = uITipsItem3;
					action2 = action3;
					num3 = holdTime;
					goto IL_0091;
				case 2:
					{
						((UITipsItem)(uITipsItem)).MultiFade((Action<UITipsItem>)(action), (num2));
						return;
					}
					IL_0091:
					num2 = num3;
					action = action2;
					uITipsItem = uITipsItem2;
					num = 2;
					break;
				}
			}
		}
	}
}
