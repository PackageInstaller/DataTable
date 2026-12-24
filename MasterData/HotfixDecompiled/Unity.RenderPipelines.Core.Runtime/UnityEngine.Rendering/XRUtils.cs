namespace UnityEngine.Rendering
{
	public static class XRUtils
	{
		public static void DrawOcclusionMesh(CommandBuffer cmd, Camera camera, bool stereoEnabled = true)
		{
			if (WrappersManagerImpl.IsPatched(1691))
			{
				WrappersManagerImpl.GetPatch(1691).__Gen_Wrap_14(cmd, camera, stereoEnabled);
			}
			else if (XRGraphics.enabled && camera.stereoEnabled && stereoEnabled)
			{
				RectInt normalizedCamViewport = new RectInt(0, 0, camera.pixelWidth, camera.pixelHeight);
				cmd.DrawOcclusionMesh(normalizedCamViewport);
			}
		}
	}
}
