namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("Post-processing/Lift, Gamma, Gain", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class LiftGammaGain : VolumeComponent, IPostProcessComponent
	{
		[Tooltip("Use this to control and apply a hue to the dark tones. This has a more exaggerated effect on shadows.")]
		public Vector4Parameter lift = new Vector4Parameter(new Vector4(1f, 1f, 1f, 0f));

		[Tooltip("Use this to control and apply a hue to the mid-range tones with a power function.")]
		public Vector4Parameter gamma = new Vector4Parameter(new Vector4(1f, 1f, 1f, 0f));

		[Tooltip("Use this to increase and apply a hue to the signal and make highlights brighter.")]
		public Vector4Parameter gain = new Vector4Parameter(new Vector4(1f, 1f, 1f, 0f));

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1861))
			{
				return WrappersManagerImpl.GetPatch(1861).__Gen_Wrap_0(this);
			}
			Vector4 vector = new Vector4(1f, 1f, 1f, 0f);
			if (!(lift != vector) && !(gamma != vector))
			{
				return gain != vector;
			}
			return true;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1862))
			{
				return WrappersManagerImpl.GetPatch(1862).__Gen_Wrap_0(this);
			}
			return true;
		}
	}
}
