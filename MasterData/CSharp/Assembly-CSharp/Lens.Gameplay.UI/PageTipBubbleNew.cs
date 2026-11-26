using System;
using Azur.Gameplay;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageTipBubbleNew")]
public class PageTipBubbleNew : Page, IUpdateSystem
{
	private const string GO_ARROW = "go_arrow";

	private const string COLOR_BG = "color_bg";

	private const string COLOR_BG_BORDER = "color_bgBorder";

	private GameObjectBinderWrapBool m_goArrow;

	private LImageBinderWrapColor m_colorBg;

	private LImageBinderWrapColor m_colorBgBorder;

	private const string TOGGLE_ANIMATION = "toggleAnimation";

	private const string ARROW_ROOT_RECT = "arrowRootRect";

	private const string ARROW_RECT = "arrowRect";

	private const string CONTENT_ROOT = "contentRoot";

	private const string BUBBLE_RECT = "bubbleRect";

	private PlayAnimationController m_toggleAnimation;

	private RectTransform m_arrowRootRect;

	private RectTransform m_arrowRect;

	private RectTransform m_contentRoot;

	private RectTransform m_bubbleRect;

	public static readonly string Name = "pageTipBubbleNew";

	private readonly Vector2 m_defaultSizeDelta = new Vector2(40f, 40f);

	private readonly Vector2 m_verticalSize = new Vector2(30f, 18f);

	private readonly Vector2 m_horizontalSize = new Vector2(18f, 30f);

	private readonly float m_defaultDistance = 64f;

	private readonly Vector4 m_defaultBubbleRectSize = new Vector4(1.5f, 10f, 1.5f, 2f);

	private Canvas _rootCanvas;

	private Vector2 _rootViewSize;

	private TimerComponent m_timer;

	private float m_bangSize;

	private UITipBubbleParams m_options;

	private int m_startPointIndex;

	private bool m_bInited;

	private bool m_bCanTouch = true;

	private int m_delayHideSelfFrameNum = -1;

	private string m_bLoadPrefabPath;

	private GameObject m_pfObj;

	private UIModule m_curModule;

	private uint m_loadChildPrefabHandlerId;

	private Vector2 m_deltaSize;

	private Vector2 m_borderDistance;

	private float m_rectW;

	private float m_rectH;

	private float m_screenH;

	private float m_screenW;

	private int m_curChildInstanceId;

	private GameObject m_parentGo;

	private RectTransform m_rect;

	public RectTransform BubbleRect => m_bubbleRect;

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleAnimation = bind.GetComponent<PlayAnimationController>("toggleAnimation");
		m_arrowRootRect = bind.GetComponent<RectTransform>("arrowRootRect");
		m_arrowRect = bind.GetComponent<RectTransform>("arrowRect");
		m_contentRoot = bind.GetComponent<RectTransform>("contentRoot");
		m_bubbleRect = bind.GetComponent<RectTransform>("bubbleRect");
		m_goArrow = new GameObjectBinderWrapBool("go_arrow", bind);
		m_colorBg = new LImageBinderWrapColor("color_bg", bind);
		m_colorBgBorder = new LImageBinderWrapColor("color_bgBorder", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		FindRootCanvas();
		_rootViewSize = GetViewSize();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshGamepadBottomCutsGroup();
		RefreshDatas(options as UITipBubbleParams);
	}

	private void RefreshGamepadBottomCutsGroup()
	{
		if (!(inputActionBinding == null))
		{
			ScriptablePageMode scriptablePageMode = UIManager.GetGroup(EUIGroup.Stack)?.preTop;
			bool flag = scriptablePageMode != null && scriptablePageMode.name == "pageHero";
			inputActionBinding.SetBottomCutsGroupInitName(flag ? "BackOnly_Offset" : "BackOnly");
		}
	}

	private void RefreshDatas(UITipBubbleParams options)
	{
		m_options = options;
		m_startPointIndex = 0;
		m_bInited = false;
		m_bCanTouch = true;
		m_bangSize = 0f;
		SetScale(Vector3.zero);
		Init();
		m_goArrow.Value = !m_options.bHideArrow;
		m_colorBg.Value = new Color(1f, 1f, 1f, (m_options.alpha >= 0f) ? m_options.alpha : 1f);
		ref LImageBinderWrapColor colorBgBorder = ref m_colorBgBorder;
		float a;
		if (m_options.bgBorderAlpha >= 0f)
		{
			a = m_options.bgBorderAlpha;
		}
		else
		{
			a = ((m_options.alpha >= 0f) ? m_options.alpha : 1f);
		}
		colorBgBorder.Value = new Color(1f, 1f, 1f, a);
		m_delayHideSelfFrameNum = -1;
	}

	private void SetScale(Vector3 scale)
	{
		if (!(gameObject == null))
		{
			gameObject.transform.localScale = scale;
		}
	}

	private void Init()
	{
		Action<GameObject> action = (GameObject childObj) =>
		{
			if (m_options.moduleType != null)
			{
				if (m_curModule != null)
				{
					m_curModule.SetOptions(m_options.moduleOptions);
				}
				else
				{
					m_curModule = UIEntityRegistry.CreateAndAddEntity(m_options.moduleType, childObj, (IUIEntity)this) as UIModule;
					m_curModule.SetOptions(m_options.moduleOptions);
				}
			}
			if (m_options.trans == null)
			{
				HideSelf();
			}
			else
			{
				SetScale(Vector3.one);
				Vector3 position = m_options.trans.position;
				Vector3 vector = UIManager.root.InverseTransformPoint(position);
				if (m_options.posOffset != Vector3.zero)
				{
					vector += m_options.posOffset;
				}
				(gameObject.transform as RectTransform).anchoredPosition3D = new Vector3(vector.x, vector.y, 0f);
				gameObject.transform.localScale = Vector3.one;
				m_deltaSize = ((m_options.transSize != Vector2.zero) ? m_options.transSize : m_defaultSizeDelta);
				m_borderDistance = m_options.borderDistance;
				InitUIBubbleBase(m_options.pointTo, m_options.bCanTouch);
				m_timer.AddTimerOnce("RefreshNavAfterLoad", (float _) =>
				{
					m_curModule?.navigationBinding?.ResetCurrentArea();
				}, 0.15f);
			}
		};
		if (!string.IsNullOrEmpty(m_bLoadPrefabPath) && m_bLoadPrefabPath.Equals(m_options.prefabPath))
		{
			if (!(m_pfObj == null))
			{
				action(m_pfObj);
			}
		}
		else
		{
			LoadChildPrefabAsync(m_options.prefabPath, action);
		}
	}

	private void LoadChildPrefabAsync(string pfPath, Action<GameObject> cbk)
	{
		m_bLoadPrefabPath = pfPath;
		UIManager.uiLoader.SpawnAsync(pfPath, (uint uid, GameObject go) =>
		{
			if (go == null)
			{
				MJLog.LogError("cant load asset from {0}", pfPath, ELogModule.UIMgr);
			}
			else if (m_bLoadPrefabPath == null || m_bLoadPrefabPath != pfPath)
			{
				PrefabManager.Instance.RecycleByLoader(uid);
			}
			else
			{
				ReleaseChildPrefab();
				m_loadChildPrefabHandlerId = uid;
				m_pfObj = go;
				RectTransform rectTransform = m_pfObj.transform as RectTransform;
				if (rectTransform != null)
				{
					rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
					rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
					rectTransform.pivot = new Vector2(0.5f, 0.5f);
					rectTransform.anchoredPosition3D = Vector3.zero;
				}
				m_pfObj.transform.localScale = Vector3.one;
				cbk?.Invoke(m_pfObj);
			}
		}, m_contentRoot, defaultActive: true, EAssetOperationModule.UI, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
	}

	private void ReleaseChildPrefab()
	{
		if (m_pfObj != null)
		{
			BoundGameObject.Destroy(m_pfObj);
			m_pfObj = null;
		}
		if (m_curModule != null)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(m_curModule);
			m_curModule = null;
		}
		if (m_loadChildPrefabHandlerId != 0)
		{
			PrefabManager.Instance.RecycleByLoader(m_loadChildPrefabHandlerId);
			m_loadChildPrefabHandlerId = 0u;
		}
	}

	private void InitUIBubbleBase(int pointTo, bool bCanTouch)
	{
		m_bCanTouch = bCanTouch;
		m_startPointIndex = pointTo;
		SetImgContentSize(m_pfObj.transform as RectTransform);
		m_bInited = true;
	}

	private void SetImgContentSize(RectTransform childTrans)
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(childTrans);
		Vector2 sizeDelta = childTrans.sizeDelta;
		childTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, sizeDelta.y);
		childTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, sizeDelta.x);
		UpdateContainerSize(sizeDelta);
	}

	private void SetImageContentSizeAndPivot(RectTransform childTrans, Vector2 pivot)
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(childTrans);
		Vector2 sizeDelta = childTrans.sizeDelta;
		childTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, sizeDelta.y);
		childTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, sizeDelta.x);
		Vector2 pivot2 = m_bubbleRect.pivot;
		SetImageAnchored(m_bubbleRect, pivot);
		Vector2 vector = m_bubbleRect.pivot * m_bubbleRect.rect.size - pivot2 * m_bubbleRect.rect.size;
		Vector2 anchoredPosition = m_bubbleRect.anchoredPosition;
		m_bubbleRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, sizeDelta.x + m_borderDistance.x * 2f);
		m_bubbleRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, sizeDelta.y + m_borderDistance.y * 2f);
		m_bubbleRect.anchoredPosition = anchoredPosition + vector;
	}

	private void UpdateContainerSize(Vector2 childSizeDelta)
	{
		m_bubbleRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, childSizeDelta.x + m_borderDistance.x * 2f);
		m_bubbleRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, childSizeDelta.y + m_borderDistance.y * 2f);
		SetPosition();
	}

	private void SetImageAnchored(RectTransform obj, Vector2 pivot)
	{
		obj.pivot = pivot;
	}

	private bool TrySetPosLeft(Vector2 initPos, float rectW, float rectH, float screenW, float screenH, Vector2 transSize)
	{
		Vector2 horizontalSize = m_horizontalSize;
		if (initPos.x - (horizontalSize.x + transSize.x) - rectW >= (0f - (screenW - m_defaultDistance)) / 2f)
		{
			SetImageAnchored(m_arrowRootRect, new Vector2(1f, 0.5f));
			m_arrowRect.localEulerAngles = Vector3.zero;
			m_arrowRect.anchoredPosition3D = Vector3.zero;
			m_arrowRootRect.anchoredPosition3D = new Vector3(0f - transSize.x, 0f, 0f);
			SetImageAnchored(m_bubbleRect, new Vector2(1f, 0.5f));
			Vector2 bubbleOffset = m_options.bubbleOffset;
			rectH += m_defaultDistance;
			float num = 0f;
			float num2 = initPos.y + bubbleOffset.y;
			if (num2 + rectH / 2f > screenH / 2f)
			{
				num = screenH / 2f - (num2 + rectH / 2f);
			}
			else if (num2 - rectH / 2f < (0f - screenH) / 2f)
			{
				num = (0f - screenH) / 2f + rectH / 2f - num2;
			}
			m_bubbleRect.anchoredPosition3D = new Vector3(0f - (horizontalSize.x + transSize.x + m_defaultBubbleRectSize.x) + bubbleOffset.x, bubbleOffset.y + num, 0f);
			return true;
		}
		return false;
	}

	private bool TrySetPosTop(Vector2 initPos, float rectW, float rectH, float screenW, float screenH, Vector2 transSize)
	{
		Vector2 verticalSize = m_verticalSize;
		if (initPos.y + verticalSize.y + rectH <= (screenH - m_defaultDistance) / 2f)
		{
			SetImageAnchored(m_arrowRootRect, new Vector2(0.5f, 0f));
			m_arrowRect.localEulerAngles = new Vector3(0f, 0f, -90f);
			m_arrowRect.anchoredPosition3D = new Vector3(0f, -6f, 0f);
			m_arrowRootRect.anchoredPosition3D = new Vector3(0f, transSize.y, 0f);
			SetImageAnchored(m_bubbleRect, new Vector2(0.5f, 0f));
			Vector2 bubbleOffset = m_options.bubbleOffset;
			rectW += m_defaultDistance;
			float num = 0f;
			float num2 = initPos.x + bubbleOffset.x;
			if (num2 + rectW / 2f > screenW / 2f)
			{
				num = screenW / 2f - (num2 + rectW / 2f);
			}
			else if (num2 - rectW / 2f < (0f - screenW) / 2f)
			{
				num = (0f - screenW) / 2f + rectW / 2f - num2;
			}
			m_bubbleRect.anchoredPosition3D = new Vector3(bubbleOffset.x + num, verticalSize.y + transSize.y + m_defaultBubbleRectSize.w + bubbleOffset.y, 0f);
			return true;
		}
		return false;
	}

	private bool TrySetPosRight(Vector2 initPos, float rectW, float rectH, float screenW, float screenH, Vector2 transSize)
	{
		Vector2 horizontalSize = m_horizontalSize;
		if (initPos.x + horizontalSize.x + rectW <= (screenW - m_defaultDistance) / 2f)
		{
			SetImageAnchored(m_arrowRootRect, new Vector2(0f, 0.5f));
			m_arrowRect.localEulerAngles = new Vector3(0f, 0f, 180f);
			m_arrowRect.anchoredPosition3D = Vector3.zero;
			m_arrowRootRect.anchoredPosition3D = new Vector3(transSize.x, 0f, 0f);
			SetImageAnchored(m_bubbleRect, new Vector2(0f, 0.5f));
			Vector2 bubbleOffset = m_options.bubbleOffset;
			rectH += m_defaultDistance;
			float num = 0f;
			float num2 = initPos.y + bubbleOffset.y;
			if (num2 + rectH / 2f > screenH / 2f)
			{
				num = screenH / 2f - (num2 + rectH / 2f);
			}
			else if (num2 - rectH / 2f < (0f - screenH) / 2f)
			{
				num = (0f - screenH) / 2f + rectH / 2f - num2;
			}
			m_bubbleRect.anchoredPosition3D = new Vector3(horizontalSize.x + transSize.x + m_defaultBubbleRectSize.z + bubbleOffset.x, bubbleOffset.y + num, 0f);
			return true;
		}
		return false;
	}

	private bool TrySetPosBottom(Vector2 initPos, float rectW, float rectH, float screenW, float screenH, Vector2 transSize)
	{
		Vector2 verticalSize = m_verticalSize;
		if (initPos.y - verticalSize.y - rectH >= (0f - (screenH - m_defaultDistance)) / 2f)
		{
			SetImageAnchored(m_arrowRootRect, new Vector2(0.5f, 1f));
			m_arrowRect.localEulerAngles = new Vector3(0f, 0f, 90f);
			m_arrowRect.anchoredPosition3D = new Vector3(0f, 6f, 0f);
			m_arrowRootRect.anchoredPosition3D = new Vector3(0f, 0f - transSize.y, 0f);
			SetImageAnchored(m_bubbleRect, new Vector2(0.5f, 1f));
			Vector2 bubbleOffset = m_options.bubbleOffset;
			rectW += m_defaultDistance;
			float num = 0f;
			float num2 = initPos.x + bubbleOffset.x;
			if (num2 + rectW / 2f > screenW / 2f)
			{
				num = screenW / 2f - (num2 + rectW / 2f);
			}
			else if (num2 - rectW / 2f < (0f - screenW) / 2f)
			{
				num = (0f - screenW) / 2f + rectW / 2f - num2;
			}
			m_bubbleRect.anchoredPosition3D = new Vector3(bubbleOffset.x + num, 0f - (verticalSize.y + transSize.y + m_defaultBubbleRectSize.y) + bubbleOffset.y, 0f);
			return true;
		}
		return false;
	}

	private bool TrySetPosByIndex(int index, Vector2 initPos, float rectW, float rectH, float screenW, float screenH, Vector2 transSize)
	{
		return index switch
		{
			0 => TrySetPosLeft(initPos, rectW, rectH, screenW, screenH, transSize), 
			1 => TrySetPosTop(initPos, rectW, rectH, screenW, screenH, transSize), 
			2 => TrySetPosRight(initPos, rectW, rectH, screenW, screenH, transSize), 
			3 => TrySetPosBottom(initPos, rectW, rectH, screenW, screenH, transSize), 
			_ => false, 
		};
	}

	private void SetPosition()
	{
		m_rect = gameObject.GetComponent<RectTransform>();
		Vector2 anchoredPosition = m_rect.anchoredPosition;
		m_rectW = m_bubbleRect.rect.width;
		m_rectH = m_bubbleRect.rect.height;
		m_screenH = _rootViewSize.y;
		m_screenW = _rootViewSize.x - m_bangSize * 2f;
		if (m_options.fitScreenIndexs != null && m_options.fitScreenIndexs.Length != 0)
		{
			for (int i = 0; i < m_options.fitScreenIndexs.Length && !TrySetPosByIndex(m_options.fitScreenIndexs[i], anchoredPosition, m_rectW, m_rectH, m_screenW, m_screenH, m_deltaSize); i++)
			{
			}
			return;
		}
		for (int j = 0; j < 4; j++)
		{
			if (TrySetPosByIndex(m_startPointIndex, anchoredPosition, m_rectW, m_rectH, m_screenW, m_screenH, m_deltaSize))
			{
				break;
			}
			m_startPointIndex = (m_startPointIndex + 1) % 4;
		}
	}

	private void RefreshPosition()
	{
		Vector3 position = m_options.trans.position;
		Vector3 vector = UIManager.root.InverseTransformPoint(position);
		if (m_options.posOffset != Vector3.zero)
		{
			vector += m_options.posOffset;
		}
		RectTransform rectTransform = gameObject.transform as RectTransform;
		rectTransform.anchoredPosition3D = new Vector3(vector.x, vector.y, 0f);
		gameObject.transform.localScale = Vector3.one;
		Vector2 initPos = ((m_rect != null) ? m_rect.anchoredPosition : rectTransform.anchoredPosition);
		if (m_options.fitScreenIndexs != null && m_options.fitScreenIndexs.Length != 0)
		{
			for (int i = 0; i < m_options.fitScreenIndexs.Length && !TrySetPosByIndex(m_options.fitScreenIndexs[i], initPos, m_rectW, m_rectH, m_screenW, m_screenH, m_deltaSize); i++)
			{
			}
			return;
		}
		for (int j = 0; j < 4; j++)
		{
			if (TrySetPosByIndex(m_startPointIndex, initPos, m_rectW, m_rectH, m_screenW, m_screenH, m_deltaSize))
			{
				break;
			}
			m_startPointIndex = (m_startPointIndex + 1) % 4;
		}
	}

	private void RefreshImgContentSize()
	{
		if (m_pfObj != null)
		{
			SetImgContentSize(m_pfObj.transform as RectTransform);
		}
	}

	private GameObject GetParentCanvasLayer(Transform child)
	{
		if (child == null)
		{
			return null;
		}
		int instanceID = child.GetInstanceID();
		if (m_curChildInstanceId != 0 && m_curChildInstanceId == instanceID)
		{
			return m_parentGo;
		}
		m_curChildInstanceId = instanceID;
		Transform transform = child;
		Transform transform2;
		while (true)
		{
			if (transform.parent == null)
			{
				return null;
			}
			transform2 = transform.parent;
			if (transform2.gameObject.GetComponent<Canvas>() != null)
			{
				break;
			}
			transform = transform2;
		}
		m_parentGo = transform2.gameObject;
		return m_parentGo;
	}

	private void FindRootCanvas()
	{
		Canvas[] componentsInParent = gameObject.GetComponentsInParent<Canvas>();
		if (componentsInParent.Length != 0)
		{
			for (int num = componentsInParent.Length - 1; num >= 0; num--)
			{
				if (componentsInParent[num].isRootCanvas)
				{
					_rootCanvas = componentsInParent[num];
					break;
				}
			}
			if (_rootCanvas == null && componentsInParent.Length != 0)
			{
				_rootCanvas = componentsInParent[0];
			}
		}
		if (_rootCanvas == null)
		{
			MJLog.LogError("LFullScreenFitter: 未找到根Canvas - {0}", gameObject.name, ELogModule.UIMgr);
		}
	}

	private Vector2 GetViewSize()
	{
		if (_rootCanvas == null)
		{
			return new Vector2(Screen.width, Screen.height);
		}
		if (_rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay || _rootCanvas.renderMode == RenderMode.ScreenSpaceCamera)
		{
			Vector2 renderingDisplaySize = _rootCanvas.renderingDisplaySize;
			float scaleFactor = _rootCanvas.scaleFactor;
			return new Vector2(renderingDisplaySize.x / scaleFactor, renderingDisplaySize.y / scaleFactor);
		}
		RectTransform component = _rootCanvas.GetComponent<RectTransform>();
		if (component != null)
		{
			return component.rect.size;
		}
		return new Vector2(Screen.width, Screen.height);
	}

	public void OnUpdate(float time)
	{
		if (!m_bInited)
		{
			return;
		}
		if (m_delayHideSelfFrameNum > 0)
		{
			m_delayHideSelfFrameNum--;
			if (m_delayHideSelfFrameNum == 0)
			{
				HideSelf();
				return;
			}
		}
		if (m_options.trans != null && (bool)m_options.trans)
		{
			if (m_options.trans.gameObject != null && !m_options.trans.gameObject.activeInHierarchy)
			{
				HideSelf();
				return;
			}
			GameObject parentCanvasLayer = GetParentCanvasLayer(m_options.trans);
			if (parentCanvasLayer != null && gameObject != null && gameObject.layer != parentCanvasLayer.layer)
			{
				gameObject.layer = parentCanvasLayer.layer;
			}
			if (Input.GetAxis("Mouse ScrollWheel") != 0f)
			{
				HideSelf();
				return;
			}
			if (Input.GetMouseButtonDown(0))
			{
				if (!m_bCanTouch)
				{
					HideSelfOnClick();
					return;
				}
				if (!RectTransformUtility.RectangleContainsScreenPoint(screenPoint: new Vector2(Input.mousePosition.x, Input.mousePosition.y), rect: m_bubbleRect, cam: CameraManager.uiCamera))
				{
					HideSelfOnClick();
					return;
				}
			}
			if (m_options.bFollowTargetTrans)
			{
				RefreshPosition();
			}
		}
		else
		{
			HideSelf();
		}
	}

	private void HideSelfOnClick()
	{
		if (m_options != null && m_options.delayClickHideSelf)
		{
			if (m_delayHideSelfFrameNum <= 0)
			{
				m_delayHideSelfFrameNum = ((m_options.delayClickHideSelfFrameNum <= 0) ? 1 : m_options.delayClickHideSelfFrameNum);
			}
		}
		else
		{
			HideSelf();
		}
	}

	private void HideSelf()
	{
		UIManager.Close(name);
		m_bInited = false;
	}

	public void StopHideSelf()
	{
		m_delayHideSelfFrameNum = -1;
	}

	public override void OnClose()
	{
		base.OnClose();
		if (m_curModule != null)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(m_curModule);
			m_curModule = null;
		}
		m_bInited = false;
		m_bCanTouch = true;
	}

	public override void Destroy()
	{
		ReleaseChildPrefab();
		base.Destroy();
	}
}
