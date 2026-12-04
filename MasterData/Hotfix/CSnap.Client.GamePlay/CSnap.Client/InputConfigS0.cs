using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

[CreateAssetMenu(menuName = "ScriptableObjects/InputConfigSO")]
public class InputConfigS0 : ScriptableObject
{
	[Header("通用-灵敏度(X-Y)")]
	public Vector2 InputSensitivity;

	[Header("PC-额外灵敏度系数(1+x)")]
	public Vector2 PCInputExtraSensitivity;

	[Header("通用-瞄准灵敏度(会作为额外系数)")]
	public Vector2 ZoomInputSensitivity;

	[Header("通用 - 开镜灵敏度系数(1+x)")]
	public Vector2 OpenMirrorSensitivity;

	[Header("通用 - FOV灵敏度系数(斜率k)")]
	public float FovCoe;

	[Header("通用 - FOV灵敏度起始FOV(b)")]
	public float StartFov = 90f;

	[Header("普通模式-旋转输入速度曲线-Yaw")]
	public AnimationCurve InputRotationYawCurve_Normal;

	[Header("普通模式-旋转输入速度曲线-Pitch")]
	public AnimationCurve InputRotationPitchCurve_Normal;

	[Header("速度模式-旋转输入速度曲线-Yaw")]
	public AnimationCurve InputRotationYawCurve_Velocity;

	[Header("速度模式-旋转输入速度曲线-Pitch")]
	public AnimationCurve InputRotationPitchCurve_Velocity;

	[Header("距离模式-旋转输入速度曲线-Yaw")]
	public AnimationCurve InputRotationYawCurve_Distance;

	[Header("距离模式-旋转输入速度曲线-Pitch")]
	public AnimationCurve InputRotationPitchCurve_Distance;

	[Header("距离模式-距离钳制曲线（当前距离长度和半屏长度的比值输出曲线0-1）")]
	public AnimationCurve InputRotationDistanceCurve;

	[Header("移动端-加速模式设置")]
	public ERotationInputAccType InputAccType;

	[Header("移动端-旋转首帧输入削弱系数")]
	public float FirstFrameRotateInputFactor;

	[Header("移动端-距离模式下-距离占比权重值")]
	public float DistanceRotateMode_DistanceFactor;

	[Header("移动端-移动输入死区半径")]
	public float MoveInputDeadAreaRadius;

	[Header("移动端-移动输入角度阈值")]
	public float MoveInputAngleThreshold;

	[Header("移动端-是否开启移动区域触发翻滚输入")]
	public bool IsOpenMoveAreaRoll;

	[Header("移动端-移动区域触发翻滚的距离(英寸距离)")]
	public float RollDistance;

	[Header("移动端-加速模式的加速系数")]
	public float2 SpeedModeCoe;

	[Header("移动端-是否开启陀螺仪")]
	public bool bIsOpenGyroscope;

	[Header("移动端-Pitch陀螺仪转速灵敏度")]
	public float GyroscopePitchRotateSpeed = 10f;

	[Header("移动端-Yaw陀螺仪转速灵敏度")]
	public float GyroscopeYawRotateSpeed = 10f;

	[Header("移动端-陀螺仪Pitch反转")]
	public bool GyroscopePitchReversal;

	[Header("移动端-陀螺仪Yaw反转")]
	public bool GyroscopeYawReversal;
}
