using System;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class MagicClothWeightBehavior : SkillBehaviorBase
{
	private float m_weight;

	private int m_blendTime;

	private EntityHandle m_aliveEntity;

	private float[] m_clothTypeWeight = Array.Empty<float>();

	public override string behaviorName { get; set; } = "MagicClothWeightBehavior";

	public override void OnReset()
	{
		base.OnReset();
		m_weight = 0f;
		m_blendTime = 0;
		m_aliveEntity = null;
		m_clothTypeWeight = Array.Empty<float>();
	}

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_aliveEntity = entity;
		ConfigMagicClothWeightBehaviorData configMagicClothWeightBehaviorData = data.ReadAs<ConfigMagicClothWeightBehaviorData>();
		m_weight = configMagicClothWeightBehaviorData.weight;
		m_blendTime = configMagicClothWeightBehaviorData.blendTime;
		m_clothTypeWeight = configMagicClothWeightBehaviorData.clothTypeWeight.AsArray();
	}

	public override void Start()
	{
		base.Start();
		using ChangeMagicClothArgs changeMagicClothArgs = ClassManager.Get<ChangeMagicClothArgs>();
		changeMagicClothArgs.weight = m_weight;
		changeMagicClothArgs.blendTime = m_blendTime;
		changeMagicClothArgs.clothTypeWeights = m_clothTypeWeight;
		m_aliveEntity.entity.Transmit(ETransmitType.ChangeMagicClothBlendWeight, changeMagicClothArgs);
	}

	public override void End()
	{
		base.End();
		using ChangeMagicClothArgs changeMagicClothArgs = ClassManager.Get<ChangeMagicClothArgs>();
		changeMagicClothArgs.weight = 1f;
		changeMagicClothArgs.blendTime = m_blendTime;
		changeMagicClothArgs.clothTypeWeights = Array.Empty<float>();
		m_aliveEntity.entity.Transmit(ETransmitType.ChangeMagicClothBlendWeight, changeMagicClothArgs);
	}
}
