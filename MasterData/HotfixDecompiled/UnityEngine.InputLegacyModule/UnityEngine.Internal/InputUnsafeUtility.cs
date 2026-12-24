namespace UnityEngine.Internal
{
	[NativeHeader("Runtime/Input/InputBindings.h")]
	internal static class InputUnsafeUtility
	{
		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal static extern bool GetKeyString(string name);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal unsafe static extern bool GetKeyString__Unmanaged(byte* name, int nameLen);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal static extern bool GetKeyUpString(string name);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal unsafe static extern bool GetKeyUpString__Unmanaged(byte* name, int nameLen);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal static extern bool GetKeyDownString(string name);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal unsafe static extern bool GetKeyDownString__Unmanaged(byte* name, int nameLen);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal static extern float GetAxis(string axisName);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal unsafe static extern float GetAxis__Unmanaged(byte* axisName, int axisNameLen);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal static extern float GetAxisRaw(string axisName);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal unsafe static extern float GetAxisRaw__Unmanaged(byte* axisName, int axisNameLen);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal static extern bool GetButton(string buttonName);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal unsafe static extern bool GetButton__Unmanaged(byte* buttonName, int buttonNameLen);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal static extern bool GetButtonDown(string buttonName);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal unsafe static extern byte GetButtonDown__Unmanaged(byte* buttonName, int buttonNameLen);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal static extern bool GetButtonUp(string buttonName);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		internal unsafe static extern bool GetButtonUp__Unmanaged(byte* buttonName, int buttonNameLen);
	}
}
