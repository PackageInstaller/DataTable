namespace IQIGame.Rendering.InstancedObjects;

internal static class InstanceRendererCapabilities
{
	public static bool ShouldUseIndirect(bool supportComputeBuffer, bool forceDirectRendering)
	{
		if (supportComputeBuffer)
		{
			return !forceDirectRendering;
		}
		return false;
	}
}
