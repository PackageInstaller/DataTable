using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicBase.Battle.Process;
using ProjectU.LogicBase.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleCombatUIController : UIControllerBase
{
	private BattleActorInfo m_leftActor;

	private BattleActorInfo m_leftActorHelper;

	private BattleActorInfo m_rightActor;

	private BattleActorInfo m_rightActorHelper;

	private CombatActorUIController m_leftCtrl;

	private CombatActorUIController m_rightCtrl;

	private CooperateStateType m_leftCooperateStateType;

	private CooperateStateType m_rightCooperateStateType;

	private BattleActorInfo m_attacker;

	private BattleActorInfo m_defender;

	public bool m_isOpened;

	private bool m_startCombat;

	private int m_timerId;

	private Action EventOnConfirmButtonClick;

	private Action EventOnCancelButtonClick;

	private float m_attackAnimationEarlyEndTime = 0.2f;

	[Header("攻击Spine之后，拉屏之前的延迟时间")]
	public float m_skillPullScreenDelayStartTime = 0.4f;

	[Header("攻击Spine之后，3C拉屏之前的延迟时间")]
	public float m_skillPullScreen3CDelayStartTime = 0.2f;

	private float m_stageAnnounceValidTime = 0.5f;

	private bool m_isNormalSkill;

	private int m_skillId;

	private CanvasGroup m_rootCanvasGroup;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIController;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_buttonGroup;

	[AutoBind("./ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_confirmButton;

	[AutoBind("./ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_cancelButton;

	[AutoBind("./MainRoot/Self", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_self;

	[AutoBind("./MainRoot/Enemy", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_enemy;

	[AutoBind("./EventTriggerRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_eventTriggerUIState;

	[AutoBind("./MainRoot/CoverGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_battleText;

	[AutoBind("./MoveDown", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_moveDownState;

	[AutoBind("./SpineAttack", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_hitSpineAnimation;

	[AutoBind("./Char/CombatChar0", AutoBindAttribute.InitState.NotInit, false)]
	protected FlatActorWrap m_leftSpineActor;

	[AutoBind("./Char/CombatChar1", AutoBindAttribute.InitState.NotInit, false)]
	protected FlatActorWrap m_rightSpineActor;

	public bool IsConfirmingSkill { get; private set; }

	public event Action<bool> EventOnOpenStateChanged;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rootCanvasGroup = gameObject.GetOrAddComponent<CanvasGroup>();
		RegisterEvent();
		SetButtonClickListener("m_cancelButton", OnCancelButtonClick);
		SetButtonClickListener("m_confirmButton", OnConfirmButtonClick);
		m_leftCtrl = GameObjectUtility.AddControllerToGameObject<CombatActorUIController>(m_self);
		m_rightCtrl = GameObjectUtility.AddControllerToGameObject<CombatActorUIController>(m_enemy);
		m_mainUIController.SetToUIStateExtra("Close1", p2: true);
	}

	public override void Clear()
	{
		base.Clear();
		UnRegisterEvent();
	}

	private void RegisterEvent()
	{
		Singleton<EventManager>.Instance._0024xob<ActionProcess, Action>(EventID.CombatUIShowDetail, EventOnShowCombatDetail);
		Singleton<EventManager>.Instance._0024xob<int, int>(EventID.CombatUIProtect, EventOnCombatUIProtect);
		Singleton<EventManager>.Instance._0024wob(EventID.Battle_SkillAnnounceStart_3C, EventOnSkillAnnounceStart_3C);
		Singleton<EventManager>.Instance._0024wob(EventID.Battle_SkillAnnounceEnd_3C, EventOnSkillAnnounceEnd_3C);
	}

	private void UnRegisterEvent()
	{
		Singleton<EventManager>.Instance._0024Zob<ActionProcess, Action>(EventID.CombatUIShowDetail, EventOnShowCombatDetail);
		Singleton<EventManager>.Instance._0024Zob<int, int>(EventID.CombatUIProtect, EventOnCombatUIProtect);
		Singleton<EventManager>.Instance._0024Yob(EventID.Battle_SkillAnnounceStart_3C, EventOnSkillAnnounceStart_3C);
		Singleton<EventManager>.Instance._0024Yob(EventID.Battle_SkillAnnounceEnd_3C, EventOnSkillAnnounceEnd_3C);
	}

	public void UpdateAndShowInfo(BattleActorInfo p1, BattleActorInfo p2, BattleActorInfo p3, BattleActorInfo p4, int p5, Action p6, Action p7, bool p8 = true)
	{
		EventOnConfirmButtonClick = p6;
		EventOnCancelButtonClick = p7;
		m_attacker = p1;
		m_defender = p3;
		m_skillId = p5;
		m_isNormalSkill = p1.NormalSkillId == p5;
		ActorSkillBase attackerSkill = p1.BattleActor._0024piC(p5);
		int num = BattleHelper._0024Mvb(attackerSkill, p3.BattleActor);
		string p9;
		if (TeamUtility.IsFriendTeamType(p1.TeamType))
		{
			m_leftActor = p1;
			m_leftActorHelper = p2;
			m_rightActor = p3;
			m_rightActorHelper = p4;
			m_leftCooperateStateType = CooperateStateType.Attack;
			m_rightCooperateStateType = CooperateStateType.Guard;
			if (p8)
			{
				if (num != 0)
				{
					p9 = ((num > 0) ? "ShowSelfAdvantage1" : "ShowSelfInferiority1");
				}
				else
				{
					p9 = "ShowSame1";
				}
			}
			else if (num != 0)
			{
				p9 = ((num > 0) ? "ShowSelfAdvantage2" : "ShowSelfInferiority2");
			}
			else
			{
				p9 = "ShowSame2";
			}
		}
		else
		{
			m_leftActor = p3;
			m_leftActorHelper = p4;
			m_rightActor = p1;
			m_rightActorHelper = p2;
			m_leftCooperateStateType = CooperateStateType.Guard;
			m_rightCooperateStateType = CooperateStateType.Attack;
			if (p8)
			{
				if (num != 0)
				{
					p9 = ((num > 0) ? "ShowSelfInferiority1" : "ShowSelfAdvantage1");
				}
				else
				{
					p9 = "ShowSame1";
				}
			}
			else if (num != 0)
			{
				p9 = ((num > 0) ? "ShowSelfInferiority2" : "ShowSelfAdvantage2");
			}
			else
			{
				p9 = "ShowSame2";
			}
		}
		m_leftActor._0024vub();
		m_rightActor._0024vub();
		m_leftCtrl.UpdateActorBasicInfo(m_leftActor, m_rightActor, m_leftActorHelper, m_leftCooperateStateType);
		m_rightCtrl.UpdateActorBasicInfo(m_rightActor, m_leftActor, m_rightActorHelper, m_rightCooperateStateType);
		m_leftCtrl.UpdateActorSkillPropNumBeforeCastSkill(p1, p3, p5, p4: false);
		m_rightCtrl.UpdateActorSkillPropNumBeforeCastSkill(p1, p3, p5, p4: false);
		if (m_leftActorHelper != null)
		{
			m_leftActorHelper._0024Uub();
		}
		if (m_rightActorHelper != null)
		{
			m_rightActorHelper._0024Uub();
		}
		m_buttonGroup.SetActiveSafely(p8);
		m_battleText.SetActiveSafely(p8);
		m_mainUIController.SetToUIStateExtra(p9, p2: false, p3: true, (bool flag) =>
		{
			if (LocalUserConfig.IsNeedShowCombatDamagePreview() && attackerSkill is ActorSkillNormalAttackBase)
			{
				(attackerSkill as ActorSkillNormalAttackBase)._0024AHA(p3.BattleActor, out var p10, out var _, out var p12, out var _, out var p14, out var p15, out var p16, out var p17, out var p18, out var _, out var _);
				bool p21 = p1.BattleActor._0024NgC() >= Formula.Fix64_10000;
				if (m_rightActor.Hp + m_rightActor.Shield <= p10)
				{
					AudioPlayUtility.PlaySoundIndependently("UI_combat_Kill_It");
				}
				else if (m_leftActor.Hp + m_leftActor.Shield <= p12)
				{
					AudioPlayUtility.PlaySoundIndependently("UI_combat_Kill_Me");
				}
				else
				{
					AudioPlayUtility.PlaySoundIndependently("UI_combat_common");
				}
				m_leftCtrl.PreviewDamage(p1.ActorId, p10, p12, p14, p15, p16, p17, p21, p18);
				m_rightCtrl.PreviewDamage(p1.ActorId, p10, p12, p14, p15, p16, p17, p21, p18);
			}
		});
		SetOpenState(p1: true);
		m_startCombat = false;
	}

	public void UpdateAndShowCombatInfo(BattleActorInfo p1, BattleActorInfo p2, BattleActorInfo p3, BattleActorInfo p4, int p5, Action p6)
	{
		if (m_isOpened)
		{
			m_startCombat = true;
			if (p6 != null)
			{
				p6();
			}
			return;
		}
		m_attacker = p1;
		m_defender = p3;
		m_skillId = p5;
		m_isNormalSkill = p1.NormalSkillId == p5;
		int num = BattleHelper._0024Mvb(p1.BattleActor._0024piC(p5), p3.BattleActor);
		string p7;
		if (TeamUtility.IsFriendTeamType(p1.TeamType))
		{
			m_leftActor = p1;
			m_leftActorHelper = p2;
			m_rightActor = p3;
			m_rightActorHelper = p4;
			m_leftCooperateStateType = CooperateStateType.Attack;
			m_rightCooperateStateType = CooperateStateType.Guard;
			if (num != 0)
			{
				p7 = ((num > 0) ? "ShowSelfAdvantage2" : "ShowSelfInferiority2");
			}
			else
			{
				p7 = "ShowSame2";
			}
		}
		else
		{
			m_leftActor = p3;
			m_leftActorHelper = p4;
			m_rightActor = p1;
			m_rightActorHelper = p2;
			m_leftCooperateStateType = CooperateStateType.Guard;
			m_rightCooperateStateType = CooperateStateType.Attack;
			if (num != 0)
			{
				p7 = ((num > 0) ? "ShowSelfInferiority2" : "ShowSelfAdvantage2");
			}
			else
			{
				p7 = "ShowSame2";
			}
		}
		m_leftCtrl.UpdateActorBasicInfo(m_leftActor, m_rightActor, m_leftActorHelper, m_leftCooperateStateType);
		m_rightCtrl.UpdateActorBasicInfo(m_rightActor, m_leftActor, m_rightActorHelper, m_rightCooperateStateType);
		m_leftCtrl.UpdateActorPropNumBySnapshot(p1, p3, p5, p4: false);
		m_rightCtrl.UpdateActorPropNumBySnapshot(p1, p3, p5, p4: false);
		m_buttonGroup.SetActiveSafely(p2: false);
		m_battleText.SetActiveSafely(p2: false);
		m_mainUIController.SetToUIStateExtra(p7, p2: false, p3: true, (bool flag) =>
		{
			if (p6 != null)
			{
				p6();
			}
		});
		SetOpenState(p1: true);
		m_startCombat = true;
	}

	public void HideCombatInfo(Action p1 = null)
	{
		if (m_isOpened)
		{
			m_moveDownState.SetToUIStateExtra("None");
			if (BattleUITask.GetUITask() != null)
			{
				BattleUITask.GetUITask().PlayUIProcess(CloseUI(), p2: true, (UIProcess uIProcess, bool flag) =>
				{
					if (p1 != null)
					{
						p1();
					}
				});
			}
			else
			{
				m_mainUIController.SetToUIStateExtra("Close2", p2: false, p3: true, (bool flag) =>
				{
					if (p1 != null)
					{
						p1();
					}
				});
			}
		}
		else if (p1 != null)
		{
			p1();
		}
		m_rightCtrl.Hide();
		m_leftCtrl.Hide();
		m_leftActor = null;
		m_leftActorHelper = null;
		m_rightActor = null;
		m_rightActorHelper = null;
		EventOnConfirmButtonClick = null;
		EventOnCancelButtonClick = null;
		m_leftSpineActor.SetActiveSafely(p2: false);
		m_rightSpineActor.SetActiveSafely(p2: false);
		m_attacker = null;
		m_defender = null;
		m_skillId = 0;
		m_isNormalSkill = true;
		SetOpenState(p1: false);
		m_startCombat = false;
	}

	private void SetOpenState(bool p1)
	{
		if (m_isOpened != p1)
		{
			m_isOpened = p1;
			if (EventOnOpenStateChanged != null)
			{
				EventOnOpenStateChanged(p1);
			}
		}
	}

	public UIProcess CloseUI()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIController, "Close2", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private void OnCancelButtonClick(UIControllerBase p1)
	{
		if (EventOnCancelButtonClick != null)
		{
			Action eventOnCancelButtonClick = EventOnCancelButtonClick;
			EventOnCancelButtonClick = null;
			eventOnCancelButtonClick();
		}
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		if (!m_attacker._0024dub())
		{
			HideCombatInfo();
		}
		else if (EventOnConfirmButtonClick != null)
		{
			m_buttonGroup.SetActiveSafely(p2: false);
			m_battleText.SetActiveSafely(p2: false);
			AudioPlayUtility.PlaySoundIndependently("Play_UI_Battle_Get_into");
			Action eventOnConfirmButtonClick = EventOnConfirmButtonClick;
			EventOnConfirmButtonClick = null;
			IsConfirmingSkill = true;
			try
			{
				eventOnConfirmButtonClick();
			}
			finally
			{
				IsConfirmingSkill = false;
			}
		}
	}

	private void EventOnSkillAnnounceStart_3C()
	{
		if (m_isOpened)
		{
			m_rootCanvasGroup.alpha = 0f;
		}
	}

	private void EventOnSkillAnnounceEnd_3C()
	{
		if (m_isOpened)
		{
			m_rootCanvasGroup.alpha = 1f;
		}
	}

	private void EventOnCombatUIProtect(int p1, int p2)
	{
		if (m_isOpened)
		{
			CooperateGuard(p1, p2);
		}
	}

	private void EventOnShowCombatDetail(ActionProcess p1, Action p2)
	{
		if (!m_isOpened)
		{
			if (p1.Type == ProcessType.ProcessType_BattleActorPropSnapshot)
			{
				if (m_leftCtrl != null)
				{
					m_leftCtrl.UpdateActorSnapshotProp((ActionProcessBattleActorPropSnapshot)p1);
				}
				if (m_rightCtrl != null)
				{
					m_rightCtrl.UpdateActorSnapshotProp((ActionProcessBattleActorPropSnapshot)p1);
				}
			}
			p2?.Invoke();
			return;
		}
		switch (p1.Type)
		{
		case ProcessType.ProcessType_NormalAttackFast:
			NormalAttackFast((p1.m_owner._0024wgC() == m_leftActor.ActorId) ? "LeftAttackChange" : "RightAttackChange", p1, p2);
			break;
		case ProcessType.ProcessType_NormalAttack:
			NormalAttack(p1, p2);
			break;
		case ProcessType.ProcessType_NormalDoubleHit:
			NormalDoubleHit((p1.m_owner._0024wgC() == m_leftActor.ActorId) ? "LeftCombo" : "RightCombo", p1, p2);
			break;
		case ProcessType.ProcessType_NormalChasingStrikeFast:
			NormalChasingStrikeFast((p1.m_owner._0024wgC() == m_leftActor.ActorId) ? "LeftChase" : "RightChase", p1, p2);
			break;
		case ProcessType.ProcessType_NormalFightBack:
			NormalFightBackAttack(p1, p2);
			break;
		case ProcessType.ProcessType_NormalChasingStrike:
			NormalChasingStrike((p1.m_owner._0024wgC() == m_leftActor.ActorId) ? "LeftChase" : "RightChase", p1, p2);
			break;
		case ProcessType.ProcessType_OnHit:
			OnHit((ActionProcessOnHit)p1, p2);
			break;
		case ProcessType.ProcessType_Heal:
			OnHeal((ActionProcessHeal)p1, p2);
			break;
		case ProcessType.ProcessType_CooperateAttack:
			CooperateAttack(p1, p2);
			break;
		case ProcessType.ProcessType_AttachBuf:
			AttachBuf(p1, p2);
			break;
		case ProcessType.ProcessType_BufTriggerAnnounce:
			BufTriggerAnnounce((ActionProcessBufTriggerAnnounce)p1, p2);
			break;
		case ProcessType.ProcessType_BattleActorPropSnapshot:
			m_leftCtrl.UpdateActorSnapshotProp((ActionProcessBattleActorPropSnapshot)p1);
			m_rightCtrl.UpdateActorSnapshotProp((ActionProcessBattleActorPropSnapshot)p1);
			if (m_startCombat)
			{
				m_leftCtrl.UpdateActorPropNumBySnapshot(m_attacker, m_defender, m_skillId, p4: true);
				m_rightCtrl.UpdateActorPropNumBySnapshot(m_attacker, m_defender, m_skillId, p4: true);
			}
			p2?.Invoke();
			break;
		case ProcessType.ProcessType_Dead:
		{
			int num = 0;
			if (p1.m_owner != null)
			{
				num = p1.m_owner._0024wgC();
			}
			if (num == m_attacker.ActorId || num == m_defender.ActorId)
			{
				HideCombatInfo();
			}
			p2?.Invoke();
			break;
		}
		case ProcessType.ProcessType_RiderShiChange:
			OnRiderShiChange(p1 as ActionProcessRiderShiChange, p2);
			break;
		default:
			Debug.Log($"BattleCombatUIController.EventOnShowCombatDetail 接收了没处理的Process:{p1.Type}");
			p2?.Invoke();
			break;
		}
	}

	private void NormalAttackFast(string p1, ActionProcess p2, Action p3)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2.m_owner._0024mGC());
		if (configDataCharacterInfo != null)
		{
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			if (configDataCharacterShowInfo != null)
			{
				AudioPlayUtility.PlaySoundIndependently(configDataCharacterShowInfo.FastAttackVoice);
			}
		}
		StageAnnounceAttack(p1, () =>
		{
			if (m_leftCtrl != null)
			{
				m_leftCtrl.HideHelperActorUI();
			}
			if (m_rightCtrl != null)
			{
				m_rightCtrl.HideHelperActorUI();
			}
			NormalAttack(p2, p3);
		});
	}

	private void NormalChasingStrike(string p1, ActionProcess p2, Action p3)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2.m_owner._0024mGC());
		if (configDataCharacterInfo != null)
		{
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			if (configDataCharacterShowInfo != null)
			{
				AudioPlayUtility.PlaySoundIndependently(configDataCharacterShowInfo.ChaseAttackVoice);
			}
		}
		int actorId = p2.m_owner._0024wgC();
		StageAnnounceAttack(p1, () =>
		{
			Attack(actorId, SpineAttackSpeedType.Fast, p3);
		});
	}

	private void NormalDoubleHit(string p1, ActionProcess p2, Action p3)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2.m_owner._0024mGC());
		if (configDataCharacterInfo != null)
		{
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			if (configDataCharacterShowInfo != null)
			{
				AudioPlayUtility.PlaySoundIndependently(configDataCharacterShowInfo.DoubleAttackVoice);
			}
		}
		int actorId = p2.m_owner._0024wgC();
		StageAnnounceAttack(p1, () =>
		{
			Attack(actorId, SpineAttackSpeedType.Fast, p3);
		});
	}

	private void NormalChasingStrikeFast(string p1, ActionProcess p2, Action p3)
	{
		int actorId = p2.m_owner._0024wgC();
		StageAnnounceAttack(p1, () =>
		{
			Attack(actorId, SpineAttackSpeedType.Fast, p3);
		});
	}

	private void StageAnnounceAttack(string p1, Action p2)
	{
		AudioPlayUtility.PlaySoundIndependently("Play_ui_combat_xiangong");
		m_eventTriggerUIState.SetToUIStateExtra(p1);
		Singleton<TimerManager>.Instance.Start(m_stageAnnounceValidTime, p2);
	}

	private void NormalAttack(ActionProcess p1, Action p2)
	{
		m_moveDownState.SetToUIStateExtra("MoveDown", p2: false, p3: false);
		if (m_rightCooperateStateType == CooperateStateType.Guard && m_rightCtrl != null)
		{
			m_rightCtrl.HideHelperActorUI();
		}
		else if (m_leftCooperateStateType == CooperateStateType.Guard && m_leftCtrl != null)
		{
			m_leftCtrl.HideHelperActorUI();
		}
		AttackAndPullScreenAnnounce(p1, p2);
	}

	private void NormalFightBackAttack(ActionProcess p1, Action p2)
	{
		AttackAndPullScreenAnnounce(p1, p2);
	}

	private void AttackAndPullScreenAnnounce(ActionProcess p1, Action p2)
	{
		SpineAttackSpeedType p3 = SpineAttackSpeedType.Normal;
		if (!m_isNormalSkill && p1.m_owner._0024wgC() == m_attacker.ActorId)
		{
			if (m_timerId != 0)
			{
				Singleton<TimerManager>.Instance.Stop(m_timerId);
				m_timerId = 0;
			}
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillId);
			float p4;
			if (configDataSkillInfo != null && configDataSkillInfo.AnnounceFlag == 2)
			{
				p4 = m_skillPullScreen3CDelayStartTime;
				p3 = SpineAttackSpeedType.Skill3C;
			}
			else
			{
				p4 = m_skillPullScreenDelayStartTime;
				p3 = SpineAttackSpeedType.Slow;
			}
			m_timerId = Singleton<TimerManager>.Instance.Start(p4, () =>
			{
				m_leftSpineActor.Pause();
				m_rightSpineActor.Pause();
				BattlePerformUITask.Instance.PullSkillScreen(m_attacker.ActorId, EAnnounceType.Skill, m_skillId, p1.Type, () =>
				{
					m_leftSpineActor.Resume();
					m_rightSpineActor.Resume();
				});
			});
		}
		Attack(p1.m_owner._0024wgC(), p3, p2);
	}

	protected void CastSkill(ActionProcess p1, Action p2)
	{
		int p3 = p1.m_owner._0024wgC();
		if (m_leftCtrl.CheckSelfOrHelpActor(p3))
		{
			m_leftCtrl.TriggerSkillAnnounce(((ActionProcessCastSkill)p1).m_skillId, p1.m_owner);
		}
		else if (m_rightCtrl.CheckSelfOrHelpActor(p3))
		{
			m_rightCtrl.TriggerSkillAnnounce(((ActionProcessCastSkill)p1).m_skillId, p1.m_owner);
		}
		p2?.Invoke();
	}

	private void Attack(int p1, SpineAttackSpeedType p2, Action p3)
	{
		if (m_leftCtrl.CheckSelfOrHelpActor(p1))
		{
			UpdateCharImage(p1, m_leftCtrl.CharacterShowId, p2, p3);
		}
		else if (m_rightCtrl.CheckSelfOrHelpActor(p1))
		{
			UpdateCharImage(p1, m_rightCtrl.CharacterShowId, p2, p3);
		}
		else
		{
			p3?.Invoke();
		}
	}

	private void OnHit(ActionProcessOnHit p1, Action p2)
	{
		if (p1 == null || p1.m_damageInfo == null || p1.m_owner == null)
		{
			Debug.LogErrorFormat("BattleCombatUIController.OnHit invalid process : process == null {0}, process.m_damageInfo == null {1},process.m_owner == null {2}", p1 == null, p1 == null || p1.m_damageInfo == null, p1 == null || p1.m_owner == null);
			p2?.Invoke();
			return;
		}
		int p3 = p1.m_owner._0024wgC();
		if (m_leftCtrl.CheckSelfActor(p3))
		{
			BattleActorInfo battleActorInfo = (p1.m_damageInfo.m_isFromCooperate ? m_rightActorHelper : m_rightActor);
			if (battleActorInfo == null || m_attacker == null)
			{
				Debug.LogError("BattleCombatUIController.OnHit m_leftCtrl realSrcActor == null {0}, m_attacker == null {1}", battleActorInfo == null, m_attacker == null);
				p2?.Invoke();
			}
			else
			{
				int p4 = ((battleActorInfo.ActorId == m_attacker.ActorId) ? m_skillId : battleActorInfo.NormalSkillId);
				m_leftCtrl.ShowDamage(p1, battleActorInfo, p4, p2);
			}
		}
		else if (m_rightCtrl.CheckSelfActor(p3))
		{
			BattleActorInfo battleActorInfo2 = (p1.m_damageInfo.m_isFromCooperate ? m_leftActorHelper : m_leftActor);
			if (battleActorInfo2 == null || m_attacker == null)
			{
				Debug.LogError("BattleCombatUIController.OnHit m_rightCtrl realSrcActor == null {0}, m_attacker == null {1}", battleActorInfo2 == null, m_attacker == null);
				p2?.Invoke();
			}
			else
			{
				int p5 = ((battleActorInfo2.ActorId == m_attacker.ActorId) ? m_skillId : battleActorInfo2.NormalSkillId);
				m_rightCtrl.ShowDamage(p1, battleActorInfo2, p5, p2);
			}
		}
		else
		{
			p2?.Invoke();
		}
	}

	private void OnRiderShiChange(ActionProcessRiderShiChange p1, Action p2)
	{
		if (p1 == null)
		{
			Debug.LogErrorFormat("BattleCombatUIController.OnRiderShiChange invalid process : process == null {0}", p1 == null);
			p2?.Invoke();
			return;
		}
		int actorId = p1.m_actorId;
		if (m_leftCtrl.CheckSelfActor(actorId))
		{
			m_leftCtrl.ShowRiderShiChange(p1, p2);
		}
		else if (m_rightCtrl.CheckSelfActor(actorId))
		{
			m_rightCtrl.ShowRiderShiChange(p1, p2);
		}
		else
		{
			p2?.Invoke();
		}
	}

	private void OnHeal(ActionProcessHeal p1, Action p2)
	{
		if (m_leftCtrl != null)
		{
			m_leftCtrl.UpdateActorBlood();
		}
		if (m_rightCtrl != null)
		{
			m_rightCtrl.UpdateActorBlood();
		}
		p2?.Invoke();
	}

	private void CooperateAttack(ActionProcess p1, Action p2)
	{
		ActionProcessCooperateProcess actionProcessCooperateProcess = (ActionProcessCooperateProcess)p1;
		CooperateType cooperateType = actionProcessCooperateProcess.m_cooperateType;
		int skillId = actionProcessCooperateProcess.m_skillId;
		ConfigDataCooperateAttackPerformance configDataCooperateAttackPerformance = ConfigDataLoader.Instance.GetConfigDataCooperateAttackPerformance(skillId);
		if (cooperateType == CooperateType.CooperateType_None && configDataCooperateAttackPerformance != null)
		{
			cooperateType = configDataCooperateAttackPerformance.CooperateType;
		}
		switch (cooperateType)
		{
		case CooperateType.CooperateType_ChangeSign:
		case CooperateType.CooperateType_AddBuff:
		case CooperateType.CooperateType_Debuff:
			if (m_leftCtrl.CheckSelfOrHelpActor(p1.m_owner._0024wgC()) || m_rightCtrl.CheckSelfOrHelpActor(p1.m_owner._0024wgC()))
			{
				m_leftCtrl.CooperateAnnounce((ActionProcessCooperateProcess)p1, cooperateType, p2);
				m_rightCtrl.CooperateAnnounce((ActionProcessCooperateProcess)p1, cooperateType, p2);
			}
			else
			{
				p2?.Invoke();
			}
			break;
		case CooperateType.CooperateType_Attack:
		{
			int p3 = p1.m_owner._0024wgC();
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p3);
			UpdateCharImage(p3, actor.CharacterShowInfo.ID, SpineAttackSpeedType.Fast, p2);
			break;
		}
		case CooperateType.CooperateType_None:
			p2?.Invoke();
			break;
		}
	}

	private void CooperateGuard(int p1, int p2)
	{
		if (m_leftActorHelper != null && m_leftActorHelper.ActorId == p2)
		{
			m_leftCtrl.CooperateGuardAnnounce(m_leftActorHelper);
			m_leftActor = m_leftActorHelper;
			m_defender = m_leftActorHelper;
			return;
		}
		if (m_rightActorHelper != null && m_rightActorHelper.ActorId == p2)
		{
			m_rightCtrl.CooperateGuardAnnounce(m_rightActorHelper);
			m_rightActor = m_rightActorHelper;
			m_defender = m_rightActorHelper;
			return;
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p2);
		if (actor != null)
		{
			if (m_leftActor.ActorId == p1)
			{
				m_rightCtrl.CooperateGuardAnnounce(actor);
				m_rightActor = actor;
				m_defender = actor;
			}
			else if (m_rightActor.ActorId == p1)
			{
				m_leftCtrl.CooperateGuardAnnounce(actor);
				m_leftActor = actor;
				m_defender = actor;
			}
		}
	}

	private void AttachBuf(ActionProcess p1, Action p2)
	{
		if (p1 is ActionProcessAttachBuf actionProcessAttachBuf)
		{
			int p3 = actionProcessAttachBuf.m_owner._0024wgC();
			if (m_leftCtrl.CheckSelfActor(p3))
			{
				m_leftCtrl.AttachBuff(actionProcessAttachBuf.m_bufId);
			}
			else if (m_rightCtrl.CheckSelfActor(p3))
			{
				m_rightCtrl.AttachBuff(actionProcessAttachBuf.m_bufId);
			}
		}
		p2?.Invoke();
	}

	private void BufTriggerAnnounce(ActionProcessBufTriggerAnnounce p1, Action p2)
	{
		int p3 = p1.m_owner._0024wgC();
		if (m_leftCtrl.CheckSelfActor(p3))
		{
			m_leftCtrl.TriggerBuffAnnounce(p1.m_triggerBufId);
		}
		else if (m_rightCtrl.CheckSelfActor(p3))
		{
			m_rightCtrl.TriggerBuffAnnounce(p1.m_triggerBufId);
		}
		p2?.Invoke();
	}

	private void UpdateCharImage(int p1, int p2, SpineAttackSpeedType p3, Action p4)
	{
		float maxTweenDurationByUIState;
		if (m_leftCtrl.CheckSelfOrHelpActor(p1))
		{
			string p5 = "SpineLeftAttack";
			switch (p3)
			{
			case SpineAttackSpeedType.Fast:
				p5 = "SpineLeftAttackFast";
				break;
			case SpineAttackSpeedType.Slow:
				p5 = "SpineLeftAttackSkill";
				break;
			case SpineAttackSpeedType.Skill3C:
				p5 = "SpineLeftAttackSkill3C";
				break;
			}
			maxTweenDurationByUIState = m_hitSpineAnimation.GetMaxTweenDurationByUIState(p5);
			m_hitSpineAnimation.SetToUIStateExtra(p5);
			m_leftSpineActor.SetActor(p2, EFlatActorRootType.BattleCombatUI, EFlatActorResourceType.CharacterShow);
			m_leftSpineActor.SetActiveSafely(p2: true);
		}
		else
		{
			string p6 = "SpineRightAttack";
			switch (p3)
			{
			case SpineAttackSpeedType.Fast:
				p6 = "SpineRightAttackFast";
				break;
			case SpineAttackSpeedType.Slow:
				p6 = "SpineRightAttackSkill";
				break;
			case SpineAttackSpeedType.Skill3C:
				p6 = "SpineRightAttackSkill3C";
				break;
			}
			maxTweenDurationByUIState = m_hitSpineAnimation.GetMaxTweenDurationByUIState(p6);
			m_hitSpineAnimation.SetToUIStateExtra(p6);
			m_rightSpineActor.SetActor(p2, EFlatActorRootType.BattleCombatUI, EFlatActorResourceType.CharacterShow);
			m_rightSpineActor.SetActiveSafely(p2: true);
		}
		Singleton<TimerManager>.Instance.Start(maxTweenDurationByUIState - m_attackAnimationEarlyEndTime, p4);
	}
}
