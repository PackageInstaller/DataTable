using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Framework.UI;

public class LMouseHoverRotation : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[Header("旋转目标设置")]
	[Tooltip("需要旋转的目标对象，如果为空则旋转自身")]
	public Transform targetTransform;

	[Header("旋转参数")]
	[Tooltip("X轴最大旋转角度")]
	public float maxRotationX = 15f;

	[Tooltip("Y轴最大旋转角度")]
	public float maxRotationY = 15f;

	[Tooltip("Z轴最大旋转角度")]
	public float maxRotationZ = 5f;

	[Tooltip("XYZ旋转倍率")]
	public Vector3 rotationFactor = new Vector3(1f, -1f, -1f);

	[Header("响应区域")]
	[Tooltip("用于检测鼠标位置的RectTransform，如果为空则使用当前对象的RectTransform")]
	public RectTransform hoverArea;

	[Header("平滑设置")]
	[Tooltip("旋转平滑过渡速度")]
	public float smoothSpeed = 8f;

	[Tooltip("是否启用平滑过渡")]
	public bool useSmoothing = true;

	[Header("其他设置")]
	[Tooltip("鼠标离开时是否重置旋转")]
	public bool resetOnExit = true;

	[Tooltip("启用/禁用效果")]
	public bool isEnabled = true;

	private Vector3 initialRotation;

	private bool isHovering;

	private RectTransform effectiveHoverArea;

	private bool m_isPcPlatform;

	private Camera m_UICamera;

	private Camera UICamera
	{
		get
		{
			if (m_UICamera == null)
			{
				if (CameraManager.uiCamera != null)
				{
					m_UICamera = CameraManager.uiCamera;
				}
				else
				{
					m_UICamera = GameObject.Find("[UI Camera]").GetComponent<Camera>();
				}
			}
			return m_UICamera;
		}
	}

	private void Start()
	{
		m_isPcPlatform = AppConfigManager.IsPcPlatformForUI;
		if (!m_isPcPlatform)
		{
			isEnabled = false;
			enabled = false;
			return;
		}
		if (targetTransform == null)
		{
			targetTransform = transform;
		}
		if (hoverArea == null)
		{
			effectiveHoverArea = GetComponent<RectTransform>();
			if (effectiveHoverArea == null)
			{
				MJLog.LogError("未找到RectTransform组件！请确保此脚本挂在UI对象上或指定hoverArea。", ELogModule.UIMgr);
				isEnabled = false;
				return;
			}
		}
		else
		{
			effectiveHoverArea = hoverArea;
		}
		initialRotation = targetTransform.localEulerAngles;
	}

	private void Update()
	{
		if (!m_isPcPlatform || !isEnabled)
		{
			return;
		}
		if (!isHovering && resetOnExit)
		{
			if (useSmoothing)
			{
				targetTransform.localRotation = Quaternion.Lerp(targetTransform.localRotation, Quaternion.Euler(initialRotation), smoothSpeed * Time.deltaTime);
			}
			else
			{
				targetTransform.localEulerAngles = initialRotation;
			}
		}
		if (isHovering)
		{
			if (IsMouseOverHoverArea())
			{
				OnPointerMove();
			}
			else
			{
				isHovering = false;
			}
		}
	}

	private bool IsMouseOverHoverArea()
	{
		Vector2 localPoint;
		return RectTransformUtility.ScreenPointToLocalPointInRectangle(effectiveHoverArea, Input.mousePosition, UICamera, out localPoint);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (m_isPcPlatform && isEnabled)
		{
			isHovering = true;
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (m_isPcPlatform && isEnabled)
		{
			isHovering = false;
		}
	}

	public void OnPointerMove()
	{
		if (m_isPcPlatform && isEnabled && isHovering && RectTransformUtility.ScreenPointToLocalPointInRectangle(effectiveHoverArea, Input.mousePosition, UICamera, out var localPoint))
		{
			UpdateRotationBasedOnMousePosition(localPoint);
		}
	}

	private void UpdateRotationBasedOnMousePosition(Vector2 localPoint)
	{
		Rect rect = effectiveHoverArea.rect;
		float num = Mathf.Clamp01((localPoint.x - rect.x) / rect.width);
		float num2 = Mathf.Clamp01((localPoint.y - rect.y) / rect.height);
		float num3 = (num - 0.5f) * 2f;
		float num4 = (num2 - 0.5f) * 2f;
		Vector3 vector = new Vector3(num4 * maxRotationX * rotationFactor.x, num3 * maxRotationY * rotationFactor.y, num3 * maxRotationZ * rotationFactor.z);
		if (useSmoothing)
		{
			targetTransform.localRotation = Quaternion.Lerp(targetTransform.localRotation, Quaternion.Euler(initialRotation + vector), smoothSpeed * Time.deltaTime);
		}
		else
		{
			targetTransform.localEulerAngles = initialRotation + vector;
		}
	}

	public void EnableEffect()
	{
		if (m_isPcPlatform)
		{
			isEnabled = true;
		}
	}

	public void DisableEffect()
	{
		if (m_isPcPlatform)
		{
			isEnabled = false;
			if (resetOnExit && targetTransform != null)
			{
				targetTransform.localEulerAngles = initialRotation;
			}
		}
	}

	public void SetRotationLimits(float x, float y, float z)
	{
		maxRotationX = x;
		maxRotationY = y;
		maxRotationZ = z;
	}

	public void ResetToInitial()
	{
		targetTransform.localEulerAngles = initialRotation;
	}
}
