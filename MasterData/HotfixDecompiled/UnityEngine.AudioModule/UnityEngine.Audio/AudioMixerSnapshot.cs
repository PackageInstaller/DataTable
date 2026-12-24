namespace UnityEngine.Audio
{
	[NativeHeader("Modules/Audio/Public/AudioMixerSnapshot.h")]
	public class AudioMixerSnapshot : Object, ISubAssetNotDuplicatable
	{
		[NativeProperty]
		public extern AudioMixer audioMixer
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		internal AudioMixerSnapshot()
		{
		}

		public void TransitionTo(float timeToReach)
		{
			audioMixer.TransitionToSnapshot(this, timeToReach);
		}
	}
}
