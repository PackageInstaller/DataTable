using System;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneActorOverride : BattleSceneActor
{
	private GameObject m_rootSceneObj;

	private BattleSceneMultiActor m_rootSceneActor;

	private BattleSceneActorOverrideConfig m_config;

	public override bool canPushBack => false;

	public override bool playDead
	{
		get
		{
			if (m_config != null)
			{
				return !m_config.useLayerMask;
			}
			return false;
		}
	}

	public int layerIndex
	{
		get
		{
			if (!(m_config != null))
			{
				return 0;
			}
			return m_config.layerIndex;
		}
	}

	public BattleSceneMultiActor rootSceneActor => m_rootSceneActor;

	public override void Initialize(BattleActorInfo p1, bool p2 = true)
	{
		m_config = GetComponent<BattleSceneActorOverrideConfig>();
		m_rootSceneObj = Singleton<BattleSceneManager>.Instance.GetSceneObj(m_config.sceneObjName);
		base.Initialize(p1, p2);
		if (m_rootSceneObj != null)
		{
			m_rootSceneActor = m_rootSceneObj.GetComponent<BattleSceneMultiActor>();
		}
		if (m_rootSceneActor != null)
		{
			if (m_config != null)
			{
				m_rootSceneActor.RegisterSceneActor(m_config.layerIndex, this);
			}
			SetClipOverrideName(AnimCtrl.normalIdleClipName, EIdleOverridePriority.OverrideActor, m_rootSceneActor.GetInitClipName(AnimCtrl.normalIdleClipName));
			SetClipOverrideName(AnimCtrl.combatIdleClipName, EIdleOverridePriority.OverrideActor, m_rootSceneActor.GetInitClipName(AnimCtrl.combatIdleClipName));
			if (!m_config.useLayerMask)
			{
				m_rootSceneActor.ResetDeadPerformance(layerIndex);
			}
		}
	}

	protected override void InitDramaContainer()
	{
		DramaContainer = InitDramaContainer(gameObject, m_rootSceneObj);
	}

	protected override AnimController CreateAnimController()
	{
		if (m_rootSceneObj != null)
		{
			Animator component = m_rootSceneObj.GetComponent<Animator>();
			if (component != null)
			{
				if (m_config.useLayerMask)
				{
					component.SetActiveSafely(p2: false);
					component.SetActiveSafely(p2: true);
				}
				return new AnimControllerOverride(component, m_config);
			}
		}
		return base.CreateAnimController();
	}

	public void PlayDeadPerformance(bool p1, Action p2)
	{
		if (m_rootSceneActor != null)
		{
			m_rootSceneActor.PlayDeadPerformance(layerIndex, p1, p2);
		}
	}
}
