using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigEffectCondition : IAzurConfig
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

	public int bodySize => 20;

	public Hash128Key fingerprint => new Hash128Key(67499295673703580uL, 7791477393548843909uL);

	public Vector2 compareRange => AzurConfigReadHelper.Read<Vector2>(_pointerOffset, 0);

	public VString compareNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 8);

	public string compareName => compareNameVS.value;

	public AnimatorTimelineBehaviorData.EEffectCompareType compareType => (AnimatorTimelineBehaviorData.EEffectCompareType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public float compareValue => AzurConfigReadHelper.ReadSingle(_pointerOffset, 16);

	public static bool operator ==(ConfigEffectCondition a, ConfigEffectCondition b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigEffectCondition a, ConfigEffectCondition b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigEffectCondition? a, ConfigEffectCondition? b)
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

	public static bool operator !=(ConfigEffectCondition? a, ConfigEffectCondition? b)
	{
		return !(a == b);
	}
}
