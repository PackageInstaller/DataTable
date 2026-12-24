namespace MagicLightProbes
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(MeshFilter))]
	[RequireComponent(typeof(MeshRenderer))]
	public class MLPCombinedMesh : MonoBehaviour
	{
		public bool includeInactive;

		public Material combinedMeshMaterial;
	}
}
