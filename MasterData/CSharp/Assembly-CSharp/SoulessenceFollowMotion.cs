using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.InputSystem;

public class SoulessenceFollowMotion : MonoBehaviour
{
	public enum EGyroTiltAxis
	{
		Roll,
		Pitch,
		Yaw
	}

	[Header("Animator")]
	[Tooltip("目标Animator")]
	public Animator animator;

	[Tooltip("要控制的状态名")]
	public string stateName = "YourState";

	[Tooltip("Animator所在层，默认0")]
	public int layer;

	[Header("Mapping")]
	[Tooltip("是否限制鼠标坐标在屏幕范围内")]
	public bool clampToScreen = true;

	[Tooltip("是否在开始时自动跳到初始时间")]
	public bool initializeOnStart = true;

	[Range(0f, 1f)]
	[Tooltip("初始归一化时间")]
	public float initialNormalizedTime;

	[Header("Smoothing / Inertia")]
	[Tooltip("平滑时间，越小跟随越快，越大惯性越明显")]
	public float smoothTime = 0.15f;

	[Tooltip("最大跟随速度，设很大即可近似不限")]
	public float maxSpeed = 10f;

	[Tooltip("是否使用非线性缓动曲线处理输入")]
	public bool useInputEase;

	[Tooltip("是否启用灵子跟随旋转（PC：鼠标；移动端：陀螺仪）")]
	public bool useFollowRotation = true;

	[Tooltip("输入缓动曲线，X是原始输入(0~1)，Y是映射结果(0~1)")]
	public AnimationCurve inputEaseCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	[Header("Gamepad")]
	[Tooltip("手柄速度")]
	public float gamepadSpeed = 60f;

	[Header("Mobile Gyro")]
	[Tooltip("陀螺仪单侧最大倾斜角度，映射到 0~1")]
	public float gyroMaxTiltAngle = 30f;

	[Tooltip("使用陀螺仪的哪个轴向倾斜")]
	public EGyroTiltAxis gyroTiltAxis;

	[Header("Debug")]
	[Range(0f, 1f)]
	[SerializeField]
	private float targetTime;

	[Range(0f, 1f)]
	[SerializeField]
	private float currentTime;

	private float timeVelocity;

	private int stateHash;

	private bool initialized;

	private bool gyroEnabled;

	private Quaternion gyroBaseAttitude;

	private bool isLimitMouseRangeX;

	private float mouseRangeMinX;

	private float mouseRangeMaxX;

	private float mouseRangeMinY;

	private float mouseRangeMaxY;

	private bool UsePcFollow
	{
		get
		{
			if (useFollowRotation)
			{
				return AppConfigManager.IsPcPlatformForUI;
			}
			return false;
		}
	}

	private bool UseGyroFollow
	{
		get
		{
			if (useFollowRotation && !AppConfigManager.IsPcPlatformForUI)
			{
				return gyroEnabled;
			}
			return false;
		}
	}

	private void Awake()
	{
		if (animator == null)
		{
			animator = GetComponent<Animator>();
		}
		stateHash = Animator.StringToHash(stateName);
	}

	private void Start()
	{
		if (animator == null)
		{
			Debug.LogError("MouseHorizontalToAnimation: Animator 未设置。");
			enabled = false;
			return;
		}
		animator.speed = 0f;
		if (initializeOnStart)
		{
			Initialize();
		}
	}

	private void Initialize()
	{
		if (initializeOnStart)
		{
			initialNormalizedTime = Mathf.Clamp01(initialNormalizedTime);
			targetTime = initialNormalizedTime;
			currentTime = initialNormalizedTime;
			ApplyAnimationTime(currentTime);
			initialized = true;
		}
	}

	private void OnEnable()
	{
		TryEnableGyro();
		if (initializeOnStart)
		{
			Initialize();
		}
	}

	private void OnDisable()
	{
		gyroEnabled = false;
	}

	private void Update()
	{
		if (!(animator == null) && useFollowRotation)
		{
			if (InputManager.IsEnableGamePad)
			{
				UpdateGamepadFollow();
			}
			else if (UseGyroFollow)
			{
				UpdateGyroFollow();
			}
			else if (UsePcFollow)
			{
				UpdateMouseFollow();
			}
		}
	}

	private void TryEnableGyro()
	{
		gyroEnabled = false;
		if (useFollowRotation && !AppConfigManager.IsPcPlatformForUI && SystemInfo.supportsGyroscope)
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

	private float GetGyroTiltAngle()
	{
		Quaternion quaternion = GyroAttitudeToUnity(Input.gyro.attitude);
		Vector3 eulerAngles = (Quaternion.Inverse(gyroBaseAttitude) * quaternion).eulerAngles;
		float num = gyroTiltAxis switch
		{
			EGyroTiltAxis.Pitch => eulerAngles.x, 
			EGyroTiltAxis.Yaw => eulerAngles.y, 
			_ => eulerAngles.z, 
		};
		if (num > 180f)
		{
			num -= 360f;
		}
		return num;
	}

	private void UpdateGyroFollow()
	{
		float num = Mathf.Max(1f, gyroMaxTiltAngle);
		float gyroTiltAngle = GetGyroTiltAngle();
		float value = Mathf.InverseLerp(0f - num, num, gyroTiltAngle);
		value = Mathf.Clamp01(value);
		ApplySmoothedTargetTime(value);
	}

	private void UpdateMouseFollow()
	{
		float num = Input.mousePosition.x;
		if (clampToScreen)
		{
			num = Mathf.Clamp(num, 0f, Screen.width);
		}
		float num2 = Screen.width;
		if (isLimitMouseRangeX)
		{
			if (num < mouseRangeMinX || num > mouseRangeMaxX)
			{
				return;
			}
			float y = Input.mousePosition.y;
			if (y < mouseRangeMinY || y > mouseRangeMaxY)
			{
				return;
			}
			num2 = mouseRangeMaxX - mouseRangeMinX;
			num -= mouseRangeMinX;
		}
		float value = ((num2 > 0f) ? (num / num2) : 0f);
		value = Mathf.Clamp01(value);
		ApplySmoothedTargetTime(value);
	}

	private void UpdateGamepadFollow()
	{
		if (InputManager.IsEnableGamePad && InputManager.GetCurrentDevice(includeVirtualMouse: false) is Gamepad gamepad)
		{
			float x = gamepad.rightStick.ReadValue().x;
			x = Mathf.Clamp(x, -1f, 1f);
			if (Mathf.Abs(x) < 0.001f)
			{
				x = 0f;
			}
			float value = currentTime + x * gamepadSpeed * Time.deltaTime;
			value = Mathf.Clamp01(value);
			ApplySmoothedTargetTime(value);
		}
	}

	private void ApplySmoothedTargetTime(float normalized)
	{
		targetTime = (useInputEase ? Mathf.Clamp01(inputEaseCurve.Evaluate(normalized)) : normalized);
		currentTime = Mathf.SmoothDamp(currentTime, targetTime, ref timeVelocity, smoothTime, maxSpeed, Time.deltaTime);
		currentTime = Mathf.Clamp01(currentTime);
		ApplyAnimationTime(currentTime);
	}

	private void ApplyAnimationTime(float normalizedTime)
	{
		animator.Play(stateHash, layer, normalizedTime);
		animator.Update(0f);
	}

	public void SetTargetTime(float t)
	{
		targetTime = Mathf.Clamp01(t);
	}

	public void SnapToTime(float t)
	{
		t = Mathf.Clamp01(t);
		targetTime = t;
		currentTime = t;
		timeVelocity = 0f;
		ApplyAnimationTime(currentTime);
	}

	public float GetCurrentTime()
	{
		return currentTime;
	}

	public float GetTargetTime()
	{
		return targetTime;
	}

	public void SetLimitMouseRange(bool limit, float minX, float maxX, float minY, float maxY)
	{
		isLimitMouseRangeX = limit;
		mouseRangeMinX = minX;
		mouseRangeMaxX = maxX;
		mouseRangeMinY = minY;
		mouseRangeMaxY = maxY;
	}

	public void ResetGyroFollowBaseline()
	{
		ResetGyroBaseline();
	}
}
