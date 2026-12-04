using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Framework;

[RequireComponent(typeof(CanvasRenderer))]
public class UINoDrawRaycast : Graphic
{
	protected UINoDrawRaycast()
	{
		useLegacyMeshGeneration = false;
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		toFill.Clear();
	}
}
