using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class PreCheckBehaviorData : SkillBehaviorData
{
	public List<string> customStrings = new List<string>();

	public List<int> customInts = new List<int>();

	public List<MyFloat> customFloats = new List<MyFloat>();

	public List<MyVector3> customVector3s = new List<MyVector3>();

	public List<Vector3Int> customVector3Ints = new List<Vector3Int>();

	public List<MyCurve> customCurves = new List<MyCurve>();

	public int mPreChekType;

	public Vector3 position;

	public Color color;

	public Vector3 size;

	public float radius;

	public int lockType;

	public int injectionMoveType;

	public bool isOpposite;

	public float speed;

	public int interval;

	public int collisionType;

	public float collideHeight;

	public override Type runtimeType => typeof(PreCheckBehavior);

	public override bool runOnRemote => true;
}
