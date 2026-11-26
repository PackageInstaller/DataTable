using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[Serializable]
public class Rail
{
	public int ID;

	public int mainRailId = -1;

	public Vector3 relatedPosition;

	public Quaternion relatedRotation;

	public Vector3 relatedScale;

	public float speed;

	public float radius;

	public List<ControlPoint> controlPoints;

	public string description;

	public bool isClosed;

	public string effectPath;

	public string mark;
}
