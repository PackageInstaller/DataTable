using System.Collections.Generic;
using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Azur.Core.MMap;

public struct ConfigBulletActionObject : IAzurConfig
{
	private static Dictionary<int, int> triggerActionIndexMap = new Dictionary<int, int>();

	private int _pointerOffset;

	public int triggerActionIndex
	{
		get
		{
			if (!triggerActionIndexMap.TryGetValue(pointerOffset, out var value))
			{
				return 0;
			}
			return value;
		}
	}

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

	public int bodySize => 72;

	public Hash128Key fingerprint => new Hash128Key(17680600731863222707uL, 5956070254377272768uL);

	public ConfigActionCatchBack actionCatchBack => new ConfigActionCatchBack
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 0)
	};

	public ConfigActionChangeMoveParameter actionChangeMoveParameter => new ConfigActionChangeMoveParameter
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 4)
	};

	public ConfigActionEarlyWarning actionEarlyWarning => new ConfigActionEarlyWarning
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 8)
	};

	public ConfigActionElementParameter actionElementParameter => new ConfigActionElementParameter
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 12)
	};

	public ConfigActionGetBulletParameter actionGetBulletParameter => new ConfigActionGetBulletParameter
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 16)
	};

	public ConfigActionModifyCollider actionModifyCollider => new ConfigActionModifyCollider
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 20)
	};

	public ConfigActionModifyCustomVariable actionModifyCustomVariable => new ConfigActionModifyCustomVariable
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 24)
	};

	public ConfigActionModifyPreCollider actionModifyPreCollider => new ConfigActionModifyPreCollider
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 28)
	};

	public ConfigActionPetCatchParameter actionPetCatchParameter => new ConfigActionPetCatchParameter
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 32)
	};

	public ConfigActionPlayEffect actionPlayEffect => new ConfigActionPlayEffect
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 36)
	};

	public ConfigActionReflexBulletParameter actionReflexBulletParameter => new ConfigActionReflexBulletParameter
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 40)
	};

	public ConfigActionRemoveBulletParameter actionRemoveBulletParameter => new ConfigActionRemoveBulletParameter
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 44)
	};

	public ConfigActionResetRotationParameter actionResetRotationParameter => new ConfigActionResetRotationParameter
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 48)
	};

	public ConfigActionSetCustomTargetParameter actionSetCustomTargetParameter => new ConfigActionSetCustomTargetParameter
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 52)
	};

	public ConfigActionSummonBulletParameter actionSummonBulletParameter => new ConfigActionSummonBulletParameter
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 56)
	};

	public EBulletActionType actionType => (EBulletActionType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public int doDelayActionTime => AzurConfigReadHelper.ReadInt32(_pointerOffset, 64);

	public int doActionMaxCount => AzurConfigReadHelper.ReadInt32(_pointerOffset, 68);

	public void SetTriggerActionIndex(int _triggerActionIndex)
	{
		triggerActionIndexMap.set_Item(pointerOffset, _triggerActionIndex);
	}

	public void GetEffect(List<string> effects)
	{
		if (actionPlayEffect != null && !string.IsNullOrEmpty(actionPlayEffect.effectMediaPackName))
		{
			effects.Add(actionPlayEffect.effectMediaPackName);
		}
		if (actionEarlyWarning != null && actionEarlyWarning.EarlyWaringBehaviorData != null && string.IsNullOrEmpty(actionEarlyWarning.EarlyWaringBehaviorData._mediaPackName))
		{
			effects.Add(actionEarlyWarning.EarlyWaringBehaviorData._mediaPackName);
		}
	}

	public static bool operator ==(ConfigBulletActionObject a, ConfigBulletActionObject b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigBulletActionObject a, ConfigBulletActionObject b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigBulletActionObject? a, ConfigBulletActionObject? b)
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

	public static bool operator !=(ConfigBulletActionObject? a, ConfigBulletActionObject? b)
	{
		return !(a == b);
	}
}
