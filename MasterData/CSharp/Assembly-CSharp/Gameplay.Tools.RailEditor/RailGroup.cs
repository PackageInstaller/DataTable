using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[Serializable]
public class RailGroup
{
	public int ID;

	public Vector3 position;

	public Quaternion rotation;

	public Vector3 scale;

	public bool isRelatedTRS;

	public List<Rail> rails;

	public string description;

	public string effectPath;
}
