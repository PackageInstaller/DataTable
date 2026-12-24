namespace UnityEngine.Experimental.Audio
{
	[StaticAccessor("AudioSampleProviderBindings", StaticAccessorType.DoubleColon)]
	[NativeType(Header = "Modules/Audio/Public/ScriptBindings/AudioSampleProvider.bindings.h")]
	public class AudioSampleProvider
	{
		public delegate void SampleFramesHandler(AudioSampleProvider provider, uint sampleFrameCount);

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private SampleFramesHandler sampleFramesAvailable;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private SampleFramesHandler sampleFramesOverflow;

		[RequiredByNativeCode]
		private void InvokeSampleFramesAvailable(int sampleFrameCount)
		{
			if (sampleFramesAvailable != null)
			{
				sampleFramesAvailable(this, (uint)sampleFrameCount);
			}
		}

		[RequiredByNativeCode]
		private void InvokeSampleFramesOverflow(int droppedSampleFrameCount)
		{
			if (sampleFramesOverflow != null)
			{
				sampleFramesOverflow(this, (uint)droppedSampleFrameCount);
			}
		}
	}
}
