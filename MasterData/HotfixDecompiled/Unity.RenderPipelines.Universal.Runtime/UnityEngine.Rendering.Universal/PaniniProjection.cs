namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("Post-processing/Panini Projection", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class PaniniProjection : VolumeComponent, IPostProcessComponent
	{
		[Tooltip("Panini projection distance.")]
		public ClampedFloatParameter distance = new ClampedFloatParameter(0f, 0f, 1f);

		[Tooltip("Panini projection crop to fit.")]
		public ClampedFloatParameter cropToFit = new ClampedFloatParameter(1f, 0f, 1f);

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1865))
			{
				return WrappersManagerImpl.GetPatch(1865).__Gen_Wrap_0(this);
			}
			return distance.value > 0f;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1866))
			{
				return WrappersManagerImpl.GetPatch(1866).__Gen_Wrap_0(this);
			}
			return false;
		}
	}
}
