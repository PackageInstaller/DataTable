namespace UWASDK
{
	[Preserve]
	public static class UWA_Method
	{
		public static AssetBundle ConvertIntPtrToAssetBundle(IntPtr gcHandlePtr)
		{
			if (gcHandlePtr == IntPtr.Zero)
			{
				return null;
			}
			return GCHandle.FromIntPtr(gcHandlePtr).Target as AssetBundle;
		}
	}
}
