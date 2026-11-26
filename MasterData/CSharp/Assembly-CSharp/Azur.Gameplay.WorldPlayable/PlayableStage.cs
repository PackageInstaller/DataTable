using System;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.UI.BlackMask;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableStage : IClass
{
	private Action<PlayableStage, EStageExitReason> m_OnExitInternal;

	private Action<PlayableStage, PlayableStage, bool> m_OnEnter;

	private Action<PlayableStage, EStageExitReason> m_OnExit;

	private Action<PlayableStage> m_OnSkip;

	private bool m_WaitForExit;

	private EStageExitReason m_WaitForExitCachedReason;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool initialized { get; protected set; }

	public int id { get; protected set; }

	public int stageType { get; protected set; }

	public bool enableAutoExit => maxDuration > 0f;

	public float maxDuration { get; protected set; }

	public bool enableMinDuration => minDuration > 0f;

	public float minDuration { get; protected set; }

	public bool enableBlackMask { get; protected set; }

	public float blackMaskFadeTime { get; protected set; }

	public PlayableStageController controller { get; protected set; }

	public bool isRunning { get; protected set; }

	public float runningTime { get; protected set; }

	public void OnReset()
	{
		ResetRunningData();
		m_OnExit = null;
		m_OnEnter = null;
		m_OnSkip = null;
		id = 0;
		initialized = false;
		stageType = 0;
		maxDuration = 0f;
		minDuration = 0f;
		enableBlackMask = false;
		blackMaskFadeTime = 0f;
		controller = null;
		m_OnExitInternal = null;
	}

	public void ListenStageEnterEvent(Action<PlayableStage, PlayableStage, bool> callback)
	{
		if (callback != null)
		{
			m_OnEnter = (Action<PlayableStage, PlayableStage, bool>)Delegate.Combine(m_OnEnter, callback);
		}
	}

	public void CancelStageEnterEvent(Action<PlayableStage, PlayableStage, bool> callback)
	{
		if (callback != null)
		{
			m_OnEnter = (Action<PlayableStage, PlayableStage, bool>)Delegate.Remove(m_OnEnter, callback);
		}
	}

	public void ListenStageExitEvent(Action<PlayableStage, EStageExitReason> callback)
	{
		if (callback != null)
		{
			m_OnExit = (Action<PlayableStage, EStageExitReason>)Delegate.Combine(m_OnExit, callback);
		}
	}

	public void CancelStageExitEvent(Action<PlayableStage, EStageExitReason> callback)
	{
		if (callback != null)
		{
			m_OnExit = (Action<PlayableStage, EStageExitReason>)Delegate.Remove(m_OnExit, callback);
		}
	}

	public void ListenStageSkipEvent(Action<PlayableStage> callback)
	{
		if (callback != null)
		{
			m_OnSkip = (Action<PlayableStage>)Delegate.Combine(m_OnSkip, callback);
		}
	}

	public void CancelStageSkipEvent(Action<PlayableStage> callback)
	{
		if (callback != null)
		{
			m_OnSkip = (Action<PlayableStage>)Delegate.Remove(m_OnSkip, callback);
		}
	}

	internal void Init(int id, int stageType, float maxDuration, float minDuration, bool enableBlackMask, float blackMaskFadeTime, Action<PlayableStage, EStageExitReason> exitCallbackInternal, PlayableStageController controller)
	{
		if (!initialized)
		{
			if (controller == null || controller.playableUnit == null || controller.playableUnit.id == 0)
			{
				MJLog.LogError("玩法阶段初始化失败,所属阶段控制器不合法", ELogModule.Playable);
				return;
			}
			if (id == 0 || stageType == 0)
			{
				MJLog.LogError("玩法阶段初始化失败,阶段配置不合法,配置id:{0},玩法id:{1}", id, controller.playableUnit.id, ELogModule.Playable);
				return;
			}
			this.controller = controller;
			m_OnExitInternal = exitCallbackInternal;
			this.id = id;
			this.stageType = stageType;
			this.maxDuration = maxDuration;
			this.minDuration = minDuration;
			this.enableBlackMask = enableBlackMask;
			this.blackMaskFadeTime = blackMaskFadeTime;
			initialized = true;
		}
	}

	internal bool Enter(bool isEnterOnStart, PlayableStage prevStage)
	{
		if (isRunning)
		{
			return false;
		}
		isRunning = true;
		OnEnter(isEnterOnStart, prevStage);
		return true;
	}

	protected virtual void OnEnter(bool isEnterOnStart, PlayableStage prevStage)
	{
		if (enableBlackMask)
		{
			ShowBlackMask();
		}
		m_OnEnter?.Invoke(this, prevStage, isEnterOnStart);
	}

	internal void Exit(EStageExitReason reason)
	{
		if (isRunning)
		{
			if (reason == EStageExitReason.Framework)
			{
				ExitInternal(reason);
			}
			else if (enableMinDuration && runningTime < minDuration)
			{
				m_WaitForExit = true;
				m_WaitForExitCachedReason = reason;
			}
			else
			{
				ExitInternal(reason);
			}
		}
	}

	private void ExitInternal(EStageExitReason reason = EStageExitReason.None)
	{
		if (isRunning)
		{
			isRunning = false;
			OnExit(reason);
			m_OnExitInternal?.Invoke(this, reason);
			ResetRunningData();
		}
	}

	protected virtual void OnExit(EStageExitReason reason)
	{
		if (enableBlackMask)
		{
			HideBlackMask();
		}
		m_OnExit?.Invoke(this, reason);
	}

	internal void Skip()
	{
		OnSkip();
	}

	protected virtual void OnSkip()
	{
		m_OnSkip?.Invoke(this);
	}

	internal void Update(float deltaTime)
	{
		if (TickAndCheckIfNeedExit(deltaTime, out var reason))
		{
			ExitInternal(reason);
		}
		else
		{
			OnUpdate(deltaTime);
		}
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	internal virtual void OnPlayableStart()
	{
	}

	internal virtual void OnPlayableStop()
	{
		ResetRunningData();
		m_OnExit = null;
		m_OnEnter = null;
		m_OnSkip = null;
	}

	internal virtual void OnPlayableNodeDispose()
	{
	}

	private bool TickAndCheckIfNeedExit(float deltaTime, out EStageExitReason reason)
	{
		reason = EStageExitReason.None;
		if (enableAutoExit && runningTime >= maxDuration)
		{
			reason = EStageExitReason.TimeOut;
			return true;
		}
		if (m_WaitForExit && runningTime >= minDuration)
		{
			reason = m_WaitForExitCachedReason;
			m_WaitForExit = false;
			m_WaitForExitCachedReason = EStageExitReason.None;
			return true;
		}
		runningTime += deltaTime;
		return false;
	}

	private void StopAllRunningActions()
	{
	}

	private void ReleaseAllActions()
	{
	}

	private void ResetRunningData()
	{
		isRunning = false;
		runningTime = 0f;
		m_WaitForExit = false;
		m_WaitForExitCachedReason = EStageExitReason.None;
	}

	private void ShowBlackMask()
	{
		BlackMaskManager.Instance.Play(BlackMaskHelper.CreateWorldAdapterPro(blackMaskFadeTime, 0f, 0f, forbidInput: true, pauseTime: false, completeClose: false));
	}

	private void HideBlackMask()
	{
		BlackMaskManager.Instance.Play(BlackMaskHelper.CreateWorldAdapterPro(0f, 0f, blackMaskFadeTime, forbidInput: true, pauseTime: true, completeClose: true, ELuaBlackMaskType.FadeOut));
	}

	public override string ToString()
	{
		return $"{GetType()}:stageType:{stageType},stageId:{id}";
	}
}
