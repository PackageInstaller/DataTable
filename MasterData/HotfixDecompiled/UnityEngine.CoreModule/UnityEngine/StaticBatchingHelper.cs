namespace UnityEngine
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[NativeHeader("Runtime/Graphics/Mesh/StaticBatching.h")]
	internal struct StaticBatchingHelper
	{
		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("StaticBatching::CombineMeshesForStaticBatching")]
		internal static extern void CombineMeshes(GameObject[] gos, GameObject staticBatchRoot);
	}
}
