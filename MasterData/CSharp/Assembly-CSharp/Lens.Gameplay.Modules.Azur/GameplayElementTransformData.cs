using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class GameplayElementTransformData
{
	public string desc;

	public Vector3 pos;

	public Quaternion rot;

	public Vector3 scale;

	public GameplayElementTransformData(string d, Transform trans)
	{
		desc = d;
		pos = trans.position;
		rot = trans.rotation;
		scale = trans.localScale;
	}

	public GameplayElementTransformData()
	{
	}
}
