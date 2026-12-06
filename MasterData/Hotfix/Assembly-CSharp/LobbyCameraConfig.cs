using UnityEngine;

[CreateAssetMenu(fileName = "CameraConfig", menuName = "Lobby/创建大休息室相机配置")]
public class LobbyCameraConfig : ScriptableObject
{
	[Header("自由相机设置")]
	[Tooltip("初始距离")]
	public float distance = 3.5f;

	[Tooltip("最小距离")]
	public float minDistance = 0.5f;

	[Tooltip("最大距离")]
	public float maxDistance = 4.5f;

	[Range(-90f, 0f)]
	[Tooltip("最小俯仰角")]
	public float pitchMin = -60f;

	[Tooltip("最大俯仰角")]
	[Range(0f, 90f)]
	public float pitchMax = 80f;

	[Tooltip("旋转速度")]
	public float rotationSpeed = 50f;

	[Tooltip("平滑移动速度")]
	public float smoothingSpeed = 1f;

	[Tooltip("碰撞后相机与障碍物的额外缓冲距离")]
	public float collisionBuffer = 0.2f;

	[Min(0.01f)]
	[Tooltip("碰撞检测球半径")]
	public float collisionRadius = 0.15f;

	[Tooltip("碰撞检测层")]
	public LayerMask collisionMask;

	[Tooltip("移动灵敏度系数")]
	public float moveSensitivity = 1f;

	[Tooltip("缩放灵敏度档位(1,2,3)")]
	[Range(1f, 3f)]
	public int zoomSensitivity = 2;

	[Tooltip("镜头垂直灵敏度为水平灵敏度的百分比")]
	public float v2hSensitivity = 100f;

	[Tooltip("移动端触摸滑动系数")]
	public float mobileTouchRate = 0.05f;

	[Tooltip("旋转阻尼系数")]
	public float angularDamping = 0.3f;

	[Tooltip("移动阻尼系数")]
	public float moveDamping = 0.6f;

	[Tooltip("移动端镜头方向镜像")]
	public bool isMirror;

	[Header("家具相机设置")]
	[Tooltip("相机快速移动的距离阈值")]
	public float cameraQuickMoveThreshold = 2f;

	[Header("专注模式相机设置")]
	[Tooltip("相机向前推进的目标距离")]
	public float forwardMoveDis = 3f;

	[Tooltip("初始fov")]
	public float initFov = 30f;

	[Tooltip("fov最小值")]
	public float minFov = 15f;

	[Tooltip("fov最大值")]
	public float maxFov = 60f;

	[Tooltip("fov步程")]
	public float fovScrollSpeed = 10f;

	[Tooltip("专注模式相较于自由模式下相机移动灵敏度比值")]
	public float focusSensitivity = 0.5f;

	[Tooltip("专注模式下横向移动的最大范围")]
	public float yawAbsoluteValue = 20f;

	[Tooltip("专注模式下纵向移动的最大范围")]
	public float pitchAbsoluteValue = 10f;

	[Tooltip("初始距离")]
	[Header("泳池小游戏相机设置")]
	public float buttGame_distance = 3f;

	[Tooltip("大招近景距离")]
	public float buttGame_middleDistance = 1.5f;

	[Range(-90f, 0f)]
	[Tooltip("最小俯仰角")]
	public float buttGame_pitchMin = -60f;

	[Range(0f, 90f)]
	[Tooltip("最大俯仰角")]
	public float buttGame_pitchMax = 60f;

	[Tooltip("旋转速度")]
	public float buttGame_rotationSpeed = 50f;

	[Tooltip("镜头推进速度")]
	public float buttGame_moveSpeed = 1f;

	[Tooltip("镜头推进速度曲线")]
	public AnimationCurve buttGame_moveSpeedCurve;

	[Tooltip("镜头纵向偏移值")]
	public float buttGame_yAxisOffset;

	[Tooltip("拳击初始距离")]
	[Header("健身房小游戏相机设置")]
	public float gymGame_punchDistance = 3f;

	[Tooltip("跑步机初始距离")]
	public float gymGame_treadmillDistance = 3f;

	[Tooltip("卧推初始距离")]
	public float gymGame_benchDistance = 3f;

	[Tooltip("大招近景距离")]
	public float gymGame_middleDistance = 1.5f;

	[Range(-90f, 0f)]
	[Tooltip("最小俯仰角")]
	public float gymGame_pitchMin = -60f;

	[Range(0f, 90f)]
	[Tooltip("最大俯仰角")]
	public float gymGame_pitchMax = 60f;

	[Tooltip("旋转速度")]
	public float gymGame_rotationSpeed = 50f;

	[Tooltip("镜头推进速度")]
	public float gymGame_moveSpeed = 1f;

	[Tooltip("镜头推进速度曲线")]
	public AnimationCurve gymGame_moveSpeedCurve;

	[Tooltip("镜头纵向偏移值")]
	public float gymGame_yAxisOffset;

	[Header("健身房小游戏初始镜头角度")]
	[Tooltip("拳击初始水平方位角")]
	public float gymGame_punchYaw = 90f;

	[Tooltip("拳击初始俯仰角")]
	public float gymGame_punchPitch;

	[Tooltip("跑步机P1初始水平方位角")]
	public float gymGame_treadmillP1Yaw = 90f;

	[Tooltip("跑步机P1初始俯仰角")]
	public float gymGame_treadmillP1Pitch;

	[Tooltip("跑步机P2初始水平方位角")]
	public float gymGame_treadmillP2Yaw = 90f;

	[Tooltip("跑步机P2初始俯仰角")]
	public float gymGame_treadmillP2Pitch;

	[Tooltip("卧推P1初始水平方位角")]
	public float gymGame_benchP1Yaw = 90f;

	[Tooltip("卧推P1初始俯仰角")]
	public float gymGame_benchP1Pitch;

	[Tooltip("卧推P2初始水平方位角")]
	public float gymGame_benchP2Yaw = 90f;

	[Tooltip("卧推P2初始俯仰角")]
	public float gymGame_benchP2Pitch;
}
