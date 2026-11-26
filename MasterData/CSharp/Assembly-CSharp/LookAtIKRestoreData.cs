using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LookAtIKRestoreData
{
	public string configDataName = "";

	public float weight;

	[SerializeField]
	public List<string> bonePathList = new List<string>();
}
