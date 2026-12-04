using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[DisallowMultipleComponent]
[AddComponentMenu("UI/RaycastFilter")]
[RequireComponent(typeof(CanvasRenderer))]
public class RaycastFilter : MaskableGraphic
{
	protected RaycastFilter()
	{
		useLegacyMeshGeneration = false;
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		toFill.Clear();
	}
}
