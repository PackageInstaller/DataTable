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

	public void UpdateRole(int _1, int _1, bool _1)
	{
		if (_1 <= 0)
		{
			ClearRole();
		}
		else
		{
			if (m_charId == _1)
			{
				return;
			}
			ClearRole();
			m_actor = SceneActorUtility.CreateNormalSceneActor(_1, 0, _1, transform, _1);
			m_charId = _1;
			m_slotSetting = gameObject.GetComponent<PeakArenaResultSlotSetting>();
			m_animator = m_actor.GetComponent<Animator>();
			if (!(m_slotSetting != null) || !(m_animator != null))
			{
				return;
			}
			if (!string.IsNullOrEmpty(m_slotSetting.OverrideClipName))
			{
				AnimationClip animationClipFromMotions = GetAnimationClipFromMotions(_1, _1, m_slotSetting.OverrideClipName, _1, out m_voice, out var _2);
				if (animationClipFromMotions != null)
				{
					SetupAnimatorOverride(m_animator, m_slotSetting.Animation, animationClipFromMotions, _2);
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

	private AnimationClip GetAnimationClipFromMotions(int _1, int _1, string _1, bool _1, out string _1, out AnimationClip _1)
	{
		_1 = string.Empty;
		_1 = null;
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1);
		if (configDataCharacterShowInfo == null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			if (configDataCharacterInfo != null)
			{
				configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			}
		}
		if (_1 && configDataCharacterShowInfo != null && configDataCharacterShowInfo.CharacterIDInDoor > 0)
		{
			configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterShowInfo.CharacterIDInDoor) ?? configDataCharacterShowInfo;
		}
		if (configDataCharacterShowInfo == null || string.IsNullOrEmpty(configDataCharacterShowInfo.MotionSettingPath))
		{
			return null;
		}
		_1 = configDataCharacterShowInfo.SelectAnnounceVoice;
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
					_1 = animationClip2;
				}
				if (animationClip2.name == _1)
				{
					animationClip = animationClip2;
				}
				if (animationClip != null && _1 != null)
				{
					return animationClip;
				}
			}
		}
		return animationClip;
	}

	private void SetupAnimatorOverride(Animator _1, string _1, AnimationClip _1, AnimationClip _1)
	{
		RuntimeAnimatorController runtimeAnimatorController = _1.runtimeAnimatorController;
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
			animatorOverrideController2.set_Item(_1, _1);
			animatorOverrideController2.set_Item("NormalIdle", _1);
			if (_1.runtimeAnimatorController != animatorOverrideController2)
			{
				_1.runtimeAnimatorController = animatorOverrideController2;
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
