using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class SelfColliderKeyFrameBehaviorData : SkillBehaviorData
{
	[AzurConfigTargetTypeName("ConfigKeyFrameData_SelfColliderKeyFrameBehaviorData")]
	public struct KeyFrameData
	{
		public int frame;

		public Vector3 position;

		public Vector3 size;

		public float angle;

		public Vector3 vecParam;
	}

	public List<string> customStrings = new List<string>();

	public List<int> customInts = new List<int>();

	public List<MyFloat> customFloats = new List<MyFloat>();

	public List<MyVector3> customVector3s = new List<MyVector3>();

	public List<Vector3Int> customVector3Ints = new List<Vector3Int>();

	public List<MyCurve> customCurves = new List<MyCurve>();

	[AzurConfigIgnore]
	public new List<int> elementList = new List<int>();

	public int selectColliderIndex;

	public bool needRevert;

	public List<KeyFrameData> keyFrameData = new List<KeyFrameData>();

	public override Type runtimeType => typeof(SelfColliderKeyFrameBehavior);

	public override bool runOnRemote => true;
}
