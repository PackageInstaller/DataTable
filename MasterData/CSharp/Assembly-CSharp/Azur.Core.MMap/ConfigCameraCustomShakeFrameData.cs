using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigCameraCustomShakeFrameData : IAzurConfig
{
	private int _pointerOffset;

	public int pointerOffset
	{
		get
		{
			return _pointerOffset;
		}
		set
		{
			_pointerOffset = value;
		}
	}

	public bool isValidConfig => _pointerOffset > 0;

	public int bodySize => 48;

	public Hash128Key fingerprint => new Hash128Key(8460516023378603862uL, 13686664407012912674uL);

	public MyVector3 currentRotation => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public int frame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public float currentDuration => AzurConfigReadHelper.ReadSingle(_pointerOffset, 28);

	public float screenXOffset => AzurConfigReadHelper.ReadSingle(_pointerOffset, 32);

	public float screenYOffset => AzurConfigReadHelper.ReadSingle(_pointerOffset, 36);

	public float cameraDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 40);

	public float fov => AzurConfigReadHelper.ReadSingle(_pointerOffset, 44);

	public static bool operator ==(ConfigCameraCustomShakeFrameData a, ConfigCameraCustomShakeFrameData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigCameraCustomShakeFrameData a, ConfigCameraCustomShakeFrameData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigCameraCustomShakeFrameData? a, ConfigCameraCustomShakeFrameData? b)
	{
		if (!a.HasValue)
		{
			if (b.HasValue)
			{
				return b.Value._pointerOffset == 0;
			}
			return true;
		}
		if (!b.HasValue)
		{
			return a.Value._pointerOffset == 0;
		}
		return a.Value._pointerOffset == b.Value._pointerOffset;
	}

	public static bool operator !=(ConfigCameraCustomShakeFrameData? a, ConfigCameraCustomShakeFrameData? b)
	{
		return !(a == b);
	}
}
