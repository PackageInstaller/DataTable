using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

[Game]
[Singleton]
[DontSerialize]
public class AutoAimLockTransformComponent : BaseComponent
{
	public uint CurrentLockTargetID;

	public List<Transform> SortTransforms = new List<Transform>();

	public List<EAutoAimPoint> SortPoints = new List<EAutoAimPoint>();

	public Transform CurrentLockSocketA;

	public Transform CurrentLockSocketB;

	public LockType LockType;

	public bool OffsetTanSet;

	public float OffsetTan;

	public EAutoAimPoint PointAType;

	public EAutoAimPoint PointBType;

	public override void OnReset()
	{
		LockType = LockType.None;
		CurrentLockSocketA = null;
		CurrentLockSocketB = null;
		OffsetTan = 0f;
		OffsetTanSet = false;
		PointAType = EAutoAimPoint.DefaultCenter;
		PointBType = EAutoAimPoint.DefaultCenter;
		SortTransforms.Clear();
		SortPoints.Clear();
	}
}
