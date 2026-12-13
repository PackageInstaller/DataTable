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
		m_rectSignalTrans.SetActiveSafely(_1: false);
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

	public void ShowActorBattleInfo(BattleActorInfo _1, BattleActorInfo _1, int _1)
	{
		if (TeamUtility.IsFriendTeamType(_1.TeamType))
		{
			m_mainUIState.SetToUIStateExtra("OurAttack", false, false);
			m_leftActorCtrl.ActorInfo = _1;
			m_rightActorCtrl.ActorInfo = _1;
			ActorSkillBase actorSkillBase = _1._0024PTb(_1);
			if (actorSkillBase != null)
			{
				m_leftActorCtrl.PropertyAdvantag = BattleHelper._0024fUb(actorSkillBase, _1.BattleActor);
			}
			else
			{
				m_leftActorCtrl.PropertyAdvantag = BattleHelper._0024EUb(_1.ActorSign, _1.ActorSign);
			}
			if (_1.NormalSkill != null)
			{
				m_rightActorCtrl.PropertyAdvantag = BattleHelper._0024fUb(_1.NormalSkill, _1.BattleActor);
			}
			else
			{
				m_rightActorCtrl.PropertyAdvantag = BattleHelper._0024EUb(_1.ActorSign, _1.ActorSign);
			}
		}
		else
		{
			m_mainUIState.SetToUIStateExtra("EnemyAttacked", false, false);
			m_rightActorCtrl.ActorInfo = _1;
			m_leftActorCtrl.ActorInfo = _1;
			ActorSkillBase actorSkillBase2 = _1._0024PTb(_1);
			if (actorSkillBase2 != null)
			{
				m_rightActorCtrl.PropertyAdvantag = BattleHelper._0024fUb(actorSkillBase2, _1.BattleActor);
			}
			else
			{
				m_rightActorCtrl.PropertyAdvantag = BattleHelper._0024EUb(_1.ActorSign, _1.ActorSign);
			}
			if (_1.NormalSkill != null)
			{
				m_leftActorCtrl.PropertyAdvantag = BattleHelper._0024fUb(_1.NormalSkill, _1.BattleActor);
			}
			else
			{
				m_leftActorCtrl.PropertyAdvantag = BattleHelper._0024EUb(_1.ActorSign, _1.ActorSign);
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

	private void CombatBloodUIStateChange(bool _1)
	{
		m_mainUIState.SetToUIStateExtra(_1 ? "OurAttack" : "EnemyAttacked", false, false);
	}

	private void EventOnSkillAnnounceStart_3C()
	{
		m_rootCanvasGroup.alpha = 0f;
	}

	private void EventOnSkillAnnounceEnd_3C()
	{
		m_rootCanvasGroup.alpha = 1f;
	}

	private void EventOnSceneActorRiderShiChange(int _1)
	{
		if (m_leftActorCtrl != null && m_leftActorCtrl.ActorInfo != null && m_leftActorCtrl.ActorInfo.ActorId == _1)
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
		Singleton<EventManager>.Instance._0024rNb<BloodChangeWrap, bool>(EventID.CombatMultipleBloodChange, EventOnDisplayMultipleBloodChange);
		Singleton<EventManager>.Instance._0024rNb<CombatActType, bool>(EventID.ActorInfo_OnCombatActName, EventOnDisplayCombatTransitionState);
		Singleton<EventManager>.Instance._0024QNb<bool>(EventID.CombatBloodPositionChange, CombatBloodUIStateChange);
		Singleton<EventManager>.Instance._0024qNb(EventID.Battle_SkillAnnounceStart_3C, EventOnSkillAnnounceStart_3C);
		Singleton<EventManager>.Instance._0024qNb(EventID.Battle_SkillAnnounceEnd_3C, EventOnSkillAnnounceEnd_3C);
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.SceneActorRiderShiChange, EventOnSceneActorRiderShiChange);
	}

	private void UnRegisterEvent()
	{
		Singleton<EventManager>.Instance._0024TNb<BloodChangeWrap, bool>(EventID.CombatMultipleBloodChange, EventOnDisplayMultipleBloodChange);
		Singleton<EventManager>.Instance._0024TNb<CombatActType, bool>(EventID.ActorInfo_OnCombatActName, EventOnDisplayCombatTransitionState);
		Singleton<EventManager>.Instance._0024tNb<bool>(EventID.CombatBloodPositionChange, CombatBloodUIStateChange);
		Singleton<EventManager>.Instance._0024SNb(EventID.Battle_SkillAnnounceStart_3C, EventOnSkillAnnounceStart_3C);
		Singleton<EventManager>.Instance._0024SNb(EventID.Battle_SkillAnnounceEnd_3C, EventOnSkillAnnounceEnd_3C);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.SceneActorRiderShiChange, EventOnSceneActorRiderShiChange);
	}

	private void EventOnDisplayCombatTransitionState(CombatActType _1, bool _1)
	{
		switch (_1)
		{
		case CombatActType.ChaseAct:
			m_combatEvent.SetToUIStateExtra(_1 ? "Chase" : "EnemyChase");
			break;
		case CombatActType.DoubleAct:
			m_combatEvent.SetToUIStateExtra(_1 ? "Combo" : "EnemyCombo");
			break;
		case CombatActType.FightBackFastAct:
			m_combatEvent.SetToUIStateExtra(_1 ? "FirstStrike" : "EnemyFirstStrike");
			break;
		case CombatActType.None:
			break;
		}
	}

	private void EventOnDisplayMultipleBloodChange(BloodChangeWrap _1, bool _1)
	{
		bool flag = m_leftActorCtrl != null && m_leftActorCtrl.ActorInfo != null && m_leftActorCtrl.ActorInfo.ActorId == _1.ActorId;
		if (_1.IsDodge && !_1)
		{
			m_combatState.SetToUIStateExtra(flag ? "LeftDodge" : "RightDodge");
			return;
		}
		if (flag)
		{
			m_leftActorCtrl.OnHit(_1);
		}
		else
		{
			m_rightActorCtrl.OnHit(_1);
		}
		if (!_1)
		{
			if (_1.IsCritical)
			{
				m_criticalDamageText.text = (_1.ShowBloodChange + _1.ShowShieldChange).ToString();
				m_criticalDamage.SetToUIStateExtra(flag ? "Our" : "Enemy");
			}
			else if (_1.Restraint > 0)
			{
				m_brokenDamageText.text = (_1.ShowBloodChange + _1.ShowShieldChange).ToString();
				m_brokenDamage.SetToUIStateExtra(flag ? "Our" : "Enemy");
			}
			else if (_1.Restraint < 0)
			{
				m_restrainedDamageText.text = (_1.ShowBloodChange + _1.ShowShieldChange).ToString();
				m_restrainedDamage.SetToUIStateExtra(flag ? "Our" : "Enemy");
			}
			else
			{
				m_normalDamageText.text = (_1.ShowBloodChange + _1.ShowShieldChange).ToString();
				m_normalDamage.SetToUIStateExtra(flag ? "Our" : "Enemy");
			}
		}
	}
}
