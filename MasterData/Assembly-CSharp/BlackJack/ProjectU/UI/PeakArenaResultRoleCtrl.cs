using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaResultRoleCtrl : UIControllerBase
{
	private NormalSceneActor m_actor;

	private Animator m_animator;

	private int m_charId;

	private Transform m_hubTransform;

	private RuntimeAnimatorController m_initAnimController;

	private string m_voice;

	private PeakArenaResultSlotSetting m_slotSetting;

	public void UpdateRole(int p1, int p2, bool p3)
	{
		if (p1 <= 0)
		{
			ClearRole();
		}
		else
		{
			if (m_charId == p1)
			{
				return;
			}
			ClearRole();
			m_actor = SceneActorUtility.CreateNormalSceneActor(p1, 0, p2, transform, p3);
			m_charId = p1;
			m_slotSetting = gameObject.GetComponent<PeakArenaResultSlotSetting>();
			m_animator = m_actor.GetComponent<Animator>();
			if (!(m_slotSetting != null) || !(m_animator != null))
			{
				return;
			}
			if (!string.IsNullOrEmpty(m_slotSetting.OverrideClipName))
			{
				AnimationClip animationClipFromMotions = GetAnimationClipFromMotions(p1, p2, m_slotSetting.OverrideClipName, p3, out m_voice, out var p4);
				if (animationClipFromMotions != null)
				{
					SetupAnimatorOverride(m_animator, m_slotSetting.Animation, animationClipFromMotions, p4);
					return;
				}
			}
			m_animator.Play(m_slotSetting.Animation);
			m_animator.Update(0f);
		}
	}

	public void PlayAnimation()
	{
		AudioPlayUtility.Play3DSound(m_voice, m_actor.gameObject);
		AnimatorStateInfo currentAnimatorStateInfo = m_animator.GetCurrentAnimatorStateInfo(0);
		m_animator.SetBool("IsInCombat", value: true);
		m_animator.Play(m_slotSetting.Animation);
		m_animator.Update(0f);
		float time = currentAnimatorStateInfo.length * m_animator.speed / Time.timeScale;
		Invoke("SetToNormalClip", time);
	}

	private void SetToNormalClip()
	{
		m_animator.SetBool("IsInCombat", value: false);
		m_animator.Update(0f);
	}

	private AnimationClip GetAnimationClipFromMotions(int p1, int p2, string p3, bool p4, out string p5, out AnimationClip p6)
	{
		p5 = string.Empty;
		p6 = null;
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(p2);
		if (configDataCharacterShowInfo == null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
			if (configDataCharacterInfo != null)
			{
				configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			}
		}
		if (p4 && configDataCharacterShowInfo != null && configDataCharacterShowInfo.CharacterIDInDoor > 0)
		{
			configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterShowInfo.CharacterIDInDoor) ?? configDataCharacterShowInfo;
		}
		if (configDataCharacterShowInfo == null || string.IsNullOrEmpty(configDataCharacterShowInfo.MotionSettingPath))
		{
			return null;
		}
		p5 = configDataCharacterShowInfo.SelectAnnounceVoice;
		CharacterMotionsSetting asset = AssetUtility.GetAsset<CharacterMotionsSetting>(configDataCharacterShowInfo.MotionSettingPath);
		if (asset == null || asset.m_animationClips == null)
		{
			return null;
		}
		AnimationClip animationClip = null;
		foreach (AnimationClip animationClip2 in asset.m_animationClips)
		{
			if (!(animationClip2 == null))
			{
				if (animationClip2.name == "NormalIdle")
				{
					p6 = animationClip2;
				}
				if (animationClip2.name == p3)
				{
					animationClip = animationClip2;
				}
				if (animationClip != null && p6 != null)
				{
					return animationClip;
				}
			}
		}
		return animationClip;
	}

	private void SetupAnimatorOverride(Animator p1, string p2, AnimationClip p3, AnimationClip p4)
	{
		RuntimeAnimatorController runtimeAnimatorController = p1.runtimeAnimatorController;
		if (!(runtimeAnimatorController == null))
		{
			RuntimeAnimatorController asset = AssetUtility.GetAsset<RuntimeAnimatorController>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/Animation/CommonActorController.controller");
			AnimatorOverrideController animatorOverrideController = asset as AnimatorOverrideController;
			AnimatorOverrideController animatorOverrideController2;
			if (animatorOverrideController != null)
			{
				List<KeyValuePair<AnimationClip, AnimationClip>> overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();
				animatorOverrideController.GetOverrides(overrides);
				animatorOverrideController2 = new AnimatorOverrideController(animatorOverrideController.runtimeAnimatorController);
				animatorOverrideController2.ApplyOverrides(overrides);
			}
			else
			{
				animatorOverrideController2 = new AnimatorOverrideController(asset);
			}
			animatorOverrideController2.set_Item(p2, p3);
			animatorOverrideController2.set_Item("NormalIdle", p4);
			if (p1.runtimeAnimatorController != animatorOverrideController2)
			{
				p1.runtimeAnimatorController = animatorOverrideController2;
			}
			m_initAnimController = runtimeAnimatorController;
		}
	}

	private void ResetAnimController()
	{
		if (m_animator != null && m_initAnimController != null)
		{
			m_animator.runtimeAnimatorController = m_initAnimController;
			m_animator.Update(0f);
		}
	}

	public void ClearRole()
	{
		if (m_actor != null)
		{
			ResetAnimController();
			m_actor.UnInitialize();
			SceneActorUtility.DespawnTransform(m_actor.transform);
			m_actor = null;
		}
		CancelInvoke("SetToNormalClip");
		m_charId = 0;
		m_initAnimController = null;
	}

	public Transform GetHubTransform()
	{
		if (m_hubTransform == null)
		{
			Transform transform = base.transform.Find("HudRoot");
			if (transform == null)
			{
				GameObject gameObject = GameObjectUtility.FindChildGameObject_R(base.gameObject, "HudRoot");
				if (gameObject != null)
				{
					transform = gameObject.transform;
				}
			}
			m_hubTransform = ((transform != null) ? transform : base.transform);
		}
		return m_hubTransform;
	}

	public override void Clear()
	{
		ClearRole();
		base.Clear();
	}
}
