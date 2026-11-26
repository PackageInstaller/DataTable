using System.Collections.Generic;

namespace Lens.Framework.Utility;

public interface ISnapshotPropertyManager
{
	float GetBattlePropertyCurrentValue(int entityId, ulong key, int propertyId, bool isRatio = false, List<int> tags = null);

	float GetExternalBaseValue(int entityId, ulong key, int propertyId);

	float GetExternalExtraValue(int entityId, ulong key, int propertyId);

	float GetExternalPercentValue(int entityId, ulong key, int propertyId);

	float GetBaseValue(int entityId, ulong key, int propertyId);

	float GetDynamicExtraChangeValue(int entityId, ulong key, int propertyId);

	float GetDynamicChangePercentValue(int entityId, ulong key, int propertyId);

	float GetHp(int entityId, ulong key);

	float GetSp(int entityId, ulong key);

	float GetShieldOutputValue(int entityId, ulong key);

	float GetConsumeElementPackCount(int entityId, ulong key, int elementId);
}
