namespace Plugins.vivoGameSDK.Runtime
{
	public struct VKFrameParams
	{
		public ulong scenecolorPtr;

		public ulong scenedepthPtr;

		public ulong bk_motionvectorPtr;

		public ulong fw_motionvectorPtr;

		public ulong bk_motionvector_certaintyPtr;

		[MarshalAs(UnmanagedType.I1)]
		public bool reverse_depth;

		public ulong uiPtr;

		public double jitterX;

		public double jitterY;
	}
}
