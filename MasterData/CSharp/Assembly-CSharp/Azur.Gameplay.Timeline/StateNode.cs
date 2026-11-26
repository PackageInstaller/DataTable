using System;
using UnityEngine;

namespace Azur.Gameplay.Timeline;

[Serializable]
public class StateNode
{
	public string stateName;

	public string loopClipName;

	public string autoNextStateGuid;

	public Vector2 position = Vector2.zero;

	public string guid = Guid.NewGuid().ToString();
}
