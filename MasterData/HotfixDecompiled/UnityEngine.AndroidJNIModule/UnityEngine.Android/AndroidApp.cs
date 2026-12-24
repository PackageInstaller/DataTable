namespace UnityEngine.Android
{
	[StaticAccessor("AndroidApp", StaticAccessorType.DoubleColon)]
	[NativeHeader("Modules/AndroidJNI/Public/AndroidApp.bindings.h")]
	[NativeConditional("PLATFORM_ANDROID")]
	internal static class AndroidApp
	{
		public static extern IntPtr UnityPlayerRaw
		{
			[MethodImpl((MethodImplOptions)4096)]
			[ThreadSafe]
			get;
		}
	}
}
