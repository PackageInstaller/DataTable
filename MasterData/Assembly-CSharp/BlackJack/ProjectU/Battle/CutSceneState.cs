using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public abstract class CutSceneState : ProcessHandlerState
{
	private bool m_isSkipped;

	public bool isSkipped => m_isSkipped;

	protected virtual bool isSkipNeedLoading => false;

	protected override void OnSetListener()
	{
		base.OnSetListener();
		m_listener.RegisterListener<List<ActionProcess>>(EBattleEventID.ActorAction, OnActorAction);
	}

	protected override void OnTick(float _1)
	{
		base.OnTick(_1);
		if (m_battleInstance != null && isLoadingOrUnloading)
		{
			m_battleInstance._0024FCd(0u);
		}
	}

	private void OnActorAction(List<ActionProcess> _1)
	{
		HandleProcessList(_1);
	}

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024qNb(EventID.Battle_SkipCutScene, OnSkipCutScene);
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		Singleton<EventManager>.Instance._0024SNb(EventID.Battle_SkipCutScene, OnSkipCutScene);
	}

	private void OnSkipCutScene()
	{
		if (!isRunning)
		{
			return;
		}
		Battle4CutScene battleCutScene = m_battleInstance as Battle4CutScene;
		if (battleCutScene == null)
		{
			return;
		}
		TryClearClip();
		Pause(EPauseId.Main);
		m_isSkipped = true;
		AudioPlayUtility.SetMuteState(false, false, false, false);
		if (isSkipNeedLoading)
		{
			Action action = () =>
			{
				MonoSingleton<TimelineManager>.Instance.StopTimeline();
				MonoSingleton<DramaManager>.Instance.StopAllTimeline();
				battleCutScene._0024Wcd();
			};
			LoadingUITask.StartLoadingUITask(LoadingType.Black, action);
		}
		else
		{
			battleCutScene._0024Wcd();
		}
	}
}
