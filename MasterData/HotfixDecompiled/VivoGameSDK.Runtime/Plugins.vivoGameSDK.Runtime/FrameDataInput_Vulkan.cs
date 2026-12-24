namespace Plugins.vivoGameSDK.Runtime
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct FrameDataInput_Vulkan
	{
		public ulong depth;

		public ulong lastDepth;

		public ulong backMv;

		public ulong forwardMv;

		public int width;

		public int height;

		public int targetWidth;

		public int targetHeight;

		public int resizedWidth;

		public int resizedHeight;

		public float metaLongJitter;

		public float metaShortJitter;

		public byte bFirstFrame;

		public byte bSceneFlag;

		public byte bYFlip;

		public byte bReverseZ;

		public byte bErrorFwdMV;

		public byte bOppositeMvX;

		public byte bOppositeMvY;

		public byte pad0;

		public int rotation;

		public byte bDilationDisabled;

		public byte pad1;

		public byte pad2;

		public byte pad3;

		public float motionBlurIntensity;

		public float motionBlurRange;

		public byte motionBlurEnabled;

		public byte pad4;

		public byte pad5;

		public byte pad6;

		public byte pad7;

		public byte pad8;

		public byte pad9;

		public byte pad10;

		public ulong command_buffer;

		public ulong render_pass;

		public ulong frame_buffer;

		public ulong colorOriginal;

		public ulong colorResizedImage;

		public ulong colorResizedImageView;

		public int bNeedFlipColorAfterPacking;

		public int bNeedFlipUIAfterPacking;

		public int bNeedFlipMVDAfterPacking;

		public int colorRotation;
	}
}
