using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Cinemachine;

[Serializable]
public class CameraBindingInfo
{
	public string CameraStand;

	public CinemachineVirtualCameraBase VirtualCamera;

	[CompilerGenerated]
	private Action FinishCallback;

	public string ResetStand;

	public float ReflectionCubeRotate;

	public bool alwaysOn;

	public event Action DBMDCIKAPHH
	{
		[CompilerGenerated]
		add
		{
			Action action = FinishCallback;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref FinishCallback, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = FinishCallback;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref FinishCallback, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public CameraBindingInfo()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void BPNKIHNBAED()
	{
		FinishCallback?.Invoke();
	}
}
