namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	public sealed class DepthOfFieldFocusModeParameter : VolumeParameter<DepthOfFieldFocusMode>
	{
		public DepthOfFieldFocusModeParameter(DepthOfFieldFocusMode value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
