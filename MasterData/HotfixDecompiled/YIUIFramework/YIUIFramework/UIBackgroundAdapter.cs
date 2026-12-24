namespace YIUIFramework
{
	[RequireComponent(typeof(RectTransform))]
	[ExecuteAlways]
	public class UIBackgroundAdapter : MonoBehaviour
	{
		[SerializeField]
		private BGFitMode fitMode;

		[Tooltip("仅模式2/3 生效。宽高比 = 宽 / 高，0 表示使用设计分辨率 1920/1080 ≈ 1.7778")]
		[SerializeField]
		private float aspectRatio;

		private RectTransform rect;

		private AspectRatioFitter ratioFitter;

		private const float DesignWidth = 1920f;

		private const float DesignHeight = 1080f;

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2719))
			{
				WrappersManagerImpl.GetPatch(2719).__Gen_Wrap_11(this);
				return;
			}
			EnsureInit();
			Apply();
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(2727))
			{
				WrappersManagerImpl.GetPatch(2727).__Gen_Wrap_11(this);
				return;
			}
			EnsureInit();
			Apply();
		}

		private void EnsureInit()
		{
			if (WrappersManagerImpl.IsPatched(2720))
			{
				WrappersManagerImpl.GetPatch(2720).__Gen_Wrap_11(this);
				return;
			}
			if (rect == null)
			{
				rect = GetComponent<RectTransform>();
			}
			if (aspectRatio <= 0f)
			{
				aspectRatio = 1.7777778f;
			}
		}

		private void Apply()
		{
			if (WrappersManagerImpl.IsPatched(2721))
			{
				WrappersManagerImpl.GetPatch(2721).__Gen_Wrap_11(this);
			}
			else if (!(rect == null))
			{
				bool flag = fitMode == BGFitMode.HeightFill || fitMode == BGFitMode.WidthFill;
				SetRatioFitter(flag);
				switch (fitMode)
				{
				case BGFitMode.StretchFill:
					ApplyStretchFill();
					break;
				case BGFitMode.HeightFill:
					ApplyHeightFill();
					break;
				case BGFitMode.WidthFill:
					ApplyWidthFill();
					break;
				case BGFitMode.Center:
					ApplyCenter();
					break;
				}
			}
		}

		private void ApplyStretchFill()
		{
			if (WrappersManagerImpl.IsPatched(2723))
			{
				WrappersManagerImpl.GetPatch(2723).__Gen_Wrap_11(this);
				return;
			}
			rect.anchorMin = Vector2.zero;
			rect.anchorMax = Vector2.one;
			rect.pivot = new Vector2(0.5f, 0.5f);
			rect.anchoredPosition = Vector2.zero;
			rect.sizeDelta = Vector2.zero;
		}

		private void ApplyHeightFill()
		{
			if (WrappersManagerImpl.IsPatched(2724))
			{
				WrappersManagerImpl.GetPatch(2724).__Gen_Wrap_11(this);
				return;
			}
			ratioFitter.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
			ratioFitter.aspectRatio = aspectRatio;
			rect.anchorMin = new Vector2(0.5f, 0f);
			rect.anchorMax = new Vector2(0.5f, 1f);
			rect.pivot = new Vector2(0.5f, 0.5f);
			rect.anchoredPosition = Vector2.zero;
			rect.sizeDelta = Vector2.zero;
		}

		private void ApplyWidthFill()
		{
			if (WrappersManagerImpl.IsPatched(2725))
			{
				WrappersManagerImpl.GetPatch(2725).__Gen_Wrap_11(this);
				return;
			}
			ratioFitter.aspectMode = AspectRatioFitter.AspectMode.WidthControlsHeight;
			ratioFitter.aspectRatio = aspectRatio;
			rect.anchorMin = new Vector2(0f, 0.5f);
			rect.anchorMax = new Vector2(1f, 0.5f);
			rect.pivot = new Vector2(0.5f, 0.5f);
			rect.anchoredPosition = Vector2.zero;
			rect.sizeDelta = Vector2.zero;
		}

		private void ApplyCenter()
		{
			if (WrappersManagerImpl.IsPatched(2726))
			{
				WrappersManagerImpl.GetPatch(2726).__Gen_Wrap_11(this);
				return;
			}
			rect.anchorMin = new Vector2(0.5f, 0.5f);
			rect.anchorMax = new Vector2(0.5f, 0.5f);
			rect.pivot = new Vector2(0.5f, 0.5f);
			rect.anchoredPosition = Vector2.zero;
			Graphic component = GetComponent<Graphic>();
			if ((bool)component)
			{
				component.SetNativeSize();
			}
		}

		private void SetRatioFitter(bool need)
		{
			if (WrappersManagerImpl.IsPatched(2722))
			{
				WrappersManagerImpl.GetPatch(2722).__Gen_Wrap_22(this, need);
				return;
			}
			if (ratioFitter == null)
			{
				ratioFitter = GetComponent<AspectRatioFitter>();
			}
			if (need)
			{
				if (ratioFitter == null)
				{
					ratioFitter = gameObject.AddComponent<AspectRatioFitter>();
				}
				ratioFitter.enabled = true;
			}
			else if (ratioFitter != null)
			{
				UnityEngine.Object.Destroy(ratioFitter);
				ratioFitter = null;
			}
		}
	}
}
