namespace UnityEngine
{
	[StructLayout(LayoutKind.Sequential)]
	[NativeHeader("Modules/AssetBundle/Public/AssetBundleUnloadOperation.h")]
	[RequiredByNativeCode]
	public class AssetBundleUnloadOperation : AsyncOperation
	{
		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("WaitForCompletion")]
		public extern void WaitForCompletion();
	}
}
