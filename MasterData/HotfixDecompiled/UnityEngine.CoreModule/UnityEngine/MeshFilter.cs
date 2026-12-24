namespace UnityEngine
{
	[NativeHeader("Runtime/Graphics/Mesh/MeshFilter.h")]
	[RequireComponent(typeof(Transform))]
	public sealed class MeshFilter : Component
	{
		public extern Mesh sharedMesh
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern Mesh mesh
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("GetInstantiatedMeshFromScript")]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("SetInstantiatedMesh")]
			set;
		}

		[RequiredByNativeCode]
		private void DontStripMeshFilter()
		{
		}
	}
}
