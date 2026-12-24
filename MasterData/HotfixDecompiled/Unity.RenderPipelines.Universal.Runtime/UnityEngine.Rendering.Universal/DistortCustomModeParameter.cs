namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	public sealed class DistortCustomModeParameter : VolumeParameter<DistortCustomMode>
	{
		public DistortCustomModeParameter(DistortCustomMode value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
