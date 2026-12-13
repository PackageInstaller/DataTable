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

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_battleSceneBloodUIController = GameObjectUtility.AddControllerToGameObject<BattleSceneBloodUIController>(m_sceneBloodRoot);
		m_announceUIController = GameObjectUtility.AddControllerToGameObject<BattleSceneSkillAnnounceUIController>(m_headAnnounceRoot);
		m_sceneDamageUIController = GameObjectUtility.AddControllerToGameObject<BattleSceneBloodDamageUIController>(m_sceneDamageRoot);
		Singleton<EventManager>.Instance._0024QNb<ActorDamageParam>(EventID.SceneBloodValueChange, EventOnSceneBloodChange);
	}

	public override void Clear()
	{
		base.Clear();
		Singleton<EventManager>.Instance._0024tNb<ActorDamageParam>(EventID.SceneBloodValueChange, EventOnSceneBloodChange);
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

	public void ShowOrHideActorSignState(bool _1, BattleActorInfo _1 = null, List<BattleGridInfo4Select> _1 = null, int _1 = -1)
	{
		m_battleSceneBloodUIController.ShowOrHideActorSignState(_1, _1, _1, _1);
	}

	public void ShowOrHideSceneBloodWithBattleEvent(bool _1, List<int> _1 = null)
	{
		m_battleSceneBloodUIController.ShowOrHideSceneBloodWithBattleEvent(_1, _1);
	}

	public void ShowAnnounce(int _1, EAnnounceType _1, int _1, int _1, Action _1 = null)
	{
		Action action = () =>
		{
			if (_1 != null)
			{
				_1();
			}
		};
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1);
		if (m_announceUIController != null && sceneActor != null)
		{
			m_announceUIController.ShowAnnounce(sceneActor, _1, _1, _1, action);
		}
		else
		{
			action();
		}
	}

	public void PlayScreenEffect(int _1, bool _1 = false)
	{
		if (_1 == 0)
		{
			foreach (Transform screenEffect in m_screenEffectList)
			{
				Singleton<ParticleManager>.Instance._0024COb(screenEffect);
			}
			m_screenEffectList.Clear();
			return;
		}
		Transform item = Singleton<ParticleManager>.Instance._0024BOb(new EfxOptions
		{
			EfxId = _1,
			Offset = Vector3.zero,
			Parent = m_screenEffectRoot,
			AutoRelease = !_1
		});
		if (_1)
		{
			m_screenEffectList.Add(item);
		}
	}

	public void ShowOrHideScreenEffect(bool _1)
	{
		foreach (Transform screenEffect in m_screenEffectList)
		{
			screenEffect.SetActiveSafely(_1);
		}
	}

	private void EventOnSceneBloodChange(ActorDamageParam _1)
	{
		if (!BattleUITask.IsShowBattleCombatUI())
		{
			if (_1.m_damageType == ActorDamageParam.DamageType.Exp)
			{
				m_sceneDamageUIController.ShowDamageText(_1);
			}
			else if (m_battleSceneBloodUIController.GetBloodSceneActorShowState(_1.m_actorId) && !_1.m_disableDamageNum && BattleSceneActorManager.Instance.GetSceneActor(_1.m_actorId) != null)
			{
				m_sceneDamageUIController.ShowDamageText(_1);
			}
		}
	}
}
