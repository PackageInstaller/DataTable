using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigActionSetCustomTargetParameter : IAzurConfig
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

	public int bodySize => 5;

	public Hash128Key fingerprint => new Hash128Key(12465058087819985001uL, 3006587707694970409uL);

	public ConfigBulletTargetCustomInfo customTarget => new ConfigBulletTargetCustomInfo
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 0)
	};

	public bool useCustomTarget => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 4);

	public static bool operator ==(ConfigActionSetCustomTargetParameter a, ConfigActionSetCustomTargetParameter b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigActionSetCustomTargetParameter a, ConfigActionSetCustomTargetParameter b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigActionSetCustomTargetParameter? a, ConfigActionSetCustomTargetParameter? b)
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

	public static bool operator !=(ConfigActionSetCustomTargetParameter? a, ConfigActionSetCustomTargetParameter? b)
	{
		return !(a == b);
	}
}
