namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	public sealed class GrayScaleQualityParameter : VolumeParameter<GrayScaleQuality>
	{
		public GrayScaleQualityParameter(GrayScaleQuality value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
