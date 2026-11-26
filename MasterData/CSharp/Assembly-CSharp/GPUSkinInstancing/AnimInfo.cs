using System;
using UnityEngine;

namespace GPUSkinInstancing;

[Serializable]
public struct AnimInfo
{
	public string animName;

	public Vector2Int frameRange;

	public bool isLoop;
}
