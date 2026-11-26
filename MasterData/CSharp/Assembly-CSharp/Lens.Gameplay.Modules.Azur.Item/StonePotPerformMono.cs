using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Item;

public class StonePotPerformMono : MonoBehaviour
{
	public StonePotLeaf[] leafs;

	public AnimationCurve DownCurve;

	public AnimationCurve RecoverCurve;

	public bool bake;

	public SkinnedMeshRenderer render;

	public MeshCollider collider;
}
