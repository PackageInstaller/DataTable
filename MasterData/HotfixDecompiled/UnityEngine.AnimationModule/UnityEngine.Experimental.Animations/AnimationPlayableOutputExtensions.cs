namespace UnityEngine.Experimental.Animations
{
	[StaticAccessor("AnimationPlayableOutputExtensionsBindings", StaticAccessorType.DoubleColon)]
	[NativeHeader("Modules/Animation/AnimatorDefines.h")]
	[NativeHeader("Modules/Animation/ScriptBindings/AnimationPlayableOutputExtensions.bindings.h")]
	public static class AnimationPlayableOutputExtensions
	{
		public static void SetAnimationStreamSource(this AnimationPlayableOutput output, AnimationStreamSource streamSource)
		{
			InternalSetAnimationStreamSource(output.GetHandle(), streamSource);
		}

		public static void SetSortingOrder(this AnimationPlayableOutput output, ushort sortingOrder)
		{
			InternalSetSortingOrder(output.GetHandle(), sortingOrder);
		}

		[NativeThrows]
		private static void InternalSetAnimationStreamSource(PlayableOutputHandle output, AnimationStreamSource streamSource)
		{
			InternalSetAnimationStreamSource_Injected(ref output, streamSource);
		}

		[NativeThrows]
		private static void InternalSetSortingOrder(PlayableOutputHandle output, int sortingOrder)
		{
			InternalSetSortingOrder_Injected(ref output, sortingOrder);
		}

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void InternalSetAnimationStreamSource_Injected(ref PlayableOutputHandle output, AnimationStreamSource streamSource);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void InternalSetSortingOrder_Injected(ref PlayableOutputHandle output, int sortingOrder);
	}
}
