namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	public sealed class GrayScaleModeParameter : VolumeParameter<GrayScaleMode>
	{
		public GrayScaleModeParameter(GrayScaleMode value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
