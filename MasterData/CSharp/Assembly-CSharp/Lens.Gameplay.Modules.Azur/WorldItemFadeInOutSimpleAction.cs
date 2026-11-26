using Azur.Gameplay.Core.Play;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemFadeInOutSimpleAction : WorldItemSimpleActionBase<WorldItemFadeInOutSimpleActionConfig>
{
	[SerializeField]
	private Renderer m_Renderer;

	private MaterialPropertyBlock m_PropertyBlock;

	private OnTimer m_UpdateAction;

	private int m_TimerId;

	private float m_CurrentTimer;

	private float m_Duration;

	private bool m_IsFadeIn;

	protected override void OnExecute(WorldItemFadeInOutSimpleActionConfig config)
	{
		if ((bool)m_Renderer)
		{
			if (m_PropertyBlock == null)
			{
				m_PropertyBlock = new MaterialPropertyBlock();
			}
			RegisterUpdate(config.duration, config.isFadeIn);
			if (config.isFadeIn)
			{
				SetGameObjectActive(active: true);
			}
		}
	}

	private void OnDestroy()
	{
		DeregisterUpdate();
	}

	private void OnDisable()
	{
		DeregisterUpdate();
	}

	private void RegisterUpdate(float duration, bool isFadeIn)
	{
		DeregisterUpdate();
		m_IsFadeIn = isFadeIn;
		if (duration <= 0f)
		{
			duration = 1f;
		}
		m_CurrentTimer = duration;
		m_Duration = duration;
		if (m_UpdateAction == null)
		{
			m_UpdateAction = OnUpdate;
		}
		m_TimerId = AzurWorld.Instance.worldTimer.Repeat(m_UpdateAction, 0.001f);
	}

	private void DeregisterUpdate()
	{
		if (m_TimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_TimerId);
			m_TimerId = 0;
		}
	}

	private void OnUpdate(float deltaTime)
	{
		if (m_TimerId == 0)
		{
			return;
		}
		if (m_CurrentTimer <= 0f)
		{
			DeregisterUpdate();
			if (!m_IsFadeIn)
			{
				SetGameObjectActive(active: false);
			}
			return;
		}
		float t = m_CurrentTimer / m_Duration;
		float num = Mathf.Lerp(0f, 1f, t);
		if (m_IsFadeIn)
		{
			num = 1f - num;
		}
		SetFadeValue(num);
		m_CurrentTimer -= deltaTime;
	}

	private void SetFadeValue(float value)
	{
		m_Renderer.AZGetPropertyBlock("WorldItemFadeInOutSimpleAction", m_PropertyBlock);
		EffectUtility.SetFadeClip(m_PropertyBlock, value);
		EffectUtility.SetFadeControl(m_PropertyBlock, value);
		m_Renderer.AZSetPropertyBlock("WorldItemFadeInOutSimpleAction", m_PropertyBlock);
	}

	private void SetGameObjectActive(bool active)
	{
		m_Renderer.gameObject.SetActive(active);
	}
}
