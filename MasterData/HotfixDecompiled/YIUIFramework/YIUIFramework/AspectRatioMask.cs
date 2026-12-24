namespace YIUIFramework
{
	[RequireComponent(typeof(Canvas))]
	public class AspectRatioMask : MonoBehaviour
	{
		private Canvas m_Canvas;

		private RectTransform m_BarMin;

		private RectTransform m_BarMax;

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2214))
			{
				WrappersManagerImpl.GetPatch(2214).__Gen_Wrap_11(this);
				return;
			}
			m_Canvas = GetComponent<Canvas>();
			m_Canvas.enabled = false;
			m_BarMin = CreateBar("BarMin");
			m_BarMax = CreateBar("BarMax");
		}

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(2216))
			{
				WrappersManagerImpl.GetPatch(2216).__Gen_Wrap_11(this);
			}
			else
			{
				YIUISafeAreaSetting.SafeArea.RegisterWithInitValue(OnSafeAreaChange);
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(2220))
			{
				WrappersManagerImpl.GetPatch(2220).__Gen_Wrap_11(this);
			}
			else
			{
				YIUISafeAreaSetting.SafeArea.UnRegister(OnSafeAreaChange);
			}
		}

		private RectTransform CreateBar(string barName)
		{
			if (WrappersManagerImpl.IsPatched(2215))
			{
				return WrappersManagerImpl.GetPatch(2215).__Gen_Wrap_322(this, barName);
			}
			GameObject gameObject = new GameObject(barName)
			{
				layer = base.gameObject.layer
			};
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			rectTransform.SetParent(transform, worldPositionStays: false);
			Image image = gameObject.AddComponent<Image>();
			image.color = Color.black;
			image.raycastTarget = false;
			return rectTransform;
		}

		private void OnSafeAreaChange(int _)
		{
			if (WrappersManagerImpl.IsPatched(2217))
			{
				WrappersManagerImpl.GetPatch(2217).__Gen_Wrap_18(this, _);
				return;
			}
			Vector2 value = YIUISafeAreaSetting.CanvasSize.Value;
			PanelMgr.GetMatchScreenSize(out var width, out var height);
			Vector2 vector = SafeAreaAdapterUtils.CalculateAspectPadding(value, width, height);
			if (vector.x > 0f)
			{
				float num = vector.x / value.x;
				SetAnchor(m_BarMin, Vector2.zero, new Vector2(num, 1f));
				SetAnchor(m_BarMax, new Vector2(1f - num, 0f), Vector2.one);
			}
			else if (vector.y > 0f)
			{
				float num2 = vector.y / value.y;
				SetAnchor(m_BarMin, Vector2.zero, new Vector2(1f, num2));
				SetAnchor(m_BarMax, new Vector2(0f, 1f - num2), Vector2.one);
			}
			else
			{
				SetAnchor(m_BarMin, Vector2.zero, Vector2.zero);
				SetAnchor(m_BarMax, Vector2.zero, Vector2.zero);
			}
			m_Canvas.enabled = vector.x > 0f || vector.y > 0f;
		}

		private static void SetAnchor(RectTransform rect, Vector2 min, Vector2 max)
		{
			if (WrappersManagerImpl.IsPatched(2219))
			{
				WrappersManagerImpl.GetPatch(2219).__Gen_Wrap_399(rect, min, max);
				return;
			}
			rect.anchorMin = min;
			rect.anchorMax = max;
			rect.offsetMin = Vector2.zero;
			rect.offsetMax = Vector2.zero;
		}
	}
}
