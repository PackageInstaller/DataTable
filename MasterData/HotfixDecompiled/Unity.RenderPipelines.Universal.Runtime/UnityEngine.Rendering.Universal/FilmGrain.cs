namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("Post-processing/Film Grain", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class FilmGrain : VolumeComponent, IPostProcessComponent
	{
		[Tooltip("The type of grain to use. You can select a preset or provide your own texture by selecting Custom.")]
		public FilmGrainLookupParameter type = new FilmGrainLookupParameter(FilmGrainLookup.Thin1);

		[Tooltip("Use the slider to set the strength of the Film Grain effect.")]
		public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

		[Tooltip("Controls the noisiness response curve based on scene luminance. Higher values mean less noise in light areas.")]
		public ClampedFloatParameter response = new ClampedFloatParameter(0.8f, 0f, 1f);

		[Tooltip("Controls the color level for improved grain mode. Higher values mean more color variation.")]
		public ClampedFloatParameter colorLevel = new ClampedFloatParameter(1f, 0f, 1f);

		[Tooltip("A tileable texture to use for the grain. The neutral value is 0.5 where no grain is applied.")]
		public NoInterpTextureParameter texture = new NoInterpTextureParameter(null);

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1853))
			{
				return WrappersManagerImpl.GetPatch(1853).__Gen_Wrap_0(this);
			}
			if (intensity.value > 0f)
			{
				if (type.value == FilmGrainLookup.Custom)
				{
					return texture.value != null;
				}
				return true;
			}
			return false;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1854))
			{
				return WrappersManagerImpl.GetPatch(1854).__Gen_Wrap_0(this);
			}
			return true;
		}
	}
}
