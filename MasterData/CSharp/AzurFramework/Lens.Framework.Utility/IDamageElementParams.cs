using System.Collections.Generic;

namespace Lens.Framework.Utility;

public interface IDamageElementParams
{
	int damageType { get; }

	int damageElementalType { get; }

	int armerPenetration { get; }

	int magicPenetration { get; }

	float physicalRatio { get; }

	float magicRatio { get; }

	int elementCalFactor { get; }

	float weakBreakDamageRate { get; }

	int rebound { get; }

	int leech { get; }

	bool mercy { get; }

	int minimunHpValue { get; }

	int damageMinimunValueType { get; }

	bool collectionDamage { get; }

	IReadOnlyList<ICollectionDamageConfig1> collectionDamageConfigs1 { get; }

	IReadOnlyList<ICollectionDamageConfig2> collectionDamageConfigs2 { get; }

	int GetRealFunctionId();
}
