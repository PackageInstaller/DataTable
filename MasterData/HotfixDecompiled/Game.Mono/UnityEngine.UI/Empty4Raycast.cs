namespace UnityEngine.UI
{
	[RequireComponent(typeof(CanvasRenderer))]
	public class Empty4Raycast : MaskableGraphic
	{
		protected Empty4Raycast()
		{
			((Graphic)(this)).useLegacyMeshGeneration = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
		}

		protected override void OnPopulateMesh(VertexHelper toFill)
		{
			((VertexHelper)(toFill)).Clear();
		}
	}
}
