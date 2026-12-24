namespace System.Diagnostics
{
	internal class ProcessWaitHandle : WaitHandle
	{
		internal ProcessWaitHandle(SafeProcessHandle processHandle)
		{
			throw new PlatformNotSupportedException();
		}
	}
}
