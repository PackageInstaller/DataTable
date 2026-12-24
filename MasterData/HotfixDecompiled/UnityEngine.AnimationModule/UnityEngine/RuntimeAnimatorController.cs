namespace UnityEngine
{
	[NativeHeader("Modules/Animation/RuntimeAnimatorController.h")]
	[UsedByNativeCode]
	[ExcludeFromObjectFactory]
	public class RuntimeAnimatorController : Object
	{
		public extern AnimationClip[] animationClips
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		protected RuntimeAnimatorController()
		{
		}
	}
}
