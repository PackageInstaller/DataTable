using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CombatBloodUIController : UIControllerBase
{
	private CombatActorBloodUIController m_leftActorCtrl;

	private CombatActorBloodUIController m_rightActorCtrl;

	private CanvasGroup m_rootCanvasGroup;

	[AutoBind("./MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./MainRoot/Self/LeftRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_leftActorObject;

	[AutoBind("./MainRoot/Enemy/RightRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_rightActorObject;

	[AutoBind("./Event", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_combatEvent;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_combatState;

	[AutoBind("./CriticalDamage", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_criticalDamage;

	[AutoBind("./CriticalDamage/MainRoot/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_criticalDamageText;

	[AutoBind("./BrokenDamage", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_brokenDamage;

	[AutoBind("./BrokenDamage/MainRoot/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_brokenDamageText;

	[AutoBind("./NormalDamage", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_normalDamage;

	[AutoBind("./NormalDamage/MainRoot/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_normalDamageText;

	[AutoBind("./Restrained", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_restrainedDamage;

	[AutoBind("./Restrained/MainRoot/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_restrainedDamageText;

	[AutoBind("./Signal", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_rectSignalTrans;

	[AutoBind("./Signal", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_rectSignalUIState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Initialize();
		m_rectSignalTrans.SetActiveSafely(p2: false);
		HideUIPanel();
		m_rootCanvasGroup = gameObject.GetOrAddComponent<CanvasGroup>();
	}

	public override void Clear()
	{
		base.Clear();
		UnRegisterEvent();
		m_leftActorCtrl = null;
		m_rightActorCtrl = null;
	}

	public void ShowActorBattleInfo(BattleActorInfo p1, BattleActorInfo p2, int p3)
	{
		if (TeamUtility.IsFriendTeamType(p1.TeamType))
		{
			m_mainUIState.SetToUIStateExtra("OurAttack", p2: false, p3: false);
			m_leftActorCtrl.ActorInfo = p1;
			m_rightActorCtrl.ActorInfo = p2;
			ActorSkillBase actorSkillBase = p1._0024xub(p3);
			if (actorSkillBase != null)
			{
				m_leftActorCtrl.PropertyAdvantag = BattleHelper._0024Mvb(actorSkillBase, p2.BattleActor);
			}
			else
			{
				m_leftActorCtrl.PropertyAdvantag = BattleHelper._0024mvb(p1.ActorSign, p2.ActorSign);
			}
			if (p2.NormalSkill != null)
			{
				m_rightActorCtrl.PropertyAdvantag = BattleHelper._0024Mvb(p2.NormalSkill, p1.BattleActor);
			}
			else
			{
				m_rightActorCtrl.PropertyAdvantag = BattleHelper._0024mvb(p2.ActorSign, p1.ActorSign);
			}
		}
		else
		{
			m_mainUIState.SetToUIStateExtra("EnemyAttacked", p2: false, p3: false);
			m_rightActorCtrl.ActorInfo = p1;
			m_leftActorCtrl.ActorInfo = p2;
			ActorSkillBase actorSkillBase2 = p1._0024xub(p3);
			if (actorSkillBase2 != null)
			{
				m_rightActorCtrl.PropertyAdvantag = BattleHelper._0024Mvb(actorSkillBase2, p2.BattleActor);
			}
			else
			{
				m_rightActorCtrl.PropertyAdvantag = BattleHelper._0024mvb(p1.ActorSign, p2.ActorSign);
			}
			if (p2.NormalSkill != null)
			{
				m_leftActorCtrl.PropertyAdvantag = BattleHelper._0024Mvb(p2.NormalSkill, p1.BattleActor);
			}
			else
			{
				m_leftActorCtrl.PropertyAdvantag = BattleHelper._0024mvb(p2.ActorSign, p1.ActorSign);
			}
		}
		m_leftActorCtrl.UpdateActorInfo();
		m_rightActorCtrl.UpdateActorInfo();
		gameObject.SetActive(value: true);
	}

	public void HideUIPanel()
	{
		gameObject.SetActive(value: false);
	}

	private void Initialize()
	{
		m_leftActorCtrl = GameObjectUtility.AddControllerToGameObject<CombatActorBloodUIController>(m_leftActorObject);
		m_rightActorCtrl = GameObjectUtility.AddControllerToGameObject<CombatActorBloodUIController>(m_rightActorObject);
		RegisterEvent();
	}

	private void CombatBloodUIStateChange(bool p1)
	{
		m_mainUIState.SetToUIStateExtra(p1 ? "OurAttack" : "EnemyAttacked", p2: false, p3: false);
	}

	private void EventOnSkillAnnounceStart_3C()
	{
		m_rootCanvasGroup.alpha = 0f;
	}

	private void EventOnSkillAnnounceEnd_3C()
	{
		m_rootCanvasGroup.alpha = 1f;
	}

	private void EventOnSceneActorRiderShiChange(int p1)
	{
		if (m_leftActorCtrl != null && m_leftActorCtrl.ActorInfo != null && m_leftActorCtrl.ActorInfo.ActorId == p1)
		{
			m_leftActorCtrl.UpdateShiValue();
		}
		else
		{
			m_rightActorCtrl.UpdateShiValue();
		}
	}

	private void RegisterEvent()
	{
		Singleton<EventManager>.Instance._0024xob<BloodChangeWrap, bool>(EventID.CombatMultipleBloodChange, EventOnDisplayMultipleBloodChange);
		Singleton<EventManager>.Instance._0024xob<CombatActType, bool>(EventID.ActorInfo_OnCombatActName, EventOnDisplayCombatTransitionState);
		Singleton<EventManager>.Instance._0024Wob<bool>(EventID.CombatBloodPositionChange, CombatBloodUIStateChange);
		Singleton<EventManager>.Instance._0024wob(EventID.Battle_SkillAnnounceStart_3C, EventOnSkillAnnounceStart_3C);
		Singleton<EventManager>.Instance._0024wob(EventID.Battle_SkillAnnounceEnd_3C, EventOnSkillAnnounceEnd_3C);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.SceneActorRiderShiChange, EventOnSceneActorRiderShiChange);
	}

	private void UnRegisterEvent()
	{
		Singleton<EventManager>.Instance._0024Zob<BloodChangeWrap, bool>(EventID.CombatMultipleBloodChange, EventOnDisplayMultipleBloodChange);
		Singleton<EventManager>.Instance._0024Zob<CombatActType, bool>(EventID.ActorInfo_OnCombatActName, EventOnDisplayCombatTransitionState);
		Singleton<EventManager>.Instance._0024zob<bool>(EventID.CombatBloodPositionChange, CombatBloodUIStateChange);
		Singleton<EventManager>.Instance._0024Yob(EventID.Battle_SkillAnnounceStart_3C, EventOnSkillAnnounceStart_3C);
		Singleton<EventManager>.Instance._0024Yob(EventID.Battle_SkillAnnounceEnd_3C, EventOnSkillAnnounceEnd_3C);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.SceneActorRiderShiChange, EventOnSceneActorRiderShiChange);
	}

	private void EventOnDisplayCombatTransitionState(CombatActType p1, bool p2)
	{
		switch (p1)
		{
		case CombatActType.ChaseAct:
			m_combatEvent.SetToUIStateExtra(p2 ? "Chase" : "EnemyChase");
			break;
		case CombatActType.DoubleAct:
			m_combatEvent.SetToUIStateExtra(p2 ? "Combo" : "EnemyCombo");
			break;
		case CombatActType.FightBackFastAct:
			m_combatEvent.SetToUIStateExtra(p2 ? "FirstStrike" : "EnemyFirstStrike");
			break;
		case CombatActType.None:
			break;
		}
	}

	private void EventOnDisplayMultipleBloodChange(BloodChangeWrap p1, bool p2)
	{
		bool flag = m_leftActorCtrl != null && m_leftActorCtrl.ActorInfo != null && m_leftActorCtrl.ActorInfo.ActorId == p1.ActorId;
		if (p1.IsDodge && !p2)
		{
			m_combatState.SetToUIStateExtra(flag ? "LeftDodge" : "RightDodge");
			return;
		}
		if (flag)
		{
			m_leftActorCtrl.OnHit(p1);
		}
		else
		{
			m_rightActorCtrl.OnHit(p1);
		}
		if (!p2)
		{
			if (p1.IsCritical)
			{
				m_criticalDamageText.text = (p1.ShowBloodChange + p1.ShowShieldChange).ToString();
				m_criticalDamage.SetToUIStateExtra(flag ? "Our" : "Enemy");
			}
			else if (p1.Restraint > 0)
			{
				m_brokenDamageText.text = (p1.ShowBloodChange + p1.ShowShieldChange).ToString();
				m_brokenDamage.SetToUIStateExtra(flag ? "Our" : "Enemy");
			}
			else if (p1.Restraint < 0)
			{
				m_restrainedDamageText.text = (p1.ShowBloodChange + p1.ShowShieldChange).ToString();
				m_restrainedDamage.SetToUIStateExtra(flag ? "Our" : "Enemy");
			}
			else
			{
				m_normalDamageText.text = (p1.ShowBloodChange + p1.ShowShieldChange).ToString();
				m_normalDamage.SetToUIStateExtra(flag ? "Our" : "Enemy");
			}
		}
	}
}
