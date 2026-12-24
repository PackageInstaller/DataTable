namespace VGame.RenderCore
{
	public unsafe struct SoftwareOcclusionOccludeeBounds(Bounds bounds)
	{
		public unsafe float3 Center = (float3)(((Bounds*)((nint)(&bounds)))->center);

		public unsafe float3 Extents = (float3)(((Bounds*)((nint)(&bounds)))->extents);
	}
}
