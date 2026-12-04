using System;
using Animancer;
using CSnap.Math;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace CSnap.Client;

public class BoneLeanAnimancerJob : AnimancerJob<BoneLeanAnimancerJob.BoneLeanJob>, IDisposable
{
	public struct BoneLeanJob : IAnimationJob
	{
		public struct AimInfo
		{
			public bool enabled;

			public float pitchAnglePercent;

			public float yawStep;

			public float yaw;

			public float t;

			public Vector3 up;

			public Vector3 right;

			public NativeArray<TransformStreamHandle> bones;

			public NativeArray<float> RotatePitchAngle;

			public NativeArray<Quaternion> lastRotation;

			public NativeArray<Quaternion> nowRotation;

			public void ProcessAnimation(AnimationStream stream)
			{
				if (!enabled)
				{
					return;
				}
				for (int i = 0; i < bones.Length; i++)
				{
					if (bones.get_Item(i).IsValid(stream) && !bones.get_Item(i).IsResolved(stream))
					{
						Quaternion value = Quaternion.AngleAxis(RotatePitchAngle.get_Item(i) * pitchAnglePercent, right);
						if (i == 0)
						{
							value *= Quaternion.AngleAxis(yawStep, up);
							value *= Quaternion.AngleAxis(yaw - yawStep, up);
						}
						lastRotation.set_Item(i, bones.get_Item(i).GetRotation(stream));
						value *= lastRotation.get_Item(i);
						nowRotation.set_Item(i, value);
						if (bones.get_Item(i).IsValid(stream))
						{
							bones.get_Item(i).SetRotation(stream, Quaternion.Slerp(lastRotation.get_Item(i), nowRotation.get_Item(i), t));
						}
					}
				}
			}
		}

		public struct RaiseGunInfo
		{
			public bool enabled;

			public float compensationYaw;

			public float compensationPitch;

			public float t;

			public Vector3 up;

			public Vector3 right;

			public NativeArray<TransformStreamHandle> bones;

			public NativeArray<Quaternion> lastRotation;

			public NativeArray<Quaternion> nowRotation;

			public void ProcessAnimation(AnimationStream stream)
			{
				if (!enabled)
				{
					return;
				}
				for (int i = 0; i < bones.Length; i++)
				{
					if (bones.get_Item(i).IsValid(stream) && !bones.get_Item(i).IsResolved(stream))
					{
						Quaternion value = Quaternion.AngleAxis(compensationYaw, up);
						value *= Quaternion.AngleAxis(compensationPitch, right);
						lastRotation.set_Item(i, bones.get_Item(i).GetRotation(stream));
						value *= lastRotation.get_Item(i);
						nowRotation.set_Item(i, value);
						if (bones.get_Item(i).IsValid(stream))
						{
							bones.get_Item(i).SetRotation(stream, Quaternion.Slerp(lastRotation.get_Item(i), nowRotation.get_Item(i), t));
						}
					}
				}
			}
		}

		public struct HitInfo
		{
			public bool enabled;

			public bool isFirst;

			public bool IsHeadShot;

			public float hitScale;

			public bool isBack;

			public Vector3 HitDir;

			public float hitLerpTime;

			public float HitLerpTime1;

			public float HitLerpTime2;

			public NativeArray<Quaternion> lastQuaternion;

			public NativeArray<Quaternion> lastHeadQuaternion;

			public NativeArray<float> HitHeadAngles;

			public NativeArray<float> HitAngles;

			public NativeArray<TransformStreamHandle> HitHeadTrans;

			public NativeArray<TransformStreamHandle> HitTrans;

			public void ProcessAnimation(AnimationStream stream)
			{
				if (!enabled)
				{
					return;
				}
				float num = hitLerpTime;
				if (isFirst)
				{
					if (IsHeadShot)
					{
						for (int i = 0; i < HitHeadTrans.Length; i++)
						{
							if (HitHeadTrans.get_Item(i).IsValid(stream))
							{
								lastHeadQuaternion.set_Item(i, HitHeadTrans.get_Item(i).GetRotation(stream));
							}
						}
						return;
					}
					for (int j = 0; j < HitTrans.Length; j++)
					{
						if (HitTrans.get_Item(j).IsValid(stream))
						{
							lastQuaternion.set_Item(j, HitTrans.get_Item(j).GetRotation(stream));
						}
					}
					return;
				}
				if (!isBack)
				{
					Vector3 axis = Vector3.Cross(Vector3.up, HitDir);
					if (IsHeadShot)
					{
						for (int k = 0; k < HitHeadTrans.Length; k++)
						{
							if (HitHeadTrans.get_Item(k).IsValid(stream))
							{
								Quaternion rotation = HitHeadTrans.get_Item(k).GetRotation(stream);
								lastHeadQuaternion.set_Item(k, Quaternion.Slerp(rotation, Quaternion.AngleAxis(HitHeadAngles.get_Item(k), axis) * rotation, num / HitLerpTime1));
								HitHeadTrans.get_Item(k).SetRotation(stream, lastHeadQuaternion.get_Item(k));
							}
						}
						return;
					}
					for (int l = 0; l < HitTrans.Length; l++)
					{
						if (HitTrans.get_Item(l).IsValid(stream))
						{
							float angle = hitScale * HitAngles.get_Item(l);
							Quaternion rotation2 = HitTrans.get_Item(l).GetRotation(stream);
							lastQuaternion.set_Item(l, Quaternion.Slerp(rotation2, Quaternion.AngleAxis(angle, axis) * rotation2, num / HitLerpTime1));
							HitTrans.get_Item(l).SetRotation(stream, lastQuaternion.get_Item(l));
						}
					}
					return;
				}
				if (IsHeadShot)
				{
					for (int m = 0; m < HitHeadTrans.Length; m++)
					{
						if (HitHeadTrans.get_Item(m).IsValid(stream))
						{
							lastHeadQuaternion.set_Item(m, Quaternion.Slerp(lastHeadQuaternion.get_Item(m), HitHeadTrans.get_Item(m).GetRotation(stream), num / HitLerpTime2));
							HitHeadTrans.get_Item(m).SetRotation(stream, lastHeadQuaternion.get_Item(m));
						}
					}
					return;
				}
				for (int n = 0; n < HitTrans.Length; n++)
				{
					if (HitTrans.get_Item(n).IsValid(stream))
					{
						lastQuaternion.set_Item(n, Quaternion.Slerp(lastQuaternion.get_Item(n), HitTrans.get_Item(n).GetRotation(stream), num / HitLerpTime2));
						HitTrans.get_Item(n).SetRotation(stream, lastQuaternion.get_Item(n));
					}
				}
			}
		}

		public struct RecoilInfo
		{
			public struct RecoilOnAxis
			{
				public NativeArray<float> AnglePercent;

				public float RotateAngle;
			}

			public bool enabled;

			public float t;

			public Vector3 up;

			public Vector3 right;

			public Vector3 forward;

			public NativeArray<TransformStreamHandle> bones;

			public RecoilOnAxis RecoilOnPitch;

			public RecoilOnAxis RecoilOnYaw;

			public RecoilOnAxis RecoilOnRoll;

			public NativeArray<Quaternion> lastRotation;

			public NativeArray<Quaternion> nowRotation;

			private Quaternion ProcessOnAxis(RecoilOnAxis recoilOnAxis, int i, Vector3 axis)
			{
				return Quaternion.AngleAxis(recoilOnAxis.AnglePercent.get_Item(i) * recoilOnAxis.RotateAngle, axis);
			}

			public void ProcessAnimation(AnimationStream stream)
			{
				if (!enabled)
				{
					return;
				}
				for (int i = 0; i < bones.Length; i++)
				{
					if (bones.get_Item(i).IsValid(stream))
					{
						lastRotation.set_Item(i, bones.get_Item(i).GetRotation(stream));
						Quaternion quaternion2 = lastRotation.get_Item(i);
						if (RecoilOnPitch.AnglePercent.Length > i)
						{
							quaternion2 = ProcessOnAxis(RecoilOnPitch, i, right) * quaternion2;
						}
						if (RecoilOnYaw.AnglePercent.Length > i)
						{
							quaternion2 = ProcessOnAxis(RecoilOnYaw, i, up) * quaternion2;
						}
						if (RecoilOnRoll.AnglePercent.Length > i)
						{
							quaternion2 = ProcessOnAxis(RecoilOnRoll, i, forward) * quaternion2;
						}
						nowRotation.set_Item(i, quaternion2);
						if (bones.get_Item(i).IsValid(stream))
						{
							bones.get_Item(i).SetRotation(stream, Quaternion.Slerp(lastRotation.get_Item(i), nowRotation.get_Item(i), t));
						}
					}
				}
			}
		}

		public struct MoveInfo
		{
			public bool enabled;

			public bool isUpperBodyLeanEnabled;

			public float compensationYaw;

			public float upperBodyYaw;

			public float t;

			public Vector3 up;

			public NativeArray<TransformStreamHandle> bones;

			public NativeArray<TransformStreamHandle> excludeBones;

			public NativeArray<Quaternion> lastRotation;

			public NativeArray<Quaternion> nowRotation;

			public NativeArray<Quaternion> excludeLastRotation;

			public NativeArray<Quaternion> excludeNowRotation;

			public void ProcessAnimation(AnimationStream stream)
			{
				if (!enabled)
				{
					return;
				}
				for (int i = 0; i < bones.Length; i++)
				{
					if (bones.get_Item(i).IsValid(stream) && !bones.get_Item(i).IsResolved(stream))
					{
						lastRotation.set_Item(i, bones.get_Item(i).GetRotation(stream));
						Quaternion value = Quaternion.AngleAxis(compensationYaw, up);
						value *= lastRotation.get_Item(i);
						nowRotation.set_Item(i, value);
						if (bones.get_Item(i).IsValid(stream))
						{
							bones.get_Item(i).SetRotation(stream, Quaternion.Slerp(lastRotation.get_Item(i), nowRotation.get_Item(i), t));
						}
					}
				}
				if (!isUpperBodyLeanEnabled)
				{
					return;
				}
				for (int j = 0; j < excludeBones.Length; j++)
				{
					if (excludeBones.get_Item(j).IsValid(stream) && !excludeBones.get_Item(j).IsResolved(stream))
					{
						excludeLastRotation.set_Item(j, excludeBones.get_Item(j).GetRotation(stream));
						Quaternion value2 = Quaternion.AngleAxis(upperBodyYaw, up);
						value2 *= excludeLastRotation.get_Item(j);
						excludeNowRotation.set_Item(j, value2);
						if (excludeBones.get_Item(j).IsValid(stream))
						{
							excludeBones.get_Item(j).SetRotation(stream, Quaternion.Slerp(excludeLastRotation.get_Item(j), excludeNowRotation.get_Item(j), t));
						}
					}
				}
			}
		}

		public struct RotateInfo
		{
			public bool enabled;

			public float yawAnglePercent;

			public float t;

			public Vector3 forward;

			public NativeArray<TransformStreamHandle> bones;

			public NativeArray<float> RotateRollAngle;

			public NativeArray<Quaternion> lastRotation;

			public NativeArray<Quaternion> nowRotation;

			public void ProcessAnimation(AnimationStream stream)
			{
				if (!enabled)
				{
					return;
				}
				for (int i = 0; i < bones.Length; i++)
				{
					if (bones.get_Item(i).IsValid(stream) && !bones.get_Item(i).IsResolved(stream))
					{
						Quaternion value = Quaternion.AngleAxis(RotateRollAngle.get_Item(i) * yawAnglePercent, forward);
						lastRotation.set_Item(i, bones.get_Item(i).GetRotation(stream));
						value *= lastRotation.get_Item(i);
						nowRotation.set_Item(i, value);
						if (bones.get_Item(i).IsValid(stream))
						{
							bones.get_Item(i).SetRotation(stream, Quaternion.Slerp(lastRotation.get_Item(i), nowRotation.get_Item(i), t));
						}
					}
				}
			}
		}

		public struct FootOffsetInfo
		{
			public bool enabled;

			public Quaternion rotationAngles;

			public Vector3 scales;

			public NativeArray<TransformStreamHandle> bones;

			public void ProcessAnimation(AnimationStream stream)
			{
				if (!enabled)
				{
					return;
				}
				for (int i = 0; i < bones.Length; i++)
				{
					if (bones.get_Item(i).IsValid(stream) && !bones.get_Item(i).IsResolved(stream) && bones.get_Item(i).IsValid(stream))
					{
						bones.get_Item(i).SetLocalScale(stream, scales);
						bones.get_Item(i).SetLocalRotation(stream, rotationAngles * bones.get_Item(i).GetLocalRotation(stream));
					}
				}
			}
		}

		public AimInfo aimInfo;

		public RaiseGunInfo raiseGunInfo;

		public HitInfo hitInfo;

		public RecoilInfo recoilInfo;

		public MoveInfo moveInfo;

		public RotateInfo rotateInfo;

		public FootOffsetInfo footOffsetInfo;

		public void ProcessRootMotion(AnimationStream stream)
		{
		}

		public void ProcessAnimation(AnimationStream stream)
		{
			recoilInfo.ProcessAnimation(stream);
			aimInfo.ProcessAnimation(stream);
			raiseGunInfo.ProcessAnimation(stream);
			hitInfo.ProcessAnimation(stream);
			rotateInfo.ProcessAnimation(stream);
			moveInfo.ProcessAnimation(stream);
			footOffsetInfo.ProcessAnimation(stream);
		}
	}

	private NativeArray<float> AimPitchAngles_job;

	private NativeArray<float> HitAngles_job;

	private NativeArray<float> HitHeadAngles_job;

	private NativeArray<float> RecoilAnglesOnPitch_job;

	private NativeArray<float> RecoilAnglesOnYaw_job;

	private NativeArray<float> RecoilAnglesOnRoll_job;

	private NativeArray<float> RotateAngles_job;

	private float hitLerpTime;

	private float HitPhase1LerpTime;

	private float HitPhase2LerpTime;

	private bool isBack;

	private bool isHeadShot;

	private float hitScale = 1f;

	private Vector3 hitDir;

	private bool isFirst;

	private bool isHit;

	private NativeArray<TransformStreamHandle> AimTrans_job;

	private NativeArray<TransformStreamHandle> RecoilTrans_job;

	private NativeArray<TransformStreamHandle> HitTrans_job;

	private NativeArray<TransformStreamHandle> HitHeadTrans_job;

	private NativeArray<TransformStreamHandle> MoveTrans_job;

	private NativeArray<TransformStreamHandle> MoveExcludeTrans_job;

	private NativeArray<TransformStreamHandle> RotateTrans_job;

	private NativeArray<TransformStreamHandle> RaiseGunTrans_job;

	private NativeArray<TransformStreamHandle> FootOffsetTrans_job;

	private NativeArray<Quaternion> hitBoneLastQuaternion;

	private NativeArray<Quaternion> hitHeadLastQuaternion;

	private NativeArray<Quaternion> aimBoneLastQuaternion;

	private NativeArray<Quaternion> aimBoneNewQuaternion;

	private NativeArray<Quaternion> recoilLastQuaternion;

	private NativeArray<Quaternion> recoilNewQuaternion;

	private NativeArray<Quaternion> moveBoneLastQuaternion;

	private NativeArray<Quaternion> moveBoneNewQuaternion;

	private NativeArray<Quaternion> moveExcludeBoneLastQuaternion;

	private NativeArray<Quaternion> moveExcludeBoneNewQuaternion;

	private NativeArray<Quaternion> rotateBoneLastQuaternion;

	private NativeArray<Quaternion> rotateBoneNewQuaternion;

	private NativeArray<Quaternion> raiseGunBoneLastQuaternion;

	private NativeArray<Quaternion> raiseGunBoneNewQuaternion;

	private float aimBoneMaxPitchAngle = 80f;

	private float recoilLerpSpeed = 10f;

	private Transform root;

	private float aimBoneLerpT;

	private float raiseGunBoneLerpT;

	private float recoilBoneLerpT;

	private float moveBoneLerpT;

	private float rotateBoneLerpT;

	private Vector3 controllerRight;

	private Vector3 controllerForward;

	public BoneLeanAnimancerJob(AnimancerPlayable animancer)
	{
		_Job = new BoneLeanJob
		{
			aimInfo = new BoneLeanJob.AimInfo
			{
				enabled = false
			},
			raiseGunInfo = new BoneLeanJob.RaiseGunInfo
			{
				enabled = false
			},
			hitInfo = new BoneLeanJob.HitInfo
			{
				enabled = false
			},
			recoilInfo = new BoneLeanJob.RecoilInfo
			{
				enabled = false
			},
			moveInfo = new BoneLeanJob.MoveInfo
			{
				enabled = false
			},
			rotateInfo = new BoneLeanJob.RotateInfo
			{
				enabled = false
			},
			footOffsetInfo = new BoneLeanJob.FootOffsetInfo
			{
				enabled = false
			}
		};
		root = animancer.Component.gameObject.transform;
		CreatePlayable(animancer);
		animancer.Disposables.Add(this);
	}

	public void InitAimInfo(Animator animator, Transform[] _Bones, float[] PitchAngles, float _maxPitchAngle)
	{
		aimBoneMaxPitchAngle = _maxPitchAngle;
		AimPitchAngles_job = CollectionHelper.CreateNativeArray(PitchAngles, Allocator.Persistent);
		AimTrans_job = CollectionHelper.CreateNativeArray<TransformStreamHandle>(_Bones.Length, Allocator.Persistent);
		for (int i = 0; i < _Bones.Length; i++)
		{
			AimTrans_job.set_Item(i, animator.BindStreamTransform(_Bones[i]));
		}
		aimBoneNewQuaternion = CollectionHelper.CreateNativeArray<Quaternion>(AimTrans_job.Length, Allocator.Persistent);
		aimBoneLastQuaternion = CollectionHelper.CreateNativeArray<Quaternion>(AimTrans_job.Length, Allocator.Persistent);
		for (int j = 0; j < AimTrans_job.Length; j++)
		{
			aimBoneNewQuaternion.set_Item(j, _Bones[j].rotation);
			aimBoneLastQuaternion.set_Item(j, aimBoneNewQuaternion.get_Item(j));
		}
	}

	public void InitRaiseGunInfo(Animator animator, Transform[] _Bones)
	{
		RaiseGunTrans_job = CollectionHelper.CreateNativeArray<TransformStreamHandle>(_Bones.Length, Allocator.Persistent);
		for (int i = 0; i < _Bones.Length; i++)
		{
			RaiseGunTrans_job.set_Item(i, animator.BindStreamTransform(_Bones[i]));
		}
		raiseGunBoneNewQuaternion = CollectionHelper.CreateNativeArray<Quaternion>(RaiseGunTrans_job.Length, Allocator.Persistent);
		raiseGunBoneLastQuaternion = CollectionHelper.CreateNativeArray<Quaternion>(RaiseGunTrans_job.Length, Allocator.Persistent);
		for (int j = 0; j < RaiseGunTrans_job.Length; j++)
		{
			raiseGunBoneNewQuaternion.set_Item(j, _Bones[j].rotation);
			raiseGunBoneLastQuaternion.set_Item(j, raiseGunBoneNewQuaternion.get_Item(j));
		}
	}

	public void InitHitInfo(Animator animator, float[] hitAngles, float[] hitHeadAngles, Transform[] hitTrans, Transform[] hitHeadTrans, float hitPhase1LerpTime, float hitPhase2LerpTime, float heavyHitScale)
	{
		HitAngles_job = CollectionHelper.CreateNativeArray(hitAngles, Allocator.Persistent);
		HitHeadAngles_job = CollectionHelper.CreateNativeArray(hitHeadAngles, Allocator.Persistent);
		HitTrans_job = CollectionHelper.CreateNativeArray<TransformStreamHandle>(hitTrans.Length, Allocator.Persistent);
		HitHeadTrans_job = CollectionHelper.CreateNativeArray<TransformStreamHandle>(hitHeadTrans.Length, Allocator.Persistent);
		hitBoneLastQuaternion = CollectionHelper.CreateNativeArray<Quaternion>(hitTrans.Length, Allocator.Persistent);
		hitHeadLastQuaternion = CollectionHelper.CreateNativeArray<Quaternion>(hitHeadTrans.Length, Allocator.Persistent);
		for (int i = 0; i < hitTrans.Length; i++)
		{
			HitTrans_job.set_Item(i, animator.BindStreamTransform(hitTrans[i]));
		}
		for (int j = 0; j < hitHeadTrans.Length; j++)
		{
			HitHeadTrans_job.set_Item(j, animator.BindStreamTransform(hitHeadTrans[j]));
		}
		HitPhase1LerpTime = hitPhase1LerpTime;
		HitPhase2LerpTime = hitPhase2LerpTime;
	}

	public void InitRecoilInfo(Animator animator, Transform[] _Bones, float recoilLerpSpeed, BoneLeanController.RecoilLeanOnAxisInfo xRecoilLeanOnAxisInfo, BoneLeanController.RecoilLeanOnAxisInfo yRecoilLeanOnAxisInfo, BoneLeanController.RecoilLeanOnAxisInfo zRecoilLeanOnAxisInfo)
	{
		this.recoilLerpSpeed = recoilLerpSpeed;
		RecoilAnglesOnPitch_job = CollectionHelper.CreateNativeArray(xRecoilLeanOnAxisInfo.recoilLeanAnglePercents, Allocator.Persistent);
		RecoilAnglesOnYaw_job = CollectionHelper.CreateNativeArray(yRecoilLeanOnAxisInfo.recoilLeanAnglePercents, Allocator.Persistent);
		RecoilAnglesOnRoll_job = CollectionHelper.CreateNativeArray(zRecoilLeanOnAxisInfo.recoilLeanAnglePercents, Allocator.Persistent);
		RecoilTrans_job = CollectionHelper.CreateNativeArray<TransformStreamHandle>(_Bones.Length, Allocator.Persistent);
		recoilLastQuaternion = CollectionHelper.CreateNativeArray<Quaternion>(_Bones.Length, Allocator.Persistent);
		recoilNewQuaternion = CollectionHelper.CreateNativeArray<Quaternion>(_Bones.Length, Allocator.Persistent);
		for (int i = 0; i < _Bones.Length; i++)
		{
			RecoilTrans_job.set_Item(i, animator.BindStreamTransform(_Bones[i]));
		}
		for (int j = 0; j < _Bones.Length; j++)
		{
			recoilNewQuaternion.set_Item(j, _Bones[j].rotation);
			recoilLastQuaternion.set_Item(j, recoilNewQuaternion.get_Item(j));
		}
	}

	public void InitMoveInfo(Animator animator, Transform[] _Bones, Transform[] _ExcludeBones)
	{
		MoveTrans_job = CollectionHelper.CreateNativeArray<TransformStreamHandle>(_Bones.Length, Allocator.Persistent);
		MoveExcludeTrans_job = CollectionHelper.CreateNativeArray<TransformStreamHandle>(_ExcludeBones.Length, Allocator.Persistent);
		moveBoneLastQuaternion = CollectionHelper.CreateNativeArray<Quaternion>(_Bones.Length, Allocator.Persistent);
		moveBoneNewQuaternion = CollectionHelper.CreateNativeArray<Quaternion>(_Bones.Length, Allocator.Persistent);
		moveExcludeBoneLastQuaternion = CollectionHelper.CreateNativeArray<Quaternion>(_ExcludeBones.Length, Allocator.Persistent);
		moveExcludeBoneNewQuaternion = CollectionHelper.CreateNativeArray<Quaternion>(_ExcludeBones.Length, Allocator.Persistent);
		for (int i = 0; i < _Bones.Length; i++)
		{
			MoveTrans_job.set_Item(i, animator.BindStreamTransform(_Bones[i]));
		}
		for (int j = 0; j < _Bones.Length; j++)
		{
			moveBoneNewQuaternion.set_Item(j, _Bones[j].rotation);
			moveBoneLastQuaternion.set_Item(j, moveBoneNewQuaternion.get_Item(j));
		}
		for (int k = 0; k < _ExcludeBones.Length; k++)
		{
			MoveExcludeTrans_job.set_Item(k, animator.BindStreamTransform(_ExcludeBones[k]));
		}
		for (int l = 0; l < _ExcludeBones.Length; l++)
		{
			moveExcludeBoneNewQuaternion.set_Item(l, _ExcludeBones[l].rotation);
			moveExcludeBoneLastQuaternion.set_Item(l, moveExcludeBoneNewQuaternion.get_Item(l));
		}
	}

	public void InitRotateInfo(Animator animator, Transform[] _Bones, float[] rollAngles)
	{
		RotateAngles_job = CollectionHelper.CreateNativeArray(rollAngles, Allocator.Persistent);
		RotateTrans_job = CollectionHelper.CreateNativeArray<TransformStreamHandle>(_Bones.Length, Allocator.Persistent);
		for (int i = 0; i < _Bones.Length; i++)
		{
			RotateTrans_job.set_Item(i, animator.BindStreamTransform(_Bones[i]));
		}
		rotateBoneNewQuaternion = CollectionHelper.CreateNativeArray<Quaternion>(RotateTrans_job.Length, Allocator.Persistent);
		rotateBoneLastQuaternion = CollectionHelper.CreateNativeArray<Quaternion>(RotateTrans_job.Length, Allocator.Persistent);
		for (int j = 0; j < RotateTrans_job.Length; j++)
		{
			rotateBoneNewQuaternion.set_Item(j, _Bones[j].rotation);
			rotateBoneLastQuaternion.set_Item(j, rotateBoneNewQuaternion.get_Item(j));
		}
	}

	public void InitFootOffsetInfo(Animator animator, Transform[] _Bones)
	{
		FootOffsetTrans_job = CollectionHelper.CreateNativeArray<TransformStreamHandle>(_Bones.Length, Allocator.Persistent);
		for (int i = 0; i < _Bones.Length; i++)
		{
			FootOffsetTrans_job.set_Item(i, animator.BindStreamTransform(_Bones[i]));
		}
	}

	public void SetJobData()
	{
		if (_Playable.IsValid())
		{
			_Playable.SetJobData(_Job);
		}
	}

	public void UpdateAimJobData(bool leanEnabled, Quaternion aimRot, float deltaTime, float yawRotateSpeed, ref float currentAppliedYaw, out float yaw, out float pitchAnglePercent)
	{
		yaw = 0f;
		pitchAnglePercent = 0f;
		BoneLeanJob.AimInfo aimInfo = new BoneLeanJob.AimInfo
		{
			enabled = leanEnabled
		};
		if (leanEnabled)
		{
			aimBoneLerpT += deltaTime * 10f;
			aimBoneLerpT = Mathf.Min(aimBoneLerpT, 1f);
			controllerForward = aimRot * Vector3.forward;
			controllerRight = aimRot * Vector3.right;
			Vector3 to = Vector3.ProjectOnPlane(controllerForward, Vector3.up);
			yaw = Vector3.SignedAngle(root.forward, to, root.up);
			float target = Mathf.DeltaAngle(currentAppliedYaw, yaw);
			float num = Mathf.MoveTowards(0f, target, yawRotateSpeed * deltaTime);
			currentAppliedYaw += num;
			to = Quaternion.AngleAxis(0f - yaw, Vector3.up) * controllerForward;
			float num2 = Vector3.SignedAngle(root.forward, to, root.right);
			pitchAnglePercent = math.clamp(num2 / aimBoneMaxPitchAngle, -1f, 1f);
			aimInfo.pitchAnglePercent = pitchAnglePercent;
			aimInfo.yawStep = num;
			aimInfo.yaw = yaw;
			aimInfo.up = root.up;
			aimInfo.t = aimBoneLerpT;
			aimInfo.right = controllerRight;
			aimInfo.RotatePitchAngle = AimPitchAngles_job;
			aimInfo.bones = AimTrans_job;
			aimInfo.lastRotation = aimBoneLastQuaternion;
			aimInfo.nowRotation = aimBoneNewQuaternion;
		}
		_Job.aimInfo = aimInfo;
	}

	public void UpdateRaiseGunJobData(bool leanEnabled, float compensationYaw, float compensationPitch, float deltaTime)
	{
		BoneLeanJob.RaiseGunInfo raiseGunInfo = new BoneLeanJob.RaiseGunInfo
		{
			enabled = leanEnabled
		};
		if (leanEnabled)
		{
			raiseGunBoneLerpT += deltaTime * 10f;
			raiseGunBoneLerpT = Mathf.Min(raiseGunBoneLerpT, 1f);
			raiseGunInfo.compensationYaw = compensationYaw;
			raiseGunInfo.compensationPitch = compensationPitch;
			raiseGunInfo.up = root.up;
			raiseGunInfo.right = root.right;
			raiseGunInfo.t = raiseGunBoneLerpT;
			raiseGunInfo.bones = RaiseGunTrans_job;
			raiseGunInfo.lastRotation = raiseGunBoneLastQuaternion;
			raiseGunInfo.nowRotation = raiseGunBoneNewQuaternion;
		}
		_Job.raiseGunInfo = raiseGunInfo;
	}

	public void UpdateHitJobData(float deltaTime, bool forceDisableHit = false)
	{
		if (forceDisableHit)
		{
			isHit = false;
		}
		BoneLeanJob.HitInfo hitInfo = new BoneLeanJob.HitInfo
		{
			enabled = isHit
		};
		if (isHit)
		{
			hitInfo.isFirst = isFirst;
			hitInfo.isBack = isBack;
			hitInfo.HitDir = hitDir;
			hitInfo.IsHeadShot = isHeadShot;
			hitInfo.hitScale = hitScale;
			hitInfo.hitLerpTime = hitLerpTime;
			hitInfo.HitLerpTime1 = HitPhase1LerpTime;
			hitInfo.HitLerpTime2 = HitPhase2LerpTime;
			hitInfo.HitTrans = HitTrans_job;
			hitInfo.HitAngles = HitAngles_job;
			hitInfo.HitHeadTrans = HitHeadTrans_job;
			hitInfo.HitHeadAngles = HitHeadAngles_job;
			hitInfo.lastQuaternion = hitBoneLastQuaternion;
			hitInfo.lastHeadQuaternion = hitHeadLastQuaternion;
			if (isFirst)
			{
				isFirst = false;
			}
			else if (!isBack)
			{
				if (hitLerpTime < HitPhase1LerpTime)
				{
					hitLerpTime += deltaTime;
					if (hitLerpTime >= HitPhase1LerpTime)
					{
						hitLerpTime = 0f;
						isBack = true;
					}
				}
			}
			else if (hitLerpTime < HitPhase2LerpTime)
			{
				hitLerpTime += deltaTime;
				if (hitLerpTime >= HitPhase2LerpTime)
				{
					isBack = false;
					isHit = false;
				}
			}
		}
		_Job.hitInfo = hitInfo;
	}

	public void UpdateRecoilJobData(bool leanEnabled, Vector3 recoilAngle, float deltaTime)
	{
		BoneLeanJob.RecoilInfo recoilInfo = new BoneLeanJob.RecoilInfo
		{
			enabled = leanEnabled
		};
		if (leanEnabled)
		{
			recoilBoneLerpT += deltaTime * recoilLerpSpeed;
			recoilBoneLerpT = Mathf.Min(recoilBoneLerpT, 1f);
			recoilInfo.bones = RecoilTrans_job;
			recoilInfo.RecoilOnPitch.RotateAngle = recoilAngle.x;
			recoilInfo.RecoilOnPitch.AnglePercent = RecoilAnglesOnPitch_job;
			recoilInfo.RecoilOnYaw.RotateAngle = recoilAngle.y;
			recoilInfo.RecoilOnYaw.AnglePercent = RecoilAnglesOnYaw_job;
			recoilInfo.RecoilOnRoll.RotateAngle = recoilAngle.z;
			recoilInfo.RecoilOnRoll.AnglePercent = RecoilAnglesOnRoll_job;
			recoilInfo.lastRotation = recoilLastQuaternion;
			recoilInfo.nowRotation = recoilNewQuaternion;
			recoilInfo.t = recoilBoneLerpT;
			recoilInfo.up = root.up;
			recoilInfo.right = controllerRight;
			recoilInfo.forward = controllerForward;
		}
		_Job.recoilInfo = recoilInfo;
	}

	public void UpdateMoveJobData(bool leanEnabled, bool isUpperBodyLeanEnabled, float compensationYaw, float upperBodyYaw, float deltaTime)
	{
		BoneLeanJob.MoveInfo moveInfo = new BoneLeanJob.MoveInfo
		{
			enabled = leanEnabled
		};
		if (leanEnabled)
		{
			moveBoneLerpT += deltaTime * 10f;
			moveBoneLerpT = Mathf.Min(moveBoneLerpT, 1f);
			moveInfo.compensationYaw = compensationYaw;
			moveInfo.upperBodyYaw = upperBodyYaw;
			moveInfo.up = root.up;
			moveInfo.t = moveBoneLerpT;
			moveInfo.bones = MoveTrans_job;
			moveInfo.lastRotation = moveBoneLastQuaternion;
			moveInfo.nowRotation = moveBoneNewQuaternion;
			moveInfo.isUpperBodyLeanEnabled = isUpperBodyLeanEnabled;
			moveInfo.excludeBones = MoveExcludeTrans_job;
			moveInfo.excludeLastRotation = moveExcludeBoneLastQuaternion;
			moveInfo.excludeNowRotation = moveExcludeBoneNewQuaternion;
		}
		_Job.moveInfo = moveInfo;
	}

	public void UpdateRotateJobData(bool leanEnabled, float yawAnglePercent, float deltaTime)
	{
		BoneLeanJob.RotateInfo rotateInfo = new BoneLeanJob.RotateInfo
		{
			enabled = leanEnabled
		};
		if (leanEnabled)
		{
			rotateBoneLerpT += deltaTime * 10f;
			rotateBoneLerpT = Mathf.Min(rotateBoneLerpT, 1f);
			rotateInfo.yawAnglePercent = yawAnglePercent;
			rotateInfo.t = rotateBoneLerpT;
			rotateInfo.forward = root.forward;
			rotateInfo.bones = RotateTrans_job;
			rotateInfo.RotateRollAngle = RotateAngles_job;
			rotateInfo.lastRotation = rotateBoneLastQuaternion;
			rotateInfo.nowRotation = rotateBoneNewQuaternion;
		}
		_Job.rotateInfo = rotateInfo;
	}

	public void UpdateFootOffsetJobData(bool leanEnabled, Quaternion rotations, Vector3 scales)
	{
		BoneLeanJob.FootOffsetInfo footOffsetInfo = new BoneLeanJob.FootOffsetInfo
		{
			enabled = leanEnabled
		};
		if (leanEnabled)
		{
			footOffsetInfo.bones = FootOffsetTrans_job;
			footOffsetInfo.scales = scales;
			footOffsetInfo.rotationAngles = rotations;
		}
		_Job.footOffsetInfo = footOffsetInfo;
	}

	public void OnGetHit(Vector3 _hitDir, bool _isHeadShot, float _hitScale)
	{
		isHeadShot = _isHeadShot;
		hitScale = _hitScale;
		hitDir = _hitDir;
		isHit = true;
		isFirst = true;
		isBack = false;
		hitLerpTime = 0f;
	}

	void IDisposable.Dispose()
	{
		Dispose();
	}

	private void Dispose()
	{
		if (MoveTrans_job.IsCreated)
		{
			MoveTrans_job.Dispose();
		}
		if (MoveExcludeTrans_job.IsCreated)
		{
			MoveExcludeTrans_job.Dispose();
		}
		if (moveBoneLastQuaternion.IsCreated)
		{
			moveBoneLastQuaternion.Dispose();
		}
		if (moveBoneNewQuaternion.IsCreated)
		{
			moveBoneNewQuaternion.Dispose();
		}
		if (moveExcludeBoneLastQuaternion.IsCreated)
		{
			moveExcludeBoneLastQuaternion.Dispose();
		}
		if (moveExcludeBoneNewQuaternion.IsCreated)
		{
			moveExcludeBoneNewQuaternion.Dispose();
		}
		if (AimPitchAngles_job.IsCreated)
		{
			AimPitchAngles_job.Dispose();
		}
		if (AimTrans_job.IsCreated)
		{
			AimTrans_job.Dispose();
		}
		if (aimBoneLastQuaternion.IsCreated)
		{
			aimBoneLastQuaternion.Dispose();
		}
		if (aimBoneNewQuaternion.IsCreated)
		{
			aimBoneNewQuaternion.Dispose();
		}
		if (RaiseGunTrans_job.IsCreated)
		{
			RaiseGunTrans_job.Dispose();
		}
		if (raiseGunBoneLastQuaternion.IsCreated)
		{
			raiseGunBoneLastQuaternion.Dispose();
		}
		if (raiseGunBoneNewQuaternion.IsCreated)
		{
			raiseGunBoneNewQuaternion.Dispose();
		}
		if (HitAngles_job.IsCreated)
		{
			HitAngles_job.Dispose();
		}
		if (HitHeadAngles_job.IsCreated)
		{
			HitHeadAngles_job.Dispose();
		}
		if (HitTrans_job.IsCreated)
		{
			HitTrans_job.Dispose();
		}
		if (HitHeadTrans_job.IsCreated)
		{
			HitHeadTrans_job.Dispose();
		}
		if (hitBoneLastQuaternion.IsCreated)
		{
			hitBoneLastQuaternion.Dispose();
		}
		if (hitHeadLastQuaternion.IsCreated)
		{
			hitHeadLastQuaternion.Dispose();
		}
		if (RecoilAnglesOnPitch_job.IsCreated)
		{
			RecoilAnglesOnPitch_job.Dispose();
		}
		if (RecoilAnglesOnYaw_job.IsCreated)
		{
			RecoilAnglesOnYaw_job.Dispose();
		}
		if (RecoilAnglesOnRoll_job.IsCreated)
		{
			RecoilAnglesOnRoll_job.Dispose();
		}
		if (RecoilTrans_job.IsCreated)
		{
			RecoilTrans_job.Dispose();
		}
		if (recoilLastQuaternion.IsCreated)
		{
			recoilLastQuaternion.Dispose();
		}
		if (recoilNewQuaternion.IsCreated)
		{
			recoilNewQuaternion.Dispose();
		}
		if (RotateAngles_job.IsCreated)
		{
			RotateAngles_job.Dispose();
		}
		if (RotateTrans_job.IsCreated)
		{
			RotateTrans_job.Dispose();
		}
		if (rotateBoneLastQuaternion.IsCreated)
		{
			rotateBoneLastQuaternion.Dispose();
		}
		if (rotateBoneNewQuaternion.IsCreated)
		{
			rotateBoneNewQuaternion.Dispose();
		}
		if (FootOffsetTrans_job.IsCreated)
		{
			FootOffsetTrans_job.Dispose();
		}
	}

	public override void Destroy()
	{
		Dispose();
		base.Destroy();
	}
}
