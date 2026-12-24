public class AkGeometryInstanceParams : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	public AkWorldTransform PositionAndOrientation
	{
		get
		{
			IntPtr intPtr = AkSoundEnginePINVOKE.CSharp_AkGeometryInstanceParams_PositionAndOrientation_get(swigCPtr);
			if (!(intPtr == IntPtr.Zero))
			{
				return new AkWorldTransform(intPtr, cMemoryOwn: false);
			}
			return null;
		}
		set
		{
			AkSoundEnginePINVOKE.CSharp_AkGeometryInstanceParams_PositionAndOrientation_set(swigCPtr, AkWorldTransform.getCPtr(value));
		}
	}

	public Vector3 Scale
	{
		get
		{
			return AkSoundEnginePINVOKE.CSharp_AkGeometryInstanceParams_Scale_get(swigCPtr);
		}
		set
		{
			AkSoundEnginePINVOKE.CSharp_AkGeometryInstanceParams_Scale_set(swigCPtr, value);
		}
	}

	public bool UseForReflectionAndDiffraction
	{
		get
		{
			return AkSoundEnginePINVOKE.CSharp_AkGeometryInstanceParams_UseForReflectionAndDiffraction_get(swigCPtr);
		}
		set
		{
			AkSoundEnginePINVOKE.CSharp_AkGeometryInstanceParams_UseForReflectionAndDiffraction_set(swigCPtr, value);
		}
	}

	internal AkGeometryInstanceParams(IntPtr cPtr, bool cMemoryOwn)
	{
		swigCMemOwn = cMemoryOwn;
		swigCPtr = cPtr;
	}

	internal static IntPtr getCPtr(AkGeometryInstanceParams obj)
	{
		return obj?.swigCPtr ?? IntPtr.Zero;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
		Dispose();
		swigCPtr = cPtr;
	}

	~AkGeometryInstanceParams()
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
					AkSoundEnginePINVOKE.CSharp_delete_AkGeometryInstanceParams(swigCPtr);
				}
				swigCPtr = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}
	}

	public AkGeometryInstanceParams()
		: this(AkSoundEnginePINVOKE.CSharp_new_AkGeometryInstanceParams(), cMemoryOwn: true)
	{
	}
}
