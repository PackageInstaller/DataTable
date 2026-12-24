namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	[VolumeComponentMenuForRenderPipeline("VGame/Twitch", new Type[] { typeof(UniversalRenderPipeline) })]
	public sealed class Twitch : VolumeComponent, IPostProcessComponent
	{
		[Tooltip("Twitch Mode.")]
		public TwitchModeParameter mode = new TwitchModeParameter(TwitchMode.Normal);

		[Tooltip("Enable Twitch on Y axes.")]
		public BoolParameter twitchVertical = new BoolParameter(value: true, overrideState: true);

		[Tooltip("Twitch frequency on Y axes.")]
		public ClampedFloatParameter twitchVFreq = new ClampedFloatParameter(0f, -1f, 1f);

		public bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(1877))
			{
				return WrappersManagerImpl.GetPatch(1877).__Gen_Wrap_0(this);
			}
			return twitchVFreq.overrideState;
		}

		public bool IsTileCompatible()
		{
			if (WrappersManagerImpl.IsPatched(1878))
			{
				return WrappersManagerImpl.GetPatch(1878).__Gen_Wrap_0(this);
			}
			return false;
		}
	}
}
