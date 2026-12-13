using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneMultiActor : SceneObjView
{
	public List<Transform> m_chestList = new List<Transform>();

	private Dictionary<int, SceneActorBase> m_actorMap = new Dictionary<int, SceneActorBase>();

	private List<AudioPlayUtility.AudioState> m_switchList = new List<AudioPlayUtility.AudioState>();

	private List<KeyValuePair<AnimationClip, AnimationClip>> m_initOverrideList = new List<KeyValuePair<AnimationClip, AnimationClip>>();

	private BattleSceneActorDeadPerformance m_deadPerformance;

	private RuntimeAnimatorController m_initCtrl;

	private AnimatorOverrideController m_animOverCtrl;

	private Animator m_animator;

	public Dictionary<int, SceneActorBase> actorMap => m_actorMap;

	public override void Init()
	{
		if (m_animator == null)
		{
			m_animator = GetComponent<Animator>();
		}
		if (m_animator == null)
		{
			return;
		}
		if (m_initCtrl == null)
		{
			m_initCtrl = m_animator.runtimeAnimatorController;
		}
		if (m_animOverCtrl == null)
		{
			AnimatorOverrideController animatorOverrideController = m_initCtrl as AnimatorOverrideController;
			if (animatorOverrideController != null)
			{
				m_initOverrideList.Clear();
				animatorOverrideController.GetOverrides(m_initOverrideList);
				m_animOverCtrl = new AnimatorOverrideController(animatorOverrideController.runtimeAnimatorController);
				foreach (KeyValuePair<AnimationClip, AnimationClip> initOverride in m_initOverrideList)
				{
					m_animOverCtrl.set_Item(initOverride.Key.name, initOverride.Value);
				}
			}
			else
			{
				m_animOverCtrl = new AnimatorOverrideController(m_initCtrl);
			}
			m_animator.runtimeAnimatorController = m_animOverCtrl;
		}
		if (m_deadPerformance == null)
		{
			m_deadPerformance = GetComponent<BattleSceneActorDeadPerformance>();
		}
		if (m_deadPerformance != null)
		{
			m_deadPerformance.Init();
		}
	}

	public string GetInitClipName(string _1)
	{
		foreach (KeyValuePair<AnimationClip, AnimationClip> initOverride in m_initOverrideList)
		{
			if (_1 == initOverride.Key.name)
			{
				if (initOverride.Value != null)
				{
					return initOverride.Value.name;
				}
				return string.Empty;
			}
		}
		return string.Empty;
	}

	public void PlayDeadPerformance(int _1, bool _1, Action _1)
	{
		bool flag = false;
		if (m_deadPerformance != null && m_actorMap.TryGetValue(_1, out var value))
		{
			m_deadPerformance.Play(value.ActorId, _1, _1);
			flag = true;
		}
		if (!flag)
		{
			_1?.Invoke();
		}
	}

	public void ResetDeadPerformance(int _1)
	{
		if (m_deadPerformance != null && m_actorMap.TryGetValue(_1, out var value))
		{
			m_deadPerformance.ResetState(value.ActorId);
		}
	}

	public override void ResetView()
	{
		if (!(m_animOverCtrl != null) || !(m_initCtrl as AnimatorOverrideController != null))
		{
			return;
		}
		foreach (KeyValuePair<AnimationClip, AnimationClip> initOverride in m_initOverrideList)
		{
			m_animOverCtrl.set_Item(initOverride.Key.name, initOverride.Value);
		}
	}

	public void RegisterSceneActor(int _1, SceneActorBase _1)
	{
		m_actorMap.set_Item(_1, _1);
		if (_1.BoneBinder != null)
		{
			_1.BoneBinder.Chest = m_chestList.GetValueSafely(_1);
		}
	}

	public void PlaySound(AnimationEvent _1)
	{
		int key = 0;
		if (m_actorMap.TryGetValue(key, out var value) && !value.AnimCtrl.IsInTransition(0))
		{
			m_switchList.Clear();
			m_switchList.Add(AudioPlayUtility.GetAudioState4ActorSign(value.BattleActorInfo.ActorSign));
			AudioPlayUtility.Play3DSound(_1.stringParameter, value.soundRoot, m_switchList);
		}
	}
}
