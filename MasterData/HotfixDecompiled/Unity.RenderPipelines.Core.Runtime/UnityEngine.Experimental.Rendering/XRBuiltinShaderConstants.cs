namespace UnityEngine.Experimental.Rendering
{
	public static class XRBuiltinShaderConstants
	{
		public static readonly int unity_StereoCameraProjection = Shader.PropertyToID("unity_StereoCameraProjection");

		public static readonly int unity_StereoCameraInvProjection = Shader.PropertyToID("unity_StereoCameraInvProjection");

		public static readonly int unity_StereoMatrixV = Shader.PropertyToID("unity_StereoMatrixV");

		public static readonly int unity_StereoMatrixInvV = Shader.PropertyToID("unity_StereoMatrixInvV");

		public static readonly int unity_StereoMatrixP = Shader.PropertyToID("unity_StereoMatrixP");

		public static readonly int unity_StereoMatrixInvP = Shader.PropertyToID("unity_StereoMatrixInvP");

		public static readonly int unity_StereoMatrixVP = Shader.PropertyToID("unity_StereoMatrixVP");

		public static readonly int unity_StereoMatrixInvVP = Shader.PropertyToID("unity_StereoMatrixInvVP");

		public static readonly int unity_StereoWorldSpaceCameraPos = Shader.PropertyToID("unity_StereoWorldSpaceCameraPos");

		private static Matrix4x4[] s_cameraProjMatrix = new Matrix4x4[2];

		private static Matrix4x4[] s_invCameraProjMatrix = new Matrix4x4[2];

		private static Matrix4x4[] s_viewMatrix = new Matrix4x4[2];

		private static Matrix4x4[] s_invViewMatrix = new Matrix4x4[2];

		private static Matrix4x4[] s_projMatrix = new Matrix4x4[2];

		private static Matrix4x4[] s_invProjMatrix = new Matrix4x4[2];

		private static Matrix4x4[] s_viewProjMatrix = new Matrix4x4[2];

		private static Matrix4x4[] s_invViewProjMatrix = new Matrix4x4[2];

		private static Vector4[] s_worldSpaceCameraPos = new Vector4[2];

		public static void UpdateBuiltinShaderConstants(Matrix4x4 viewMatrix, Matrix4x4 projMatrix, bool renderIntoTexture, int viewIndex)
		{
			if (WrappersManagerImpl.IsPatched(22))
			{
				WrappersManagerImpl.GetPatch(22).__Gen_Wrap_13(viewMatrix, projMatrix, renderIntoTexture, viewIndex);
			}
		}

		public static void SetBuiltinShaderConstants(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(23))
			{
				WrappersManagerImpl.GetPatch(23).__Gen_Wrap_12(cmd);
			}
		}

		public static void Update(XRPass xrPass, CommandBuffer cmd, bool renderIntoTexture)
		{
			if (WrappersManagerImpl.IsPatched(24))
			{
				WrappersManagerImpl.GetPatch(24).__Gen_Wrap_14(xrPass, cmd, renderIntoTexture);
			}
		}
	}
}
