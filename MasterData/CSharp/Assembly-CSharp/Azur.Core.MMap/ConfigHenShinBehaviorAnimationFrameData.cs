using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigHenShinBehaviorAnimationFrameData : IAzurConfig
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

	public int bodySize => 12;

	public Hash128Key fingerprint => new Hash128Key(15024643671646796517uL, 9681653074306137463uL);

	public VString stateNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string stateName => stateNameVS.value;

	public int frame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public int transitionFrameCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public static bool operator ==(ConfigHenShinBehaviorAnimationFrameData a, ConfigHenShinBehaviorAnimationFrameData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigHenShinBehaviorAnimationFrameData a, ConfigHenShinBehaviorAnimationFrameData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigHenShinBehaviorAnimationFrameData? a, ConfigHenShinBehaviorAnimationFrameData? b)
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

	public static bool operator !=(ConfigHenShinBehaviorAnimationFrameData? a, ConfigHenShinBehaviorAnimationFrameData? b)
	{
		return !(a == b);
	}
}
