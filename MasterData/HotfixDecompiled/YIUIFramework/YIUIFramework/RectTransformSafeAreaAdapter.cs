namespace YIUIFramework
{
	public class RectTransformSafeAreaAdapter : MonoBehaviour
	{
		[Header("适配配置")]
		[SerializeField]
		private AdaptDiectionSetting adaptDiectionSetting = new AdaptDiectionSetting();

		private Vector2 _canvasSize;

		private Rect _designSafeArea;

		private RectTransform _rectTransform;

		private Vector2 m_origMin;

		private Vector2 m_origMax;

		private bool m_ignoreAspect;

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(2236))
			{
				WrappersManagerImpl.GetPatch(2236).__Gen_Wrap_11(this);
				return;
			}
			_rectTransform = GetComponent<RectTransform>();
			m_origMin = _rectTransform.offsetMin;
			m_origMax = _rectTransform.offsetMax;
			m_ignoreAspect = GetComponent<IgnoreAspectRatioAdapter>() != null;
			RefreshMetrics();
			YIUISafeAreaSetting.SafeArea.RegisterWithInitValue(OnSafeAreaChange);
		}

		private void OnSafeAreaChange(int offset)
		{
			if (WrappersManagerImpl.IsPatched(2238))
			{
				WrappersManagerImpl.GetPatch(2238).__Gen_Wrap_18(this, offset);
				return;
			}
			RefreshMetrics();
			float percent = (float)offset / 100f - 1f;
			SafeAreaAdapterUtils.SetOffset(adaptDiectionSetting, _canvasSize, _designSafeArea, percent);
			Vector4 padding = SafeAreaAdapterUtils.CalculateFinalPadding(adaptDiectionSetting, _canvasSize, _designSafeArea);
			PanelMgr.GetMatchScreenSize(out var width, out var height);
			Vector2 vector = SafeAreaAdapterUtils.CalculateAspectPadding(_canvasSize, width, height);
			_rectTransform.ApplyPaddingToRect(adaptDiectionSetting, padding, m_ignoreAspect ? Vector2.zero : vector, includeSafeArea: true, m_origMin, m_origMax);
		}

		private void RefreshMetrics()
		{
			if (WrappersManagerImpl.IsPatched(2237))
			{
				WrappersManagerImpl.GetPatch(2237).__Gen_Wrap_11(this);
				return;
			}
			Vector2 value = YIUISafeAreaSetting.CanvasSize.Value;
			if (value.x > 0f && value.y > 0f)
			{
				_canvasSize = value;
			}
			Rect value2 = YIUISafeAreaSetting.DesignSafeArea.Value;
			if (value2.width > 0f && value2.height > 0f)
			{
				_designSafeArea = value2;
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(2239))
			{
				WrappersManagerImpl.GetPatch(2239).__Gen_Wrap_11(this);
			}
			else
			{
				YIUISafeAreaSetting.SafeArea.UnRegister(OnSafeAreaChange);
			}
		}
	}
}
