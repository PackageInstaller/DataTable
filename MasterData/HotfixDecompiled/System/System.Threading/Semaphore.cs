namespace System.Threading
{
	[ComVisible(false)]
	public sealed class Semaphore : WaitHandle
	{
		private const int MAX_PATH = 260;

		public Semaphore(int initialCount, int maximumCount)
			: this(initialCount, maximumCount, null)
		{
		}

		public Semaphore(int initialCount, int maximumCount, string name)
		{
			if (initialCount < 0)
			{
				throw new ArgumentOutOfRangeException("initialCount", SR.GetString("Non-negative number required."));
			}
			if (maximumCount < 1)
			{
				throw new ArgumentOutOfRangeException("maximumCount", SR.GetString("Positive number required."));
			}
			if (initialCount > maximumCount)
			{
				throw new ArgumentException(SR.GetString("The initial count for the semaphore must be greater than or equal to zero and less than the maximum count."));
			}
			if (name != null && 260 < name.Length)
			{
				throw new ArgumentException(SR.GetString("The name can be no more than 260 characters in length."));
			}
			SafeWaitHandle safeWaitHandle = new SafeWaitHandle(CreateSemaphore_internal(initialCount, maximumCount, name, out var errorCode), ownsHandle: true);
			if (safeWaitHandle.IsInvalid)
			{
				if (name != null && name.Length != 0 && 6 == errorCode)
				{
					throw new WaitHandleCannotBeOpenedException(SR.GetString("A WaitHandle with system-wide name '{0}' cannot be created. A WaitHandle of a different type might have the same name.", name));
				}
				InternalResources.WinIOError(errorCode, "");
			}
			SafeWaitHandle = safeWaitHandle;
		}

		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[PrePrepareMethod]
		public int Release()
		{
			return Release(1);
		}

		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public int Release(int releaseCount)
		{
			if (releaseCount < 1)
			{
				throw new ArgumentOutOfRangeException("releaseCount", SR.GetString("Non-negative number required."));
			}
			if (!ReleaseSemaphore_internal(SafeWaitHandle.DangerousGetHandle(), releaseCount, out var previousCount))
			{
				throw new SemaphoreFullException();
			}
			return previousCount;
		}

		internal unsafe static IntPtr CreateSemaphore_internal(int initialCount, int maximumCount, string name, out int errorCode)
		{
			fixed (char* name2 = name)
			{
				return CreateSemaphore_icall(initialCount, maximumCount, name2, name?.Length ?? 0, out errorCode);
			}
		}

		[MethodImpl((MethodImplOptions)4096)]
		private unsafe static extern IntPtr CreateSemaphore_icall(int initialCount, int maximumCount, char* name, int name_length, out int errorCode);

		[MethodImpl((MethodImplOptions)4096)]
		internal static extern bool ReleaseSemaphore_internal(IntPtr handle, int releaseCount, out int previousCount);
	}
}
