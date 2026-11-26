using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

[Serializable]
public struct LODUnit
{
	public Mesh mesh;

	public Material[] materials;

	public float rate;
}
