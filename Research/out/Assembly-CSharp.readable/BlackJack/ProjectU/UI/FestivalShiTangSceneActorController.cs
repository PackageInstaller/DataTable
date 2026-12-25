using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FestivalShiTangSceneActorController
{
	private CharacterMotionsSetting m_motions;

	private ShenMoActorInfo m_actorInfo;

	private UnrealSeaShenMoSceneActorController m_interalCtrl;

	public FestivalShiTangSceneActorController(ShenMoActorInfo p1, Transform p2)
	{
		m_actorInfo = p1;
		int actorId = p1.ActorId;
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(actorId);
		int ownerCharId = configDataCharacterShowInfo.OwnerCharId;
		int weaponGrade = GameStaticVar.playerContext.GetWeaponGrade(ownerCharId);
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(ownerCharId, weaponGrade, actorId, p2);
		normalSceneActor.transform.localPosition = Vector3.zero;
		m_interalCtrl = new UnrealSeaShenMoSceneActorController(p1, normalSceneActor);
		m_motions = AssetUtility.GetAsset<CharacterMotionsSetting>(configDataCharacterShowInfo.MotionSettingPath);
	}

	public void DespawnActor()
	{
		if (m_interalCtrl != null)
		{
			SetAlpha(1f);
			m_interalCtrl.Reset();
			SceneActorUtility.DespawnTransform(m_interalCtrl.Actor.transform);
		}
	}

	public void SetAlpha(float p1)
	{
		if (m_interalCtrl != null)
		{
			BattleSceneActorChangeMaterial[] componentsInChildren = m_interalCtrl.Actor.GetComponentsInChildren<BattleSceneActorChangeMaterial>();
			m_interalCtrl.SetFxAlphaValue(p1);
			BattleSceneActorChangeMaterial[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetTransparentAlpha(p1, p2: true);
			}
		}
	}

	public float PlayAnimation(string p1 = "")
	{
		if (string.IsNullOrEmpty(p1) && m_actorInfo != null)
		{
			p1 = m_actorInfo.Animation;
		}
		if (string.IsNullOrEmpty(p1))
		{
			return 0f;
		}
		if (null == m_motions)
		{
			return 0f;
		}
		AnimationClip animationClip = null;
		foreach (AnimationClip animationClip2 in m_motions.m_animationClips)
		{
			if (string.Compare(animationClip2.name, p1, ignoreCase: true) == 0)
			{
				animationClip = animationClip2;
				break;
			}
		}
		if (null == animationClip || m_interalCtrl == null)
		{
			return 0f;
		}
		return m_interalCtrl.Play(animationClip);
	}
}
