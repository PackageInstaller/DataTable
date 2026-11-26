using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

[Serializable]
public struct HUDAnchorInfo
{
	public string boneName;

	public Vector2 offset;

	public static HUDAnchorInfo kInvalid;
}
