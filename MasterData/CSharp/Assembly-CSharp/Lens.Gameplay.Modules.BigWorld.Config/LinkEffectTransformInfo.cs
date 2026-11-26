using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class LinkEffectTransformInfo
{
	[Serializable]
	public struct EndPosInfo
	{
		public Vector3 noTargetOffset;

		public bool noTargetAdground;

		public bool evadeAdGround;

		public Vector3 reboundOffset;
	}

	public bool isBindBones;

	public string bindPoint;

	public Vector3 boneOffsetPosition;

	public Quaternion boneOffsetRotation;

	public Vector3 offset;

	public Vector3 euler;

	public bool freezeRotX;

	public bool freezeRotY;

	public bool freezeRotZ;

	public int effectBindType;

	public EEffectRotateType rotateType;

	public EndPosInfo endPosInfo;
}
