using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DamageText : IClass
{
	private bool m_complete;

	public float disappearTime { get; private set; }

	public RenderDamageText renderText { get; private set; }

	public double addTimer { get; private set; }

	public int receiverEntityId { get; private set; }

	public int damageConfigId { get; private set; }

	public DamageTextAnimationRuntimeBakedConfig damageTextAnimationRuntimeBakedConfig { get; private set; }

	public int priority { get; private set; }

	public float scaleTimer { get; private set; }

	public bool complete
	{
		get
		{
			return m_complete;
		}
		set
		{
			m_complete = value;
		}
	}

	public int textCount
	{
		get
		{
			if (renderText == null)
			{
				return 0;
			}
			return renderText.textCount;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnUpdate(float deltaTime)
	{
		if (m_complete)
		{
			return;
		}
		m_complete = disappearTime <= 0f;
		if (m_complete)
		{
			return;
		}
		DamageTextDistribution damageTextDistributionInfo = DamageTextDistributionUtil.GetDamageTextDistributionInfo(damageConfigId);
		if (damageTextDistributionInfo != null)
		{
			DamageText lastDamageText = damageTextDistributionInfo.GetLastDamageText(receiverEntityId);
			if (lastDamageText != null && lastDamageText.objIndex != objIndex && damageTextAnimationRuntimeBakedConfig.time - disappearTime >= scaleTimer)
			{
				deltaTime *= damageTextAnimationRuntimeBakedConfig.damageTextDistributionInfo.scaleTimeSpeed;
			}
		}
		disappearTime -= deltaTime;
		if (disappearTime <= 0f)
		{
			disappearTime = 0f;
		}
		UpdateRender(disappearTime);
	}

	public void Stop()
	{
	}

	public void Set(DamageTextData damageTextData)
	{
		complete = false;
		damageTextAnimationRuntimeBakedConfig = damageTextData.animationRuntimeBakedConfig;
		priority = damageTextData.priority;
		m_complete = false;
		addTimer = Time.time;
		receiverEntityId = damageTextData.receiverEntityId;
		disappearTime = damageTextAnimationRuntimeBakedConfig.time;
		damageConfigId = damageTextAnimationRuntimeBakedConfig.id;
		scaleTimer = damageTextAnimationRuntimeBakedConfig.time * (damageTextAnimationRuntimeBakedConfig.damageTextDistributionInfo.scaleTimePer / 100f);
		renderText = ClassManager.Get<RenderDamageText>();
		renderText.Set(damageTextData);
		DamageTextDistributionUtil.GetDamageTextDistributionInfo(damageConfigId).AddNextDamageText(this);
	}

	public void OnReset()
	{
		complete = false;
		if (renderText != null)
		{
			ClassManager.Free(renderText);
			renderText = null;
		}
		DamageTextDistributionUtil.GetDamageTextDistributionInfo(damageConfigId).RemoveDamageText(this);
		damageConfigId = 0;
		receiverEntityId = 0;
		addTimer = 0.0;
		damageTextAnimationRuntimeBakedConfig = null;
	}

	private void UpdateRender(float disappearTime)
	{
		renderText?.Render(disappearTime);
	}
}
