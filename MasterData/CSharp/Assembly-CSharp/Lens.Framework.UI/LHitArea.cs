using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LHitArea", 33)]
[RequireComponent(typeof(CanvasRenderer))]
public class LHitArea : MaskableGraphic
{
	protected LHitArea()
	{
		useLegacyMeshGeneration = false;
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		toFill.Clear();
	}
}
