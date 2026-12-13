using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class NormalAttackProcessAdapter : AttackBaseProcessAdapter
{
	protected static int[] m_skillAnnounceEfxIds = new int[2] { 10000010, 10000011 };

	protected ActionProcessOnHit m_hitProcess;

	protected SceneActorBase m_hitter;

	protected bool m_canIgnoreDistance;

	protected float m_distancePreBattle;

	protected bool m_isAttackerOwnerTeam;

	protected bool m_isDodge;

	protected virtual bool needSwitchCamera => true;

	protected override void OnInit()
	{
		base.OnInit();
		m_isAttackerOwnerTeam = m_attackProcess.m_owner._0024GFC()._0024Uub();
		m_hitProcess = FindActionProcessByProcessType(ProcessType.ProcessType_OnHit) as ActionProcessOnHit;
		InitHitter();
		m_canIgnoreDistance = false;
		if (m_attackProcess.Type == ProcessType.ProcessType_NormalAttack || m_attackProcess.Type == ProcessType.ProcessType_NormalAttackFast)
		{
			m_canIgnoreDistance = ConfigDataLoader.Instance.CheckSkillIsRange(m_attackProcess.m_skillId);
		}
	}

	protected override ProcessClip OnGetPerformanceClip()
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		if (!isScenePerformance && !needShowAnimation)
		{
			sequenceProcessClip.Add(CombatUIPerformProcessClip.Create(m_attackProcess));
			sequenceProcessClip.Add(GetOtherProcessClip());
			return sequenceProcessClip;
		}
		string text = string.Empty;
		string voice = string.Empty;
		switch (m_attackProcess.Type)
		{
		case ProcessType.ProcessType_NormalAttackFast:
			sequenceProcessClip.Add(NotifyActorCombatActNameProcessClip.Create(CombatActType.FightBackFastAct, m_isAttackerOwnerTeam));
			voice = m_attacker.BattleActorInfo.CharacterShowInfo.FastAttackVoice;
			break;
		case ProcessType.ProcessType_NormalChasingStrike:
		case ProcessType.ProcessType_NormalChasingStrikeFast:
			sequenceProcessClip.Add(NotifyActorCombatActNameProcessClip.Create(CombatActType.ChaseAct, m_isAttackerOwnerTeam));
			text = "Combat_ChaseHitAnnounce";
			voice = m_attacker.BattleActorInfo.CharacterShowInfo.ChaseAttackVoice;
			break;
		case ProcessType.ProcessType_NormalDoubleHit:
			sequenceProcessClip.Add(NotifyActorCombatActNameProcessClip.Create(CombatActType.DoubleAct, m_isAttackerOwnerTeam));
			text = "Combat_DoubleHitAnnounce";
			voice = m_attacker.BattleActorInfo.CharacterShowInfo.DoubleAttackVoice;
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			DramaTimeline dramaTimeline = BattleHelper._0024Xub(m_attacker, text, m_skillAnnounceEfxIds, _1: false, attackProcess.Type);
			sequenceProcessClip.Add(WaitDramaTimelineProcessClip.Create(dramaTimeline, _1: true, OnAnnounceEnd));
		}
		if (!m_canIgnoreDistance)
		{
			AdjustToSuitablePositionProcessClip adjustToSuitablePositionProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<AdjustToSuitablePositionProcessClip>();
			adjustToSuitablePositionProcessClip.attacker = m_attacker;
			adjustToSuitablePositionProcessClip.hitter = m_hitter;
			adjustToSuitablePositionProcessClip.characterMotion = m_characterMotion;
			sequenceProcessClip.Add(adjustToSuitablePositionProcessClip);
		}
		sequenceProcessClip.Add(GetCallbackClip(CalcDistance));
		sequenceProcessClip.Add(CameraSwitchProcessClip.Create(GetCameraSwitchFlag()));
		sequenceProcessClip.Add(NotifyCombatBloodUIStateProcessClip.Create((m_skillAdapter != null && m_skillAdapter.isGiant) || m_isAttackerOwnerTeam));
		if (!string.IsNullOrEmpty(voice))
		{
			sequenceProcessClip.Add(GetCallbackClip(() =>
			{
				AudioPlayUtility.Play3DSound(voice, m_attacker.soundRoot);
			}));
		}
		sequenceProcessClip.Add(m_dramaHandler.GetDramaTimelineProcessClip(out var ));
		sequenceProcessClip.Add(DelayProcessClip.Create(GetActionsInterval(), _1: true));
		sequenceProcessClip.Add(NotifyActorCombatActNameProcessClip.Create(CombatActType.None, _1: false));
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		parallelProcessClip.Add(sequenceProcessClip);
		parallelProcessClip.Add(GetLastDramaFinishClip());
		return parallelProcessClip;
	}

	private void OnAnnounceEnd()
	{
		m_attacker.ResetAnimatorSpeed(EActorAnimSpeedPriority.Double);
		m_attacker.ResetAnimatorSpeed(EActorAnimSpeedPriority.ChasingStrike);
		m_hitter.ResetAnimatorSpeed(EActorAnimSpeedPriority.Double);
		m_hitter.ResetAnimatorSpeed(EActorAnimSpeedPriority.ChasingStrike);
	}

	private bool GetCameraSwitchFlag()
	{
		if (m_attacker != null && m_attacker.BattleActorInfo.CharacterInfo.IsGiantism)
		{
			if (m_isAttackerOwnerTeam)
			{
				return false;
			}
			return true;
		}
		if (m_hitter != null && m_hitter.BattleActorInfo.CharacterInfo.IsGiantism)
		{
			if (m_isAttackerOwnerTeam)
			{
				return true;
			}
			return false;
		}
		return m_isAttackerOwnerTeam;
	}

	protected override bool CheckPerformance()
	{
		if (m_hitter == null && m_hitProcess == null)
		{
			m_hitProcess = (GetParentOf(ProcessType.ProcessType_AttackBegin) as AttackProcessAdapter)?.FindActionProcessByProcessType(ProcessType.ProcessType_OnHit) as ActionProcessOnHit;
			InitHitter();
		}
		if (m_hitter == null)
		{
			Debug.LogError("受击者找不到");
			return false;
		}
		return base.CheckPerformance();
	}

	private void InitHitter()
	{
		if (m_hitProcess != null && !(m_hitter != null))
		{
			int num = m_hitProcess.m_owner._0024AFC();
			m_hitter = BattleSceneActorManager.Instance.GetSceneActor(num);
			m_isDodge = m_hitProcess.m_damageInfo.m_damageFlag == 2;
		}
	}

	protected override ProcessClip GetEndProcessClip()
	{
		if (needSwitchCamera && needShowAnimation)
		{
			return GetLastSwitchCameraClip();
		}
		return null;
	}

	protected void CalcDistance()
	{
		if (m_attacker != null && m_hitter != null)
		{
			m_distancePreBattle = Vector3.Distance(m_attacker.transform.position, m_hitter.transform.position);
		}
	}

	protected ProcessClip GetLastSwitchCameraClip()
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		if (!BattleLocalManager.Instance.needSkipPerform)
		{
			sequenceProcessClip.Add(CameraSwitchProcessClip.Create(!m_isAttackerOwnerTeam));
		}
		sequenceProcessClip.Add(NotifyCombatBloodUIStateProcessClip.Create(m_isAttackerOwnerTeam));
		sequenceProcessClip.funcOnCustomCheckCanStart = GetCameraSwitchStatus;
		return sequenceProcessClip;
	}

	protected bool GetCameraSwitchStatus()
	{
		if (m_skillAdapter != null && m_skillAdapter.isGiant)
		{
			return false;
		}
		if (nextAttackProcess == null || nextAttackProcess.Type != ProcessType.ProcessType_NormalFightBack)
		{
			return false;
		}
		if (m_characterMotion == null)
		{
			return false;
		}
		if (m_hitter == null)
		{
			return false;
		}
		float distancePreBattle = m_distancePreBattle;
		if (IsSwitchActorCamp())
		{
			float num = 0f;
			bool flag = nextAttackProcess.Type == ProcessType.ProcessType_NormalFightBack;
			for (int i = 0; i < m_characterMotion.m_units.Count; i++)
			{
				if ((i == m_characterMotion.m_units.Count - 1) & flag)
				{
					ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_hitter.CharacterId);
					int signRestraint = m_hitProcess.m_damageInfo.m_signRestraint;
					if (m_isDodge)
					{
						num += m_hitter.CharacterMotionParams.m_dodgeActualDistance;
					}
					else
					{
						num = ((signRestraint < 0) ? (num + m_hitter.CharacterMotionParams.m_defenseActualDistance) : (num + m_hitter.CharacterMotionParams.m_restrainActualDistance));
					}
				}
				else
				{
					num += m_characterMotion.m_units.get_Item(i).m_motionDistance;
				}
			}
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(nextAttackProcess.m_owner._0024AFC());
			if (sceneActor != null)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(nextAttackProcess.m_skillId);
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = null;
				if (m_attacker != null && m_attacker.BattleActorInfo != null)
				{
					configDataCharacterShowInfo = m_attacker.BattleActorInfo.CharacterShowInfo;
				}
				ConfigDataDramaBehavior configDataDramaBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(BattleHelper._0024zub(configDataCharacterShowInfo, configDataSkillInfo, nextAttackProcess.Type));
				return sceneActor.GetCharacterMotion(configDataDramaBehavior.Animation)._0024Btb(distancePreBattle + num - m_characterMotion.m_moveLength);
			}
		}
		return false;
	}

	public override float GetOnHitMoveLength(int _1)
	{
		if (m_characterMotion == null)
		{
			return 0f;
		}
		bool flag = false;
		if (nextAttackProcess != null)
		{
			flag = nextAttackProcess.Type == ProcessType.ProcessType_NormalFightBack || nextAttackProcess.Type == ProcessType.ProcessType_NormalChasingStrike;
		}
		if ((_1 == m_characterMotion.m_units.Count - 1) & flag)
		{
			float num = 0f;
			for (int i = 0; i < m_characterMotion.m_units.Count - 1; i++)
			{
				num += m_characterMotion.m_units.get_Item(i).m_motionDistance;
			}
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(nextAttackProcess.m_owner._0024AFC());
			if (sceneActor != null)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(nextAttackProcess.m_skillId);
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = null;
				if (m_attacker != null && m_attacker.BattleActorInfo != null)
				{
					configDataCharacterShowInfo = m_attacker.BattleActorInfo.CharacterShowInfo;
				}
				ConfigDataDramaBehavior configDataDramaBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(BattleHelper._0024zub(configDataCharacterShowInfo, configDataSkillInfo, nextAttackProcess.Type));
				CharacterMotion characterMotion = sceneActor.GetCharacterMotion(configDataDramaBehavior.Animation);
				return m_distancePreBattle + num + characterMotion.SuitDistance - m_characterMotion.m_moveLength;
			}
		}
		else if (_1 < m_characterMotion.m_units.Count - 1)
		{
			return m_characterMotion.m_units.get_Item(_1).m_motionDistance;
		}
		return 0f;
	}

	public override void OnRelease()
	{
		m_hitProcess = null;
		m_hitter = null;
		base.OnRelease();
	}
}
