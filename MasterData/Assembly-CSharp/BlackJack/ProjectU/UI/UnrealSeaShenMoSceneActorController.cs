using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnrealSeaShenMoSceneActorController
{
	private List<ParticleSystem> m_particleSystem = new List<ParticleSystem>();

	private Dictionary<string, bool> m_fxAlphaEnableDic = new Dictionary<string, bool>();

	private Dictionary<string, List<float>> m_fxAlphaValueDic = new Dictionary<string, List<float>>();

	private Animator m_animator;

	private string m_stateName = "NormalIdle";

	protected AnimatorOverrideController m_animOverCtrl;

	protected RuntimeAnimatorController m_initAnimOverCtrl;

	private List<KeyValuePair<AnimationClip, AnimationClip>> m_initOverrideList = new List<KeyValuePair<AnimationClip, AnimationClip>>();

	public int ActorId { get; private set; }

	public string Animation { get; private set; }

	public string PosName { get; private set; }

	public NormalSceneActor Actor { get; private set; }

	public UnrealSeaShenMoSceneActorController(ShenMoActorInfo p1, NormalSceneActor p2)
	{
		ActorId = p1.ActorId;
		Animation = p1.Animation;
		PosName = p1.PosName;
		Actor = p2;
		m_animator = Actor.gameObject.GetComponent<Animator>();
		RuntimeAnimatorController runtimeAnimatorController = (m_initAnimOverCtrl = m_animator.runtimeAnimatorController);
		if (runtimeAnimatorController == null)
		{
			runtimeAnimatorController = AssetUtility.GetAsset<RuntimeAnimatorController>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Animation/CommonActorController.controller");
		}
		AnimatorOverrideController animatorOverrideController = runtimeAnimatorController as AnimatorOverrideController;
		if (animatorOverrideController != null)
		{
			m_initOverrideList.Clear();
			animatorOverrideController.GetOverrides(m_initOverrideList);
			m_animOverCtrl = new AnimatorOverrideController(animatorOverrideController.runtimeAnimatorController);
			m_animOverCtrl.ApplyOverrides(m_initOverrideList);
		}
		else
		{
			m_animOverCtrl = new AnimatorOverrideController(runtimeAnimatorController);
		}
		m_initOverrideList.Clear();
		m_animOverCtrl.GetOverrides(m_initOverrideList);
		bool flag = false;
		foreach (KeyValuePair<AnimationClip, AnimationClip> initOverride in m_initOverrideList)
		{
			if (initOverride.Key.name == m_stateName)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			m_stateName = "Camp_Idle";
		}
		if (m_animator.runtimeAnimatorController != m_animOverCtrl)
		{
			m_animator.runtimeAnimatorController = m_animOverCtrl;
		}
		m_fxAlphaValueDic.Clear();
		m_fxAlphaEnableDic.Clear();
		ParticleSystem[] componentsInChildren = Actor.GetComponentsInChildren<ParticleSystem>();
		m_particleSystem.AddRange(componentsInChildren);
		ParticleSystem[] array = componentsInChildren;
		foreach (ParticleSystem particleSystem in array)
		{
			m_fxAlphaValueDic.set_Item(particleSystem.gameObject.transform.name, new List<float>());
			ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particleSystem.colorOverLifetime;
			m_fxAlphaEnableDic.set_Item(particleSystem.gameObject.transform.name, colorOverLifetime.enabled);
			GradientAlphaKey[] alphaKeys = colorOverLifetime.color.gradient.alphaKeys;
			for (int j = 0; j < alphaKeys.Length; j++)
			{
				GradientAlphaKey gradientAlphaKey = alphaKeys[j];
				m_fxAlphaValueDic.get_Item(particleSystem.gameObject.transform.name).Add(gradientAlphaKey.alpha);
			}
		}
	}

	public void Reset()
	{
		ResetAlpha();
		m_animator.runtimeAnimatorController = m_initAnimOverCtrl;
	}

	public float Play(AnimationClip p1)
	{
		m_animOverCtrl.set_Item(m_stateName, p1);
		m_animator.Play(m_stateName);
		m_animator.Update(0f);
		return m_animator.GetCurrentAnimatorStateInfo(0).length * m_animator.speed / Time.timeScale;
	}

	public void ResetAlpha()
	{
		SetFxAlphaValue(1f);
	}

	public void SetFxAlphaValue(float p1)
	{
		foreach (ParticleSystem item in m_particleSystem)
		{
			ParticleSystem.ColorOverLifetimeModule colorOverLifetime = item.colorOverLifetime;
			colorOverLifetime.enabled = true;
			ParticleSystem.MinMaxGradient color = colorOverLifetime.color;
			GradientAlphaKey[] alphaKeys = color.gradient.alphaKeys;
			for (int i = 0; i < alphaKeys.Length; i++)
			{
				float valueSafely = m_fxAlphaValueDic.get_Item(item.transform.name).GetValueSafely(i, 0f);
				alphaKeys[i].alpha = Mathf.Clamp(p1, 0f, valueSafely);
			}
			color.gradient.alphaKeys = alphaKeys;
			colorOverLifetime.color = color;
			if (Math.Abs(p1 - 1f) < float.Epsilon)
			{
				colorOverLifetime.enabled = m_fxAlphaEnableDic.get_Item(item.gameObject.transform.name);
			}
		}
	}
}
