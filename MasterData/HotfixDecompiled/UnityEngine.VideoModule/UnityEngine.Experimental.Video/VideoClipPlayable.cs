namespace UnityEngine.Experimental.Video
{
	[NativeHeader("Runtime/Director/Core/HPlayable.h")]
	[StaticAccessor("VideoClipPlayableBindings", StaticAccessorType.DoubleColon)]
	[NativeHeader("Modules/Video/Public/Director/VideoClipPlayable.h")]
	[NativeHeader("Modules/Video/Public/VideoClip.h")]
	[NativeHeader("Modules/Video/Public/ScriptBindings/VideoClipPlayable.bindings.h")]
	[RequiredByNativeCode]
	public struct VideoClipPlayable : IPlayable, IEquatable<VideoClipPlayable>
	{
		private PlayableHandle m_Handle;

		public PlayableHandle GetHandle()
		{
			return m_Handle;
		}

		public bool Equals(VideoClipPlayable other)
		{
			return GetHandle() == other.GetHandle();
		}
	}
}
