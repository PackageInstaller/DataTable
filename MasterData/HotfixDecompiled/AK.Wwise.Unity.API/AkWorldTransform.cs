public class AkWorldTransform : IDisposable
{
	private IntPtr swigCPtr;

	protected bool swigCMemOwn;

	internal AkWorldTransform(IntPtr cPtr, bool cMemoryOwn)
	{
		swigCMemOwn = cMemoryOwn;
		swigCPtr = cPtr;
	}

	internal static IntPtr getCPtr(AkWorldTransform obj)
	{
		return obj?.swigCPtr ?? IntPtr.Zero;
	}

	internal virtual void setCPtr(IntPtr cPtr)
	{
		Dispose();
		swigCPtr = cPtr;
	}

	~AkWorldTransform()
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
					AkSoundEnginePINVOKE.CSharp_delete_AkWorldTransform(swigCPtr);
				}
				swigCPtr = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}
	}

	public AkVector64 Position()
	{
		return AkSoundEnginePINVOKE.CSharp_AkWorldTransform_Position(swigCPtr);
	}

	public Vector3 OrientationFront()
	{
		return AkSoundEnginePINVOKE.CSharp_AkWorldTransform_OrientationFront(swigCPtr);
	}

	public Vector3 OrientationTop()
	{
		return AkSoundEnginePINVOKE.CSharp_AkWorldTransform_OrientationTop(swigCPtr);
	}

	public void Set(AkVector64 in_position, Vector3 in_orientationFront, Vector3 in_orientationTop)
	{
		AkSoundEnginePINVOKE.CSharp_AkWorldTransform_Set__SWIG_0(swigCPtr, in_position, in_orientationFront, in_orientationTop);
	}

	public void Set(double in_positionX, double in_positionY, double in_positionZ, float in_orientFrontX, float in_orientFrontY, float in_orientFrontZ, float in_orientTopX, float in_orientTopY, float in_orientTopZ)
	{
		AkSoundEnginePINVOKE.CSharp_AkWorldTransform_Set__SWIG_1(swigCPtr, in_positionX, in_positionY, in_positionZ, in_orientFrontX, in_orientFrontY, in_orientFrontZ, in_orientTopX, in_orientTopY, in_orientTopZ);
	}

	public void SetPosition(AkVector64 in_position)
	{
		AkSoundEnginePINVOKE.CSharp_AkWorldTransform_SetPosition__SWIG_0(swigCPtr, in_position);
	}

	public void SetPosition(double in_x, double in_y, double in_z)
	{
		AkSoundEnginePINVOKE.CSharp_AkWorldTransform_SetPosition__SWIG_1(swigCPtr, in_x, in_y, in_z);
	}

	public void SetOrientation(Vector3 in_orientationFront, Vector3 in_orientationTop)
	{
		AkSoundEnginePINVOKE.CSharp_AkWorldTransform_SetOrientation__SWIG_0(swigCPtr, in_orientationFront, in_orientationTop);
	}

	public void SetOrientation(float in_orientFrontX, float in_orientFrontY, float in_orientFrontZ, float in_orientTopX, float in_orientTopY, float in_orientTopZ)
	{
		AkSoundEnginePINVOKE.CSharp_AkWorldTransform_SetOrientation__SWIG_1(swigCPtr, in_orientFrontX, in_orientFrontY, in_orientFrontZ, in_orientTopX, in_orientTopY, in_orientTopZ);
	}

	public AkWorldTransform()
		: this(AkSoundEnginePINVOKE.CSharp_new_AkWorldTransform(), cMemoryOwn: true)
	{
	}
}
