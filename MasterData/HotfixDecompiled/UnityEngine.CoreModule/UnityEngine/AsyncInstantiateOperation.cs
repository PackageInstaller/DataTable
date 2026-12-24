namespace UnityEngine
{
	[StructLayout(LayoutKind.Sequential)]
	[NativeHeader("Runtime/GameCode/AsyncInstantiate/AsyncInstantiateOperation.h")]
	[RequiredByNativeCode]
	public class AsyncInstantiateOperation : AsyncOperation
	{
		internal Object[] m_Result;

		public Object[] Result => m_Result;

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("IsWaitingForSceneActivation")]
		public extern bool IsWaitingForSceneActivation();

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("WaitForCompletion")]
		public extern void WaitForCompletion();

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("Cancel")]
		public extern void Cancel();
	}
}
