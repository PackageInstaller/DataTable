using System.Collections.Generic;
using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Azur.Core.MMap;

public struct ConfigBulletLogicObject : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(13031434987256749988uL, 17186831751620414102uL);

	public ConfigArray<ConfigBulletConditionObject> conditionObjects => AzurConfigReadHelper.ReadArray<ConfigBulletConditionObject>(_pointerOffset, 0);

	public ConfigArray<ConfigBulletActionObject> actionObjects => AzurConfigReadHelper.ReadArray<ConfigBulletActionObject>(_pointerOffset, 4);

	public EBulletLogicOperatorType operatorType => (EBulletLogicOperatorType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public void GetEffect(List<string> effects)
	{
		if (actionObjects != null)
		{
			for (int i = 0; i < actionObjects.Count; i++)
			{
				actionObjects[i].GetEffect(effects);
			}
		}
	}

	public static bool operator ==(ConfigBulletLogicObject a, ConfigBulletLogicObject b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigBulletLogicObject a, ConfigBulletLogicObject b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigBulletLogicObject? a, ConfigBulletLogicObject? b)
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

	public static bool operator !=(ConfigBulletLogicObject? a, ConfigBulletLogicObject? b)
	{
		return !(a == b);
	}
}
