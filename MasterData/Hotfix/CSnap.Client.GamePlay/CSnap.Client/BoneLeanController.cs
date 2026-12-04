using System;
using System.Collections.Generic;
using Animancer;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class BoneLeanController : MonoBehaviour
{
	public enum ELerpMode
	{
		None,
		Pitch,
		Yaw,
		Both
	}

	[Serializable]
	public class RecoilLeanOnAxisInfo
	{
		public float[] recoilLeanAnglePercents = new float[0];

		public Vector2 angleRange;
	}

	[Serializable]
	public class RotateLeanOnAxisInfo
	{
		public float maxAngle = 45f;

		public int windowSize = 10;

		public float lerpSpeed = 5f;

		public float[] rotateLeanAngles = new float[0];

		[HideInInspector]
		public Queue<float> yawQueue = new Queue<float>();
	}

	[Serializable]
	public class FootOffsetInfo
	{
		[Header("目标骨骼")]
		public Transform[] targetBones;

		[Header("偏移角度")]
		public Quaternion rotationOffset;

		[Header("ScaleOffset")]
		public Vector3 scaleOffset;

		public void Init(Transform targetBone0, Transform targetBone1, Vector3 rotationAngle, Vector3 scale)
		{
			targetBones = new Transform[2];
			targetBones[0] = targetBone0;
			targetBones[1] = targetBone1;
			RefreshData(rotationAngle, scale);
		}

		public void RefreshData(Vector3 rotationAngle, Vector3 scale)
		{
			rotationOffset = Quaternion.Euler(rotationAngle);
			scaleOffset = scale;
		}
	}

	private HumanoidFsmParameter _parameter;

	public Transform[] moveTrans = new Transform[0];

	public Transform[] moveExcludeTrans = new Transform[0];

	public AnimationCurve moveYawExitCurve = new AnimationCurve();

	private float moveYawExitCurveDuration;

	public float moveLeanLerpSpeed = 5f;

	public float currentMoveYaw;

	public float upperBodyMoveYaw;

	public float compensationYaw;

	public float compensationPitch;

	public float raiseGunLeanLerpSpeed = 5f;

	public Transform[] raiseGunLeanBones = Array.Empty<Transform>();

	public Transform[] aimLeanBones = Array.Empty<Transform>();

	public float maxPitchAngle = 80f;

	public float[] rotatePitchAngles;

	public const ELerpMode rotationLerpMode = ELerpMode.None;

	public AnimationCurve aimLeanLerpCurve = new AnimationCurve(new Keyframe(0f, 10f, 0f, 3.2f), new Keyframe(0.75f, 40f, 3.2f, 0f));

	public float aimLeanLerpFactor = 2f;

	private float aimLeanLerpCurveDuration;

	public float hitPhase1LerpTime;

	public float hitPhase2LerpTime;

	public float heavyHitScale = 1f;

	public float weakHeavyHitScale = 1f;

	[SerializeField]
	public HitAnimConfig hitAnimConfig = new HitAnimConfig();

	public Transform[] hitTrans = new Transform[0];

	public float[] hitAngles = new float[0];

	public Transform[] hitHeadTrans = new Transform[0];

	public float[] hitHeadAngles = new float[0];

	public bool OpenRecoilLean;

	public float RecoilLerpSpeed = 10f;

	public Transform[] recoilTrans = new Transform[0];

	[Tooltip("高度应该从1逐渐过渡到0")]
	public AnimationCurve recoilLeanExitCurve = new AnimationCurve();

	public RecoilLeanOnAxisInfo XRecoilLeanInfo = new RecoilLeanOnAxisInfo();

	public RecoilLeanOnAxisInfo YRecoilLeanInfo = new RecoilLeanOnAxisInfo();

	public RecoilLeanOnAxisInfo ZRecoilLeanInfo = new RecoilLeanOnAxisInfo();

	public Transform[] rotateTrans = new Transform[0];

	public RotateLeanOnAxisInfo RotateLeanInfo = new RotateLeanOnAxisInfo();

	public FootOffsetInfo footOffsetInfo;

	private FootAnimOffset _footAnimOffset;

	private BoneLeanAnimancerJob _leanAnimancerJob;

	private Quaternion _controllerAimRot = Quaternion.identity;

	public bool raiseGunLeanEnabled;

	public bool raiseGunLeanOnActiveLerp;

	public bool aimLeanEnabled;

	public bool aimLeanOnActiveLerp;

	private float _aimLeanLerpStartTime;

	private float _aimLeanLerpDuration;

	public bool rotateLeanEnabled;

	public bool footLeanEnabled = true;

	public EHitType lastHitType;

	private float _lastHitTime;

	public bool isInit;

	public bool recoilLeanEnabled;

	public bool TestMode;

	public KeyCode TestKeyCode = KeyCode.O;

	public Vector3 TestHitDir = Vector3.forward;

	public EHitType testHitType;

	public float currentCompensationYaw;

	public float currentCompensationPitch;

	[Header("后坐力偏移调试信息")]
	public float lastFireTime;

	public Vector3 outputRecoilAngle;

	public Vector3 rawRecoilAngle;

	private bool onMoveExcludeActiveLerp;

	private float moveExcludeLerpStartTime;

	private bool lastFrameIsGunRaise;

	private bool moveLeanEnabled;

	private bool onMoveLeanActiveLerp;

	private bool lastFrameMoveLeanActive;

	private bool isActiveMoveLean;

	private float moveLeanLerpStartTime;

	public void Init(AnimancerComponent animancerComponent, HumanoidFsmParameter parameter)
	{
		_leanAnimancerJob?.Destroy();
		_parameter = parameter;
		_leanAnimancerJob = new BoneLeanAnimancerJob(animancerComponent.Playable);
		if (aimLeanBones != null && aimLeanBones.Length != 0)
		{
			_leanAnimancerJob.InitAimInfo(animancerComponent.Animator, aimLeanBones, rotatePitchAngles, maxPitchAngle);
		}
		if (raiseGunLeanBones != null && raiseGunLeanBones.Length != 0)
		{
			_leanAnimancerJob.InitRaiseGunInfo(animancerComponent.Animator, raiseGunLeanBones);
		}
		if (hitTrans != null && hitTrans.Length != 0)
		{
			_leanAnimancerJob.InitHitInfo(animancerComponent.Animator, hitAngles, hitHeadAngles, hitTrans, hitHeadTrans, hitPhase1LerpTime, hitPhase2LerpTime, heavyHitScale);
		}
		if (OpenRecoilLean && recoilTrans != null && recoilTrans.Length != 0)
		{
			_leanAnimancerJob.InitRecoilInfo(animancerComponent.Animator, recoilTrans, RecoilLerpSpeed, XRecoilLeanInfo, YRecoilLeanInfo, ZRecoilLeanInfo);
		}
		if (moveTrans != null && moveTrans.Length != 0)
		{
			_leanAnimancerJob.InitMoveInfo(animancerComponent.Animator, moveTrans, moveExcludeTrans);
		}
		if (rotateTrans != null && rotateTrans.Length != 0)
		{
			_leanAnimancerJob.InitRotateInfo(animancerComponent.Animator, rotateTrans, RotateLeanInfo.rotateLeanAngles);
		}
		InitFootOffset(animancerComponent.Animator);
		if (footOffsetInfo != null && footOffsetInfo.targetBones.Length != 0)
		{
			_leanAnimancerJob.InitFootOffsetInfo(animancerComponent.Animator, footOffsetInfo.targetBones);
		}
		if (RotateLeanInfo.yawQueue == null)
		{
			RotateLeanInfo.yawQueue = new Queue<float>(RotateLeanInfo.windowSize);
		}
		else
		{
			RotateLeanInfo.yawQueue.Clear();
		}
		aimLeanLerpCurveDuration = aimLeanLerpCurve.GetInitDuration();
		moveYawExitCurveDuration = moveYawExitCurve.GetInitDuration();
		isInit = true;
	}

	public void InitFootOffset(Animator animator)
	{
		_footAnimOffset = gameObject.GetComponent<FootAnimOffset>();
		if (!(_footAnimOffset == null) && (footOffsetInfo == null || footOffsetInfo.targetBones == null || footOffsetInfo.targetBones.Length == 0))
		{
			Transform targetBone = _footAnimOffset.targetBone0;
			Transform targetBone2 = _footAnimOffset.targetBone1;
			Vector3 rotationOffset = _footAnimOffset.rotationOffset;
			Vector3 scaleOffset = _footAnimOffset.scaleOffset;
			footOffsetInfo = new FootOffsetInfo();
			footOffsetInfo.Init(targetBone, targetBone2, rotationOffset, scaleOffset);
			_leanAnimancerJob.InitFootOffsetInfo(animator, footOffsetInfo.targetBones);
		}
	}

	public void Reset()
	{
		_controllerAimRot = Quaternion.identity;
		_aimLeanLerpStartTime = 0f;
		aimLeanOnActiveLerp = false;
		raiseGunLeanOnActiveLerp = false;
		_leanAnimancerJob?.Destroy();
		aimLeanLerpCurveDuration = 0f;
		moveYawExitCurveDuration = 0f;
		isInit = false;
	}

	public void OnMonoUpdate(float deltaTime, bool boneLearnEnabled = true)
	{
		if (isInit)
		{
			UpdateLean(deltaTime, boneLearnEnabled);
		}
	}

	private void UpdateLean(float deltaTime, bool boneLearnEnabled = true)
	{
		float animTimeScale = _parameter.AnimTimeScale;
		float deltaTime2 = deltaTime / animTimeScale;
		if (boneLearnEnabled)
		{
			UpdateAimLean(deltaTime2);
			UpdateRaiseGunLean(deltaTime2);
			UpdateRecoilLean(deltaTime);
			UpdateHitLean(deltaTime);
			UpdateMoveLean(deltaTime);
			UpdateRotateLean(deltaTime);
			UpdateFootOffsetLean(deltaTime);
		}
		else
		{
			_leanAnimancerJob?.UpdateAimJobData(leanEnabled: false, _controllerAimRot, deltaTime, _parameter.AimYawRotateSpeed, ref _parameter.currentAppliedYaw, out _parameter.currentYaw, out _parameter.pitchAnglePercent);
			_leanAnimancerJob?.UpdateRaiseGunJobData(leanEnabled: false, currentCompensationYaw, currentCompensationPitch, deltaTime);
			_leanAnimancerJob.UpdateRecoilJobData(leanEnabled: false, outputRecoilAngle, deltaTime);
			_leanAnimancerJob.UpdateHitJobData(deltaTime, forceDisableHit: true);
			_leanAnimancerJob.UpdateMoveJobData(leanEnabled: false, isUpperBodyLeanEnabled: false, currentMoveYaw, upperBodyMoveYaw, deltaTime);
			_leanAnimancerJob.UpdateRotateJobData(leanEnabled: false, 0f, deltaTime);
			_leanAnimancerJob.UpdateFootOffsetJobData(leanEnabled: false, Quaternion.identity, Vector3.zero);
		}
		_leanAnimancerJob.SetJobData();
	}

	private void UpdateRaiseGunLean(float deltaTime)
	{
		if (_parameter != null && _parameter.bIsCameraOwner && raiseGunLeanBones != null && raiseGunLeanBones.Length != 0)
		{
			bool leanEnabled = raiseGunLeanEnabled || raiseGunLeanOnActiveLerp;
			float num = (raiseGunLeanEnabled ? Mathf.Lerp(-1f * compensationYaw, compensationYaw, _parameter.cameraSide) : 0f);
			float num2 = (raiseGunLeanEnabled ? Mathf.Lerp(-1f * compensationPitch, compensationPitch, _parameter.cameraSide) : 0f);
			currentCompensationYaw = Mathf.Lerp(currentCompensationYaw, num, raiseGunLeanLerpSpeed * deltaTime);
			currentCompensationPitch = Mathf.Lerp(currentCompensationPitch, num2, raiseGunLeanLerpSpeed * deltaTime);
			float num3 = currentCompensationPitch * (1f - Mathf.Abs(_parameter.pitchAnglePercent));
			_leanAnimancerJob?.UpdateRaiseGunJobData(leanEnabled, currentCompensationYaw, num3, deltaTime);
			if (raiseGunLeanOnActiveLerp && Mathf.Abs(num - currentCompensationYaw) < 0.1f && Mathf.Abs(num2 - currentCompensationPitch) < 0.1f)
			{
				raiseGunLeanOnActiveLerp = false;
			}
		}
	}

	private void UpdateAimLean(float deltaTime)
	{
		if (aimLeanBones == null || aimLeanBones.Length == 0)
		{
			return;
		}
		Quaternion quaternion2 = ((_parameter.bIsGeneralAimOrAdsState || _parameter.bIsFireOrEnterADSState) ? _parameter.AnimDataInterface.GetAdjustAimRotation() : transform.rotation);
		if (aimLeanOnActiveLerp)
		{
			_aimLeanLerpDuration = _parameter.Time - _aimLeanLerpStartTime;
			if (_aimLeanLerpStartTime > 0f && _aimLeanLerpDuration >= aimLeanLerpCurveDuration)
			{
				_aimLeanLerpStartTime = 0f;
				aimLeanOnActiveLerp = false;
			}
		}
		else
		{
			_aimLeanLerpDuration = 10f;
		}
		bool leanEnabled = aimLeanEnabled || aimLeanOnActiveLerp;
		if (!aimLeanOnActiveLerp)
		{
			_controllerAimRot = quaternion2;
		}
		else
		{
			Vector3 eulerAngles = quaternion2.eulerAngles;
			float num = aimLeanLerpCurve.Evaluate(_aimLeanLerpDuration) * aimLeanLerpFactor;
			Vector3 eulerAngles2 = Quaternion.Slerp(_controllerAimRot, quaternion2, num * deltaTime).eulerAngles;
			if (aimLeanOnActiveLerp)
			{
				eulerAngles.x = eulerAngles2.x;
				eulerAngles.z = eulerAngles2.z;
			}
			if (aimLeanOnActiveLerp)
			{
				eulerAngles.y = eulerAngles2.y;
			}
			_controllerAimRot = Quaternion.Euler(eulerAngles);
		}
		_leanAnimancerJob?.UpdateAimJobData(leanEnabled, _controllerAimRot, deltaTime, _parameter.AimYawRotateSpeed, ref _parameter.currentAppliedYaw, out _parameter.currentYaw, out _parameter.pitchAnglePercent);
		if (aimLeanOnActiveLerp && Quaternion.Angle(quaternion2, _controllerAimRot) < 0.5f)
		{
			_aimLeanLerpStartTime = 0f;
			aimLeanOnActiveLerp = false;
		}
	}

	private void UpdateRecoilLean(float deltaTime)
	{
		if (OpenRecoilLean && recoilTrans != null && recoilTrans.Length != 0)
		{
			recoilLeanEnabled = recoilTrans.Length != 0;
			float time = _parameter.Time - lastFireTime;
			float num = recoilLeanExitCurve.Evaluate(time);
			Vector3 vector = rawRecoilAngle * num;
			outputRecoilAngle.x = Mathf.Clamp(vector.x, XRecoilLeanInfo.angleRange.x, XRecoilLeanInfo.angleRange.y);
			outputRecoilAngle.y = Mathf.Clamp(vector.y, YRecoilLeanInfo.angleRange.x, YRecoilLeanInfo.angleRange.y);
			outputRecoilAngle.z = Mathf.Clamp(vector.z, ZRecoilLeanInfo.angleRange.x, ZRecoilLeanInfo.angleRange.y);
			_leanAnimancerJob.UpdateRecoilJobData(recoilLeanEnabled, outputRecoilAngle, deltaTime);
		}
	}

	private void UpdateHitLean(float deltaTime)
	{
		if (hitTrans != null && hitTrans.Length != 0)
		{
			_leanAnimancerJob.UpdateHitJobData(deltaTime);
		}
	}

	private void UpdateMoveLean(float deltaTime)
	{
		if (moveTrans == null || moveTrans.Length == 0)
		{
			return;
		}
		bool bIsRaisingGun = _parameter.bIsRaisingGun;
		if (!bIsRaisingGun && lastFrameIsGunRaise != bIsRaisingGun)
		{
			onMoveExcludeActiveLerp = true;
			moveExcludeLerpStartTime = _parameter.Time;
		}
		if (lastFrameMoveLeanActive != moveLeanEnabled)
		{
			if (!moveLeanEnabled)
			{
				onMoveLeanActiveLerp = true;
				moveLeanLerpStartTime = _parameter.Time;
			}
			isActiveMoveLean = moveLeanEnabled;
		}
		currentMoveYaw = Mathf.Lerp(currentMoveYaw, _parameter.moveCompensationYaw, moveLeanLerpSpeed * deltaTime);
		upperBodyMoveYaw = (bIsRaisingGun ? (-1f * currentMoveYaw) : 0f);
		float num = currentMoveYaw;
		if (onMoveExcludeActiveLerp)
		{
			float num2 = _parameter.Time - moveExcludeLerpStartTime;
			if (moveExcludeLerpStartTime > 0f && num2 >= moveYawExitCurveDuration)
			{
				moveExcludeLerpStartTime = 0f;
				onMoveExcludeActiveLerp = false;
			}
			upperBodyMoveYaw = -1f * currentMoveYaw * moveYawExitCurve.Evaluate(num2);
		}
		if (onMoveLeanActiveLerp)
		{
			float num3 = _parameter.Time - moveLeanLerpStartTime;
			if (moveLeanLerpStartTime > 0f && num3 >= moveYawExitCurveDuration)
			{
				moveLeanLerpStartTime = 0f;
				onMoveLeanActiveLerp = false;
			}
			float num4 = (isActiveMoveLean ? moveYawExitCurve.Evaluate(moveYawExitCurveDuration - num3) : moveYawExitCurve.Evaluate(num3));
			num = currentMoveYaw * num4;
		}
		bool isUpperBodyLeanEnabled = bIsRaisingGun || onMoveExcludeActiveLerp;
		bool leanEnabled = moveLeanEnabled || onMoveLeanActiveLerp;
		lastFrameMoveLeanActive = moveLeanEnabled;
		_leanAnimancerJob.UpdateMoveJobData(leanEnabled, isUpperBodyLeanEnabled, num, upperBodyMoveYaw, deltaTime);
		lastFrameIsGunRaise = bIsRaisingGun;
	}

	private void UpdateRotateLean(float deltaTime)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (RotateLeanInfo == null || rotateTrans == null || rotateTrans.Length == 0)
		{
			return;
		}
		if (_parameter.bIsDead)
		{
			_parameter.rotateAnglePerSecAvg = 0f;
		}
		else
		{
			Queue<float> yawQueue = RotateLeanInfo.yawQueue;
			yawQueue.Enqueue(_parameter.rotateAnglePerSec);
			if (yawQueue.Count > RotateLeanInfo.windowSize)
			{
				yawQueue.Dequeue();
			}
			float num = 0f;
			Enumerator<float> enumerator = yawQueue.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					float current = enumerator.Current;
					num += current;
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			float b = ((yawQueue.Count > 0) ? (num / (float)yawQueue.Count) : _parameter.rotateAnglePerSec);
			_parameter.rotateAnglePerSecAvg = Mathf.Lerp(_parameter.rotateAnglePerSecAvg, b, RotateLeanInfo.lerpSpeed * deltaTime);
		}
		float yawAnglePercent = Mathf.Clamp(_parameter.rotateAnglePerSecAvg / RotateLeanInfo.maxAngle, -1f, 1f);
		_leanAnimancerJob.UpdateRotateJobData(rotateLeanEnabled, yawAnglePercent, deltaTime);
	}

	private void UpdateFootOffsetLean(float deltaTime)
	{
		if (footOffsetInfo != null && footOffsetInfo.targetBones != null)
		{
			_leanAnimancerJob.UpdateFootOffsetJobData(footLeanEnabled, footOffsetInfo.rotationOffset, footOffsetInfo.scaleOffset);
		}
	}

	public void OnGetHit(Vector3 hitDir, EHitType hitType)
	{
		if (hitTrans == null || hitTrans.Length == 0 || hitType == EHitType.None)
		{
			return;
		}
		bool flag = (hitType & EHitType.HeavyHit) != 0;
		bool flag2 = (hitType & EHitType.LightHit) != 0;
		if (!flag && !flag2)
		{
			return;
		}
		bool flag3 = (hitType & EHitType.WeakShot) != 0;
		float hitScale;
		if (flag)
		{
			hitScale = (flag3 ? weakHeavyHitScale : heavyHitScale);
		}
		else
		{
			hitScale = 1f;
		}
		if (hitAnimConfig.lightHitCoolDown > 0f)
		{
			if ((_parameter.Time - _lastHitTime >= hitAnimConfig.lightHitCoolDown) | flag)
			{
				_lastHitTime = _parameter.Time;
				_leanAnimancerJob.OnGetHit(hitDir, flag3, hitScale);
				lastHitType = hitType;
			}
		}
		else
		{
			_leanAnimancerJob.OnGetHit(hitDir, flag3, hitScale);
		}
	}

	public float3 CalculateYawDifference(float3 yaw1, float3 yaw2)
	{
		float3 zero = float3.zero;
		zero.x = CalculateYawDifference(yaw1.x, yaw2.x);
		zero.y = CalculateYawDifference(yaw1.y, yaw2.y);
		zero.z = CalculateYawDifference(yaw1.z, yaw2.z);
		return zero;
	}

	public float CalculateYawDifference(float yaw1, float yaw2)
	{
		float num = yaw1 - yaw2;
		if (num > 180f)
		{
			num -= 360f;
		}
		else if (num < -180f)
		{
			num += 360f;
		}
		return num;
	}

	public void OnWeaponFire(List<float3> bulletDirList)
	{
		if (recoilTrans != null && recoilTrans.Length != 0)
		{
			lastFireTime = _parameter.Time;
			float3 avgBulletOffset = GetAvgBulletOffset(bulletDirList);
			rawRecoilAngle = avgBulletOffset.ToVector3();
		}
	}

	private float3 GetAvgBulletOffset(List<float3> bulletDirList)
	{
		float3 zero = float3.zero;
		float3 yaw = _parameter.PlayerAdjustAimRotation.eulerAngles.ToFloat3();
		if (bulletDirList.Count > 0)
		{
			foreach (float3 bulletDir in bulletDirList)
			{
				float3 yaw2 = math.degrees(quaternion.LookRotation(bulletDir, math.up()).ToEular());
				float3 float5 = CalculateYawDifference(yaw2, yaw);
				zero += float5;
			}
			zero /= (float)bulletDirList.Count;
		}
		return zero;
	}

	public void SetMoveLeanActive(bool leanEnabled)
	{
		moveLeanEnabled = leanEnabled;
	}

	public void SetRaiseGunLeanActive(bool leanEnabled)
	{
		if (raiseGunLeanEnabled != leanEnabled)
		{
			raiseGunLeanEnabled = leanEnabled;
			raiseGunLeanOnActiveLerp = true;
		}
	}

	public void SetAimLeanActive(bool enabled)
	{
		if (aimLeanEnabled != enabled)
		{
			aimLeanOnActiveLerp = true;
			_aimLeanLerpStartTime = _parameter.Time;
		}
		aimLeanEnabled = enabled;
	}

	public void SetRotateLeanActive(bool enabled)
	{
		if (rotateLeanEnabled != enabled)
		{
			rotateLeanEnabled = enabled;
		}
	}
}
