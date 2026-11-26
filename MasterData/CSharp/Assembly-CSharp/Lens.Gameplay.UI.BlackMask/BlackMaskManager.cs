using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.UI.BlackMask.Slot;
using UnityEngine;

namespace Lens.Gameplay.UI.BlackMask;

public class BlackMaskManager
{
	private enum EBlackMaskCloseIntent
	{
		None,
		FadeOut,
		HoldForContinuation
	}

	private enum EBlackMaskCommandType
	{
		Open,
		Close,
		CancelContinuation,
		SlotFadeIn,
		SlotLoadComplete,
		SlotStayComplete,
		SlotClosed,
		SlotTimeout,
		ForceCloseAll,
		Dispose
	}

	private sealed class BlackMaskEntry
	{
		internal readonly BlackMaskSpec Spec;

		internal readonly BlackMaskHandle Handle;

		internal readonly long EnqueueSequence;

		internal readonly BaseBlackMaskSlot Presenter;

		internal EBlackMaskCloseIntent CloseIntent;

		internal BlackMaskTiming CloseTiming;

		internal bool FadeInCompleted;

		internal bool LoadCompleted;

		internal bool Completed;

		internal List<Action<bool>> CloseCallbacks;

		internal BlackMaskEntry(BlackMaskSpec spec, BlackMaskHandle handle, long enqueueSequence, BaseBlackMaskSlot presenter)
		{
			Spec = spec;
			Handle = handle;
			EnqueueSequence = enqueueSequence;
			Presenter = presenter;
			CloseTiming = spec.Timing;
		}

		internal void AddCloseCallback(Action<bool> callback)
		{
			if (callback != null)
			{
				if (CloseCallbacks == null)
				{
					CloseCallbacks = new List<Action<bool>>(1);
				}
				CloseCallbacks.Add(callback);
			}
		}
	}

	private struct BlackMaskCommand
	{
		internal EBlackMaskCommandType Type;

		internal BlackMaskEntry Entry;

		internal BlackMaskHandle Handle;

		internal EBlackMaskSource Source;

		internal string Reason;

		internal float? FadeOutOverride;

		internal Action<bool> CloseCallback;

		internal bool IsContinuous;

		internal bool Success;
	}

	private static BlackMaskManager m_Instance;

	private readonly Dictionary<EBlackMaskSlotType, BaseBlackMaskSlot> m_Slots = new Dictionary<EBlackMaskSlotType, BaseBlackMaskSlot>();

	private readonly BlackMaskLockController m_LockController = new BlackMaskLockController();

	private readonly BlackMaskRecorder m_Recorder = new BlackMaskRecorder();

	private readonly List<BlackMaskEntry> m_WaitingQueue = new List<BlackMaskEntry>(8);

	private readonly Queue<BlackMaskCommand> m_CommandQueue = new Queue<BlackMaskCommand>(16);

	private BlackMaskEntry m_ActiveEntry;

	private EBlackMaskRuntimeState m_RuntimeState;

	private long m_HandleSequence;

	private long m_EnqueueSequence;

	private bool m_IsDrainingCommands;

	public static BlackMaskManager Instance
	{
		get
		{
			if (m_Instance == null)
			{
				m_Instance = new BlackMaskManager();
				m_Instance.Init();
			}
			return m_Instance;
		}
	}

	public bool IsAnyShowing
	{
		get
		{
			if (m_ActiveEntry != null)
			{
				return !m_ActiveEntry.Completed;
			}
			return false;
		}
	}

	internal static void CloseHandle(BlackMaskHandle handle, string reason, float? fadeOutOverride, Action<bool> onClosed, bool isContinuous)
	{
		if (m_Instance == null)
		{
			SafeInvoke(onClosed, value: false);
		}
		else
		{
			m_Instance.Close(handle, reason, fadeOutOverride, onClosed, isContinuous);
		}
	}

	private void Init()
	{
		RegisterSlot(EBlackMaskSlotType.Unified, new UnifiedMaskSlot());
		RegisterSlot(EBlackMaskSlotType.Task, new TaskMaskSlot());
		RegisterSlot(EBlackMaskSlotType.Story, new StoryMaskSlot());
		RegisterSlot(EBlackMaskSlotType.Narration, new NarrationMaskSlot());
		RegisterSlot(EBlackMaskSlotType.LuaPageMask, new LuaPageMaskSlot());
		RegisterSlot(EBlackMaskSlotType.Loading, new LoadingMaskSlot());
	}

	public BlackMaskHandle Play(BlackMaskRequest request)
	{
		if (request == null)
		{
			return null;
		}
		if (request.CloseOnly)
		{
			Close(request.Source, "CloseOnly");
			return null;
		}
		int priority = request.Priority ?? BlackMaskHelper.GetDefaultPriority(request.Source);
		BlackMaskSpec spec = BlackMaskSpec.Create(request, priority);
		BlackMaskEntry blackMaskEntry = CreateEntry(spec);
		Record("PlayRequested", spec, null);
		BlackMaskCallBackHelper.Invoke(BlackMaskCallBackHelper.Stage.PlayRequested, MakeRecord("PlayRequested", spec, null));
		EnqueueCommand(new BlackMaskCommand
		{
			Type = EBlackMaskCommandType.Open,
			Entry = blackMaskEntry
		});
		return blackMaskEntry.Handle;
	}

	public void Close(EBlackMaskSource source, string reason = "Close", float? fadeOutOverride = null, Action<bool> onClosed = null, bool isContinuous = false)
	{
		EnqueueCommand(new BlackMaskCommand
		{
			Type = EBlackMaskCommandType.Close,
			Source = source,
			Reason = reason,
			FadeOutOverride = fadeOutOverride,
			CloseCallback = onClosed,
			IsContinuous = isContinuous
		});
	}

	public void Close(BlackMaskHandle handle, string reason = "Close", float? fadeOutOverride = null, Action<bool> onClosed = null, bool isContinuous = false)
	{
		if (handle == null)
		{
			SafeInvoke(onClosed, value: false);
			return;
		}
		EnqueueCommand(new BlackMaskCommand
		{
			Type = EBlackMaskCommandType.Close,
			Handle = handle,
			Reason = reason,
			FadeOutOverride = fadeOutOverride,
			CloseCallback = onClosed,
			IsContinuous = isContinuous
		});
	}

	public void CancelContinuation(EBlackMaskSource source, string reason = "CancelContinuation")
	{
		EnqueueCommand(new BlackMaskCommand
		{
			Type = EBlackMaskCommandType.CancelContinuation,
			Source = source,
			Reason = reason
		});
	}

	public bool IsShowing(EBlackMaskSlotType slotType)
	{
		if (m_ActiveEntry != null && !m_ActiveEntry.Completed)
		{
			return m_ActiveEntry.Spec.SlotType == slotType;
		}
		return false;
	}

	public bool IsShowing(EBlackMaskSource source)
	{
		if (m_ActiveEntry != null && !m_ActiveEntry.Completed)
		{
			return m_ActiveEntry.Spec.Source == source;
		}
		return false;
	}

	public BlackMaskHandle GetActiveHandle(EBlackMaskSource source)
	{
		BlackMaskEntry activeEntry = m_ActiveEntry;
		if (activeEntry == null || activeEntry.Completed || activeEntry.Spec.Source != source)
		{
			return null;
		}
		return activeEntry.Handle;
	}

	public bool IsPending(EBlackMaskSource source)
	{
		for (int i = 0; i < m_WaitingQueue.Count; i++)
		{
			if (m_WaitingQueue.get_Item(i).Spec.Source == source)
			{
				return true;
			}
		}
		return false;
	}

	public void Dispose()
	{
		EnqueueCommand(new BlackMaskCommand
		{
			Type = EBlackMaskCommandType.Dispose,
			Reason = "Dispose"
		});
	}

	internal void OnSlotFadeIn(BlackMaskHandle handle, bool success)
	{
		EnqueueCommand(new BlackMaskCommand
		{
			Type = EBlackMaskCommandType.SlotFadeIn,
			Handle = handle,
			Success = success
		});
	}

	internal void OnSlotLoadComplete(BlackMaskHandle handle, bool success)
	{
		EnqueueCommand(new BlackMaskCommand
		{
			Type = EBlackMaskCommandType.SlotLoadComplete,
			Handle = handle,
			Success = success
		});
	}

	internal void OnSlotStayComplete(BlackMaskHandle handle)
	{
		EnqueueCommand(new BlackMaskCommand
		{
			Type = EBlackMaskCommandType.SlotStayComplete,
			Handle = handle
		});
	}

	internal void OnSlotClosed(BlackMaskHandle handle, bool success, string reason)
	{
		EnqueueCommand(new BlackMaskCommand
		{
			Type = EBlackMaskCommandType.SlotClosed,
			Handle = handle,
			Success = success,
			Reason = reason
		});
	}

	internal void OnSlotTimeout(BlackMaskHandle handle)
	{
		EnqueueCommand(new BlackMaskCommand
		{
			Type = EBlackMaskCommandType.SlotTimeout,
			Handle = handle
		});
	}

	public void ForceCloseAll(string reason = null)
	{
		EnqueueCommand(new BlackMaskCommand
		{
			Type = EBlackMaskCommandType.ForceCloseAll,
			Reason = (reason ?? "ForceCloseAll")
		});
	}

	public void ClearRecords()
	{
		m_Recorder.Clear();
	}

	internal BlackMaskRecord MakeRecord(string eventType, BlackMaskSpec spec, string reason, EBlackMaskSource? sourceOverride = null)
	{
		return m_Recorder.MakeRecord(eventType, spec, reason, sourceOverride);
	}

	public BlackMaskSnapshot GetSnapshot()
	{
		return null;
	}

	private void RegisterSlot(EBlackMaskSlotType type, BaseBlackMaskSlot slot)
	{
		slot.Manager = this;
		slot.SlotType = type;
		slot.OnCreate();
		m_Slots.set_Item(type, slot);
	}

	private BlackMaskEntry CreateEntry(BlackMaskSpec spec)
	{
		m_Slots.TryGetValue(spec.SlotType, out var value);
		BlackMaskHandle handle = new BlackMaskHandle
		{
			HandleId = ++m_HandleSequence,
			State = EBlackMaskState.Pending,
			CreatedFrame = Time.frameCount,
			CreatedRealtime = Time.realtimeSinceStartup,
			Spec = spec
		};
		return new BlackMaskEntry(spec, handle, ++m_EnqueueSequence, value);
	}

	private void EnqueueCommand(BlackMaskCommand command)
	{
		m_CommandQueue.Enqueue(command);
		if (m_IsDrainingCommands)
		{
			return;
		}
		m_IsDrainingCommands = true;
		try
		{
			while (m_CommandQueue.Count > 0)
			{
				BlackMaskCommand command2 = m_CommandQueue.Dequeue();
				try
				{
					ProcessCommand(command2);
				}
				catch (Exception ex)
				{
					MJLog.LogException(ex);
				}
			}
		}
		finally
		{
			m_IsDrainingCommands = false;
		}
	}

	private void ProcessCommand(BlackMaskCommand command)
	{
		switch (command.Type)
		{
		case EBlackMaskCommandType.Open:
			OpenCore(command.Entry);
			break;
		case EBlackMaskCommandType.Close:
			CloseCore(command);
			break;
		case EBlackMaskCommandType.CancelContinuation:
			CancelContinuationCore(command.Source, command.Reason);
			break;
		case EBlackMaskCommandType.SlotFadeIn:
			OnSlotFadeInCore(command.Handle, command.Success);
			break;
		case EBlackMaskCommandType.SlotLoadComplete:
			OnSlotLoadCompleteCore(command.Handle, command.Success);
			break;
		case EBlackMaskCommandType.SlotStayComplete:
			OnSlotStayCompleteCore(command.Handle);
			break;
		case EBlackMaskCommandType.SlotClosed:
			OnSlotClosedCore(command.Handle, command.Success, command.Reason);
			break;
		case EBlackMaskCommandType.SlotTimeout:
			OnSlotTimeoutCore(command.Handle);
			break;
		case EBlackMaskCommandType.ForceCloseAll:
			ForceCloseAllCore(command.Reason);
			break;
		case EBlackMaskCommandType.Dispose:
			DisposeCore(command.Reason);
			break;
		}
	}

	private void OpenCore(BlackMaskEntry entry)
	{
		if (entry?.Presenter == null || !entry.Presenter.CanPlay(entry.Spec))
		{
			CompleteEntry(entry, EBlackMaskResult.Failed);
		}
		else if (m_ActiveEntry == null || m_RuntimeState == EBlackMaskRuntimeState.Idle)
		{
			StartEntry(entry);
		}
		else if (m_RuntimeState == EBlackMaskRuntimeState.WaitingForContinuation)
		{
			EnqueueWaiting(entry, "active released for continuation");
			TryAdvanceReleasedActive();
		}
		else if (entry.Spec.Priority > m_ActiveEntry.Spec.Priority)
		{
			Preempt(m_ActiveEntry, entry);
		}
		else if (m_RuntimeState == EBlackMaskRuntimeState.Covered)
		{
			if (entry.Spec.Priority < m_ActiveEntry.Spec.Priority)
			{
				EnqueueWaiting(entry, "lower priority");
				return;
			}
			if (ActiveWantsContinuation() && CanHandoff(m_ActiveEntry, entry))
			{
				Handoff(m_ActiveEntry, entry);
				return;
			}
			if (ActiveWantsContinuation())
			{
				Record("ContinuousDowngraded", entry.Spec, "presenter is not compatible");
			}
			EnqueueWaiting(entry, "same priority normal replace");
			StartFadeOut(m_ActiveEntry, m_ActiveEntry.Spec.Timing, "same priority replace");
		}
		else
		{
			EnqueueWaiting(entry, "active opening or fading out");
		}
	}

	private void StartEntry(BlackMaskEntry entry)
	{
		m_ActiveEntry = entry;
		m_RuntimeState = EBlackMaskRuntimeState.Opening;
		entry.Handle.State = EBlackMaskState.FadingIn;
		m_LockController.Apply(entry.Handle);
		Record("Play", entry.Spec, null);
		BlackMaskCallBackHelper.Invoke(BlackMaskCallBackHelper.Stage.Activated, MakeRecord("Activated", entry.Spec, null));
		try
		{
			entry.Presenter.Play(entry.Spec, entry.Handle);
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex);
			FailActiveEntry(entry, "play exception");
		}
	}

	private void CloseCore(BlackMaskCommand command)
	{
		bool flag = ((command.Handle != null) ? (m_ActiveEntry?.Handle == command.Handle) : (m_ActiveEntry != null && m_ActiveEntry.Spec.Source == command.Source));
		BlackMaskSpec spec = command.Handle?.Spec ?? (flag ? m_ActiveEntry.Spec : null);
		EBlackMaskSource value = command.Handle?.Source ?? command.Source;
		Record("CloseRequested", spec, command.Reason, value);
		BlackMaskCallBackHelper.Invoke(BlackMaskCallBackHelper.Stage.CloseRequested, MakeRecord("CloseRequested", spec, command.Reason, value));
		if (flag)
		{
			BlackMaskEntry activeEntry = m_ActiveEntry;
			if (m_RuntimeState == EBlackMaskRuntimeState.FadingOut)
			{
				activeEntry.AddCloseCallback(command.CloseCallback);
				return;
			}
			BlackMaskTiming timing = (activeEntry.CloseTiming = ResolveCloseTiming(activeEntry.Spec.Timing, command.FadeOutOverride));
			if (command.IsContinuous)
			{
				activeEntry.CloseIntent = EBlackMaskCloseIntent.HoldForContinuation;
				SafeInvoke(command.CloseCallback, value: true);
				if (m_RuntimeState != EBlackMaskRuntimeState.Opening)
				{
					m_RuntimeState = EBlackMaskRuntimeState.WaitingForContinuation;
					activeEntry.Handle.State = EBlackMaskState.Holding;
					TryAdvanceReleasedActive();
				}
			}
			else
			{
				activeEntry.AddCloseCallback(command.CloseCallback);
				StartFadeOut(activeEntry, timing, command.Reason);
			}
		}
		else
		{
			bool value2 = ((command.Handle != null) ? RemoveWaitingByHandle(command.Handle) : RemoveWaitingBySource(command.Source));
			SafeInvoke(command.CloseCallback, value2);
		}
	}

	private void CancelContinuationCore(EBlackMaskSource source, string reason)
	{
		BlackMaskEntry activeEntry = m_ActiveEntry;
		if (activeEntry == null || activeEntry.Spec.Source != source || activeEntry.CloseIntent != EBlackMaskCloseIntent.HoldForContinuation)
		{
			Record("CancelContinuationIgnored", activeEntry?.Spec, reason);
			return;
		}
		Record("ContinuationCancelled", activeEntry.Spec, reason);
		StartFadeOut(activeEntry, activeEntry.CloseTiming, reason);
	}

	private void OnSlotFadeInCore(BlackMaskHandle handle, bool success)
	{
		if (!IsActiveHandle(handle))
		{
			return;
		}
		CompleteFadeIn(m_ActiveEntry, success);
		if (success)
		{
			m_ActiveEntry.Handle.State = EBlackMaskState.Holding;
			if (m_ActiveEntry.CloseIntent == EBlackMaskCloseIntent.HoldForContinuation)
			{
				m_RuntimeState = EBlackMaskRuntimeState.WaitingForContinuation;
				TryAdvanceReleasedActive();
			}
			else
			{
				m_RuntimeState = EBlackMaskRuntimeState.Covered;
				TryAdvanceCoveredQueue();
			}
		}
	}

	private void OnSlotLoadCompleteCore(BlackMaskHandle handle, bool success)
	{
		if (IsActiveHandle(handle))
		{
			CompleteLoad(m_ActiveEntry, success);
		}
	}

	private void OnSlotStayCompleteCore(BlackMaskHandle handle)
	{
		if (IsActiveHandle(handle) && m_RuntimeState != EBlackMaskRuntimeState.FadingOut)
		{
			bool flag = m_WaitingQueue.Count > 0;
			bool flag2 = m_ActiveEntry.CloseIntent == EBlackMaskCloseIntent.HoldForContinuation;
			if ((m_ActiveEntry.Spec.IsContinuous & flag) | flag2)
			{
				m_RuntimeState = EBlackMaskRuntimeState.WaitingForContinuation;
				m_ActiveEntry.Handle.State = EBlackMaskState.Holding;
				TryAdvanceReleasedActive();
			}
			else
			{
				StartFadeOut(m_ActiveEntry, m_ActiveEntry.Spec.Timing, "stay complete");
			}
		}
	}

	private void OnSlotClosedCore(BlackMaskHandle handle, bool success, string reason)
	{
		if (IsActiveHandle(handle))
		{
			BlackMaskEntry activeEntry = m_ActiveEntry;
			m_ActiveEntry = null;
			m_RuntimeState = EBlackMaskRuntimeState.Idle;
			activeEntry.Handle.State = EBlackMaskState.Closed;
			Record(success ? "Closed" : "Failed", activeEntry.Spec, reason);
			StartNextQueued();
			CompleteEntry(activeEntry, (!success) ? EBlackMaskResult.Failed : EBlackMaskResult.Closed);
			BlackMaskCallBackHelper.Invoke(BlackMaskCallBackHelper.Stage.Closed, MakeRecord(success ? "Closed" : "Failed", activeEntry.Spec, reason));
		}
	}

	private void OnSlotTimeoutCore(BlackMaskHandle handle)
	{
		if (IsActiveHandle(handle))
		{
			BlackMaskEntry activeEntry = m_ActiveEntry;
			m_ActiveEntry = null;
			m_RuntimeState = EBlackMaskRuntimeState.Idle;
			SafeForceClose(activeEntry.Presenter, "presenter timeout");
			StartNextQueued();
			CompleteEntry(activeEntry, EBlackMaskResult.Failed);
			Record("Timeout", activeEntry.Spec, "presenter timeout");
		}
	}

	private void TryAdvanceCoveredQueue()
	{
		if (m_RuntimeState != EBlackMaskRuntimeState.Covered || m_ActiveEntry == null || m_WaitingQueue.Count == 0)
		{
			return;
		}
		BlackMaskEntry blackMaskEntry = m_WaitingQueue.get_Item(0);
		if (blackMaskEntry.Spec.Priority < m_ActiveEntry.Spec.Priority)
		{
			return;
		}
		if (blackMaskEntry.Spec.Priority > m_ActiveEntry.Spec.Priority)
		{
			m_WaitingQueue.RemoveAt(0);
			Preempt(m_ActiveEntry, blackMaskEntry);
			return;
		}
		if (ActiveWantsContinuation() && CanHandoff(m_ActiveEntry, blackMaskEntry))
		{
			m_WaitingQueue.RemoveAt(0);
			Handoff(m_ActiveEntry, blackMaskEntry);
			return;
		}
		if (ActiveWantsContinuation())
		{
			Record("ContinuousDowngraded", blackMaskEntry.Spec, "presenter is not compatible");
		}
		StartFadeOut(m_ActiveEntry, m_ActiveEntry.Spec.Timing, "queued same priority replace");
	}

	private void TryAdvanceReleasedActive()
	{
		if (m_RuntimeState == EBlackMaskRuntimeState.WaitingForContinuation && m_ActiveEntry != null && m_WaitingQueue.Count != 0)
		{
			BlackMaskEntry blackMaskEntry = m_WaitingQueue.get_Item(0);
			if (CanHandoff(m_ActiveEntry, blackMaskEntry))
			{
				m_WaitingQueue.RemoveAt(0);
				Handoff(m_ActiveEntry, blackMaskEntry);
			}
			else
			{
				Record("ContinuousDowngraded", blackMaskEntry.Spec, "presenter is not compatible");
				StartFadeOut(m_ActiveEntry, m_ActiveEntry.CloseTiming, "continuous downgraded");
			}
		}
	}

	private void Handoff(BlackMaskEntry oldEntry, BlackMaskEntry nextEntry)
	{
		EBlackMaskRuntimeState runtimeState = m_RuntimeState;
		m_LockController.Apply(nextEntry.Handle);
		m_ActiveEntry = nextEntry;
		m_RuntimeState = EBlackMaskRuntimeState.Covered;
		nextEntry.Handle.State = EBlackMaskState.Holding;
		bool flag;
		try
		{
			flag = oldEntry.Presenter.HandoffCovered(nextEntry.Spec, oldEntry.Handle, nextEntry.Handle);
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex);
			flag = false;
		}
		if (!flag)
		{
			m_ActiveEntry = oldEntry;
			m_RuntimeState = runtimeState;
			oldEntry.Handle.State = EBlackMaskState.Holding;
			nextEntry.Handle.State = EBlackMaskState.Pending;
			m_LockController.Release(nextEntry.Handle);
			EnqueueWaiting(nextEntry, "handoff failed");
			Record("ContinuousDowngraded", nextEntry.Spec, "handoff failed");
			StartFadeOut(oldEntry, oldEntry.CloseTiming, "handoff failed");
		}
		else
		{
			Record("Handoff", nextEntry.Spec, null);
			CompleteEntry(oldEntry, EBlackMaskResult.Handoff);
		}
	}

	private void Preempt(BlackMaskEntry oldEntry, BlackMaskEntry nextEntry)
	{
		m_LockController.Apply(nextEntry.Handle);
		m_ActiveEntry = nextEntry;
		m_RuntimeState = EBlackMaskRuntimeState.Opening;
		nextEntry.Handle.State = EBlackMaskState.FadingIn;
		bool flag = false;
		if (oldEntry.Presenter == nextEntry.Presenter && nextEntry.Presenter.SupportsVisualPreempt)
		{
			try
			{
				flag = nextEntry.Presenter.PreemptFromCurrentVisual(nextEntry.Spec, oldEntry.Handle, nextEntry.Handle);
			}
			catch (Exception ex)
			{
				MJLog.LogException(ex);
			}
		}
		if (!flag)
		{
			SafeForceClose(oldEntry.Presenter, "preempted");
			try
			{
				nextEntry.Presenter.Play(nextEntry.Spec, nextEntry.Handle);
				flag = true;
			}
			catch (Exception ex2)
			{
				MJLog.LogException(ex2);
			}
		}
		Record("Preempted", oldEntry.Spec, "higher priority request");
		CompleteEntry(oldEntry, EBlackMaskResult.Preempted);
		BlackMaskCallBackHelper.Invoke(BlackMaskCallBackHelper.Stage.Interrupted, MakeRecord("Preempted", oldEntry.Spec, "higher priority request"));
		if (flag)
		{
			Record("Play", nextEntry.Spec, "preempt");
			BlackMaskCallBackHelper.Invoke(BlackMaskCallBackHelper.Stage.Activated, MakeRecord("Activated", nextEntry.Spec, "preempt"));
			return;
		}
		m_ActiveEntry = null;
		m_RuntimeState = EBlackMaskRuntimeState.Idle;
		SafeForceClose(nextEntry.Presenter, "preempt play failed");
		CompleteEntry(nextEntry, EBlackMaskResult.Failed);
		StartNextQueued();
	}

	private void StartFadeOut(BlackMaskEntry entry, BlackMaskTiming timing, string reason)
	{
		if (m_ActiveEntry != entry || m_RuntimeState == EBlackMaskRuntimeState.FadingOut)
		{
			return;
		}
		entry.CloseIntent = EBlackMaskCloseIntent.FadeOut;
		entry.CloseTiming = timing;
		entry.Handle.State = EBlackMaskState.FadingOut;
		m_RuntimeState = EBlackMaskRuntimeState.FadingOut;
		Record("FadeOut", entry.Spec, reason);
		try
		{
			entry.Presenter.Close(timing, reason);
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex);
			FailActiveEntry(entry, "fade out exception");
		}
	}

	private void StartNextQueued()
	{
		if (m_ActiveEntry == null && m_WaitingQueue.Count != 0)
		{
			BlackMaskEntry entry = m_WaitingQueue.get_Item(0);
			m_WaitingQueue.RemoveAt(0);
			StartEntry(entry);
		}
	}

	private void EnqueueWaiting(BlackMaskEntry entry, string reason)
	{
		entry.Handle.State = EBlackMaskState.Pending;
		int i;
		for (i = 0; i < m_WaitingQueue.Count; i++)
		{
			BlackMaskEntry blackMaskEntry = m_WaitingQueue.get_Item(i);
			if (entry.Spec.Priority > blackMaskEntry.Spec.Priority || (entry.Spec.Priority == blackMaskEntry.Spec.Priority && entry.EnqueueSequence < blackMaskEntry.EnqueueSequence))
			{
				break;
			}
		}
		m_WaitingQueue.Insert(i, entry);
		Record("Enqueued", entry.Spec, reason);
	}

	private bool RemoveWaitingBySource(EBlackMaskSource source)
	{
		bool result = false;
		for (int num = m_WaitingQueue.Count - 1; num >= 0; num--)
		{
			BlackMaskEntry blackMaskEntry = m_WaitingQueue.get_Item(num);
			if (blackMaskEntry.Spec.Source == source)
			{
				m_WaitingQueue.RemoveAt(num);
				CompleteEntry(blackMaskEntry, EBlackMaskResult.Cancelled);
				Record("RemovedFromQueue", blackMaskEntry.Spec, "close source match");
				result = true;
			}
		}
		return result;
	}

	private bool RemoveWaitingByHandle(BlackMaskHandle handle)
	{
		for (int num = m_WaitingQueue.Count - 1; num >= 0; num--)
		{
			BlackMaskEntry blackMaskEntry = m_WaitingQueue.get_Item(num);
			if (blackMaskEntry.Handle == handle)
			{
				m_WaitingQueue.RemoveAt(num);
				CompleteEntry(blackMaskEntry, EBlackMaskResult.Cancelled);
				Record("RemovedFromQueue", blackMaskEntry.Spec, "close handle match");
				return true;
			}
		}
		return false;
	}

	private void CompleteEntry(BlackMaskEntry entry, EBlackMaskResult result)
	{
		if (entry != null && !entry.Completed)
		{
			entry.Completed = true;
			entry.Handle.State = ResultToHandleState(result);
			if (!entry.FadeInCompleted)
			{
				entry.FadeInCompleted = true;
				SafeInvoke(entry.Spec.OnFadeIn, value: false);
			}
			if (!entry.LoadCompleted)
			{
				entry.LoadCompleted = true;
				SafeInvoke(entry.Spec.OnLoadComplete, value: false);
			}
			m_LockController.Release(entry.Handle);
			bool value = result == EBlackMaskResult.Closed;
			SafeInvoke(entry.Spec.OnClosed, value);
			InvokeCloseCallbacks(entry.CloseCallbacks, value);
			SafeInvoke(entry.Spec.OnCompleted, result);
		}
	}

	private void CompleteFadeIn(BlackMaskEntry entry, bool success)
	{
		if (entry != null && !entry.Completed && !entry.FadeInCompleted)
		{
			entry.FadeInCompleted = true;
			SafeInvoke(entry.Spec.OnFadeIn, success);
			Record("FadeInComplete", entry.Spec, success ? "ok" : "fail");
			BlackMaskCallBackHelper.Invoke(BlackMaskCallBackHelper.Stage.FadeInComplete, MakeRecord("FadeInComplete", entry.Spec, success ? "ok" : "fail"));
		}
	}

	private void CompleteLoad(BlackMaskEntry entry, bool success)
	{
		if (entry != null && !entry.Completed && !entry.LoadCompleted)
		{
			entry.LoadCompleted = true;
			SafeInvoke(entry.Spec.OnLoadComplete, success);
			Record("LoadComplete", entry.Spec, success ? "ok" : "fail");
			BlackMaskCallBackHelper.Invoke(BlackMaskCallBackHelper.Stage.LoadComplete, MakeRecord("LoadComplete", entry.Spec, success ? "ok" : "fail"));
		}
	}

	private void ForceCloseAllCore(string reason)
	{
		BlackMaskEntry activeEntry = m_ActiveEntry;
		m_ActiveEntry = null;
		m_RuntimeState = EBlackMaskRuntimeState.Idle;
		if (activeEntry != null)
		{
			SafeForceClose(activeEntry.Presenter, reason);
			CompleteEntry(activeEntry, EBlackMaskResult.ForceClosed);
		}
		while (m_WaitingQueue.Count > 0)
		{
			int index = m_WaitingQueue.Count - 1;
			BlackMaskEntry entry = m_WaitingQueue.get_Item(index);
			m_WaitingQueue.RemoveAt(index);
			CompleteEntry(entry, EBlackMaskResult.Cancelled);
		}
		m_LockController.ReleaseAll();
		Record("ForceCloseAll", null, reason);
		BlackMaskCallBackHelper.Invoke(BlackMaskCallBackHelper.Stage.ForceCloseAll, MakeRecord("ForceCloseAll", null, reason));
	}

	private void DisposeCore(string reason)
	{
		ForceCloseAllCore(reason);
		m_Slots.Clear();
		m_CommandQueue.Clear();
		BlackMaskCallBackHelper.ClearAll();
		m_Instance = null;
	}

	private void FailActiveEntry(BlackMaskEntry entry, string reason)
	{
		if (m_ActiveEntry == entry)
		{
			m_ActiveEntry = null;
			m_RuntimeState = EBlackMaskRuntimeState.Idle;
			SafeForceClose(entry.Presenter, reason);
			Record("Failed", entry.Spec, reason);
			StartNextQueued();
			CompleteEntry(entry, EBlackMaskResult.Failed);
		}
	}

	private bool ActiveWantsContinuation()
	{
		if (m_ActiveEntry != null)
		{
			if (!m_ActiveEntry.Spec.IsContinuous)
			{
				return m_ActiveEntry.CloseIntent == EBlackMaskCloseIntent.HoldForContinuation;
			}
			return true;
		}
		return false;
	}

	private static bool CanHandoff(BlackMaskEntry active, BlackMaskEntry next)
	{
		if (active != null && next != null && active.Presenter == next.Presenter && active.Presenter.SupportsHandoff)
		{
			return active.Presenter.CanHandoffCovered(next.Spec);
		}
		return false;
	}

	private bool IsActiveHandle(BlackMaskHandle handle)
	{
		if (handle != null && m_ActiveEntry != null)
		{
			return m_ActiveEntry.Handle == handle;
		}
		return false;
	}

	private static BlackMaskTiming ResolveCloseTiming(BlackMaskTiming original, float? fadeOutOverride)
	{
		if (!fadeOutOverride.HasValue)
		{
			return original;
		}
		return BlackMaskTiming.FromSegments(original.FadeInSeconds, original.StaySeconds, fadeOutOverride.Value);
	}

	private static EBlackMaskState ResultToHandleState(EBlackMaskResult result)
	{
		if (result != EBlackMaskResult.Closed)
		{
			return EBlackMaskState.Cancelled;
		}
		return EBlackMaskState.Closed;
	}

	private static void InvokeCloseCallbacks(List<Action<bool>> callbacks, bool value)
	{
		if (callbacks != null)
		{
			for (int i = 0; i < callbacks.Count; i++)
			{
				SafeInvoke(callbacks.get_Item(i), value);
			}
			callbacks.Clear();
		}
	}

	private static void SafeInvoke(Action<bool> callback, bool value)
	{
		if (callback == null)
		{
			return;
		}
		try
		{
			callback(value);
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex);
		}
	}

	private static void SafeInvoke(Action<EBlackMaskResult> callback, EBlackMaskResult result)
	{
		if (callback == null)
		{
			return;
		}
		try
		{
			callback(result);
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex);
		}
	}

	private static void SafeForceClose(BaseBlackMaskSlot presenter, string reason)
	{
		if (presenter == null)
		{
			return;
		}
		try
		{
			presenter.ForceClose(reason);
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex);
		}
	}

	private void Record(string eventType, BlackMaskSpec spec, string reason, EBlackMaskSource? sourceOverride = null)
	{
		EBlackMaskSource? eBlackMaskSource = sourceOverride;
		if (!eBlackMaskSource.HasValue)
		{
			_ = spec?.Source;
		}
		else
		{
			eBlackMaskSource.GetValueOrDefault();
		}
		m_Recorder.Record(eventType, spec, reason, sourceOverride);
	}
}
