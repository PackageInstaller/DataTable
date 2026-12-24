namespace UnityEngine
{
	[NativeHeader("Modules/Animation/AnimatorInfo.h")]
	[NativeHeader("Modules/Animation/ScriptBindings/Animation.bindings.h")]
	[UsedByNativeCode]
	public struct AnimatorClipInfo
	{
		private int m_ClipInstanceID;

		private float m_Weight;

		public AnimationClip clip => (m_ClipInstanceID != 0) ? InstanceIDToAnimationClipPPtr(m_ClipInstanceID) : null;

		public float weight => m_Weight;

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("AnimationBindings::InstanceIDToAnimationClipPPtr")]
		private static extern AnimationClip InstanceIDToAnimationClipPPtr(int instanceID);
	}
}
