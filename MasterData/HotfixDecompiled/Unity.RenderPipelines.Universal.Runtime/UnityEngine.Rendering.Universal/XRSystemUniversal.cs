namespace UnityEngine.Rendering.Universal
{
	internal static class XRSystemUniversal
	{
		private static Matrix4x4[] s_projMatrix = new Matrix4x4[2];

		internal static void BeginLateLatching(Camera camera, XRPassUniversal xrPass)
		{
			if (WrappersManagerImpl.IsPatched(2887))
			{
				WrappersManagerImpl.GetPatch(2887).__Gen_Wrap_38(camera, xrPass);
			}
		}

		internal static void EndLateLatching(Camera camera, XRPassUniversal xrPass)
		{
			if (WrappersManagerImpl.IsPatched(2795))
			{
				WrappersManagerImpl.GetPatch(2795).__Gen_Wrap_38(camera, xrPass);
			}
		}

		internal static void UnmarkShaderProperties(CommandBuffer cmd, XRPassUniversal xrPass)
		{
			if (WrappersManagerImpl.IsPatched(1725))
			{
				WrappersManagerImpl.GetPatch(1725).__Gen_Wrap_38(cmd, xrPass);
			}
		}

		internal static void MarkShaderProperties(CommandBuffer cmd, XRPassUniversal xrPass, bool renderIntoTexture)
		{
			if (WrappersManagerImpl.IsPatched(2888))
			{
				WrappersManagerImpl.GetPatch(2888).__Gen_Wrap_477(cmd, xrPass, renderIntoTexture);
			}
		}
	}
}
