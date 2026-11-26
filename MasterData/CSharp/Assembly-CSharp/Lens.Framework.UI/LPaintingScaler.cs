using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Extension;
using Lens.Framework.UI.Events;
using Lens.Gameplay.Managers.I18NManager;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using YooAsset;

namespace Lens.Framework.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(AspectRatioFitter))]
public class LPaintingScaler : UIBehaviour, ILayoutGroup, ILayoutController, ILayoutSelfController
{
	[Serializable]
	public class PaintingEvent : UnityEvent2
	{
	}

	[Serializable]
	public class PaintingTouchEvent : UnityEvent2<string>
	{
	}

	public const string TouchRootName = "[touch]";

	public const string FaceRootName = "[face]";

	public const string TouchAreaName_All = "all";

	public const string TouchAreaName_New = "new";

	[SerializeField]
	private string m_targetFrameName;

	[SerializeField]
	private string m_fallbackFrameName;

	private Color m_curColor = Color.white;

	public Color color = Color.white;

	private Dictionary<string, List<string>> charaFaceListDict = new Dictionary<string, List<string>>();

	private string m_curFaceName = "";

	private Image m_curFaceImage;

	private Spine.AnimationState.TrackEntryDelegate completeDelegate;

	[SerializeField]
	public string faceName = "";

	[SerializeField]
	private GraphicMaterialSwitcher m_materialSwitcher;

	[SerializeField]
	private int m_materialIndex = -1;

	[SerializeField]
	public string startingAnimation = "";

	private string m_playAnimation = "";

	private Action playAnimationCallback;

	private LPaintingScaleList m_paintingScaleList;

	private readonly List<Image> m_imageList = new List<Image>();

	public List<LMeshImage> lMeshImageList;

	public Action loadCallBack;

	private InstantiateHandle m_currentHandle;

	private string m_currentPaintPath;

	private InstantiateHandle m_delayedReleaseHandle;

	private bool m_isSwitching;

	[SerializeField]
	private PaintingEvent m_onLoad = new PaintingEvent();

	private SkeletonGraphic m_skeletonGraphic;

	private Transform m_faceRoot;

	private bool m_hideRole;

	private bool m_hideBg;

	private float m_tween = 1f;

	[SerializeField]
	private PaintingTouchEvent m_onTouch = new PaintingTouchEvent();

	private RectTransform m_Rect;

	private AspectRatioFitter m_Fitter;

	private Dictionary<RectTransform, Rect> frameRects = new Dictionary<RectTransform, Rect>();

	private string playAnimation
	{
		get
		{
			return m_playAnimation;
		}
		set
		{
			m_playAnimation = value;
			playAnimationCallback = () =>
			{
				m_skeletonGraphic.AnimationState.SetAnimation(0, m_playAnimation, loop: false);
				completeDelegate = (TrackEntry t) =>
				{
					m_skeletonGraphic.AnimationState.Complete -= completeDelegate;
					if (!string.IsNullOrEmpty(startingAnimation))
					{
						m_skeletonGraphic.AnimationState.SetAnimation(0, startingAnimation, loop: true);
					}
				};
				m_skeletonGraphic.AnimationState.Complete += completeDelegate;
				playAnimationCallback = null;
			};
			if ((bool)m_skeletonGraphic && !m_isSwitching)
			{
				playAnimationCallback();
			}
		}
	}

	public int materialIndex
	{
		get
		{
			return m_materialIndex;
		}
		set
		{
			m_materialIndex = value;
			UpdateMaterials();
		}
	}

	public PaintingEvent onLoad
	{
		get
		{
			return m_onLoad;
		}
		set
		{
			m_onLoad = value;
		}
	}

	private Transform faceRoot
	{
		get
		{
			if (m_paintingScaleList != null && (object)m_faceRoot == null)
			{
				m_faceRoot = m_paintingScaleList.transform.Find("[face]");
			}
			return m_faceRoot;
		}
	}

	public bool hideRole
	{
		get
		{
			return m_hideRole;
		}
		set
		{
			m_hideRole = value;
			if (!m_isSwitching)
			{
				SetPaintingLayersActive("_role", !m_hideRole);
				SetFaceRootActive(!m_hideRole);
			}
		}
	}

	public bool hideBg
	{
		get
		{
			return m_hideBg;
		}
		set
		{
			m_hideBg = value;
			if (!m_isSwitching)
			{
				SetPaintingLayersActive("_bg", !m_hideBg);
			}
		}
	}

	public string FrameName
	{
		get
		{
			return m_targetFrameName;
		}
		set
		{
			m_targetFrameName = value;
			SetDirty();
		}
	}

	public string FallbackFrameName
	{
		get
		{
			return m_fallbackFrameName;
		}
		set
		{
			m_fallbackFrameName = value;
			SetDirty();
		}
	}

	public string currentPaintPath => m_currentPaintPath;

	public bool isPaintingDisplayed
	{
		get
		{
			if (m_currentHandle == null || !m_currentHandle.IsDone || !(m_currentHandle.Result != null))
			{
				return m_delayedReleaseHandle != null;
			}
			return true;
		}
	}

	public GameObject currentPaintingRoot
	{
		get
		{
			if (m_currentHandle == null || !m_currentHandle.IsDone || !(m_currentHandle.Result != null))
			{
				return null;
			}
			return m_currentHandle.Result;
		}
	}

	public float Tween
	{
		get
		{
			return m_tween;
		}
		set
		{
			m_tween = value;
			SetDirty();
		}
	}

	public PaintingTouchEvent onTouch
	{
		get
		{
			return m_onTouch;
		}
		set
		{
			m_onTouch = value;
		}
	}

	private RectTransform rectTransform
	{
		get
		{
			if (m_Rect == null)
			{
				m_Rect = GetComponent<RectTransform>();
			}
			return m_Rect;
		}
	}

	private AspectRatioFitter aspectRatioFitter
	{
		get
		{
			if (m_Fitter == null)
			{
				m_Fitter = GetComponent<AspectRatioFitter>();
			}
			return m_Fitter;
		}
	}

	public void setPlayAnimation(string animName)
	{
		playAnimation = animName;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		SetDirty();
	}

	protected virtual void Update()
	{
		ApplyFaceNameIfNeeded();
		ApplyColorIfNeeded();
	}

	private void ApplyColorIfNeeded()
	{
		if (m_imageList == null || (color.r == m_curColor.r && color.g == m_curColor.g && color.b == m_curColor.b && color.a == m_curColor.a))
		{
			return;
		}
		foreach (Image image in m_imageList)
		{
			if ((bool)image)
			{
				image.color = color;
			}
		}
		if ((bool)m_curFaceImage)
		{
			m_curFaceImage.color = color;
		}
		m_curColor = color;
	}

	[ContextMenu("应用表情")]
	private void ApplyFaceNameIfNeeded()
	{
		if (faceRoot == null || m_isSwitching || faceName == m_curFaceName)
		{
			return;
		}
		if (string.IsNullOrEmpty(faceName))
		{
			m_curFaceImage = null;
		}
		foreach (Transform item in faceRoot)
		{
			GameObject gameObject = item.gameObject;
			bool flag = gameObject.name == faceName;
			if (gameObject.activeSelf != flag)
			{
				gameObject.SetActive(flag);
			}
			if (flag)
			{
				m_curFaceImage = gameObject.GetComponent<Image>();
				if ((bool)m_curFaceImage)
				{
					m_curFaceImage.color = m_curColor;
				}
			}
		}
		m_curFaceName = faceName;
	}

	public virtual void SetLayoutHorizontal()
	{
		UpdatePaintings();
	}

	public virtual void SetLayoutVertical()
	{
	}

	protected override void OnRectTransformDimensionsChange()
	{
		SetDirty();
	}

	private void SetDirty()
	{
		if (IsActive())
		{
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		}
	}

	public void Snapshoot()
	{
		frameRects.Clear();
		if (this.rectTransform.rect.width == 0f || this.rectTransform.rect.height == 0f)
		{
			return;
		}
		foreach (RectTransform item in this.rectTransform)
		{
			Rect rect = item.rect;
			Rect value = new Rect
			{
				width = rectTransform.rect.width / item.localScale.x,
				height = rectTransform.rect.height / item.localScale.y,
				center = new Vector2(item.pivot.x * rect.width, item.pivot.y * rect.height)
			};
			frameRects.Add(item, value);
		}
	}

	public void CleanSnapShoot()
	{
		frameRects.Clear();
		SetDirty();
	}

	protected override void OnDestroy()
	{
		m_onTouch?.RemoveAllListeners();
		m_onLoad?.RemoveAllListeners();
		ReleaseCurrentHandle();
	}

	private static int ResolvePaintingPrefabLayer(Transform start)
	{
		Transform transform = start;
		while (transform != null)
		{
			if (transform.GetComponent<Canvas>() != null)
			{
				return transform.gameObject.layer;
			}
			transform = transform.parent;
		}
		if (!(start != null))
		{
			return 0;
		}
		return start.gameObject.layer;
	}

	public void LoadCompleted(InstantiateHandle handle)
	{
		if (!this || handle != m_currentHandle)
		{
			return;
		}
		if (handle.Result == null)
		{
			ReleaseHandle(m_currentHandle);
			m_currentHandle = null;
			m_currentPaintPath = null;
			m_isSwitching = false;
			return;
		}
		m_isSwitching = false;
		if ((bool)m_materialSwitcher)
		{
			m_materialSwitcher.Restore();
		}
		GameObject result = handle.Result;
		result.SetLayerRecursive(ResolvePaintingPrefabLayer(transform));
		m_paintingScaleList = result.GetComponent<LPaintingScaleList>();
		m_skeletonGraphic = result.GetComponentInChildren<SkeletonGraphic>(includeInactive: true);
		m_curColor = Color.white;
		m_curFaceName = "";
		m_faceRoot = null;
		m_imageList.Clear();
		result.GetComponentsInChildren(includeInactive: true, m_imageList);
		ApplyColorIfNeeded();
		lMeshImageList.Clear();
		result.GetComponentsInChildren(includeInactive: true, lMeshImageList);
		UpdatePaintings();
		UpdateTouchButtonListeners();
		hideBg = m_hideBg;
		hideRole = m_hideRole;
		ApplyFaceNameIfNeeded();
		UpdateMaterials();
		ApplyHxHarmony(result);
		ReleaseHandle(m_delayedReleaseHandle);
		m_delayedReleaseHandle = null;
		loadCallBack?.Invoke();
		onLoad?.Invoke();
		if ((bool)m_skeletonGraphic)
		{
			playAnimationCallback?.Invoke();
			if (!string.IsNullOrEmpty(startingAnimation))
			{
				m_skeletonGraphic.AnimationState.SetAnimation(0, startingAnimation, loop: true);
			}
		}
	}

	private static void ApplyHxHarmony(GameObject paintingRoot)
	{
		if (!(paintingRoot == null))
		{
			HXSwitchSpineL2D component = paintingRoot.GetComponent<HXSwitchSpineL2D>();
			if (component != null)
			{
				component.Refresh();
			}
		}
	}

	public void LoadPainting(string paintPath)
	{
		if (paintPath == m_currentPaintPath)
		{
			loadCallBack?.Invoke();
			onLoad?.Invoke();
			return;
		}
		m_currentPaintPath = paintPath;
		if (string.IsNullOrEmpty(paintPath))
		{
			ReleaseHandle(m_delayedReleaseHandle);
			m_delayedReleaseHandle = null;
			ReleaseHandle(m_currentHandle);
			m_currentHandle = null;
			m_isSwitching = false;
			m_paintingScaleList = null;
			m_skeletonGraphic = null;
			m_curColor = Color.white;
			m_curFaceName = "";
			m_faceRoot = null;
			m_imageList.Clear();
			lMeshImageList.Clear();
			if ((bool)m_materialSwitcher)
			{
				m_materialSwitcher.Restore();
			}
			return;
		}
		if (m_currentHandle != null)
		{
			if (m_currentHandle.IsDone && m_currentHandle.Result != null)
			{
				ReleaseHandle(m_delayedReleaseHandle);
				m_delayedReleaseHandle = m_currentHandle;
			}
			else
			{
				ReleaseHandle(m_currentHandle);
			}
		}
		m_isSwitching = true;
		m_currentHandle = AzurAssets.InstantiateAsync(paintPath, transform, AssetLoadPriority.GetPriority("UI_Page"));
		m_currentHandle.Completed += LoadCompleted;
	}

	public void UpdatePaintings()
	{
		if (m_paintingScaleList == null || m_isSwitching)
		{
			return;
		}
		RectTransform rectTransform = m_paintingScaleList.transform as RectTransform;
		if ((bool)rectTransform)
		{
			if (m_paintingScaleList.GetScaleData(FrameName, out var data))
			{
				rectTransform.anchoredPosition = data.anchoredPosition;
				rectTransform.localScale = data.scale * Vector3.one;
			}
			else if (m_paintingScaleList.GetScaleData(FallbackFrameName, out data))
			{
				rectTransform.anchoredPosition = data.anchoredPosition;
				rectTransform.localScale = data.scale * Vector3.one;
			}
			else
			{
				rectTransform.anchoredPosition = Vector2.zero;
				rectTransform.localScale = Vector3.one;
			}
		}
	}

	private void SetPaintingLayersActive(string layerSuffix, bool active)
	{
		if (!(m_paintingScaleList != null))
		{
			return;
		}
		foreach (Transform item in m_paintingScaleList.transform)
		{
			string text = item.name;
			if (text.StartsWith("tex_") && text.EndsWith(layerSuffix) && item.gameObject.activeSelf != active)
			{
				item.gameObject.SetActive(active);
			}
		}
	}

	public void UpdateTouchButtonListeners()
	{
		if (m_paintingScaleList == null)
		{
			return;
		}
		Transform transform = m_paintingScaleList.transform.Find("[touch]");
		if (!transform)
		{
			return;
		}
		LButton[] componentsInChildren = transform.GetComponentsInChildren<LButton>();
		if (componentsInChildren == null)
		{
			return;
		}
		LButton[] array = componentsInChildren;
		foreach (LButton btn in array)
		{
			btn.onClick.RemoveAllListeners();
			btn.onClick.AddListener(() =>
			{
				m_onTouch?.Invoke(btn.gameObject.name);
			});
		}
	}

	public void UpdateMaterials()
	{
		if ((bool)m_materialSwitcher)
		{
			m_materialSwitcher.Switch(materialIndex);
		}
	}

	private void SetFaceRootActive(bool active)
	{
		if ((bool)faceRoot)
		{
			faceRoot.gameObject.SetActive(active);
		}
	}

	private void ReleaseHandle(InstantiateHandle handle)
	{
		handle?.Release();
	}

	public void ReleaseCurrentHandle()
	{
		ReleaseHandle(m_delayedReleaseHandle);
		m_delayedReleaseHandle = null;
		ReleaseHandle(m_currentHandle);
		m_currentHandle = null;
		m_currentPaintPath = null;
		m_isSwitching = false;
	}
}
