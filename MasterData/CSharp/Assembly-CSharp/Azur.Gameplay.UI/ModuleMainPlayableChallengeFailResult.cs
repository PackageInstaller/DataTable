using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.WorldPlayable;
using Gameplay.Manager.UIManager;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleMainPlayableChallengeFailResult : UIModule
{
	private const string FAILURE = "failure";

	private RectTransform m_failure;

	public const string MODULE_CONFIG_NAME = "moduleMainPlayableChallengeFailResult";

	private const float AUTO_CLOSE_DELAY = 5f;

	private TimerComponent m_TimerComponent;

	public override void BindComponent()
	{
		base.BindComponent();
		m_failure = bind.GetComponent<RectTransform>("failure");
	}

	public override void Created()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
		m_TimerComponent.AddTimerOnce("AutoClose", (float ud) =>
		{
			UIManager.Close(UIPageName.pagePlayableChallengeFailResult);
		}, 5f);
	}

	public override void Destroy()
	{
		m_TimerComponent.ClearTimer();
		base.Destroy();
	}

	private void OnChallengeSettle(EPlayableEvent id, VarList data)
	{
		if (id == EPlayableEvent.OnChallengeResult && !data.GetBool(1))
		{
			if (!m_failure.gameObject.activeSelf)
			{
				m_failure.gameObject.SetActive(value: true);
			}
			AudioManager.Play("Play_SFX_System_MountChallenge_Loose");
			m_TimerComponent.AddTimerOnce("AutoClose", (float ud) =>
			{
				AzurWorld.PlayableUnitMgr.Dispatch(EPlayableEvent.OnCoolRunningFailUiClose);
				UIManager.Close(UIPageName.pagePlayableChallengeFailResult);
			}, 5f);
		}
	}

	private void RegisterEventCallback()
	{
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnChallengeResult, OnChallengeSettle);
	}

	private void UnregisterEventCallback()
	{
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnChallengeResult, OnChallengeSettle);
	}
}
