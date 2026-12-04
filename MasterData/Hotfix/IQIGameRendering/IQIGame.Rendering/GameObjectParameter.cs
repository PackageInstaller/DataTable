using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Rendering;

[Serializable]
public sealed class GameObjectParameter : VolumeParameter<GameObject>
{
	public GameObjectParameter(GameObject value, bool overrideState = false)
		: base(value, overrideState)
	{
	}
}
