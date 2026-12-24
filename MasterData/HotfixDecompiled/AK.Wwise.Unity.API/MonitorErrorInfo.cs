public class MonitorErrorInfo : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	public string m_name
	{
		get
		{
			return AkSoundEngine.StringFromIntPtrOSString(AkSoundEnginePINVOKE.CSharp_MonitorErrorInfo_m_name_get(swigCPtr));
		}
		set
		{
			AkSoundEnginePINVOKE.CSharp_MonitorErrorInfo_m_name_set(swigCPtr, value);
		}
	}

	public string m_message
	{
		get
		{
			return AkSoundEngine.StringFromIntPtrOSString(AkSoundEnginePINVOKE.CSharp_MonitorErrorInfo_m_message_get(swigCPtr));
		}
		set
		{
			AkSoundEnginePINVOKE.CSharp_MonitorErrorInfo_m_message_set(swigCPtr, value);
		}
	}

	internal MonitorErrorInfo(IntPtr cPtr, bool cMemoryOwn)
	{
		swigCMemOwn = cMemoryOwn;
		swigCPtr = cPtr;
	}

	internal static IntPtr getCPtr(MonitorErrorInfo obj)
	{
		return obj?.swigCPtr ?? IntPtr.Zero;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
		Dispose();
		swigCPtr = cPtr;
	}

	~MonitorErrorInfo()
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
					AkSoundEnginePINVOKE.CSharp_delete_MonitorErrorInfo(swigCPtr);
				}
				swigCPtr = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}
	}

	public MonitorErrorInfo(string in_name, string in_message)
		: this(AkSoundEnginePINVOKE.CSharp_new_MonitorErrorInfo__SWIG_0(in_name, in_message), cMemoryOwn: true)
	{
	}

	public MonitorErrorInfo(string in_name)
		: this(AkSoundEnginePINVOKE.CSharp_new_MonitorErrorInfo__SWIG_1(in_name), cMemoryOwn: true)
	{
	}

	public MonitorErrorInfo()
		: this(AkSoundEnginePINVOKE.CSharp_new_MonitorErrorInfo__SWIG_2(), cMemoryOwn: true)
	{
	}
}
