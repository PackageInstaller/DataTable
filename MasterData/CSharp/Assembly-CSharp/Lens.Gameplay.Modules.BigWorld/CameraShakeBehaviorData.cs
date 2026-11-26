using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class CameraShakeBehaviorData : SkillBehaviorData
{
	[Serializable]
	public struct CameraCustomShakeFrameData
	{
		public int frame;

		public float currentDuration;

		public float screenXOffset;

		public float screenYOffset;

		public float cameraDistance;

		public float fov;

		public MyVector3 currentRotation;
	}

	public bool flag;

	public int fadeOut;

	public int duration;

	public MyFloat amplitude;

	public MyFloat frequency;

	public CameraShakeType shakeType;

	public MyVector3 offset;

	public MyVector3 posFreParam;

	public MyVector3 posAmpParam;

	public MyVector3 rotFreParam;

	public MyVector3 rotAmpParam;

	public List<CameraCustomShakeFrameData> frameDatas = new List<CameraCustomShakeFrameData>();

	public override Type runtimeType => typeof(CameraShakeBehavior);

	public override bool runOnRemote => false;
}
