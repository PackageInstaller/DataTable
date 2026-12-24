namespace UnityEngine.Experimental.Rendering
{
	public static class GraphicsDeviceSettings
	{
		[StaticAccessor("GetGfxDevice()", StaticAccessorType.Dot)]
		public static extern WaitForPresentSyncPoint waitForPresentSyncPoint
		{
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[StaticAccessor("GetGfxDevice()", StaticAccessorType.Dot)]
		public static extern GraphicsJobsSyncPoint graphicsJobsSyncPoint
		{
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}
	}
}
