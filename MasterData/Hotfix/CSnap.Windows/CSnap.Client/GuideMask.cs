#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

[RequireComponent(typeof(Image))]
public class GuideMask : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public float maskAlpha = 0.8f;

	private eMaskShape shapeType = eMaskShape.Rectangle;

	[FormerlySerializedAs("targetRect")]
	[SerializeField]
	[Header("交互组件")]
	private GameObject targetGo;

	[SerializeField]
	[Header("交互组件TargetRaycast")]
	private RectTransform targetRaycastRect;

	private EInputParam inputParam;

	private PlayerInputType btnIndex;

	private bool _isFlowCloseHighLight;

	private InputService_Mobile _inputServiceMobile;

	private bool isForce;

	private bool allowOtherEvent;

	private int delayTimeMs;

	private long triggerMilliseconds;

	private Action<bool> clickCallback;

	private string screenId;

	private bool waitScreenAnimation;

	private bool allowMulti;

	private Material m_Material;

	private Image m_ImageComponent;

	private bool isBattleUI;

	private static readonly int m_MainColor = Shader.PropertyToID("_MainColor");

	private static readonly int m_MaskRectID = Shader.PropertyToID("_MaskRect");

	public bool AllowOtherEvent
	{
		get
		{
			return allowOtherEvent;
		}
		set
		{
			if (allowOtherEvent != value)
			{
				allowOtherEvent = value;
				MonoSingleton<UIViewManager>.Instance.Guidemask_allowOtherEvent = allowOtherEvent;
			}
		}
	}

	public void InitEmptyMask()
	{
		Clear();
		m_ImageComponent.enabled = true;
		CSnapLogInstance.Publish("[引导][GuideMask] 开启空Mask");
		SetAlpha(0f);
	}

	public void InitMask(GuideClickData data)
	{
		InitMask(null, data.maskShape, null, null, data.forcePoint, data.allowOtherEvent, data.isLeafNode);
	}

	public void InitMask(Action<bool> clickCallback, eMaskShape shapeType, RectTransform targetRect, string screenId, bool isForce, bool allowOtherEvent, bool allowMulti, int delayTimeMs = 0, float defaultAlpha = 0.8f)
	{
		GameObject gameObject = null;
		if (targetRect != null)
		{
			gameObject = targetRect.gameObject;
		}
		maskAlpha = defaultAlpha;
		InitMask(clickCallback, shapeType, gameObject, targetRect, screenId, isForce, allowOtherEvent, allowMulti, delayTimeMs, noBattleUI: false, defaultAlpha);
	}

	public void InitMask(Action<bool> clickCallback, eMaskShape shapeType, GameObject targetGo, RectTransform targetRect, string screenId, bool isForce, bool allowOtherEvent, bool allowMulti, int delayTimeMs = 0, bool noBattleUI = true, float defaultAlpha = 0.8f)
	{
		maskAlpha = defaultAlpha;
		isBattleUI = !noBattleUI;
		m_ImageComponent.enabled = true;
		waitScreenAnimation = false;
		this.screenId = screenId;
		this.clickCallback = clickCallback;
		this.shapeType = shapeType;
		this.targetGo = targetGo;
		targetRaycastRect = targetRect;
		this.isForce = isForce;
		AllowOtherEvent = allowOtherEvent;
		this.allowMulti = allowMulti;
		this.delayTimeMs = delayTimeMs;
		triggerMilliseconds = DateTime.Now.Ticks / 10000;
		if (!string.IsNullOrEmpty(this.screenId))
		{
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(this.screenId))
			{
				AnimationFinish(this.screenId);
			}
			else
			{
				Signals.Get<OpenWindowOrPanelSignal>().AddListener(AnimationFinish);
			}
		}
		else
		{
			AnimationFinish(this.screenId);
		}
	}

	public void InitBattleUIMask(Action<bool> clickCallback, EInputParam _inputParam, PlayerInputType _btnIndex, eMaskShape shapeType, GameObject targetGo, RectTransform targetRect, string screenId, bool isForce, bool allowOtherEvent, bool allowMulti, int delayTimeMs = 0, float defaultAlpha = 0.8f, bool isFlowCloseHighLight = false)
	{
		maskAlpha = defaultAlpha;
		inputParam = _inputParam;
		btnIndex = _btnIndex;
		_isFlowCloseHighLight = isFlowCloseHighLight;
		Signals.Get<PlayerInputClickSignal>().RemoveListener(BattleUIMaskClickCallBack);
		Signals.Get<PlayerInputClickSignal>().AddListener(BattleUIMaskClickCallBack);
		InitMask(clickCallback, shapeType, targetGo, targetRect, screenId, isForce, allowOtherEvent, allowMulti, delayTimeMs, noBattleUI: false, defaultAlpha);
	}

	private void BattleUIMaskClickCallBack(EInputParam? clickKeyCode, PlayerInputType? clickBtnIndex)
	{
		int num = 0;
		if (clickKeyCode.HasValue && inputParam != clickKeyCode.Value)
		{
			num = (num << 1) | 1;
		}
		if (clickBtnIndex.HasValue && btnIndex != clickBtnIndex.Value)
		{
			num = (num << 1) | 1;
		}
		if (num == 0 || (inputParam == EInputParam.kMovementInput && btnIndex == PlayerInputType.ButtonNum))
		{
			triggerMilliseconds = 0L;
			delayTimeMs = 0;
			if (!_isFlowCloseHighLight)
			{
				clickCallback?.Invoke(obj: true);
			}
			Signals.Get<PlayerInputClickSignal>().RemoveListener(BattleUIMaskClickCallBack);
		}
	}

	public bool CheckDelayTime()
	{
		if (delayTimeMs > 0 && DateTime.Now.Ticks / 10000 - triggerMilliseconds < delayTimeMs)
		{
			return false;
		}
		return true;
	}

	public void AnimationFinish(string screenId)
	{
		waitScreenAnimation = true;
		if (targetRaycastRect != null)
		{
			Vector4 rect = Trans2UV(targetRaycastRect);
			if (shapeType == eMaskShape.Round)
			{
				EnableCircleFinalMask(rect);
			}
			else
			{
				EnableRectFinalMask(rect);
			}
			SetAlpha(maskAlpha);
		}
		else
		{
			SetAlpha(0f);
		}
	}

	public void ClearFlowHighLight()
	{
		if (_isFlowCloseHighLight)
		{
			_isFlowCloseHighLight = false;
			clickCallback?.Invoke(obj: true);
		}
	}

	public void SetAlpha(float alpha)
	{
		Color color = m_Material.GetColor(m_MainColor);
		color.a = 1f * alpha;
		m_Material.SetColor(m_MainColor, color);
	}

	public void Clear()
	{
		clickCallback = null;
		targetGo = null;
		targetRaycastRect = null;
		isForce = false;
		waitScreenAnimation = false;
		if ((bool)m_ImageComponent)
		{
			m_ImageComponent.enabled = false;
		}
		inputParam = EInputParam.kMovementInput;
		btnIndex = PlayerInputType.ButtonNum;
		_isFlowCloseHighLight = false;
		Signals.Get<PlayerInputClickSignal>().RemoveListener(BattleUIMaskClickCallBack);
		Signals.Get<OpenWindowOrPanelSignal>().RemoveListener(AnimationFinish);
	}

	private Vector4 Trans2UV(RectTransform rectTransform)
	{
		Vector3[] array = new Vector3[4];
		rectTransform.GetWorldCorners(array);
		Vector2 vector = Trans2ViewPort(array[0]);
		Vector2 vector2 = Trans2ViewPort(array[2]);
		return new Vector4(vector.x, vector.y, vector2.x - vector.x, vector2.y - vector.y);
	}

	private Vector2 Trans2ViewPort(Vector3 oriPos)
	{
		return MonoSingleton<UIViewManager>.Instance.GetUICamera().WorldToViewportPoint(oriPos);
	}

	private Vector2 LocalPos2Normalise(Vector2 pos)
	{
		RectTransform rectTransform = transform as RectTransform;
		float x = Mathf.Clamp(pos.x / rectTransform.rect.width, 0f, 1f);
		float y = Mathf.Clamp(pos.y / rectTransform.rect.height, 0f, 1f);
		return new Vector2(x, y);
	}

	public void EnableRectFinalMask(Vector4 rect)
	{
		rect.z += rect.x;
		rect.w += rect.y;
		SetMaskType(isSphere: false);
		m_Material.SetVector(m_MaskRectID, rect);
	}

	public void EnableCircleFinalMask(Vector4 rect)
	{
		rect.z /= 2f;
		rect.w /= 2f;
		rect.x += rect.z;
		rect.y += rect.w;
		SetMaskType(isSphere: true);
		m_Material.SetVector(m_MaskRectID, rect);
	}

	private void SetMaskType(bool isSphere)
	{
		if (isSphere)
		{
			m_Material.EnableKeyword("_SPHERE_TYPE");
		}
		else
		{
			m_Material.DisableKeyword("_SPHERE_TYPE");
		}
	}

	private void Awake()
	{
		m_ImageComponent = GetComponent<Image>();
		m_Material = m_ImageComponent.material;
		((RectTransform)transform).anchorMin = Vector2.zero;
		((RectTransform)transform).anchorMax = Vector2.one;
		((RectTransform)transform).anchoredPosition = Vector2.zero;
		((RectTransform)transform).sizeDelta = Vector2.zero;
		Shader shader = Shader.Find("UI/FinalMask");
		if (m_Material == null || m_Material.shader != shader)
		{
			m_Material = new Material(shader);
			m_ImageComponent.material = m_Material;
		}
		MonoSingleton<UIViewManager>.Instance.GuideMask_Go = gameObject;
		MonoSingleton<UIViewManager>.Instance.Guidemask_allowOtherEvent = AllowOtherEvent;
		Signals.Get<FlowGuideClearHighLightSignal>().AddListener(ClearFlowHighLight);
	}

	private void OnDestroy()
	{
		MonoSingleton<UIViewManager>.Instance.GuideMask_Go = null;
		MonoSingleton<UIViewManager>.Instance.Guidemask_allowOtherEvent = false;
		Signals.Get<FlowGuideClearHighLightSignal>().RemoveListener(ClearFlowHighLight);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (CheckDelayTime() && (string.IsNullOrEmpty(screenId) || waitScreenAnimation) && (allowMulti || Input.touchCount <= 1))
		{
			Action<bool> action = clickCallback;
			bool flag = PassPointerEvent(eventData);
			if (!isForce || targetRaycastRect == null)
			{
				flag = true;
			}
			if (flag)
			{
				triggerMilliseconds = 0L;
				delayTimeMs = 0;
			}
			if (!_isFlowCloseHighLight)
			{
				action?.Invoke(flag);
			}
		}
	}

	private bool PassPointerEvent(PointerEventData eventData)
	{
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(eventData, list);
		if (targetGo == null || targetRaycastRect == null)
		{
			return true;
		}
		GameObject gameObject = targetRaycastRect.gameObject;
		UIButton component = gameObject.GetComponent<UIButton>();
		if (component != null && component.GetMTargetGraphic() != null)
		{
			gameObject = component.GetMTargetGraphic().gameObject;
		}
		int num = 1;
		for (int i = 0; i < list.Count; i++)
		{
			num--;
			if (base.gameObject == list.get_Item(i).gameObject)
			{
				num = 1;
			}
			else if (num == 0)
			{
				if (gameObject == list.get_Item(i).gameObject || targetGo == list.get_Item(i).gameObject)
				{
					ExecuteEvents.Execute(targetGo, eventData, ExecuteEvents.pointerClickHandler);
					return true;
				}
				if (AllowOtherEvent)
				{
					Transform transform = FindNearestClickHandler(list.get_Item(i).gameObject.transform);
					if (transform != null)
					{
						ExecuteEvents.Execute(transform.gameObject, eventData, ExecuteEvents.pointerClickHandler);
					}
					return false;
				}
			}
			else if (gameObject == list.get_Item(i).gameObject || targetGo == list.get_Item(i).gameObject)
			{
				CSnapLogInstance.ErrorAdditional("[引导][GuideMask] some other Panel Block！");
				return false;
			}
		}
		return false;
	}

	private Transform FindNearestClickHandler(Transform target)
	{
		if (target == null)
		{
			return null;
		}
		Transform transform = target;
		while (transform != null)
		{
			if (transform.GetComponent<IPointerClickHandler>() != null)
			{
				return transform;
			}
			transform = transform.parent;
		}
		return null;
	}
}
