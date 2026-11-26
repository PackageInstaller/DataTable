using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public class AnimatorTimelineMagicClothWeightBehavior : IAnimatorTimelineBehavior, IClass
{
	private EntityHandle m_aliveEntity;

	private AnimatorTimelineMagicClothWeightBehaviorData m_data;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public AnimatorTimelineBehaviorData data => m_data;

	public int startFrame { get; set; }

	public int endFrame { get; set; }

	public bool isStart { get; set; }

	public bool isLoop { get; }

	public void OnReset()
	{
		m_data = null;
		m_aliveEntity = null;
	}

	public void Initialize(EntityHandle entity, AnimatorTimelineBehaviorData data)
	{
		m_data = data as AnimatorTimelineMagicClothWeightBehaviorData;
		m_aliveEntity = entity;
	}

	public void Start()
	{
		AliveEntity entity = m_aliveEntity.GetEntity<AliveEntity>();
		if (entity != null)
		{
			ChangeMagicClothArgs changeMagicClothArgs = ClassManager.Get<ChangeMagicClothArgs>();
			changeMagicClothArgs.weight = m_data.weight;
			changeMagicClothArgs.blendTime = m_data.blendTime;
			changeMagicClothArgs.clothTypeWeights = m_data.clothTypeWeight;
			entity.Transmit(ETransmitType.ChangeMagicClothBlendWeight, changeMagicClothArgs);
			changeMagicClothArgs.Free();
		}
	}

	public void Update(int frame)
	{
	}

	public void End()
	{
		AliveEntity entity = m_aliveEntity.GetEntity<AliveEntity>();
		if (entity != null)
		{
			ChangeMagicClothArgs changeMagicClothArgs = ClassManager.Get<ChangeMagicClothArgs>();
			changeMagicClothArgs.weight = 1f;
			changeMagicClothArgs.blendTime = m_data.blendTime;
			changeMagicClothArgs.clothTypeWeights = Array.Empty<float>();
			entity.Transmit(ETransmitType.ChangeMagicClothBlendWeight, changeMagicClothArgs);
			changeMagicClothArgs.Free();
		}
	}

	public void Evaluate(int frame)
	{
	}

	public void Stop()
	{
		AliveEntity entity = m_aliveEntity.GetEntity<AliveEntity>();
		if (entity != null)
		{
			ChangeMagicClothArgs changeMagicClothArgs = ClassManager.Get<ChangeMagicClothArgs>();
			changeMagicClothArgs.weight = 1f;
			changeMagicClothArgs.blendTime = m_data.blendTime;
			changeMagicClothArgs.clothTypeWeights = Array.Empty<float>();
			entity.Transmit(ETransmitType.ChangeMagicClothBlendWeight, changeMagicClothArgs);
			changeMagicClothArgs.Free();
		}
	}

	public void PreStop()
	{
	}
}
