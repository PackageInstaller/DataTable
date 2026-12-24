namespace System.Threading
{
	[ComVisible(true)]
	public sealed class Mutex : WaitHandle
	{
		[MethodImpl((MethodImplOptions)4096)]
		private static extern bool ReleaseMutex_internal(IntPtr handle);

		public Mutex(bool initiallyOwned, string name)
		{
			throw new NotSupportedException();
		}

		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		public void ReleaseMutex()
		{
			if (!ReleaseMutex_internal(Handle))
			{
				throw new ApplicationException("Mutex is not owned");
			}
		}
	}
}
