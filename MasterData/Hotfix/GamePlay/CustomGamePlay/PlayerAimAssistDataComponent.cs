using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class PlayerAimAssistDataComponent : BaseComponent
{
	public class AimFirstTimeCD : IResetable
	{
		public uint targetID;

		public float FirstAimCD;

		public void Reset()
		{
			targetID = 0u;
			FirstAimCD = 0f;
		}
	}

	public bool bIsActiveAimAssist;

	public Quaternion CurrentFrameExtraRotation;

	public float CurrentFrameAimAssistStrength;

	public bool bIsHitAimAssistBox;

	public List<FAimAssistTargetContext> TargetEntityList = new List<FAimAssistTargetContext>();

	public bool bIsHitSceneCapsuleCollider;

	public Collider CurrentAimAssistBox;

	public Entity CurrentTargetEntity;

	public bool bLastFoundPotentialLockTarget;

	public float LastCheckPotentialLockTargetMonoTime;

	public bool bFoundValidLockTarget;

	public bool bFoundPotentialLockTarget;

	public float CheckPotentialTargetMonoTime;

	public bool bCanActive;

	public bool bIsInterrupted;

	public Collider LastAimAssistBox;

	public float LockResidueTime;

	public float AfterEscapeDontLockResidueTime;

	public float CurrentAngleSpeed;

	public float2 CurrentAngleForward;

	public uint LeaveCapsuleFrame;

	public float IgnorebackAimTargetTime;

	public List<AimFirstTimeCD> FirstAimCDs = new List<AimFirstTimeCD>();

	public AimStateInfo StateInfo;

	public override void OnReset()
	{
		bIsActiveAimAssist = false;
		CurrentFrameExtraRotation = Quaternion.identity;
		CurrentFrameAimAssistStrength = 1f;
		bIsHitAimAssistBox = false;
		CurrentAimAssistBox = null;
		bLastFoundPotentialLockTarget = false;
		LastCheckPotentialLockTargetMonoTime = 0f;
		bFoundValidLockTarget = false;
		bFoundPotentialLockTarget = false;
		CheckPotentialTargetMonoTime = 0f;
		bCanActive = false;
		bIsInterrupted = false;
		LastAimAssistBox = null;
		LockResidueTime = 0f;
		AfterEscapeDontLockResidueTime = 0f;
		CurrentAngleSpeed = 0f;
		CurrentAngleForward = float2.zero;
		LeaveCapsuleFrame = 0u;
		StateInfo.Reset();
		FirstAimCDs.Clear();
	}
}
