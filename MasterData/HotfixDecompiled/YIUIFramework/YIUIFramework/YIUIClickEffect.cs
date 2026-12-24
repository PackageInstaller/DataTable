namespace YIUIFramework
{
	public class YIUIClickEffect : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
	{
		[Tooltip("被影响的目标")]
		public RectTransform targetTsf;

		[Tooltip("变化大小 (倍数)")]
		public float scaleValue = 0.9f;

		[Tooltip("变小时间")]
		public float scaleTime;

		[Tooltip("变大时间")]
		public float popTime;

		private Button m_button;

		private Vector3 targetScale;

		private Vector3 atScale;

		public Ease ease = Ease.OutElastic;

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2733))
			{
				WrappersManagerImpl.GetPatch(2733).__Gen_Wrap_11(this);
				return;
			}
			m_button = GetComponent<Button>();
			if (targetTsf == null)
			{
				targetTsf = transform.gameObject.GetComponent<RectTransform>();
			}
			atScale = targetTsf.localScale;
			targetScale = atScale * scaleValue;
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(2734))
			{
				WrappersManagerImpl.GetPatch(2734).__Gen_Wrap_11(this);
			}
			else
			{
				targetTsf.DOKill();
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2735))
			{
				WrappersManagerImpl.GetPatch(2735).__Gen_Wrap_12(this, eventData);
			}
			else if ((bool)m_button)
			{
				if (m_button.enabled && m_button.interactable)
				{
					targetTsf.DOScale(targetScale, scaleTime).SetEase(ease);
				}
			}
			else
			{
				targetTsf.DOScale(targetScale, scaleTime).SetEase(ease);
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2736))
			{
				WrappersManagerImpl.GetPatch(2736).__Gen_Wrap_12(this, eventData);
				return;
			}
			targetTsf.DOKill();
			targetTsf.DOScale(atScale, popTime).SetEase(ease);
		}
	}
}
