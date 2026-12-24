namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("Post-processing/Chromatic Aberration", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class ChromaticAberration : VolumeComponent, IPostProcessComponent
	{
		[Tooltip("Use the slider to set the strength of the Chromatic Aberration effect.")]
		public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

		[Tooltip("set the offset of the Chromatic Aberration effect.")]
		public Vector2Parameter offset = new Vector2Parameter(Vector2.zero);

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1840))
			{
				return WrappersManagerImpl.GetPatch(1840).__Gen_Wrap_0(this);
			}
			if (!(intensity.value > 0f))
			{
				return offset.value != Vector2.zero;
			}
			return true;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1841))
			{
				return WrappersManagerImpl.GetPatch(1841).__Gen_Wrap_0(this);
			}
			return false;
		}
	}
}
