namespace UnityEngine.Diagnostics
{
	[NativeHeader("Runtime/Export/Diagnostics/DiagnosticsUtils.bindings.h")]
	[NativeHeader("Runtime/Misc/GarbageCollectSharedAssets.h")]
	public static class Utils
	{
		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("DiagnosticsUtils_Bindings::ForceCrash", IsThreadSafe = true, ThrowsException = true)]
		public static extern void ForceCrash(ForcedCrashCategory crashCategory);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("DiagnosticsUtils_Bindings::NativeAssert", IsThreadSafe = true)]
		public static extern void NativeAssert(string message);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("DiagnosticsUtils_Bindings::NativeError", IsThreadSafe = true)]
		public static extern void NativeError(string message);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("DiagnosticsUtils_Bindings::NativeWarning", IsThreadSafe = true)]
		public static extern void NativeWarning(string message);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("ValidateHeap")]
		public static extern void ValidateHeap();
	}
}
