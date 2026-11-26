using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Azur.Core.MMap;

public struct ConfigCustomVariable_ActionModifyCustomVariable : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(4635946948808025766uL, 13187777152180129056uL);

	public BulletActionObject.ActionModifyCustomVariable.CustomVariable.EModifyType modifyType => (BulletActionObject.ActionModifyCustomVariable.CustomVariable.EModifyType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public int variableKey => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public float variableValue => AzurConfigReadHelper.ReadSingle(_pointerOffset, 8);

	public static bool operator ==(ConfigCustomVariable_ActionModifyCustomVariable a, ConfigCustomVariable_ActionModifyCustomVariable b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigCustomVariable_ActionModifyCustomVariable a, ConfigCustomVariable_ActionModifyCustomVariable b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigCustomVariable_ActionModifyCustomVariable? a, ConfigCustomVariable_ActionModifyCustomVariable? b)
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

	public static bool operator !=(ConfigCustomVariable_ActionModifyCustomVariable? a, ConfigCustomVariable_ActionModifyCustomVariable? b)
	{
		return !(a == b);
	}
}
