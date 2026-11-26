using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class CameraBehaviorData : SkillBehaviorData
{
	[Serializable]
	public class CameraBehaviorChangeData
	{
		public int intParam1;

		public int intParam2;

		public int intParam3;

		public int intParam4;

		public int intParam5;

		public float floatParam1;

		public float floatParam2;

		public float floatParam3;

		public float floatParam4;

		public float floatParam5;

		public float floatParam6;

		public float floatParam7;

		public float floatParam8;

		public float floatParam9;

		public float floatParam10;

		public float floatParam11;

		public bool boolParam1;

		public bool boolParam2;

		public bool boolParam3;

		public bool boolParam4;

		public bool boolParam5;

		public bool boolParam6;

		public bool boolParam7;

		public bool boolParam8;

		public bool boolParam9;

		public bool boolParam10;

		public bool boolParam11;

		public bool boolParam12;

		public bool boolParam13;

		public bool boolParam14;

		public bool boolParam15;

		public MyVector3 vecParam1;

		public MyVector3 vecParam2;

		public MyVector3 vecParam3;

		public MyVector3 vecParam4;

		public MyCurve animationCurve = new MyCurve();

		public MyCurve animationCurve2 = new MyCurve();

		public ERotateType rotateXType;

		public ERotateType rotateYType;

		public int frame;
	}

	public ECameraBehaviorType cameraBehaviorType;

	public bool interruptSkillTimeline;

	public SkillTimelineData.ESkillTimelineTag interruptSkillTimelineTags;

	public List<int> interruptSkillTimelineFrames = new List<int> { 0 };

	public List<CameraBehaviorChangeData> cameraBehaviorChangeDatas = new List<CameraBehaviorChangeData>();

	public bool ignoreLookAt;

	public override Type runtimeType => typeof(CameraBehavior);

	public override bool runOnRemote => cameraBehaviorType == ECameraBehaviorType.BossParameters;
}
