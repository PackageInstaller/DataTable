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
		m_mainUIController.SetToUIStateExtra("Close1", true);
	}

	public override void Clear()
	{
		base.Clear();
		UnRegisterEvent();
	}

	private void RegisterEvent()
	{
		Singleton<EventManager>.Instance._0024rNb<ActionProcess, Action>(EventID.CombatUIShowDetail, EventOnShowCombatDetail);
		Singleton<EventManager>.Instance._0024rNb<int, int>(EventID.CombatUIProtect, EventOnCombatUIProtect);
		Singleton<EventManager>.Instance._0024qNb(EventID.Battle_SkillAnnounceStart_3C, EventOnSkillAnnounceStart_3C);
		Singleton<EventManager>.Instance._0024qNb(EventID.Battle_SkillAnnounceEnd_3C, EventOnSkillAnnounceEnd_3C);
	}

	private void UnRegisterEvent()
	{
		Singleton<EventManager>.Instance._0024TNb<ActionProcess, Action>(EventID.CombatUIShowDetail, EventOnShowCombatDetail);
		Singleton<EventManager>.Instance._0024TNb<int, int>(EventID.CombatUIProtect, EventOnCombatUIProtect);
		Singleton<EventManager>.Instance._0024SNb(EventID.Battle_SkillAnnounceStart_3C, EventOnSkillAnnounceStart_3C);
		Singleton<EventManager>.Instance._0024SNb(EventID.Battle_SkillAnnounceEnd_3C, EventOnSkillAnnounceEnd_3C);
	}

	public void UpdateAndShowInfo(BattleActorInfo _1, BattleActorInfo _1, BattleActorInfo _1, BattleActorInfo _1, int _1, Action _1, Action _1, bool _1 = true)
	{
		EventOnConfirmButtonClick = _1;
		EventOnCancelButtonClick = _1;
		m_attacker = _1;
		m_defender = _1;
		m_skillId = _1;
		m_isNormalSkill = _1.NormalSkillId == _1;
		ActorSkillBase attackerSkill = _1.BattleActor._0024thC(_1);
		int num = BattleHelper._0024fUb(attackerSkill, _1.BattleActor);
		string text;
		if (TeamUtility.IsFriendTeamType(_1.TeamType))
		{
			m_leftActor = _1;
			m_leftActorHelper = _1;
			m_rightActor = _1;
			m_rightActorHelper = _1;
			m_leftCooperateStateType = CooperateStateType.Attack;
			m_rightCooperateStateType = CooperateStateType.Guard;
			if (_1)
			{
				if (num != 0)
				{
					text = ((num > 0) ? "ShowSelfAdvantage1" : "ShowSelfInferiority1");
				}
				else
				{
					text = "ShowSame1";
				}
			}
			else if (num != 0)
			{
				text = ((num > 0) ? "ShowSelfAdvantage2" : "ShowSelfInferiority2");
			}
			else
			{
				text = "ShowSame2";
			}
		}
		else
		{
			m_leftActor = _1;
			m_leftActorHelper = _1;
			m_rightActor = _1;
			m_rightActorHelper = _1;
			m_leftCooperateStateType = CooperateStateType.Guard;
			m_rightCooperateStateType = CooperateStateType.Attack;
			if (_1)
			{
				if (num != 0)
				{
					text = ((num > 0) ? "ShowSelfInferiority1" : "ShowSelfAdvantage1");
				}
				else
				{
					text = "ShowSame1";
				}
			}
			else if (num != 0)
			{
				text = ((num > 0) ? "ShowSelfInferiority2" : "ShowSelfAdvantage2");
			}
			else
			{
				text = "ShowSame2";
			}
		}
		m_leftActor._0024NTb();
		m_rightActor._0024NTb();
		m_leftCtrl.UpdateActorBasicInfo(m_leftActor, m_rightActor, m_leftActorHelper, m_leftCooperateStateType);
		m_rightCtrl.UpdateActorBasicInfo(m_rightActor, m_leftActor, m_rightActorHelper, m_rightCooperateStateType);
		m_leftCtrl.UpdateActorSkillPropNumBeforeCastSkill(_1, _1, _1, _1: false);
		m_rightCtrl.UpdateActorSkillPropNumBeforeCastSkill(_1, _1, _1, _1: false);
		if (m_leftActorHelper != null)
		{
			m_leftActorHelper._0024nTb();
		}
		if (m_rightActorHelper != null)
		{
			m_rightActorHelper._0024nTb();
		}
		m_buttonGroup.SetActiveSafely(_1);
		m_battleText.SetActiveSafely(_1);
		m_mainUIController.SetToUIStateExtra(text, _1: false, _1: true, delegate
		{
			if (LocalUserConfig.IsNeedShowCombatDamagePreview() && attackerSkill is ActorSkillNormalAttackBase)
			{
				(attackerSkill as ActorSkillNormalAttackBase)._0024mhA(_1.BattleActor, out var _2, out var _, out var _4, out var _, out var _6, out var _7, out var _8, out var _9, out var _10, out var _, out var _);
				bool flag = _1.BattleActor._0024sfC() >= Formula.Fix64_10000;
				if (m_rightActor.Hp + m_rightActor.Shield <= _2)
				{
					AudioPlayUtility.PlaySoundIndependently("UI_combat_Kill_It");
				}
				else if (m_leftActor.Hp + m_leftActor.Shield <= _4)
				{
					AudioPlayUtility.PlaySoundIndependently("UI_combat_Kill_Me");
				}
				else
				{
					AudioPlayUtility.PlaySoundIndependently("UI_combat_common");
				}
				m_leftCtrl.PreviewDamage(_1.ActorId, _2, _4, _6, _7, _8, _9, flag, _10);
				m_rightCtrl.PreviewDamage(_1.ActorId, _2, _4, _6, _7, _8, _9, flag, _10);
			}
		});
		SetOpenState(_1: true);
		m_startCombat = false;
	}

	public void UpdateAndShowCombatInfo(BattleActorInfo _1, BattleActorInfo _1, BattleActorInfo _1, BattleActorInfo _1, int _1, Action _1)
	{
		if (m_isOpened)
		{
			m_startCombat = true;
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		m_attacker = _1;
		m_defender = _1;
		m_skillId = _1;
		m_isNormalSkill = _1.NormalSkillId == _1;
		int num = BattleHelper._0024fUb(_1.BattleActor._0024thC(_1), _1.BattleActor);
		string text;
		if (TeamUtility.IsFriendTeamType(_1.TeamType))
		{
			m_leftActor = _1;
			m_leftActorHelper = _1;
			m_rightActor = _1;
			m_rightActorHelper = _1;
			m_leftCooperateStateType = CooperateStateType.Attack;
			m_rightCooperateStateType = CooperateStateType.Guard;
			if (num != 0)
			{
				text = ((num > 0) ? "ShowSelfAdvantage2" : "ShowSelfInferiority2");
			}
			else
			{
				text = "ShowSame2";
			}
		}
		else
		{
			m_leftActor = _1;
			m_leftActorHelper = _1;
			m_rightActor = _1;
			m_rightActorHelper = _1;
			m_leftCooperateStateType = CooperateStateType.Guard;
			m_rightCooperateStateType = CooperateStateType.Attack;
			if (num != 0)
			{
				text = ((num > 0) ? "ShowSelfInferiority2" : "ShowSelfAdvantage2");
			}
			else
			{
				text = "ShowSame2";
			}
		}
		m_leftCtrl.UpdateActorBasicInfo(m_leftActor, m_rightActor, m_leftActorHelper, m_leftCooperateStateType);
		m_rightCtrl.UpdateActorBasicInfo(m_rightActor, m_leftActor, m_rightActorHelper, m_rightCooperateStateType);
		m_leftCtrl.UpdateActorPropNumBySnapshot(_1, _1, _1, _1: false);
		m_rightCtrl.UpdateActorPropNumBySnapshot(_1, _1, _1, _1: false);
		m_buttonGroup.SetActiveSafely(_1: false);
		m_battleText.SetActiveSafely(_1: false);
		m_mainUIController.SetToUIStateExtra(text, _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
		SetOpenState(_1: true);
		m_startCombat = true;
	}

	public void HideCombatInfo(Action _1 = null)
	{
		if (m_isOpened)
		{
			m_moveDownState.SetToUIStateExtra("None");
			if (BattleUITask.GetUITask() != null)
			{
				BattleUITask.GetUITask().PlayUIProcess(CloseUI(), _1: true, delegate
				{
					if (_1 != null)
					{
						_1();
					}
				});
			}
			else
			{
				m_mainUIController.SetToUIStateExtra("Close2", _1: false, _1: true, delegate
				{
					if (_1 != null)
					{
						_1();
					}
				});
			}
		}
		else if (_1 != null)
		{
			_1();
		}
		m_rightCtrl.Hide();
		m_leftCtrl.Hide();
		m_leftActor = null;
		m_leftActorHelper = null;
		m_rightActor = null;
		m_rightActorHelper = null;
		EventOnConfirmButtonClick = null;
		EventOnCancelButtonClick = null;
		m_leftSpineActor.SetActiveSafely(_1: false);
		m_rightSpineActor.SetActiveSafely(_1: false);
		m_attacker = null;
		m_defender = null;
		m_skillId = 0;
		m_isNormalSkill = true;
		SetOpenState(_1: false);
		m_startCombat = false;
	}

	private void SetOpenState(bool _1)
	{
		if (m_isOpened != _1)
		{
			m_isOpened = _1;
			if (EventOnOpenStateChanged != null)
			{
				EventOnOpenStateChanged(_1);
			}
		}
	}

	public UIProcess CloseUI()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIController, "Close2", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private void OnCancelButtonClick(UIControllerBase _1)
	{
		if (EventOnCancelButtonClick != null)
		{
			Action eventOnCancelButtonClick = EventOnCancelButtonClick;
			EventOnCancelButtonClick = null;
			eventOnCancelButtonClick();
		}
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		if (!m_attacker._0024Vtb())
		{
			HideCombatInfo();
		}
		else if (EventOnConfirmButtonClick != null)
		{
			m_buttonGroup.SetActiveSafely(_1: false);
			m_battleText.SetActiveSafely(_1: false);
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

	private void EventOnCombatUIProtect(int _1, int _1)
	{
		if (m_isOpened)
		{
			CooperateGuard(_1, _1);
		}
	}

	private void EventOnShowCombatDetail(ActionProcess _1, Action _1)
	{
		if (!m_isOpened)
		{
			if (_1.Type == ProcessType.ProcessType_BattleActorPropSnapshot)
			{
				if (m_leftCtrl != null)
				{
					m_leftCtrl.UpdateActorSnapshotProp((ActionProcessBattleActorPropSnapshot)_1);
				}
				if (m_rightCtrl != null)
				{
					m_rightCtrl.UpdateActorSnapshotProp((ActionProcessBattleActorPropSnapshot)_1);
				}
			}
			_1?.Invoke();
			return;
		}
		switch (_1.Type)
		{
		case ProcessType.ProcessType_NormalAttackFast:
			NormalAttackFast((_1.m_owner._0024AFC() == m_leftActor.ActorId) ? "LeftAttackChange" : "RightAttackChange", _1, _1);
			break;
		case ProcessType.ProcessType_NormalAttack:
			NormalAttack(_1, _1);
			break;
		case ProcessType.ProcessType_NormalDoubleHit:
			NormalDoubleHit((_1.m_owner._0024AFC() == m_leftActor.ActorId) ? "LeftCombo" : "RightCombo", _1, _1);
			break;
		case ProcessType.ProcessType_NormalChasingStrikeFast:
			NormalChasingStrikeFast((_1.m_owner._0024AFC() == m_leftActor.ActorId) ? "LeftChase" : "RightChase", _1, _1);
			break;
		case ProcessType.ProcessType_NormalFightBack:
			NormalFightBackAttack(_1, _1);
			break;
		case ProcessType.ProcessType_NormalChasingStrike:
			NormalChasingStrike((_1.m_owner._0024AFC() == m_leftActor.ActorId) ? "LeftChase" : "RightChase", _1, _1);
			break;
		case ProcessType.ProcessType_OnHit:
			OnHit((ActionProcessOnHit)_1, _1);
			break;
		case ProcessType.ProcessType_Heal:
			OnHeal((ActionProcessHeal)_1, _1);
			break;
		case ProcessType.ProcessType_CooperateAttack:
			CooperateAttack(_1, _1);
			break;
		case ProcessType.ProcessType_AttachBuf:
			AttachBuf(_1, _1);
			break;
		case ProcessType.ProcessType_BufTriggerAnnounce:
			BufTriggerAnnounce((ActionProcessBufTriggerAnnounce)_1, _1);
			break;
		case ProcessType.ProcessType_BattleActorPropSnapshot:
			m_leftCtrl.UpdateActorSnapshotProp((ActionProcessBattleActorPropSnapshot)_1);
			m_rightCtrl.UpdateActorSnapshotProp((ActionProcessBattleActorPropSnapshot)_1);
			if (m_startCombat)
			{
				m_leftCtrl.UpdateActorPropNumBySnapshot(m_attacker, m_defender, m_skillId, _1: true);
				m_rightCtrl.UpdateActorPropNumBySnapshot(m_attacker, m_defender, m_skillId, _1: true);
			}
			_1?.Invoke();
			break;
		case ProcessType.ProcessType_Dead:
		{
			int num = 0;
			if (_1.m_owner != null)
			{
				num = _1.m_owner._0024AFC();
			}
			if (num == m_attacker.ActorId || num == m_defender.ActorId)
			{
				HideCombatInfo();
			}
			_1?.Invoke();
			break;
		}
		case ProcessType.ProcessType_RiderShiChange:
			OnRiderShiChange(_1 as ActionProcessRiderShiChange, _1);
			break;
		default:
			Debug.Log($"BattleCombatUIController.EventOnShowCombatDetail 接收了没处理的Process:{_1.Type}");
			_1?.Invoke();
			break;
		}
	}

	private void NormalAttackFast(string _1, ActionProcess _1, Action _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.m_owner._0024QFC());
		if (configDataCharacterInfo != null)
		{
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			if (configDataCharacterShowInfo != null)
			{
				AudioPlayUtility.PlaySoundIndependently(configDataCharacterShowInfo.FastAttackVoice);
			}
		}
		StageAnnounceAttack(_1, () =>
		{
			if (m_leftCtrl != null)
			{
				m_leftCtrl.HideHelperActorUI();
			}
			if (m_rightCtrl != null)
			{
				m_rightCtrl.HideHelperActorUI();
			}
			NormalAttack(_1, _1);
		});
	}

	private void NormalChasingStrike(string _1, ActionProcess _1, Action _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.m_owner._0024QFC());
		if (configDataCharacterInfo != null)
		{
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			if (configDataCharacterShowInfo != null)
			{
				AudioPlayUtility.PlaySoundIndependently(configDataCharacterShowInfo.ChaseAttackVoice);
			}
		}
		int actorId = _1.m_owner._0024AFC();
		StageAnnounceAttack(_1, () =>
		{
			Attack(actorId, SpineAttackSpeedType.Fast, _1);
		});
	}

	private void NormalDoubleHit(string _1, ActionProcess _1, Action _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.m_owner._0024QFC());
		if (configDataCharacterInfo != null)
		{
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			if (configDataCharacterShowInfo != null)
			{
				AudioPlayUtility.PlaySoundIndependently(configDataCharacterShowInfo.DoubleAttackVoice);
			}
		}
		int actorId = _1.m_owner._0024AFC();
		StageAnnounceAttack(_1, () =>
		{
			Attack(actorId, SpineAttackSpeedType.Fast, _1);
		});
	}

	private void NormalChasingStrikeFast(string _1, ActionProcess _1, Action _1)
	{
		int actorId = _1.m_owner._0024AFC();
		StageAnnounceAttack(_1, () =>
		{
			Attack(actorId, SpineAttackSpeedType.Fast, _1);
		});
	}

	private void StageAnnounceAttack(string _1, Action _1)
	{
		AudioPlayUtility.PlaySoundIndependently("Play_ui_combat_xiangong");
		m_eventTriggerUIState.SetToUIStateExtra(_1);
		Singleton<TimerManager>.Instance.Start(m_stageAnnounceValidTime, _1);
	}

	private void NormalAttack(ActionProcess _1, Action _1)
	{
		m_moveDownState.SetToUIStateExtra("MoveDown", false, false);
		if (m_rightCooperateStateType == CooperateStateType.Guard && m_rightCtrl != null)
		{
			m_rightCtrl.HideHelperActorUI();
		}
		else if (m_leftCooperateStateType == CooperateStateType.Guard && m_leftCtrl != null)
		{
			m_leftCtrl.HideHelperActorUI();
		}
		AttackAndPullScreenAnnounce(_1, _1);
	}

	private void NormalFightBackAttack(ActionProcess _1, Action _1)
	{
		AttackAndPullScreenAnnounce(_1, _1);
	}

	private void AttackAndPullScreenAnnounce(ActionProcess _1, Action _1)
	{
		SpineAttackSpeedType spineAttackSpeedType = SpineAttackSpeedType.Normal;
		if (!m_isNormalSkill && _1.m_owner._0024AFC() == m_attacker.ActorId)
		{
			if (m_timerId != 0)
			{
				Singleton<TimerManager>.Instance.Stop(m_timerId);
				m_timerId = 0;
			}
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillId);
			float num;
			if (configDataSkillInfo != null && configDataSkillInfo.AnnounceFlag == 2)
			{
				num = m_skillPullScreen3CDelayStartTime;
				spineAttackSpeedType = SpineAttackSpeedType.Skill3C;
			}
			else
			{
				num = m_skillPullScreenDelayStartTime;
				spineAttackSpeedType = SpineAttackSpeedType.Slow;
			}
			m_timerId = Singleton<TimerManager>.Instance.Start(num, () =>
			{
				m_leftSpineActor.Pause();
				m_rightSpineActor.Pause();
				BattlePerformUITask.Instance.PullSkillScreen(m_attacker.ActorId, EAnnounceType.Skill, m_skillId, _1.Type, () =>
				{
					m_leftSpineActor.Resume();
					m_rightSpineActor.Resume();
				});
			});
		}
		Attack(_1.m_owner._0024AFC(), spineAttackSpeedType, _1);
	}

	protected void CastSkill(ActionProcess _1, Action _1)
	{
		int num = _1.m_owner._0024AFC();
		if (m_leftCtrl.CheckSelfOrHelpActor(num))
		{
			m_leftCtrl.TriggerSkillAnnounce(((ActionProcessCastSkill)_1).m_skillId, _1.m_owner);
		}
		else if (m_rightCtrl.CheckSelfOrHelpActor(num))
		{
			m_rightCtrl.TriggerSkillAnnounce(((ActionProcessCastSkill)_1).m_skillId, _1.m_owner);
		}
		_1?.Invoke();
	}

	private void Attack(int _1, SpineAttackSpeedType _1, Action _1)
	{
		if (m_leftCtrl.CheckSelfOrHelpActor(_1))
		{
			UpdateCharImage(_1, m_leftCtrl.CharacterShowId, _1, _1);
		}
		else if (m_rightCtrl.CheckSelfOrHelpActor(_1))
		{
			UpdateCharImage(_1, m_rightCtrl.CharacterShowId, _1, _1);
		}
		else
		{
			_1?.Invoke();
		}
	}

	private void OnHit(ActionProcessOnHit _1, Action _1)
	{
		if (_1 == null || _1.m_damageInfo == null || _1.m_owner == null)
		{
			Debug.LogErrorFormat("BattleCombatUIController.OnHit invalid process : process == null {0}, process.m_damageInfo == null {1},process.m_owner == null {2}", _1 == null, _1 == null || _1.m_damageInfo == null, _1 == null || _1.m_owner == null);
			_1?.Invoke();
			return;
		}
		int num = _1.m_owner._0024AFC();
		if (m_leftCtrl.CheckSelfActor(num))
		{
			BattleActorInfo battleActorInfo = (_1.m_damageInfo.m_isFromCooperate ? m_rightActorHelper : m_rightActor);
			if (battleActorInfo == null || m_attacker == null)
			{
				Debug.LogError("BattleCombatUIController.OnHit m_leftCtrl realSrcActor == null {0}, m_attacker == null {1}", battleActorInfo == null, m_attacker == null);
				_1?.Invoke();
			}
			else
			{
				int num2 = ((battleActorInfo.ActorId == m_attacker.ActorId) ? m_skillId : battleActorInfo.NormalSkillId);
				m_leftCtrl.ShowDamage(_1, battleActorInfo, num2, _1);
			}
		}
		else if (m_rightCtrl.CheckSelfActor(num))
		{
			BattleActorInfo battleActorInfo2 = (_1.m_damageInfo.m_isFromCooperate ? m_leftActorHelper : m_leftActor);
			if (battleActorInfo2 == null || m_attacker == null)
			{
				Debug.LogError("BattleCombatUIController.OnHit m_rightCtrl realSrcActor == null {0}, m_attacker == null {1}", battleActorInfo2 == null, m_attacker == null);
				_1?.Invoke();
			}
			else
			{
				int num3 = ((battleActorInfo2.ActorId == m_attacker.ActorId) ? m_skillId : battleActorInfo2.NormalSkillId);
				m_rightCtrl.ShowDamage(_1, battleActorInfo2, num3, _1);
			}
		}
		else
		{
			_1?.Invoke();
		}
	}

	private void OnRiderShiChange(ActionProcessRiderShiChange _1, Action _1)
	{
		if (_1 == null)
		{
			Debug.LogErrorFormat("BattleCombatUIController.OnRiderShiChange invalid process : process == null {0}", _1 == null);
			_1?.Invoke();
			return;
		}
		int actorId = _1.m_actorId;
		if (m_leftCtrl.CheckSelfActor(actorId))
		{
			m_leftCtrl.ShowRiderShiChange(_1, _1);
		}
		else if (m_rightCtrl.CheckSelfActor(actorId))
		{
			m_rightCtrl.ShowRiderShiChange(_1, _1);
		}
		else
		{
			_1?.Invoke();
		}
	}

	private void OnHeal(ActionProcessHeal _1, Action _1)
	{
		if (m_leftCtrl != null)
		{
			m_leftCtrl.UpdateActorBlood();
		}
		if (m_rightCtrl != null)
		{
			m_rightCtrl.UpdateActorBlood();
		}
		_1?.Invoke();
	}

	private void CooperateAttack(ActionProcess _1, Action _1)
	{
		ActionProcessCooperateProcess actionProcessCooperateProcess = (ActionProcessCooperateProcess)_1;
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
			if (m_leftCtrl.CheckSelfOrHelpActor(_1.m_owner._0024AFC()) || m_rightCtrl.CheckSelfOrHelpActor(_1.m_owner._0024AFC()))
			{
				m_leftCtrl.CooperateAnnounce((ActionProcessCooperateProcess)_1, cooperateType, _1);
				m_rightCtrl.CooperateAnnounce((ActionProcessCooperateProcess)_1, cooperateType, _1);
			}
			else
			{
				_1?.Invoke();
			}
			break;
		case CooperateType.CooperateType_Attack:
		{
			int num = _1.m_owner._0024AFC();
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(num);
			UpdateCharImage(num, actor.CharacterShowInfo.ID, SpineAttackSpeedType.Fast, _1);
			break;
		}
		case CooperateType.CooperateType_None:
			_1?.Invoke();
			break;
		}
	}

	private void CooperateGuard(int _1, int _1)
	{
		if (m_leftActorHelper != null && m_leftActorHelper.ActorId == _1)
		{
			m_leftCtrl.CooperateGuardAnnounce(m_leftActorHelper);
			m_leftActor = m_leftActorHelper;
			m_defender = m_leftActorHelper;
			return;
		}
		if (m_rightActorHelper != null && m_rightActorHelper.ActorId == _1)
		{
			m_rightCtrl.CooperateGuardAnnounce(m_rightActorHelper);
			m_rightActor = m_rightActorHelper;
			m_defender = m_rightActorHelper;
			return;
		}
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1);
		if (actor != null)
		{
			if (m_leftActor.ActorId == _1)
			{
				m_rightCtrl.CooperateGuardAnnounce(actor);
				m_rightActor = actor;
				m_defender = actor;
			}
			else if (m_rightActor.ActorId == _1)
			{
				m_leftCtrl.CooperateGuardAnnounce(actor);
				m_leftActor = actor;
				m_defender = actor;
			}
		}
	}

	private void AttachBuf(ActionProcess _1, Action _1)
	{
		if (_1 is ActionProcessAttachBuf actionProcessAttachBuf)
		{
			int num = actionProcessAttachBuf.m_owner._0024AFC();
			if (m_leftCtrl.CheckSelfActor(num))
			{
				m_leftCtrl.AttachBuff(actionProcessAttachBuf.m_bufId);
			}
			else if (m_rightCtrl.CheckSelfActor(num))
			{
				m_rightCtrl.AttachBuff(actionProcessAttachBuf.m_bufId);
			}
		}
		_1?.Invoke();
	}

	private void BufTriggerAnnounce(ActionProcessBufTriggerAnnounce _1, Action _1)
	{
		int num = _1.m_owner._0024AFC();
		if (m_leftCtrl.CheckSelfActor(num))
		{
			m_leftCtrl.TriggerBuffAnnounce(_1.m_triggerBufId);
		}
		else if (m_rightCtrl.CheckSelfActor(num))
		{
			m_rightCtrl.TriggerBuffAnnounce(_1.m_triggerBufId);
		}
		_1?.Invoke();
	}

	private void UpdateCharImage(int _1, int _1, SpineAttackSpeedType _1, Action _1)
	{
		float maxTweenDurationByUIState;
		if (m_leftCtrl.CheckSelfOrHelpActor(_1))
		{
			string text = "SpineLeftAttack";
			switch (_1)
			{
			case SpineAttackSpeedType.Fast:
				text = "SpineLeftAttackFast";
				break;
			case SpineAttackSpeedType.Slow:
				text = "SpineLeftAttackSkill";
				break;
			case SpineAttackSpeedType.Skill3C:
				text = "SpineLeftAttackSkill3C";
				break;
			}
			maxTweenDurationByUIState = m_hitSpineAnimation.GetMaxTweenDurationByUIState(text);
			m_hitSpineAnimation.SetToUIStateExtra(text);
			m_leftSpineActor.SetActor(_1, EFlatActorRootType.BattleCombatUI, EFlatActorResourceType.CharacterShow);
			m_leftSpineActor.SetActiveSafely(_1: true);
		}
		else
		{
			string text2 = "SpineRightAttack";
			switch (_1)
			{
			case SpineAttackSpeedType.Fast:
				text2 = "SpineRightAttackFast";
				break;
			case SpineAttackSpeedType.Slow:
				text2 = "SpineRightAttackSkill";
				break;
			case SpineAttackSpeedType.Skill3C:
				text2 = "SpineRightAttackSkill3C";
				break;
			}
			maxTweenDurationByUIState = m_hitSpineAnimation.GetMaxTweenDurationByUIState(text2);
			m_hitSpineAnimation.SetToUIStateExtra(text2);
			m_rightSpineActor.SetActor(_1, EFlatActorRootType.BattleCombatUI, EFlatActorResourceType.CharacterShow);
			m_rightSpineActor.SetActiveSafely(_1: true);
		}
		Singleton<TimerManager>.Instance.Start(maxTweenDurationByUIState - m_attackAnimationEarlyEndTime, _1);
	}
}
