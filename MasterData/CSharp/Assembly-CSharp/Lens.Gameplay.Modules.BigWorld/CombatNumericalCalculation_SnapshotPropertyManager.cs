using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Framework.Utility;

namespace Lens.Gameplay.Modules.BigWorld;

public class CombatNumericalCalculation_SnapshotPropertyManager : ISnapshotPropertyManager
{
	public float GetBattlePropertyCurrentValue(int entityId, ulong key, int propertyId, bool isRatio = false, List<int> tags = null)
	{
		return Singleton<SnapshotPropertyManager>.Instance.GetBattlePropertyCurrentValue(entityId, key, propertyId, isRatio, tags);
	}

	public float GetExternalBaseValue(int entityId, ulong key, int propertyId)
	{
		return Singleton<SnapshotPropertyManager>.Instance.GetExternalBaseValue(entityId, key, propertyId);
	}

	public float GetExternalExtraValue(int entityId, ulong key, int propertyId)
	{
		return Singleton<SnapshotPropertyManager>.Instance.GetExternalExtraValue(entityId, key, propertyId);
	}

	public float GetExternalPercentValue(int entityId, ulong key, int propertyId)
	{
		return Singleton<SnapshotPropertyManager>.Instance.GetExternalPercentValue(entityId, key, propertyId);
	}

	public float GetBaseValue(int entityId, ulong key, int propertyId)
	{
		return Singleton<SnapshotPropertyManager>.Instance.GetBaseValue(entityId, key, propertyId);
	}

	public float GetDynamicExtraChangeValue(int entityId, ulong key, int propertyId)
	{
		return Singleton<SnapshotPropertyManager>.Instance.GetDynamicExtraChangeValue(entityId, key, propertyId);
	}

	public float GetDynamicChangePercentValue(int entityId, ulong key, int propertyId)
	{
		return Singleton<SnapshotPropertyManager>.Instance.GetDynamicChangePercentValue(entityId, key, propertyId);
	}

	public float GetHp(int entityId, ulong key)
	{
		return Singleton<SnapshotPropertyManager>.Instance.GetHp(entityId, key);
	}

	public float GetSp(int entityId, ulong key)
	{
		return Singleton<SnapshotPropertyManager>.Instance.GetSp(entityId, key);
	}

	public float GetShieldOutputValue(int entityId, ulong key)
	{
		List<ShieldData> shieldOutput = Singleton<SnapshotPropertyManager>.Instance.GetShieldOutput(entityId, key);
		if (shieldOutput != null)
		{
			int num = 0;
			foreach (ShieldData item in shieldOutput)
			{
				num += item.shieldHp;
			}
			return num;
		}
		return 0f;
	}

	public float GetConsumeElementPackCount(int entityId, ulong key, int elementId)
	{
		return Singleton<SnapshotPropertyManager>.Instance.GetConsumeElementPackCount(entityId, key, elementId);
	}
}
