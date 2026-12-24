namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	public sealed class BokehQualityParameter : VolumeParameter<BokehQuality>
	{
		public BokehQualityParameter(BokehQuality value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
