using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI.BlackMask;

internal sealed class BlackMaskLockController
{
	private const string UnifiedTimeLockKey = "BlackMaskManager_UnifiedMask";

	private const string UnifiedCursorLockKey = "BlackMaskManager_UnifiedCursor";

	private static readonly Action<AliveEntity> PauseAIAction = PauseAI;

	private static readonly Action<AliveEntity> ResumeAIAction = ResumeAI;

	private readonly HashSet<long> m_AIPauseHolders = new HashSet<long>();

	private readonly HashSet<long> m_InputLockHolders = new HashSet<long>();

	private readonly HashSet<long> m_TimeLockHolders = new HashSet<long>();

	private readonly HashSet<long> m_CursorLockHolders = new HashSet<long>();

	internal bool IsInputLocked => m_InputLockHolders.Count > 0;

	internal bool IsTimeLocked => m_TimeLockHolders.Count > 0;

	internal bool IsAIPaused => m_AIPauseHolders.Count > 0;

	internal void Apply(BlackMaskHandle handle)
	{
		BlackMaskSpec blackMaskSpec = handle?.Spec;
		if (blackMaskSpec == null)
		{
			return;
		}
		if (blackMaskSpec.BlockInput && m_InputLockHolders.Add(handle.HandleId))
		{
			handle.AppliedInputLock = true;
			if (m_InputLockHolders.Count == 1)
			{
				InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.Task);
			}
		}
		if (handle.SlotType == EBlackMaskSlotType.Unified && blackMaskSpec.CursorPolicy == EBlackMaskCursorPolicy.Show && m_CursorLockHolders.Add(handle.HandleId))
		{
			handle.AppliedCursorLock = true;
			if (m_CursorLockHolders.Count == 1)
			{
				UIManager.uiListenerMiddleware?.ControlCameraLock("BlackMaskManager_UnifiedCursor", isLock: true);
			}
		}
		if (handle.SlotType == EBlackMaskSlotType.Unified && blackMaskSpec.BlockWorldTime && m_TimeLockHolders.Add(handle.HandleId))
		{
			handle.AppliedTimeLock = true;
			if (m_TimeLockHolders.Count == 1)
			{
				UIManager.uiListenerMiddleware?.ControlTimeLock("BlackMaskManager_UnifiedMask", isLock: true);
			}
		}
		if (blackMaskSpec.PauseAIWhenNoTimeLock && !blackMaskSpec.BlockWorldTime && m_AIPauseHolders.Add(handle.HandleId))
		{
			handle.AppliedAIPause = true;
			if (m_AIPauseHolders.Count == 1)
			{
				ForEachAliveEntity(PauseAIAction);
			}
		}
	}

	internal void Release(BlackMaskHandle handle)
	{
		if (handle == null)
		{
			return;
		}
		if (handle.AppliedInputLock)
		{
			handle.AppliedInputLock = false;
			if (m_InputLockHolders.Remove(handle.HandleId) && m_InputLockHolders.Count == 0)
			{
				InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Task);
			}
		}
		if (handle.AppliedCursorLock)
		{
			handle.AppliedCursorLock = false;
			if (m_CursorLockHolders.Remove(handle.HandleId) && m_CursorLockHolders.Count == 0)
			{
				UIManager.uiListenerMiddleware?.ControlCameraLock("BlackMaskManager_UnifiedCursor", isLock: false);
			}
		}
		if (handle.AppliedTimeLock)
		{
			handle.AppliedTimeLock = false;
			if (m_TimeLockHolders.Remove(handle.HandleId) && m_TimeLockHolders.Count == 0)
			{
				UIManager.uiListenerMiddleware?.ControlTimeLock("BlackMaskManager_UnifiedMask", isLock: false);
			}
		}
		if (handle.AppliedAIPause)
		{
			handle.AppliedAIPause = false;
			if (m_AIPauseHolders.Remove(handle.HandleId) && m_AIPauseHolders.Count == 0)
			{
				ForEachAliveEntity(ResumeAIAction);
			}
		}
	}

	internal void ReleaseAll()
	{
		if (m_InputLockHolders.Count > 0)
		{
			m_InputLockHolders.Clear();
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Task);
		}
		if (m_CursorLockHolders.Count > 0)
		{
			m_CursorLockHolders.Clear();
			UIManager.uiListenerMiddleware?.ControlCameraLock("BlackMaskManager_UnifiedCursor", isLock: false);
		}
		if (m_TimeLockHolders.Count > 0)
		{
			m_TimeLockHolders.Clear();
			UIManager.uiListenerMiddleware?.ControlTimeLock("BlackMaskManager_UnifiedMask", isLock: false);
		}
		if (m_AIPauseHolders.Count > 0)
		{
			m_AIPauseHolders.Clear();
			ForEachAliveEntity(ResumeAIAction);
		}
	}

	private static void ForEachAliveEntity(Action<AliveEntity> action)
	{
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		if (allEntities == null)
		{
			return;
		}
		foreach (EntityHandle item in allEntities)
		{
			AliveEntity entity = item.GetEntity<AliveEntity>();
			if (entity != null && entity.IsValid() && entity.isAlive)
			{
				action(entity);
			}
		}
	}

	private static void PauseAI(AliveEntity entity)
	{
		entity.PauseAI();
	}

	private static void ResumeAI(AliveEntity entity)
	{
		entity.ResumeAI();
	}
}
