namespace UnityEngine
{
	[StructLayout(LayoutKind.Sequential)]
	[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadAssetOperation.h")]
	[RequiredByNativeCode]
	public class AssetBundleRequest : ResourceRequest
	{
		public new Object asset => GetResult();

		public extern Object[] allAssets
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeMethod("GetAllLoadedAssets")]
			get;
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("GetLoadedAsset")]
		protected override extern Object GetResult();
	}
}
