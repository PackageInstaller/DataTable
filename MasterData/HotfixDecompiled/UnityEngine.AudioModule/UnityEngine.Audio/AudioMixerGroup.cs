namespace UnityEngine.Audio
{
	[NativeHeader("Modules/Audio/Public/AudioMixerGroup.h")]
	public class AudioMixerGroup : Object, ISubAssetNotDuplicatable
	{
		[NativeProperty]
		public extern AudioMixer audioMixer
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		internal AudioMixerGroup()
		{
		}
	}
}
