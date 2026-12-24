public class AkTrivialStdMovePolicy : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	internal AkTrivialStdMovePolicy(IntPtr cPtr, bool cMemoryOwn)
	{
		swigCMemOwn = cMemoryOwn;
		swigCPtr = cPtr;
	}

	internal static IntPtr getCPtr(AkTrivialStdMovePolicy obj)
	{
		return obj?.swigCPtr ?? IntPtr.Zero;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
		Dispose();
		swigCPtr = cPtr;
	}

	~AkTrivialStdMovePolicy()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (swigCPtr != IntPtr.Zero)
			{
				if (swigCMemOwn)
				{
					swigCMemOwn = false;
					AkSoundEnginePINVOKE.CSharp_delete_AkTrivialStdMovePolicy(swigCPtr);
				}
				swigCPtr = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}
	}

	public static bool IsTrivial()
	{
		return AkSoundEnginePINVOKE.CSharp_AkTrivialStdMovePolicy_IsTrivial();
	}

	public AkTrivialStdMovePolicy()
		: this(AkSoundEnginePINVOKE.CSharp_new_AkTrivialStdMovePolicy(), cMemoryOwn: true)
	{
	}
}
