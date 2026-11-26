using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigConditionElement : IAzurConfig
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

	public int bodySize => 16;

	public Hash128Key fingerprint => new Hash128Key(16031502368478016332uL, 4857927640080791701uL);

	public ConfigArray<Vector3Int> ConditionList => AzurConfigReadHelper.ReadArray<Vector3Int>(_pointerOffset, 0);

	public ConfigArray<UObjectId> Elements => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 4);

	public ConfigArray<UObjectId> NoDelElements => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 8);

	public EElementTriggerConditionType ConditionType => (EElementTriggerConditionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public static bool operator ==(ConfigConditionElement a, ConfigConditionElement b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigConditionElement a, ConfigConditionElement b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigConditionElement? a, ConfigConditionElement? b)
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

	public static bool operator !=(ConfigConditionElement? a, ConfigConditionElement? b)
	{
		return !(a == b);
	}
}
