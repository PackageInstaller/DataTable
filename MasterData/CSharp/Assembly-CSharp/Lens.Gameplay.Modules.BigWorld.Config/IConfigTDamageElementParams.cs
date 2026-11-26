using Azur.Core.Collection;
using Azur.Core.MMap;
using Lens.Framework.Utility;

namespace Lens.Gameplay.Modules.BigWorld.Config;

public interface IConfigTDamageElementParams : IConfigTElementParams, IAzurConfig, IDamageElementParams
{
	bool useConfigHeight { get; }

	float damageEffectHeight { get; }

	int fxRandomID { get; }

	new EDamageType damageType { get; }

	bool ignoreDamageEvent { get; }

	bool setAttackerToSelf { get; }

	new EDamageElementalType damageElementalType { get; }

	bool useCountermeasures { get; }

	HeroReboundBehaviorData.ReboundType reboundType { get; }

	TDamageElementParams.EDamageRotateType rotateType { get; }

	int knockBackId { get; }

	int knockBackForce { get; }

	TDamageElementParams.EEntityRotateType entityRotateType { get; }

	new ConfigArray<ConfigCollectionDamageValue1> collectionDamageConfigs1 { get; }

	new ConfigArray<ConfigCollectionDamageValue2> collectionDamageConfigs2 { get; }
}
