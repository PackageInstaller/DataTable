namespace UnityEngine.Video
{
	[NativeHeader("Modules/Video/Public/VideoClip.h")]
	[RequiredByNativeCode]
	public sealed class VideoClip : Object
	{
		public extern string originalPath
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern ulong frameCount
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern double frameRate
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		[NativeName("Duration")]
		public extern double length
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern uint width
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern uint height
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern uint pixelAspectRatioNumerator
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern uint pixelAspectRatioDenominator
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern bool sRGB
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("IssRGB")]
			get;
		}

		public extern ushort audioTrackCount
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		private VideoClip()
		{
		}

		[MethodImpl((MethodImplOptions)4096)]
		public extern ushort GetAudioChannelCount(ushort audioTrackIdx);

		[MethodImpl((MethodImplOptions)4096)]
		public extern uint GetAudioSampleRate(ushort audioTrackIdx);

		[MethodImpl((MethodImplOptions)4096)]
		public extern string GetAudioLanguage(ushort audioTrackIdx);
	}
}
