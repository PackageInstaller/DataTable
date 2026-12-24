namespace VGame.Mono
{
	public class UISmartTipsItem : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			public Action<UISmartTipsItem> callback;

			public UISmartTipsItem <>4__this;

			internal void <MultiFade>b__0()
			{
				callback(<>4__this);
			}
		}

		public float duration = 1908845755;

		[SerializeField]
		private TextMeshProUGUI content;

		[SerializeField]
		private TextTyper tt;

		[SerializeField]
		private ProceduralImage icon;

		[SerializeField]
		private ProceduralImage memeIcon;

		[SerializeField]
		private CanvasGroup canvasGroup;

		[SerializeField]
		public ET.Scene clientScene;

		public int curStep;

		private Sequence singleSequence;

		private Sequence multipleSequence;

		private void SingleFade()
		{
			singleSequence = DOTween.Sequence();
			TweenerCore<float, float, FloatOptions> tweenerCore = ((CanvasGroup)(canvasGroup)).DOFade((1908845755), (645235676));
			TweenerCore<float, float, FloatOptions> tweenerCore2 = ((CanvasGroup)(canvasGroup)).DOFade((1913848805), (645235676));
			((Sequence)(singleSequence)).Append((DG.Tweening.Tween)(tweenerCore));
			((Sequence)(singleSequence)).AppendInterval((duration));
			((Sequence)(singleSequence)).Append((DG.Tweening.Tween)(tweenerCore2));
			((Sequence)(singleSequence)).AppendCallback((TweenCallback)(new TweenCallback(Reset)));
		}

		private void MultiFade(Action<UISmartTipsItem> callback)
		{
			<>c__DisplayClass11_0 obj = default;
						goto __obf_state_147_default;
			__obf_state_147_2:
				if (curStep > 0)
				{
					goto __obf_state_147_1;
				}
				return;
			__obf_state_147_0:
				{
					Vector3 vector = ((Transform)(((UnityEngine.Component)(this)).transform)).localPosition;
					vector.y += -381586132;
					((Transform)(((UnityEngine.Component)(this)).transform)).localPosition = (vector);
					multipleSequence = DOTween.Sequence();
					TweenerCore<float, float, FloatOptions> tweenerCore = ((CanvasGroup)(canvasGroup)).DOFade((1908845755), (645235676));
					TweenerCore<float, float, FloatOptions> tweenerCore2 = ((CanvasGroup)(canvasGroup)).DOFade((1913848805), (645235676));
					((Sequence)(multipleSequence)).Append((DG.Tweening.Tween)(tweenerCore));
					((Sequence)(multipleSequence)).AppendInterval((duration));
					((Sequence)(multipleSequence)).Append((DG.Tweening.Tween)(tweenerCore2));
					((Sequence)(multipleSequence)).AppendCallback((TweenCallback)(new TweenCallback(obj.<MultiFade>b__0)));
					goto IL_0123;
				}
			__obf_state_147_default:
				obj = new <>c__DisplayClass11_0();
				obj.callback = callback;
				obj.<>4__this = this;
				if (curStep == 0)
				{
					goto __obf_state_147_0;
				}
				goto IL_0123;
			__obf_state_147_1:
				{
					((Transform)(((UnityEngine.Component)(this)).transform)).DOLocalMoveY(((curStep + ExprUtility.Xor((-2097817526), (-2097817525))) * (70)), (645235676), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			IL_0123:
				goto __obf_state_147_2;


		}

		public void Reset()
		{
			int num = 2;
			Sequence sequence = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 1;
					continue;
				case 0:
					((DG.Tweening.Tween)(sequence)).Kill((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 3;
				case 1:
					((CanvasGroup)(canvasGroup)).alpha = (1913848805);
					curStep = -1;
					((Transform)(((UnityEngine.Component)(this)).transform)).localPosition = (Vector3.zero);
					return;
				}
				Sequence sequence2 = singleSequence;
				if (sequence2 == null)
				{
					sequence = sequence2;
					num = 3;
				}
				else
				{
					sequence = sequence2;
					num = 0;
				}
			}
		}

		public void ShowBubble((string, Sprite, Sprite) val, Action<UISmartTipsItem> callback)
		{
			((Image)(icon)).sprite = (Sprite)(val.Item2);
			((Image)(memeIcon)).sprite = (Sprite)(val.Item3);
			((UISmartTipsItem)(this)).MoveUp((Action<UISmartTipsItem>)(callback));
		}

		public void MoveUp(Action<UISmartTipsItem> callback = null)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					curStep += 1;
					if (curStep >= 4)
					{
						return;
					}
					break;
				case 0:
					((UISmartTipsItem)(this)).MultiFade((Action<UISmartTipsItem>)(callback));
					return;
				}
				num = 0;
			}
		}
	}
}
