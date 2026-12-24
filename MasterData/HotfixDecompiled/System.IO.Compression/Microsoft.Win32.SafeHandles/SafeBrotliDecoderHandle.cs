namespace Microsoft.Win32.SafeHandles
{
	internal sealed class SafeBrotliDecoderHandle : SafeHandle
	{
		public override bool IsInvalid => handle == IntPtr.Zero;

		public SafeBrotliDecoderHandle()
			: base(IntPtr.Zero, ownsHandle: true)
		{
		}

		protected override bool ReleaseHandle()
		{
			Interop.Brotli.BrotliDecoderDestroyInstance(handle);
			return true;
		}
	}
}
