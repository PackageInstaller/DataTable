using System;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI;

public class UIMousePositionAnimatorDriver : MonoBehaviour
{
	[Header("Target RectTransform")]
	public RectTransform target;

	[Header("Animator")]
	public Animator animator;

	public string xFloatParam = "Blend x";

	public string yFloatParam = "Blend y";

	[Header("Glow Animation")]
	[Tooltip("指针进出热区时播放的 Animation 组件")]
	public Animation glowAnimation;

	public string glowShowClipName = "anim_6V_glow_show";

	public string glowHideClipName = "anim_6V_glow_hide";

	[Header("Camera")]
	public Camera uiCamera;

	[Header("Transition")]
	public float enterDuration = 0.33f;

	public float exitDuration = 0.33f;

	[Header("Value When Mouse Outside")]
	public float outsideX;

	public float outsideY;

	[Header("Toggle Node")]
	public GameObject nodeToToggle;

	[Header("Mobile Gyro")]
	[Tooltip("陀螺仪单侧最大倾斜角度，映射到 [-1, 1]")]
	public float gyroMaxTiltAngle = 30f;

	[Header("Follow Switch")]
	[Tooltip("允许跟随逻辑")]
	public bool enableFollow = true;

	[Header("手柄跟随")]
	[Tooltip("所属模块的输入绑定；配置后无需走焦即可响应右摇杆，弹窗遮挡或模块关闭时暂停")]
	public UIInputActionBinding gamepadInputBinding;

	[Tooltip("摇杆跟随及回中达到约 95% 目标的时间；仅在进入过渡结束后生效，设为 0 时直接跟随")]
	[Min(0f)]
	public float gamepadSmoothTime = 0.08f;

	public Action enableCallback;

	private const string GamepadActionPath = "GamepadUI/Common_RStickMove";

	private InputActionAsset m_gamepadActions;

	private InputAction m_gamepadAction;

	private bool m_wasGamepadMode;

	private bool m_gamepadFollowEnabled = true;

	private float currentX;

	private float currentY;

	private float m_defaultOutsideX;

	private float m_defaultOutsideY;

	private bool m_defaultOutsideCached;

	private float startX;

	private float startY;

	private float timer;

	private bool initialized;

	private bool wasInside;

	private bool isEntering;

	private bool isExiting;

	private bool gyroEnabled;

	private bool gyroFollowInitialized;

	private Quaternion gyroBaseAttitude;

	private bool UseGyroFollow
	{
		get
		{
			if (!AppConfigManager.IsPcPlatformForUI)
			{
				return gyroEnabled;
			}
			return false;
		}
	}

	private bool UseGamepadFollow
	{
		get
		{
			if (gamepadInputBinding != null && m_gamepadFollowEnabled)
			{
				return InputManager.IsEnableGamePad;
			}
			return false;
		}
	}

	private void Awake()
	{
		CacheDefaultOutsideIfNeeded();
		if (animator != null)
		{
			currentX = animator.GetFloat(xFloatParam);
			currentY = animator.GetFloat(yFloatParam);
		}
	}

	private void OnEnable()
	{
		TryEnableGyro();
		m_wasGamepadMode = UseGamepadFollow;
		enableCallback?.Invoke();
	}

	private void OnDisable()
	{
		m_gamepadActions = null;
		m_gamepadAction = null;
		if (gamepadInputBinding != null)
		{
			initialized = false;
			wasInside = false;
			isEntering = false;
			isExiting = false;
			SetNodeActive(active: false);
		}
		gyroEnabled = false;
		gyroFollowInitialized = false;
	}

	private void Update()
	{
		if (gamepadInputBinding != null)
		{
			RefreshInputMode();
		}
		if (enableFollow && !(animator == null))
		{
			if (UseGamepadFollow)
			{
				UpdateGamepadFollow();
			}
			else if (UseGyroFollow)
			{
				UpdateGyroFollow();
			}
			else
			{
				UpdateMouseFollow();
			}
		}
	}

	public void SetEnableFollow(bool enable)
	{
		if (enable)
		{
			ReleaseFixedBlend();
			enableFollow = true;
			return;
		}
		if (wasInside || isEntering)
		{
			SetNodeActive(active: false);
			PlayGlowClip(glowHideClipName);
		}
		enableFollow = false;
		isEntering = false;
		isExiting = false;
		wasInside = false;
		initialized = false;
		if (!(animator == null))
		{
			currentX = outsideX;
			currentY = outsideY;
			WriteAnimatorParams();
		}
	}

	public void SetOutsideBlend(float blendX, float blendY)
	{
		CacheDefaultOutsideIfNeeded();
		if (!Mathf.Approximately(outsideX, blendX) || !Mathf.Approximately(outsideY, blendY))
		{
			outsideX = blendX;
			outsideY = blendY;
			TryLerpToOutsideIfOutside();
		}
	}

	public void RestoreDefaultOutsideBlend()
	{
		CacheDefaultOutsideIfNeeded();
		SetOutsideBlend(m_defaultOutsideX, m_defaultOutsideY);
	}

	public void SetFixedBlend(float blendX, float blendY, bool follow = true)
	{
		bool num = !follow && (wasInside || isEntering);
		enableFollow = follow;
		isEntering = false;
		isExiting = false;
		wasInside = false;
		initialized = false;
		if (num)
		{
			SetNodeActive(active: false);
			PlayGlowClip(glowHideClipName);
		}
		currentX = blendX;
		currentY = blendY;
		if (animator != null)
		{
			WriteAnimatorParams();
		}
	}

	public void ReleaseFixedBlend()
	{
		if (enableFollow)
		{
			return;
		}
		enableFollow = true;
		isEntering = false;
		isExiting = false;
		if (UseGamepadFollow)
		{
			initialized = false;
			wasInside = false;
			return;
		}
		if (animator == null || target == null || UseGyroFollow)
		{
			initialized = false;
			wasInside = false;
			return;
		}
		Camera uiEventCamera = GetUiEventCamera();
		Vector2 screenPoint = Input.mousePosition;
		bool flag = RectTransformUtility.RectangleContainsScreenPoint(target, screenPoint, uiEventCamera);
		initialized = true;
		wasInside = flag;
		SetNodeActive(flag);
		if (flag)
		{
			BeginEnter();
		}
		else
		{
			BeginExit();
		}
	}

	private void CacheDefaultOutsideIfNeeded()
	{
		if (!m_defaultOutsideCached)
		{
			m_defaultOutsideX = outsideX;
			m_defaultOutsideY = outsideY;
			m_defaultOutsideCached = true;
		}
	}

	private void TryLerpToOutsideIfOutside()
	{
		if (UseGyroFollow && !UseGamepadFollow)
		{
			return;
		}
		if (!enableFollow || animator == null)
		{
			currentX = outsideX;
			currentY = outsideY;
			if (animator != null)
			{
				WriteAnimatorParams();
			}
		}
		else if (initialized && !wasInside)
		{
			startX = currentX;
			startY = currentY;
			timer = 0f;
			isEntering = false;
			isExiting = true;
		}
	}

	public void SetGamepadFollowEnabled(bool enabled)
	{
		if (m_gamepadFollowEnabled != enabled)
		{
			m_gamepadFollowEnabled = enabled;
			RefreshInputMode();
		}
	}

	private bool CanReadGamepadAxis()
	{
		if (Application.isFocused && InputManager.IsEnableGamePad && !InputManager.IsGamepadUIForbid && gamepadInputBinding != null && gamepadInputBinding.isActiveAndEnabled)
		{
			return gamepadInputBinding.inputEnabled;
		}
		return false;
	}

	private void RefreshInputMode()
	{
		bool useGamepadFollow = UseGamepadFollow;
		if (m_wasGamepadMode != useGamepadFollow)
		{
			m_wasGamepadMode = useGamepadFollow;
			initialized = false;
			gyroFollowInitialized = false;
		}
	}

	private Vector2 ReadGamepadAxis(InputActionAsset actions)
	{
		if (actions == null)
		{
			m_gamepadActions = null;
			m_gamepadAction = null;
			return Vector2.zero;
		}
		if ((object)m_gamepadActions != actions || m_gamepadAction == null)
		{
			m_gamepadActions = actions;
			m_gamepadAction = actions.FindAction("GamepadUI/Common_RStickMove");
		}
		if (m_gamepadAction == null || !m_gamepadAction.enabled)
		{
			return Vector2.zero;
		}
		return Vector2.ClampMagnitude(m_gamepadAction.ReadValue<Vector2>(), 1f);
	}

	private void UpdateGamepadFollow()
	{
		bool flag = CanReadGamepadAxis();
		PlayerInput playerInput = InputManager.PlayerInput;
		Vector2 axis = ((flag && playerInput != null) ? ReadGamepadAxis(playerInput.actions) : Vector2.zero);
		ApplyGamepadFollow(flag, axis, Time.unscaledDeltaTime);
		WriteAnimatorParams();
	}

	private void ApplyGamepadFollow(bool inside, Vector2 axis, float deltaTime)
	{
		if (inside && initialized && wasInside && !isEntering && gamepadSmoothTime > 0f)
		{
			float t = 1f - Mathf.Exp(-3f * deltaTime / gamepadSmoothTime);
			axis = Vector2.Lerp(new Vector2(currentX, currentY), axis, t);
		}
		ApplyTargetWithTransition(inside, axis.x, axis.y, deltaTime);
	}

	private void UpdateMouseFollow()
	{
		if (!(target == null))
		{
			Camera uiEventCamera = GetUiEventCamera();
			Vector2 screenPoint = Input.mousePosition;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(target, screenPoint, uiEventCamera, out var localPoint);
			Rect rect = target.rect;
			bool flag = RectTransformUtility.RectangleContainsScreenPoint(target, screenPoint, uiEventCamera);
			float targetX = outsideX;
			float targetY = outsideY;
			if (flag)
			{
				targetX = Mathf.InverseLerp(rect.xMin, rect.xMax, localPoint.x) * 2f - 1f;
				targetY = Mathf.InverseLerp(rect.yMin, rect.yMax, localPoint.y) * 2f - 1f;
				targetX = Mathf.Clamp(targetX, -1f, 1f);
				targetY = Mathf.Clamp(targetY, -1f, 1f);
			}
			ApplyTargetWithTransition(flag, targetX, targetY, Time.deltaTime);
			WriteAnimatorParams();
		}
	}

	private Camera GetUiEventCamera()
	{
		if (uiCamera != null)
		{
			return uiCamera;
		}
		Canvas canvas = ((target != null) ? target.GetComponentInParent<Canvas>() : null);
		if (canvas == null)
		{
			return CameraManager.uiCamera;
		}
		canvas = canvas.rootCanvas;
		if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
		{
			return null;
		}
		if (canvas.worldCamera != null)
		{
			return canvas.worldCamera;
		}
		return CameraManager.uiCamera;
	}

	private void UpdateGyroFollow()
	{
		GetGyroMappedValues(out var mappedX, out var mappedY);
		if (!gyroFollowInitialized)
		{
			gyroFollowInitialized = true;
			SetNodeActive(active: true);
			BeginEnter();
		}
		if (isEntering)
		{
			timer += Time.deltaTime;
			float t = ((enterDuration <= 0f) ? 1f : Mathf.Clamp01(timer / enterDuration));
			t = EaseInOutCubic(t);
			currentX = Mathf.Lerp(startX, mappedX, t);
			currentY = Mathf.Lerp(startY, mappedY, t);
			if (t >= 1f)
			{
				isEntering = false;
			}
		}
		else
		{
			currentX = mappedX;
			currentY = mappedY;
		}
		WriteAnimatorParams();
	}

	private void ApplyTargetWithTransition(bool inside, float targetX, float targetY, float deltaTime)
	{
		if (!initialized)
		{
			initialized = true;
			wasInside = inside;
			SetNodeActive(inside);
			if (inside)
			{
				BeginEnter();
			}
			else
			{
				BeginExit();
			}
		}
		else if (inside != wasInside)
		{
			wasInside = inside;
			SetNodeActive(inside);
			if (inside)
			{
				BeginEnter();
			}
			else
			{
				BeginExit();
			}
		}
		if (inside)
		{
			if (isEntering)
			{
				timer += deltaTime;
				float t = ((enterDuration <= 0f) ? 1f : Mathf.Clamp01(timer / enterDuration));
				t = EaseInOutCubic(t);
				currentX = Mathf.Lerp(startX, targetX, t);
				currentY = Mathf.Lerp(startY, targetY, t);
				if (t >= 1f)
				{
					isEntering = false;
				}
			}
			else
			{
				currentX = targetX;
				currentY = targetY;
			}
		}
		else if (isExiting)
		{
			timer += deltaTime;
			float t2 = ((exitDuration <= 0f) ? 1f : Mathf.Clamp01(timer / exitDuration));
			t2 = EaseInOutCubic(t2);
			currentX = Mathf.Lerp(startX, outsideX, t2);
			currentY = Mathf.Lerp(startY, outsideY, t2);
			if (t2 >= 1f)
			{
				isExiting = false;
			}
		}
		else
		{
			currentX = outsideX;
			currentY = outsideY;
		}
	}

	private void WriteAnimatorParams()
	{
		animator.SetFloat(xFloatParam, currentX);
		animator.SetFloat(yFloatParam, currentY);
	}

	private void TryEnableGyro()
	{
		gyroEnabled = false;
		gyroFollowInitialized = false;
		if (!AppConfigManager.IsPcPlatformForUI && SystemInfo.supportsGyroscope)
		{
			Input.gyro.enabled = true;
			gyroEnabled = Input.gyro.enabled;
			if (gyroEnabled)
			{
				ResetGyroBaseline();
			}
		}
	}

	private void ResetGyroBaseline()
	{
		if (SystemInfo.supportsGyroscope)
		{
			gyroBaseAttitude = GyroAttitudeToUnity(Input.gyro.attitude);
		}
	}

	private static Quaternion GyroAttitudeToUnity(Quaternion attitude)
	{
		return new Quaternion(attitude.x, attitude.y, 0f - attitude.z, 0f - attitude.w);
	}

	private void GetGyroMappedValues(out float mappedX, out float mappedY)
	{
		float num = Mathf.Max(1f, gyroMaxTiltAngle);
		Quaternion quaternion = GyroAttitudeToUnity(Input.gyro.attitude);
		Vector3 eulerAngles = (Quaternion.Inverse(gyroBaseAttitude) * quaternion).eulerAngles;
		float num2 = NormalizeSignedAngle(eulerAngles.x);
		float num3 = NormalizeSignedAngle(eulerAngles.z);
		mappedX = Mathf.Clamp(num3 / num, -1f, 1f);
		mappedY = Mathf.Clamp(num2 / num, -1f, 1f);
	}

	private static float NormalizeSignedAngle(float angle)
	{
		if (angle > 180f)
		{
			angle -= 360f;
		}
		return angle;
	}

	private void BeginEnter()
	{
		startX = currentX;
		startY = currentY;
		timer = 0f;
		isEntering = true;
		isExiting = false;
		PlayGlowClip(glowShowClipName);
	}

	private void BeginExit()
	{
		startX = currentX;
		startY = currentY;
		timer = 0f;
		isEntering = false;
		isExiting = true;
		PlayGlowClip(glowHideClipName);
	}

	private void PlayGlowClip(string clipName)
	{
		if (!(glowAnimation == null) && !string.IsNullOrEmpty(clipName))
		{
			glowAnimation.Play(clipName);
		}
	}

	private void SetNodeActive(bool active)
	{
		if (nodeToToggle != null && nodeToToggle.activeSelf != active)
		{
			nodeToToggle.SetActive(active);
		}
	}

	private float EaseInOutCubic(float t)
	{
		if (!(t < 0.5f))
		{
			return 1f - Mathf.Pow(-2f * t + 2f, 3f) * 0.5f;
		}
		return 4f * t * t * t;
	}

	public void ResetGyroFollowBaseline()
	{
		ResetGyroBaseline();
	}
}
