using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Azur.Core.MMap;

public struct ConfigCustomVariable : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(9967297238251617419uL, 18030798082710486979uL);

	public BulletConditionObject.CustomVariable.EMathOperatorType mathOperatorType => (BulletConditionObject.CustomVariable.EMathOperatorType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public int variableKey => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public float variableValue => AzurConfigReadHelper.ReadSingle(_pointerOffset, 8);

	public static bool operator ==(ConfigCustomVariable a, ConfigCustomVariable b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigCustomVariable a, ConfigCustomVariable b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigCustomVariable? a, ConfigCustomVariable? b)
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

	public static bool operator !=(ConfigCustomVariable? a, ConfigCustomVariable? b)
	{
		return !(a == b);
	}
}
