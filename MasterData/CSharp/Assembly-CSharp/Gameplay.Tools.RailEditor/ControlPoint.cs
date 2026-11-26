using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[Serializable]
public class ControlPoint
{
	public int ID;

	public int mainControlPointId = -1;

	public Vector3 relatedPosition;

	public Quaternion relatedRotation;

	public Vector3 tangentIn;

	public Vector3 tangentOut;

	public Vector3 relatedScale;

	public float speed;

	public float radius;

	public List<RailBindData> bindData;
}
