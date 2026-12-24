namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	public sealed class GlitchJitterDirectionParameter : VolumeParameter<GlitchJitterDirection>
	{
		public GlitchJitterDirectionParameter(GlitchJitterDirection value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
