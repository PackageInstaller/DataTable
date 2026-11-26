using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Lengs.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class PreCheckBehaviorV2Data : SkillBehaviorData
{
	[Serializable]
	[AzurConfigTargetTypeName("ConfigKeyFrameData_PreCheckBehaviorV2Data")]
	public class KeyFrameData
	{
		public int frame;

		public MyVector3 position;

		public MyVector3 size;

		public float angle;

		public MyVector3 vecParam;
	}

	public enum EInjectDirectlyTargetType
	{
		SkillLockTarget,
		NearestValidTarget,
		SkillCaster,
		Owner
	}

	public enum ELockType
	{
		Box,
		Sphere,
		Sector,
		Capsule,
		Ring
	}

	public string bindTransformName = "";

	public MyVector3 size = MyVector3.zero;

	public MyVector3 euler = MyVector3.zero;

	public MyVector3 offset = MyVector3.zero;

	public EElementInjectType injectType;

	public ELockType lockType;

	public EInjectDirectlyTargetType injectDirectlyTargetType;

	public List<KeyFrameData> keyFrameDatas = new List<KeyFrameData>();

	public float ringAngle;

	public bool unFollow;

	public override Type runtimeType => typeof(PreCheckBehaviorV2);

	public override bool runOnRemote => true;
}
