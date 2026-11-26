using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public struct Drawing
{
	public Mesh mesh;

	public Material[] materials;

	public ComputeBuffer buffer;

	public int count;

	public ShadowCastingMode shadowCastingMode;
}
