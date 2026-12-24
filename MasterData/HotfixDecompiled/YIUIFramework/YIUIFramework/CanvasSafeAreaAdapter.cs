namespace YIUIFramework
{
	public class CanvasSafeAreaAdapter : MonoBehaviour
	{
		private struct ChildOffset
		{
			public RectTransform rect;

			public Vector2 origMin;

			public Vector2 origMax;

			public bool ignoreSafeArea;

			public bool ignoreAspect;
		}

		[Header("适配配置")]
		[SerializeField]
		private AdaptDiectionSetting adaptDiectionSetting = new AdaptDiectionSetting();

		private Vector2 _canvasSize;

		private Rect _designSafeArea;

		private List<ChildOffset> _targetChilds;

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(2221))
			{
				WrappersManagerImpl.GetPatch(2221).__Gen_Wrap_11(this);
				return;
			}
			RefreshMetrics();
			InitTargetChilds();
			YIUISafeAreaSetting.SafeArea.RegisterWithInitValue(OnSafeAreaChange);
		}

		private void OnSafeAreaChange(int offset)
		{
			if (WrappersManagerImpl.IsPatched(2226))
			{
				WrappersManagerImpl.GetPatch(2226).__Gen_Wrap_18(this, offset);
				return;
			}
			RefreshMetrics();
			float percent = (float)offset / 100f - 1f;
			SafeAreaAdapterUtils.SetOffset(adaptDiectionSetting, _canvasSize, _designSafeArea, percent);
			UpdateAllChildsPadding();
		}

		private void RefreshMetrics()
		{
			if (WrappersManagerImpl.IsPatched(2222))
			{
				WrappersManagerImpl.GetPatch(2222).__Gen_Wrap_11(this);
				return;
			}
			_canvasSize = YIUISafeAreaSetting.CanvasSize.Value;
			Rect value = YIUISafeAreaSetting.DesignSafeArea.Value;
			if (value.width > 0f && value.height > 0f)
			{
				_designSafeArea = value;
			}
		}

		private void InitTargetChilds()
		{
			if (WrappersManagerImpl.IsPatched(2223))
			{
				WrappersManagerImpl.GetPatch(2223).__Gen_Wrap_11(this);
				return;
			}
			List<ChildOffset> targetChilds = _targetChilds;
			_targetChilds = new List<ChildOffset>();
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				RectTransform component = child.GetComponent<RectTransform>();
				if (component == null)
				{
					UnityEngine.Debug.Log("[CanvasSafeAreaAdapter] 子节点「" + child.name + "」无 RectTransform，跳过适配");
				}
				else if (IsFullScreenAnchor(component))
				{
					_targetChilds.Add(CaptureChild(component, child, targetChilds));
				}
			}
		}

		private static bool IsFullScreenAnchor(RectTransform childRect)
		{
			if (WrappersManagerImpl.IsPatched(2224))
			{
				return WrappersManagerImpl.GetPatch(2224).__Gen_Wrap_21(childRect);
			}
			if (Mathf.Approximately(childRect.anchorMin.x, 0f) && Mathf.Approximately(childRect.anchorMin.y, 0f) && Mathf.Approximately(childRect.anchorMax.x, 1f))
			{
				return Mathf.Approximately(childRect.anchorMax.y, 1f);
			}
			return false;
		}

		private static ChildOffset CaptureChild(RectTransform childRect, Transform childTrans, List<ChildOffset> prevTarget)
		{
			if (WrappersManagerImpl.IsPatched(2225))
			{
				return WrappersManagerImpl.GetPatch(2225).__Gen_Wrap_400(childRect, childTrans, prevTarget);
			}
			ChildOffset result = new ChildOffset
			{
				rect = childRect,
				origMin = childRect.offsetMin,
				origMax = childRect.offsetMax,
				ignoreSafeArea = (childTrans.GetComponent<IgnoreSafeAreaAdapter>() != null),
				ignoreAspect = (childTrans.GetComponent<IgnoreAspectRatioAdapter>() != null)
			};
			if (prevTarget == null)
			{
				return result;
			}
			for (int i = 0; i < prevTarget.Count; i++)
			{
				if (!(prevTarget[i].rect != childRect))
				{
					result.origMin = prevTarget[i].origMin;
					result.origMax = prevTarget[i].origMax;
					break;
				}
			}
			return result;
		}

		private void UpdateAllChildsPadding()
		{
			if (WrappersManagerImpl.IsPatched(2228))
			{
				WrappersManagerImpl.GetPatch(2228).__Gen_Wrap_11(this);
			}
			else if (_targetChilds != null && _targetChilds.Count != 0)
			{
				RefreshMetrics();
				Vector4 vector = SafeAreaAdapterUtils.CalculateFinalPadding(adaptDiectionSetting, _canvasSize, _designSafeArea);
				PanelMgr.GetMatchScreenSize(out var width, out var height);
				Vector2 vector2 = SafeAreaAdapterUtils.CalculateAspectPadding(_canvasSize, width, height);
				string[] array = new string[16]
				{
					"[SafeArea] ", gameObject.name, " canvasSize=", null, null, null, null, null, null, null,
					null, null, null, null, null, null
				};
				Vector2 canvasSize = _canvasSize;
				array[3] = canvasSize.ToString();
				array[4] = " designSafeArea=";
				Rect designSafeArea = _designSafeArea;
				array[5] = designSafeArea.ToString();
				array[6] = " judge=";
				array[7] = width.ToString();
				array[8] = "x";
				array[9] = height.ToString();
				array[10] = " final=";
				Vector4 vector3 = vector;
				array[11] = vector3.ToString();
				array[12] = " aspect=";
				canvasSize = vector2;
				array[13] = canvasSize.ToString();
				array[14] = " children=";
				array[15] = _targetChilds.Count.ToString();
				Log.LogInfo(string.Concat(array));
				for (int i = 0; i < _targetChilds.Count; i++)
				{
					ChildOffset childOffset = _targetChilds[i];
					childOffset.rect.ApplyPaddingToRect(adaptDiectionSetting, vector, childOffset.ignoreAspect ? Vector2.zero : vector2, !childOffset.ignoreSafeArea, childOffset.origMin, childOffset.origMax);
				}
			}
		}

		public void SetAdaptSwitch(SafeAreaDirection direction, bool enable)
		{
			if (WrappersManagerImpl.IsPatched(2231))
			{
				WrappersManagerImpl.GetPatch(2231).__Gen_Wrap_404(this, direction, enable);
				return;
			}
			SafeAreaAdapterUtils.SetAdaptSwitch(adaptDiectionSetting, direction, enable);
			UpdateAllChildsPadding();
		}

		public void RefreshAdapt()
		{
			if (WrappersManagerImpl.IsPatched(2233))
			{
				WrappersManagerImpl.GetPatch(2233).__Gen_Wrap_11(this);
			}
			else
			{
				UpdateAllChildsPadding();
			}
		}

		public void RefreshChildList()
		{
			if (WrappersManagerImpl.IsPatched(2234))
			{
				WrappersManagerImpl.GetPatch(2234).__Gen_Wrap_11(this);
				return;
			}
			InitTargetChilds();
			UpdateAllChildsPadding();
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(2235))
			{
				WrappersManagerImpl.GetPatch(2235).__Gen_Wrap_11(this);
			}
			else
			{
				YIUISafeAreaSetting.SafeArea.UnRegister(OnSafeAreaChange);
			}
		}
	}
}
