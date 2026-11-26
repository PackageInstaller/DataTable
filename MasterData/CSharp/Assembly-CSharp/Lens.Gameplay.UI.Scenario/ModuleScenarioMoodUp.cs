using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleScenarioMoodUp : UIModule
{
	protected const string GO_MOOD = "go_mood";

	protected const string ANIM_PLAY = "anim_play";

	protected const string ANIM_ON_END = "anim_onEnd";

	protected const string GO_VX = "go_vx";

	protected const string ANIM_STOP = "anim_stop";

	protected GameObjectBinderWrapBool m_goMood;

	protected LAnimationBinderWrap<string> m_animPlay;

	protected LAnimationBinderWrap<UnityAction<string>> m_animOnEnd;

	protected GameObjectBinderWrapBool m_goVx;

	protected LAnimationBinderWrapBool m_animStop;

	protected const string PARSTAR_LOVE = "parstar_love";

	protected ParticleSystem m_parstarLove;

	private const string MOOD_UP_ANIM_NAME = "anim_common_moodup_in";

	private bool m_hasPendingPlay;

	private bool m_isPlaying;

	private int m_moodLevel;

	public override void BindComponent()
	{
		base.BindComponent();
		m_parstarLove = bind.GetComponent<ParticleSystem>("parstar_love");
		m_goMood = new GameObjectBinderWrapBool("go_mood", bind);
		m_animPlay = new LAnimationBinderWrap<string>("anim_play", bind);
		m_animOnEnd = new LAnimationBinderWrap<UnityAction<string>>("anim_onEnd", bind);
		m_goVx = new GameObjectBinderWrapBool("go_vx", bind);
		m_animStop = new LAnimationBinderWrapBool("anim_stop", bind);
	}

	public override void Created()
	{
		m_animOnEnd.Add = OnAnimationEnd;
		ParticleSystem.MainModule main = m_parstarLove.main;
		main.playOnAwake = false;
		StopAnim();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_moodLevel = AzurWorld.scenarioManager.RuntimeData.MoodLevel;
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVStateChanged, OnStateChanged);
		UIManager.RegisterEvent(EUIStatus.PreOpen, OnPageStatusChanged);
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageStatusChanged);
		UIManager.RegisterEvent(EUIStatus.Hide, OnPageStatusChanged);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageStatusChanged);
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVStateChanged, OnStateChanged);
		UIManager.UnregisterEvent(EUIStatus.PreOpen, OnPageStatusChanged);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageStatusChanged);
		UIManager.UnregisterEvent(EUIStatus.Hide, OnPageStatusChanged);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageStatusChanged);
		m_hasPendingPlay = false;
		StopAnim();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshAnimationVisibility();
	}

	public override void OnHide()
	{
		base.OnHide();
		m_hasPendingPlay = false;
		StopAnim();
	}

	private void OnDataChange(EScenarioEvent id, VarList args)
	{
		int moodLevel = AzurWorld.scenarioManager.RuntimeData.MoodLevel;
		bool flag = moodLevel > m_moodLevel;
		m_moodLevel = moodLevel;
		if (flag)
		{
			m_hasPendingPlay = true;
			RefreshAnimationVisibility();
		}
	}

	private void OnStateChanged(EScenarioEvent id, VarList args)
	{
		RefreshAnimationVisibility();
	}

	private void OnPageStatusChanged(EUIStatus id, VarList args)
	{
		RefreshAnimationVisibility();
	}

	private void RefreshAnimationVisibility()
	{
		if (!IsMoodAnimationEnabledForCurrentHost() && !CanDeferMoodAnimationForHeadPat())
		{
			m_hasPendingPlay = false;
		}
		if (CanShowMoodAnimation())
		{
			TryPlayPendingAnim();
		}
		else
		{
			StopAnim();
		}
	}

	private bool CanDeferMoodAnimationForHeadPat()
	{
		if (GetParentPage() is PageRaisingScenarioMain_Qiandai)
		{
			return AzurWorld.scenarioManager.StateMachine.curStateType == EStateType.Headpat;
		}
		return false;
	}

	private void TryPlayPendingAnim()
	{
		if (m_hasPendingPlay && CanShowMoodAnimation())
		{
			m_hasPendingPlay = false;
			PlayAnim();
		}
	}

	private bool IsParentPageOnTop()
	{
		return GetParentPage()?.isOnTop ?? false;
	}

	private bool IsMoodAnimationEnabledForCurrentHost()
	{
		if (!IsRaisingMainParentPage())
		{
			return true;
		}
		EStateType curStateType = AzurWorld.scenarioManager.StateMachine.curStateType;
		if (curStateType != EStateType.StateRaisingMainTrain)
		{
			return curStateType == EStateType.StateRaisingMainTrial;
		}
		return true;
	}

	private bool CanShowMoodAnimation()
	{
		if (IsMoodAnimationEnabledForCurrentHost())
		{
			return IsParentPageOnTop();
		}
		return false;
	}

	private bool IsRaisingMainParentPage()
	{
		Page parentPage = GetParentPage();
		if (!(parentPage is PageRaisingScenarioMain))
		{
			return parentPage is PageRaisingScenarioMain_Qiandai;
		}
		return true;
	}

	private void PlayAnim()
	{
		StopAnim();
		m_isPlaying = true;
		m_goMood.Value = true;
		m_goVx.Value = true;
		m_animPlay.Value = "anim_common_moodup_in";
		m_parstarLove.Play(withChildren: true);
		AudioManager.Play("Play_SFX_System_UI_Cul_104001_Mood_Improve");
	}

	private void StopAnim()
	{
		m_isPlaying = false;
		m_parstarLove.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		m_goVx.Value = false;
		m_goMood.Value = false;
		m_animStop.Value = true;
	}

	private void OnAnimationEnd(string animName)
	{
		if (animName == "anim_common_moodup_in")
		{
			StopAnim();
		}
	}
}
