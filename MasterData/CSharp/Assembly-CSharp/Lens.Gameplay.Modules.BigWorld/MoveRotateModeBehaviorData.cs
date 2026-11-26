using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class MoveRotateModeBehaviorData : SkillBehaviorData
{
	public enum ECombineType
	{
		None,
		[InspectorName("覆盖")]
		Cover,
		[InspectorName("叠加")]
		Overlying,
		[InspectorName("反选")]
		Inverse,
		[InspectorName("重置")]
		Reset
	}

	[Serializable]
	public class MoveRotateModeBehaviorFrameData
	{
		public int frame;

		public ECombineType combineType;

		public EFsmCharacterVelocityType velocityType;

		public EFsmRotationModeType rotationType;

		public bool kiboBattleOver;

		public EFsmCharacterVelocityType kiboBattleVelocityType;

		public EFsmRotationModeType kiboBattleRotationType;
	}

	public List<MoveRotateModeBehaviorFrameData> moveRotateModeFrameDatas = new List<MoveRotateModeBehaviorFrameData>();

	public override Type runtimeType => typeof(MoveRotateModeBehavior);

	public override bool runOnRemote => false;
}
