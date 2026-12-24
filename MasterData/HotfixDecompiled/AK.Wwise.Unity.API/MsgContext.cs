public class MsgContext : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	public uint in_playingID
	{
		get
		{
			return AkSoundEnginePINVOKE.CSharp_MsgContext_in_playingID_get(swigCPtr);
		}
		set
		{
			AkSoundEnginePINVOKE.CSharp_MsgContext_in_playingID_set(swigCPtr, value);
		}
	}

	public ulong in_gameObjID
	{
		get
		{
			return AkSoundEnginePINVOKE.CSharp_MsgContext_in_gameObjID_get(swigCPtr);
		}
		set
		{
			AkSoundEnginePINVOKE.CSharp_MsgContext_in_gameObjID_set(swigCPtr, value);
		}
	}

	public uint in_soundID
	{
		get
		{
			return AkSoundEnginePINVOKE.CSharp_MsgContext_in_soundID_get(swigCPtr);
		}
		set
		{
			AkSoundEnginePINVOKE.CSharp_MsgContext_in_soundID_set(swigCPtr, value);
		}
	}

	public bool in_bIsBus
	{
		get
		{
			return AkSoundEnginePINVOKE.CSharp_MsgContext_in_bIsBus_get(swigCPtr);
		}
		set
		{
			AkSoundEnginePINVOKE.CSharp_MsgContext_in_bIsBus_set(swigCPtr, value);
		}
	}

	internal MsgContext(IntPtr cPtr, bool cMemoryOwn)
	{
		swigCMemOwn = cMemoryOwn;
		swigCPtr = cPtr;
	}

	internal static IntPtr getCPtr(MsgContext obj)
	{
		return obj?.swigCPtr ?? IntPtr.Zero;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
		Dispose();
		swigCPtr = cPtr;
	}

	~MsgContext()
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
					AkSoundEnginePINVOKE.CSharp_delete_MsgContext(swigCPtr);
				}
				swigCPtr = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}
	}

	public MsgContext(uint pId, ulong goId, uint nodeId, bool isBus)
		: this(AkSoundEnginePINVOKE.CSharp_new_MsgContext__SWIG_0(pId, goId, nodeId, isBus), cMemoryOwn: true)
	{
	}

	public MsgContext(uint pId, ulong goId, uint nodeId)
		: this(AkSoundEnginePINVOKE.CSharp_new_MsgContext__SWIG_1(pId, goId, nodeId), cMemoryOwn: true)
	{
	}

	public MsgContext(uint pId, ulong goId)
		: this(AkSoundEnginePINVOKE.CSharp_new_MsgContext__SWIG_2(pId, goId), cMemoryOwn: true)
	{
	}

	public MsgContext(uint pId)
		: this(AkSoundEnginePINVOKE.CSharp_new_MsgContext__SWIG_3(pId), cMemoryOwn: true)
	{
	}

	public MsgContext()
		: this(AkSoundEnginePINVOKE.CSharp_new_MsgContext__SWIG_4(), cMemoryOwn: true)
	{
	}
}
