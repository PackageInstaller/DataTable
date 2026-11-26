using System;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.JadeRestoration;

[Serializable]
public struct JadePieceMatchInfo
{
	public int spawnerId;

	public int priority;

	public Vector3 bestPos;

	public float posToleration;

	public int bestAngle;

	public int angleToleration;
}
