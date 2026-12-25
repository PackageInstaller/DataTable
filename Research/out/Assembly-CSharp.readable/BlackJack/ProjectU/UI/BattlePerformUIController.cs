using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattlePerformUIController : UIControllerBase
{
	private readonly List<Transform> m_screenEffectList = new List<Transform>();

	private BattleSceneBloodUIController m_battleSceneBloodUIController;

	private BattleSceneSkillAnnounceUIController m_announceUIController;

	private BattleSceneBloodDamageUIController m_sceneDamageUIController;

	[AutoBind("./ScreenEffectRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_screenEffectRoot;

	[AutoBind("./SceneBloodRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_sceneBloodRoot;

	[AutoBind("./SkillAnnounceRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_headAnnounceRoot;

	[AutoBind("./SceneDamageRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_sceneDamageRoot;

	public Transform ScreenEffectRoot => m_screenEffectRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_battleSceneBloodUIController = GameObjectUtility.AddControllerToGameObject<BattleSceneBloodUIController>(m_sceneBloodRoot);
		m_announceUIController = GameObjectUtility.AddControllerToGameObject<BattleSceneSkillAnnounceUIController>(m_headAnnounceRoot);
		m_sceneDamageUIController = GameObjectUtility.AddControllerToGameObject<BattleSceneBloodDamageUIController>(m_sceneDamageRoot);
		Singleton<EventManager>.Instance._0024Wob<ActorDamageParam>(EventID.SceneBloodValueChange, EventOnSceneBloodChange);
	}

	public override void Clear()
	{
		base.Clear();
		Singleton<EventManager>.Instance._0024zob<ActorDamageParam>(EventID.SceneBloodValueChange, EventOnSceneBloodChange);
		if (m_battleSceneBloodUIController != null)
		{
			m_battleSceneBloodUIController.Clear();
		}
		if (m_announceUIController != null)
		{
			m_announceUIController.Clear();
		}
		if (m_sceneDamageUIController != null)
		{
			m_sceneDamageUIController.Clear();
		}
		PlayScreenEffect(0);
	}

	public void ShowOrHideActorSignState(bool p1, BattleActorInfo p2 = null, List<BattleGridInfo4Select> p3 = null, int p4 = -1)
	{
		m_battleSceneBloodUIController.ShowOrHideActorSignState(p1, p2, p3, p4);
	}

	public void ShowOrHideSceneBloodWithBattleEvent(bool p1, List<int> p2 = null)
	{
		m_battleSceneBloodUIController.ShowOrHideSceneBloodWithBattleEvent(p1, p2);
	}

	public void ShowAnnounce(int p1, EAnnounceType p2, int p3, int p4, Action p5 = null)
	{
		Action action = () =>
		{
			if (p5 != null)
			{
				p5();
			}
		};
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1);
		if (m_announceUIController != null && sceneActor != null)
		{
			m_announceUIController.ShowAnnounce(sceneActor, p2, p3, p4, action);
		}
		else
		{
			action();
		}
	}

	public void PlayScreenEffect(int p1, bool p2 = false)
	{
		if (p1 == 0)
		{
			foreach (Transform screenEffect in m_screenEffectList)
			{
				Singleton<ParticleManager>.Instance._0024Ipb(screenEffect);
			}
			m_screenEffectList.Clear();
			return;
		}
		Transform item = Singleton<ParticleManager>.Instance._0024Hpb(new EfxOptions
		{
			EfxId = p1,
			Offset = Vector3.zero,
			Parent = m_screenEffectRoot,
			AutoRelease = !p2
		});
		if (p2)
		{
			m_screenEffectList.Add(item);
		}
	}

	public void ShowOrHideScreenEffect(bool p1)
	{
		foreach (Transform screenEffect in m_screenEffectList)
		{
			screenEffect.SetActiveSafely(p1);
		}
	}

	private void EventOnSceneBloodChange(ActorDamageParam p1)
	{
		if (!BattleUITask.IsShowBattleCombatUI())
		{
			if (p1.m_damageType == ActorDamageParam.DamageType.Exp)
			{
				m_sceneDamageUIController.ShowDamageText(p1);
			}
			else if (m_battleSceneBloodUIController.GetBloodSceneActorShowState(p1.m_actorId) && !p1.m_disableDamageNum && BattleSceneActorManager.Instance.GetSceneActor(p1.m_actorId) != null)
			{
				m_sceneDamageUIController.ShowDamageText(p1);
			}
		}
	}
}
