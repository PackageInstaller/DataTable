namespace UnityEngine.UI;

public class GF2EmptyRaycast : MaskableGraphic
{
	public override void SetMaterialDirty()
	{
		useLegacyMeshGeneration = false;
	}

	public override void SetVerticesDirty()
	{
	}

	protected override void OnPopulateMesh(VertexHelper IMKMEEMFBJP)
	{
		IMKMEEMFBJP.Clear();
	}
}
