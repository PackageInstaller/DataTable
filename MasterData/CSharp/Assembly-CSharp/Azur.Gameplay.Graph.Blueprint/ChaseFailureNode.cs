using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldElapse;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.FleeseChase;
using Azur.Gameplay.WorldPlayable.HanyouyouChase;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("追逐失败与跳过挑战", 0)]
[Category("世界/玩法")]
[Description("两段追逐共用失败计数；失败下插结束或超时后重置，每累计三次失败询问是否跳过挑战。")]
public class ChaseFailureNode : BasePlayableFlowNode
{
	[Name("失败下插剧情ID", 0)]
	public BBParameter<int> failStoryID;

	[Name("失败下插保底时间(秒)", 0)]
	public BBParameter<float> failureTimeout = new BBParameter<float>
	{
		value = 10f
	};

	[Name("提示标题Words Key", 0)]
	public BBParameter<string> titleText = new BBParameter<string>
	{
		value = "task_dungeon_10073_skip_title"
	};

	[Name("提示内容Words Key", 0)]
	public BBParameter<string> contentText = new BBParameter<string>
	{
		value = "task_dungeon_10073_skip_des"
	};

	[Name("跳过按钮Words Key", 0)]
	public BBParameter<string> confirmText = new BBParameter<string>
	{
		value = "task_dungeon_10073_skip_1"
	};

	[Name("继续按钮Words Key", 0)]
	public BBParameter<string> cancelText = new BBParameter<string>
	{
		value = "task_dungeon_10073_skip_2"
	};

	private FlowOutput m_OnStarted;

	private FlowOutput m_OnFailureStarted;

	private FlowOutput m_OnMovementInputRestricted;

	private FlowOutput m_OnMovementInputReleased;

	private FlowOutput m_OnFleeseRestart;

	private FlowOutput m_OnHanyouyouRestart;

	private FlowOutput m_OnSkip;

	private PlayerInputIgnoreHandle m_CombatInputIgnore;

	private PlayerInputIgnoreHandle m_MovementInputIgnore;

	private Timer m_FailureTimerOwner;

	private int m_FailureTimer;

	private int m_RequestVersion;

	private bool m_Active;

	private bool m_FailurePending;

	private bool m_StoryPending;

	private bool m_ChoicePending;

	private bool m_IsHanyouyouFailure;

	private Action<bool, StoryRealEndCallbackParam> m_StoryEndCallback;

	private int m_FreedomStoryId;

	private bool m_FreedomStoryStarted;

	private bool m_RequestingFreedomStory;

	private IEventDispatcher<EFreedomDialogEvent>.Listener m_FreedomStartCallback;

	private IEventDispatcher<EFreedomDialogEvent>.Listener m_FreedomStopCallback;

	private PageCommonTipParams m_PromptParams;

	private Action m_PromptClosedCallback;

	protected override bool listenPlayableStartEvent => true;

	protected override bool listenPlayableStopEvent => true;

	protected override void RegisterPorts()
	{
		AddFlowInput("开始挑战", OnBeginChallenge);
		AddFlowInput("二层限制开始", OnFloor2RestrictionStart);
		AddFlowInput("小玉失败", (Flow f) =>
		{
			BeginFailure(isHanyouyou: false);
		});
		AddFlowInput("寒悠悠失败", (Flow f) =>
		{
			BeginFailure(isHanyouyou: true);
		});
		AddFlowInput("小玉手动重置", (Flow f) =>
		{
			BeginManualRestart(isHanyouyou: false);
		});
		AddFlowInput("寒悠悠手动重置", (Flow f) =>
		{
			BeginManualRestart(isHanyouyou: true);
		});
		AddFlowInput("重置完成", OnRestartComplete);
		m_OnStarted = AddFlowOutput("开始完成");
		m_OnFailureStarted = AddFlowOutput("失败开始时");
		m_OnMovementInputRestricted = AddFlowOutput("移动限制开始时");
		m_OnMovementInputReleased = AddFlowOutput("移动限制解除时", "失败限制解除时");
		m_OnFleeseRestart = AddFlowOutput("小玉重置");
		m_OnHanyouyouRestart = AddFlowOutput("寒悠悠重置");
		m_OnSkip = AddFlowOutput("跳过挑战");
	}

	protected override void OnStart()
	{
		base.OnStart();
		m_Active = true;
	}

	protected override void OnStop()
	{
		try
		{
			StopChallenge();
		}
		finally
		{
			base.OnStop();
		}
	}

	protected override void OnPlayableStart(PlayableUnit playable)
	{
		m_Active = true;
	}

	protected override void OnPlayableStop(PlayableUnit playable)
	{
		StopChallenge();
	}

	private void StopChallenge()
	{
		m_Active = false;
		try
		{
			CancelPendingFailure();
		}
		finally
		{
			if (m_CombatInputIgnore != null)
			{
				ClassManager.Free(m_CombatInputIgnore);
				m_CombatInputIgnore = null;
			}
			ReleaseMovementInput();
		}
	}

	private void CancelPendingFailure()
	{
		m_RequestVersion++;
		m_StoryPending = false;
		m_FailurePending = false;
		m_ChoicePending = false;
		StopFailureTimer();
		StopOwnedStory();
		CloseOwnedPrompt();
	}

	private void BeginManualRestart(bool isHanyouyou)
	{
		if (m_Active)
		{
			CancelPendingFailure();
			m_FailurePending = true;
			m_IsHanyouyouFailure = isHanyouyou;
			ContinueAfterWorldResumed(m_RequestVersion, RestartCurrentStage);
		}
	}

	private void OnBeginChallenge(Flow flow)
	{
		if (m_Active)
		{
			if (m_CombatInputIgnore == null)
			{
				m_CombatInputIgnore = ClassManager.Get<PlayerInputIgnoreHandle>();
				m_CombatInputIgnore.IgnoreInput(EPlayerInputType.ignoreAttack);
				m_CombatInputIgnore.IgnoreInput(EPlayerInputType.ignoreSkill);
				m_CombatInputIgnore.IgnoreInput(EPlayerInputType.ignoreUltimateSkill);
				m_CombatInputIgnore.IgnoreInput(EPlayerInputType.ignorePetSkill);
				m_CombatInputIgnore.IgnoreInput(EPlayerInputType.ignoreJointStrikeSkill);
				m_CombatInputIgnore.IgnoreInput(EPlayerInputType.ignoreCountermeasures);
				m_CombatInputIgnore.IgnoreInput(EPlayerInputType.ignoreFlightSkill);
				m_CombatInputIgnore.IgnoreInput(EPlayerInputType.ignoreFlightUltimateSkill);
			}
			m_OnStarted.Call(flow);
		}
	}

	private void OnFloor2RestrictionStart(Flow flow)
	{
		if (m_Active && !m_FailurePending)
		{
			LockMovementInput();
		}
	}

	private void BeginFailure(bool isHanyouyou)
	{
		if (!m_Active || m_FailurePending || Playable == null)
		{
			return;
		}
		PlayableResetComponent playableResetComponent = Playable.GetComponent<PlayableResetComponent>() ?? Playable.AddComponent<PlayableResetComponent>();
		if (playableResetComponent == null)
		{
			return;
		}
		m_FailurePending = true;
		m_StoryPending = true;
		m_IsHanyouyouFailure = isHanyouyou;
		int businessResetCount = playableResetComponent.businessResetCount + 1;
		playableResetComponent.businessResetCount = businessResetCount;
		int requestVersion = ++m_RequestVersion;
		LockMovementInput();
		m_OnFailureStarted.Call(default);
		if (!IsPendingStory(requestVersion))
		{
			return;
		}
		float num = failureTimeout?.value ?? 10f;
		if (num <= 0f)
		{
			num = 10f;
		}
		StopFailureTimer();
		m_FailureTimerOwner = AzurWorld.Instance.worldTimer;
		m_FailureTimer = m_FailureTimerOwner.Once((float _) =>
		{
			CompleteFailureStory(requestVersion, timedOut: true);
		}, num);
		int num2 = failStoryID?.value ?? 0;
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(num2);
		if (data.rowOffset > 0 && data.storyType == 2)
		{
			RegisterFreedomStoryEvents(num2, requestVersion);
		}
		m_StoryEndCallback = (bool success, StoryRealEndCallbackParam param) =>
		{
			if (IsPendingStory(requestVersion) && m_FreedomStoryId <= 0)
			{
				if (success)
				{
					CompleteFailureStory(requestVersion, timedOut: false);
				}
				else
				{
					m_StoryEndCallback = null;
				}
			}
		};
		try
		{
			m_RequestingFreedomStory = m_FreedomStoryId > 0;
			AzurWorld.StoryMgr.PlayStory(num2, m_StoryEndCallback, isContinuous: false, null, null, null, null, ignoreCheckRepeat: true, null, () => IsPendingStory(requestVersion));
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex, ELogModule.Playable);
		}
		finally
		{
			m_RequestingFreedomStory = false;
		}
	}

	private bool IsPendingStory(int requestVersion)
	{
		if (m_Active && m_FailurePending && m_StoryPending)
		{
			return requestVersion == m_RequestVersion;
		}
		return false;
	}

	private void CompleteFailureStory(int requestVersion, bool timedOut)
	{
		if (!IsPendingStory(requestVersion))
		{
			return;
		}
		m_StoryPending = false;
		StopFailureTimer();
		if (timedOut)
		{
			StopOwnedStory();
		}
		else
		{
			m_StoryEndCallback = null;
			UnregisterFreedomStoryEvents();
			m_FreedomStoryId = 0;
			m_FreedomStoryStarted = false;
		}
		ContinueAfterWorldResumed(requestVersion, () =>
		{
			PlayableResetComponent playableResetComponent = Playable?.GetComponent<PlayableResetComponent>();
			if (playableResetComponent != null && playableResetComponent.businessResetCount >= 3)
			{
				ShowSkipPrompt(requestVersion);
			}
			else
			{
				RestartCurrentStage();
			}
		});
	}

	private void ContinueAfterWorldResumed(int requestVersion, Action continuation)
	{
		if (!m_Active || !m_FailurePending || requestVersion != m_RequestVersion)
		{
			return;
		}
		StopFailureTimer();
		m_FailureTimerOwner = AzurWorld.Instance.worldTimer;
		m_FailureTimer = m_FailureTimerOwner.Once((float _) =>
		{
			if (m_Active && m_FailurePending && requestVersion == m_RequestVersion)
			{
				StopFailureTimer();
				DungeonManager dungeonMgr = AzurWorld.DungeonMgr;
				if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld | ETimePauseFlag.AI) || (dungeonMgr != null && (dungeonMgr.GetIsReqExitDungeon || dungeonMgr.GetIsReqReEnterDungeon)))
				{
					ContinueAfterWorldResumed(requestVersion, continuation);
				}
				else
				{
					continuation();
				}
			}
		}, 0f);
	}

	private void ShowSkipPrompt(int requestVersion)
	{
		m_ChoicePending = true;
		PageCommonTipParams pageCommonTipParams = (m_PromptParams = ClassManager.Get<PageCommonTipParams>());
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue(titleText.value);
		pageCommonTipParams.txtContent = TDWordsTable.GetValue(contentText.value);
		pageCommonTipParams.txtConfirm = TDWordsTable.GetValue(confirmText.value);
		pageCommonTipParams.txtCancel = TDWordsTable.GetValue(cancelText.value);
		pageCommonTipParams.hideCancel = false;
		bool skip = false;
		pageCommonTipParams.confirmCallback = () =>
		{
			skip = true;
		};
		pageCommonTipParams.cancelCallback = () =>
		{
			skip = false;
		};
		pageCommonTipParams.closeCallback = () =>
		{
			skip = false;
		};
		m_PromptClosedCallback = () =>
		{
			OnSkipPromptClosed(requestVersion, skip);
		};
		pageCommonTipParams.pageClosedCallback = m_PromptClosedCallback;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnSkipPromptClosed(int requestVersion, bool skip)
	{
		if (m_Active && m_ChoicePending && requestVersion == m_RequestVersion && m_PromptParams != null)
		{
			m_PromptParams = null;
			m_PromptClosedCallback = null;
			ContinueAfterWorldResumed(requestVersion, () =>
			{
				ResolveChoice(requestVersion, skip);
			});
		}
	}

	private void ResolveChoice(int requestVersion, bool skip)
	{
		if (!m_Active || !m_ChoicePending || requestVersion != m_RequestVersion)
		{
			return;
		}
		m_ChoicePending = false;
		m_PromptParams = null;
		m_PromptClosedCallback = null;
		PlayableResetComponent playableResetComponent = Playable?.GetComponent<PlayableResetComponent>();
		if (playableResetComponent != null)
		{
			playableResetComponent.businessResetCount = 0;
		}
		if (skip)
		{
			PlayableModuleComponent playableModuleComponent = Playable?.GetComponent<PlayableModuleComponent>();
			if (playableModuleComponent != null)
			{
				if (playableModuleComponent.TryGetPlayableModule<FleeseChase>(out var module))
				{
					module.Skip();
				}
				if (playableModuleComponent.TryGetPlayableModule<HanyouyouChase>(out var module2))
				{
					module2.Skip();
				}
			}
			m_OnSkip.Call(default);
		}
		else
		{
			RestartCurrentStage();
		}
	}

	private void RestartCurrentStage()
	{
		if (m_IsHanyouyouFailure)
		{
			m_OnHanyouyouRestart.Call(default);
		}
		else
		{
			m_OnFleeseRestart.Call(default);
		}
	}

	private void OnRestartComplete(Flow flow)
	{
		if (!m_StoryPending && !m_ChoicePending && m_FailureTimer == 0)
		{
			m_FailurePending = false;
			ReleaseMovementInput();
		}
	}

	private void LockMovementInput()
	{
		if (m_MovementInputIgnore == null)
		{
			m_MovementInputIgnore = ClassManager.Get<PlayerInputIgnoreHandle>();
			m_MovementInputIgnore.IgnoreInput(EPlayerInputType.ignoreEvade);
			m_MovementInputIgnore.IgnoreInput(EPlayerInputType.ignoreJump);
			m_OnMovementInputRestricted.Call(default);
		}
	}

	private void ReleaseMovementInput()
	{
		if (m_MovementInputIgnore != null)
		{
			ClassManager.Free(m_MovementInputIgnore);
			m_MovementInputIgnore = null;
			m_OnMovementInputReleased.Call(default);
		}
	}

	private void StopFailureTimer()
	{
		if (m_FailureTimer != 0)
		{
			m_FailureTimerOwner.Stop(m_FailureTimer);
			m_FailureTimer = 0;
		}
		m_FailureTimerOwner = null;
	}

	private void StopOwnedStory()
	{
		Action<bool, StoryRealEndCallbackParam> storyEndCallback = m_StoryEndCallback;
		m_StoryEndCallback = null;
		int freedomStoryId = m_FreedomStoryId;
		bool freedomStoryStarted = m_FreedomStoryStarted;
		UnregisterFreedomStoryEvents();
		m_FreedomStoryId = 0;
		m_FreedomStoryStarted = false;
		m_RequestingFreedomStory = false;
		if (freedomStoryStarted)
		{
			AzurWorld.FreedomDialogMgr?.StopFreedomDialog(freedomStoryId, skipAnim: true);
		}
		StoryManager storyMgr = AzurWorld.StoryMgr;
		if (storyEndCallback != null && storyMgr?.controller?.playParam?.storyRealEndCallback == storyEndCallback)
		{
			storyMgr.Stop();
		}
	}

	private void RegisterFreedomStoryEvents(int storyId, int requestVersion)
	{
		m_FreedomStoryId = storyId;
		m_FreedomStoryStarted = false;
		m_FreedomStartCallback = (EFreedomDialogEvent type, VarList args) =>
		{
			if (IsPendingStory(requestVersion) && m_RequestingFreedomStory && args.GetInt(0) == storyId)
			{
				m_FreedomStoryStarted = true;
			}
		};
		m_FreedomStopCallback = (EFreedomDialogEvent type, VarList args) =>
		{
			if (IsPendingStory(requestVersion) && m_FreedomStoryStarted && args.GetInt(0) == storyId)
			{
				m_FreedomStoryStarted = false;
				CompleteFailureStory(requestVersion, timedOut: false);
			}
		};
		AzurWorld.FreedomDialogMgr.RegisterEvent(EFreedomDialogEvent.Start, m_FreedomStartCallback);
		AzurWorld.FreedomDialogMgr.RegisterEvent(EFreedomDialogEvent.Stop, m_FreedomStopCallback);
	}

	private void UnregisterFreedomStoryEvents()
	{
		if (m_FreedomStartCallback != null)
		{
			AzurWorld.FreedomDialogMgr?.UnregisterEvent(EFreedomDialogEvent.Start, m_FreedomStartCallback);
		}
		if (m_FreedomStopCallback != null)
		{
			AzurWorld.FreedomDialogMgr?.UnregisterEvent(EFreedomDialogEvent.Stop, m_FreedomStopCallback);
		}
		m_FreedomStartCallback = null;
		m_FreedomStopCallback = null;
	}

	private void CloseOwnedPrompt()
	{
		PageCommonTipParams promptParams = m_PromptParams;
		Action promptClosedCallback = m_PromptClosedCallback;
		m_PromptParams = null;
		m_PromptClosedCallback = null;
		if (promptParams != null && promptClosedCallback != null && UIManager.GetPage("pageCommonTip")?.options == promptParams && promptParams.pageClosedCallback == promptClosedCallback)
		{
			UIManager.Close("pageCommonTip");
		}
	}
}
