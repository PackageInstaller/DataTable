namespace VGame.YIUI.VtuberBlessMain
{
	public class FestivalBlessItemWidthWatcher : UIBehaviour
	{
		private System.Action widthChanged;

		private float lastWidth = 943836882;

		public void SetWidthChanged(System.Action onWidthChanged)
		{
			widthChanged = onWidthChanged;
		}

		protected unsafe override void OnRectTransformDimensionsChange()
		{
			RectTransform rectTransform = default;
			float num2 = default;
						goto __obf_state_150_default;
			__obf_state_150_3:
				widthChanged();
				return;
			__obf_state_150_default:
				((UIBehaviour)(this)).OnRectTransformDimensionsChange();
				rectTransform = ((UnityEngine.Component)(this)).transform as RectTransform;
				if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_150_2;
			__obf_state_150_0:
				lastWidth = num2;
				if (widthChanged != null)
				{
					goto __obf_state_150_3;
				}
				return;
			__obf_state_150_2:
				{
					Rect rect = ((RectTransform)(rectTransform)).rect;
					num2 = ((Rect*)((nint)(&rect)))->width;
					if (!Mathf.Approximately((num2), (lastWidth)))
					{
						goto __obf_state_150_0;
					}
					return;
				}


		}
	}
}
