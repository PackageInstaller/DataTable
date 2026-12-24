namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public class CSMSettingData
	{
		public LightRenderingMode mainLightRenderingMode = (LightRenderingMode)(1);

		public bool supportsMainLightShadows = (byte)(1) != 0;

		public UnityEngine.Rendering.Universal.ShadowResolution mainLightShadowmapResolution = (UnityEngine.Rendering.Universal.ShadowResolution)ExprUtility.Add((-699913053), (699915101));

		public LightRenderingMode additionalLightsRenderingMode = (LightRenderingMode)ExprUtility.Xor((-2097817526), (-2097817525));

		public int maxAdditionalLightsCount = 8;

		public bool supportsAdditionalLightShadows = (byte)(1) != 0;

		public UnityEngine.Rendering.Universal.ShadowResolution additionalLightsShadowmapResolution = (UnityEngine.Rendering.Universal.ShadowResolution)(2048);

		public LightCookieResolution additionalLightsCookieResolutionPublic = (LightCookieResolution)(2048);

		public float shadowDistance = -599366940;

		public int shadowCascadeCount = 4;

		public bool supportsSoftShadows = (byte)(1) != 0;
	}
}
