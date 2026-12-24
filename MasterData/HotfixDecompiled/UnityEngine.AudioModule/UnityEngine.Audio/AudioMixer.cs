namespace UnityEngine.Audio
{
	[NativeHeader("Modules/Audio/Public/AudioMixer.h")]
	[ExcludeFromObjectFactory]
	[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioMixer.bindings.h")]
	[ExcludeFromPreset]
	public class AudioMixer : Object
	{
		[NativeProperty]
		public extern AudioMixerGroup outputAudioMixerGroup
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeProperty]
		public extern AudioMixerUpdateMode updateMode
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		internal AudioMixer()
		{
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("FindSnapshotFromName")]
		public extern AudioMixerSnapshot FindSnapshot(string name);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("AudioMixerBindings::FindMatchingGroups", IsFreeFunction = true, HasExplicitThis = true)]
		public extern AudioMixerGroup[] FindMatchingGroups(string subPath);

		internal void TransitionToSnapshot(AudioMixerSnapshot snapshot, float timeToReach)
		{
			if (snapshot == null)
			{
				throw new ArgumentException("null Snapshot passed to AudioMixer.TransitionToSnapshot of AudioMixer '" + name + "'");
			}
			if (snapshot.audioMixer != this)
			{
				throw new ArgumentException("Snapshot '" + snapshot.name + "' passed to AudioMixer.TransitionToSnapshot is not a snapshot from AudioMixer '" + name + "'");
			}
			TransitionToSnapshotInternal(snapshot, timeToReach);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("TransitionToSnapshot")]
		private extern void TransitionToSnapshotInternal(AudioMixerSnapshot snapshot, float timeToReach);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("AudioMixerBindings::TransitionToSnapshots", IsFreeFunction = true, HasExplicitThis = true, ThrowsException = true)]
		public extern void TransitionToSnapshots(AudioMixerSnapshot[] snapshots, float[] weights, float timeToReach);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod]
		public extern bool SetFloat(string name, float value);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod]
		public extern bool ClearFloat(string name);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod]
		public extern bool GetFloat(string name, out float value);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("AudioMixerBindings::GetAbsoluteAudibilityFromGroup", HasExplicitThis = true, IsFreeFunction = true)]
		internal extern float GetAbsoluteAudibilityFromGroup(AudioMixerGroup group);
	}
}
