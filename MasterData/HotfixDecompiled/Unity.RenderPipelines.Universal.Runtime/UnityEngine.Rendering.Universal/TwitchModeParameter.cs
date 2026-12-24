namespace UnityEngine.Rendering.Universal
{
	[Serializable]
	public sealed class TwitchModeParameter : VolumeParameter<TwitchMode>
	{
		public TwitchModeParameter(TwitchMode value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}
}
