using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Lens.Framework;

namespace Azur.Gameplay.FunctionJump;

public class FunctionJumpManager : BasePlay
{
	private static FunctionJumpManager s_Instance;

	private readonly Dictionary<int, FunctionJumpAction> m_JumpActions = new Dictionary<int, FunctionJumpAction>();

	private readonly HashSet<int> m_OpenFunctionIds = new HashSet<int>();

	private readonly HashSet<int> m_ForbidFunctionIds = new HashSet<int>();

	private readonly HashSet<int> m_InterruptFunctionIds = new HashSet<int>();

	private readonly HashSet<int> m_ToInterFunctionIds = new HashSet<int>();

	private readonly Dictionary<int, HashSet<int>> m_ForbiddenReasons = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, HashSet<int>> m_InterruptReasons = new Dictionary<int, HashSet<int>>();

	private readonly FunctionMutexConfig m_Config = new FunctionMutexConfig();

	private readonly List<int> m_CloseSnapshot = new List<int>();

	public static FunctionJumpManager Instance => s_Instance;

	protected override void OnCreate()
	{
		s_Instance = this;
	}

	protected override void OnDispose()
	{
		ResetAllState(clearConfigCache: true);
		if (s_Instance == this)
		{
			s_Instance = null;
		}
	}

	public FunctionJumpAction GetJumpAction(int sId)
	{
		if (m_JumpActions.TryGetValue(sId, out var value))
		{
			return value;
		}
		return null;
	}

	public bool IsActive(int funcId)
	{
		return m_OpenFunctionIds.Contains(funcId);
	}

	public bool IsForbid(int funcId, ICollection<int> forbidReasons = null)
	{
		return HasForbiddenReason(funcId, forbidReasons);
	}

	public bool IsSuspended(int funcId)
	{
		return HasInterruptReason(funcId);
	}

	public IReadOnlyCollection<int> GetOpenFunctionIds()
	{
		return m_OpenFunctionIds;
	}

	public IReadOnlyCollection<int> GetToInterFunctionIds(int funcId)
	{
		m_ToInterFunctionIds.Clear();
		List<int> mutexFunctionIds = m_Config.GetMutexFunctionIds(funcId);
		for (int i = 0; i < mutexFunctionIds.Count; i++)
		{
			if (m_OpenFunctionIds.Contains(mutexFunctionIds.get_Item(i)))
			{
				m_ToInterFunctionIds.Add(mutexFunctionIds.get_Item(i));
			}
		}
		return m_ToInterFunctionIds;
	}

	public IReadOnlyCollection<int> GetForbidFunctionIds()
	{
		m_ForbidFunctionIds.Clear();
		foreach (KeyValuePair<int, HashSet<int>> forbiddenReason in m_ForbiddenReasons)
		{
			if (forbiddenReason.Value != null && forbiddenReason.Value.Count > 0)
			{
				m_ForbidFunctionIds.Add(forbiddenReason.Key);
			}
		}
		return m_ForbidFunctionIds;
	}

	public IReadOnlyCollection<int> GetInterruptFunctionIds()
	{
		m_InterruptFunctionIds.Clear();
		foreach (KeyValuePair<int, HashSet<int>> interruptReason in m_InterruptReasons)
		{
			if (interruptReason.Value != null && interruptReason.Value.Count > 0)
			{
				m_InterruptFunctionIds.Add(interruptReason.Key);
			}
		}
		return m_InterruptFunctionIds;
	}

	public bool Open(int funcId, Action<FunctionJumpAction> configure = null, Action<BlockedReason> onBlocked = null, bool shouldPreemptOpt = false)
	{
		if (m_OpenFunctionIds.Contains(funcId))
		{
			if (!shouldPreemptOpt)
			{
				return true;
			}
			if (IsSelfMutexEnabled(funcId))
			{
				PreemptActionsOfFunction(funcId);
			}
			FunctionJumpAction functionJumpAction = FunctionJumpActionFactory.CreateAction(funcId);
			if (functionJumpAction == null)
			{
				return false;
			}
			Register(functionJumpAction);
			configure?.Invoke(functionJumpAction);
			SafeInvoke(functionJumpAction.InvokeOpen, funcId, "OnOpen");
			return true;
		}
		bool flag = HasForbiddenReason(funcId);
		bool flag2 = HasInterruptReason(funcId);
		if ((flag | flag2) && !shouldPreemptOpt)
		{
			BlockedReason blockedReason = BuildBlockedReason(funcId, flag);
			try
			{
				onBlocked?.Invoke(blockedReason);
			}
			catch (Exception)
			{
			}
			DispatchBlockedToAction(funcId, blockedReason);
			return false;
		}
		FunctionJumpAction functionJumpAction2 = FunctionJumpActionFactory.CreateAction(funcId);
		if (functionJumpAction2 == null)
		{
			return false;
		}
		m_OpenFunctionIds.Add(funcId);
		List<int> mutexFunctionIds = m_Config.GetMutexFunctionIds(funcId);
		if (mutexFunctionIds != null && mutexFunctionIds.Count > 0)
		{
			List<int> list = new List<int>(mutexFunctionIds.Count);
			foreach (int item in mutexFunctionIds)
			{
				if (item != funcId)
				{
					if (m_OpenFunctionIds.Contains(item))
					{
						list.Add(item);
					}
					else if (HasInterruptReason(item))
					{
						AddInterruptReason(item, funcId);
					}
					else
					{
						AddForbiddenReason(item, funcId);
					}
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				InterruptFunction(list.get_Item(i), funcId);
			}
		}
		Register(functionJumpAction2);
		configure?.Invoke(functionJumpAction2);
		SafeInvoke(functionJumpAction2.InvokeOpen, funcId, "OnOpen");
		return true;
	}

	public bool Close(int funcId)
	{
		if ((!m_OpenFunctionIds.Contains(funcId) && !HasAnyActionForFunctionId(funcId)) || IsSuspended(funcId))
		{
			return false;
		}
		m_OpenFunctionIds.Remove(funcId);
		m_InterruptReasons.Remove(funcId);
		m_ForbiddenReasons.Remove(funcId);
		RemoveForbiddenEffectsByBlocker(funcId);
		List<FunctionJumpAction> list = CollectActionsByFunctionId(funcId);
		for (int i = 0; i < list.Count; i++)
		{
			FunctionJumpAction functionJumpAction = list.get_Item(i);
			Unregister(functionJumpAction);
			SafeInvoke(functionJumpAction.InvokeClose, funcId, "OnClose");
			ClassManager.Free(functionJumpAction);
		}
		TryResumeTargetsAffectedBy(funcId);
		return true;
	}

	public bool CloseBySid(int sId)
	{
		if (!m_JumpActions.TryGetValue(sId, out var value))
		{
			return false;
		}
		int functionId = value.FunctionId;
		Unregister(value);
		SafeInvoke(value.InvokeClose, functionId, "OnClose");
		ClassManager.Free(value);
		if (!HasAnyActionForFunctionId(functionId))
		{
			m_OpenFunctionIds.Remove(functionId);
			m_InterruptReasons.Remove(functionId);
			m_ForbiddenReasons.Remove(functionId);
			RemoveForbiddenEffectsByBlocker(functionId);
			TryResumeTargetsAffectedBy(functionId);
		}
		return true;
	}

	public void ResetAllState(bool clearConfigCache = false)
	{
		foreach (KeyValuePair<int, FunctionJumpAction> jumpAction in m_JumpActions)
		{
			ClassManager.Free(jumpAction.Value);
		}
		m_JumpActions.Clear();
		m_OpenFunctionIds.Clear();
		m_ForbiddenReasons.Clear();
		m_InterruptReasons.Clear();
		m_ForbidFunctionIds.Clear();
		m_InterruptFunctionIds.Clear();
		m_ToInterFunctionIds.Clear();
		m_CloseSnapshot.Clear();
		FunctionJumpActionFactory.ResetSID();
		if (clearConfigCache)
		{
			m_Config.ClearCache();
		}
	}

	private BlockedReason BuildBlockedReason(int funcId, bool forbidden)
	{
		EBlockedType type = (forbidden ? EBlockedType.Forbidden : EBlockedType.Interrupted);
		IReadOnlyCollection<int> blockers;
		if (forbidden)
		{
			m_ForbiddenReasons.TryGetValue(funcId, out var value);
			blockers = value;
		}
		else
		{
			m_InterruptReasons.TryGetValue(funcId, out var value2);
			blockers = value2;
		}
		return new BlockedReason(funcId, type, blockers);
	}

	private void DispatchBlockedToAction(int funcId, BlockedReason reason)
	{
		FunctionJumpAction functionJumpAction = FunctionJumpActionFactory.CreateAction(funcId);
		if (functionJumpAction == null)
		{
			return;
		}
		try
		{
			functionJumpAction.OnBlockedHandle(reason);
		}
		catch (Exception)
		{
		}
		finally
		{
			ClassManager.Free(functionJumpAction);
		}
	}

	private void InterruptFunction(int targetFuncId, int byFuncId)
	{
		if (!m_OpenFunctionIds.Contains(targetFuncId))
		{
			return;
		}
		m_OpenFunctionIds.Remove(targetFuncId);
		RemoveForbiddenEffectsByBlocker(targetFuncId);
		AddInterruptReason(targetFuncId, byFuncId);
		TryResumeTargetsAffectedBy(targetFuncId);
		List<FunctionJumpAction> list = CollectActionsByFunctionId(targetFuncId);
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				SafeInvoke(list.get_Item(i).InvokeInterrupted, targetFuncId, "OnInterrupted");
			}
			for (int j = 0; j < list.Count; j++)
			{
				FunctionJumpAction functionJumpAction = list.get_Item(j);
				if (!functionJumpAction.IsResumable)
				{
					Unregister(functionJumpAction);
					ClassManager.Free(functionJumpAction);
				}
			}
			if (!HasAnyActionForFunctionId(targetFuncId))
			{
				RemoveInterruptReason(targetFuncId, byFuncId);
				AddForbiddenReason(targetFuncId, byFuncId);
			}
		}
		else
		{
			RemoveInterruptReason(targetFuncId, byFuncId);
		}
	}

	private void TryResumeTargetsAffectedBy(int blockerFuncId)
	{
		List<int> mutexFunctionIds = m_Config.GetMutexFunctionIds(blockerFuncId);
		if (mutexFunctionIds == null || mutexFunctionIds.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int item in mutexFunctionIds)
		{
			if (item != blockerFuncId && HasInterruptReasonFrom(item, blockerFuncId))
			{
				list.Add(item);
				RemoveInterruptReason(item, blockerFuncId);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			int num = list.get_Item(i);
			if (HasInterruptReason(num) || HasForbiddenReason(num))
			{
				continue;
			}
			List<FunctionJumpAction> list2 = CollectActionsByFunctionId(num);
			if (list2.Count == 0)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < list2.Count; j++)
			{
				if (list2.get_Item(j).IsResumable)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			m_OpenFunctionIds.Add(num);
			ReapplyForbiddenEffectsByBlocker(num);
			for (int k = 0; k < list2.Count; k++)
			{
				FunctionJumpAction functionJumpAction = list2.get_Item(k);
				if (functionJumpAction.IsResumable)
				{
					SafeInvoke(functionJumpAction.InvokeResume, num, "OnResume");
				}
			}
		}
	}

	private void Register(FunctionJumpAction action)
	{
		if (action != null)
		{
			m_JumpActions.set_Item(action.sId, action);
		}
	}

	private void Unregister(FunctionJumpAction action)
	{
		if (action != null)
		{
			m_JumpActions.Remove(action.sId);
		}
	}

	private List<FunctionJumpAction> CollectActionsByFunctionId(int funcId)
	{
		List<FunctionJumpAction> list = new List<FunctionJumpAction>();
		foreach (KeyValuePair<int, FunctionJumpAction> jumpAction in m_JumpActions)
		{
			if (jumpAction.Value.FunctionId == funcId)
			{
				list.Add(jumpAction.Value);
			}
		}
		return list;
	}

	private void PreemptActionsOfFunction(int funcId)
	{
		List<FunctionJumpAction> list = CollectActionsByFunctionId(funcId);
		if (list.Count != 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				SafeInvoke(list.get_Item(i).InvokeInterrupted, funcId, "OnInterrupted");
			}
			for (int j = 0; j < list.Count; j++)
			{
				FunctionJumpAction functionJumpAction = list.get_Item(j);
				Unregister(functionJumpAction);
				ClassManager.Free(functionJumpAction);
			}
		}
	}

	private bool IsSelfMutexEnabled(int funcId)
	{
		return m_Config.GetMutexFunctionIds(funcId)?.Contains(funcId) ?? false;
	}

	private void TryPreemptBlockersForOpen(int funcId)
	{
		HashSet<int> hashSet = new HashSet<int>();
		CollectReasonIds(funcId, m_ForbiddenReasons, hashSet);
		CollectReasonIds(funcId, m_InterruptReasons, hashSet);
		if (hashSet.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>(hashSet.Count);
		foreach (int item in hashSet)
		{
			if (item != funcId && m_OpenFunctionIds.Contains(item) && IsMutuallyMutex(funcId, item))
			{
				list.Add(item);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			InterruptFunction(list.get_Item(i), funcId);
		}
	}

	private static void CollectReasonIds(int funcId, Dictionary<int, HashSet<int>> reasonMap, HashSet<int> output)
	{
		if (!reasonMap.TryGetValue(funcId, out var value) || value == null || value.Count == 0)
		{
			return;
		}
		foreach (int item in value)
		{
			output.Add(item);
		}
	}

	public bool IsAllMutuallyMutex(int funcId, List<int> forbidReasonIds)
	{
		foreach (int forbidReasonId in forbidReasonIds)
		{
			if (!IsMutuallyMutex(funcId, forbidReasonId))
			{
				return false;
			}
		}
		return true;
	}

	private bool IsMutuallyMutex(int funcId, int otherFuncId)
	{
		List<int> mutexFunctionIds = m_Config.GetMutexFunctionIds(funcId);
		if (mutexFunctionIds == null || !mutexFunctionIds.Contains(otherFuncId))
		{
			return false;
		}
		List<int> mutexFunctionIds2 = m_Config.GetMutexFunctionIds(otherFuncId);
		if (mutexFunctionIds2 == null || !mutexFunctionIds2.Contains(funcId))
		{
			return false;
		}
		return true;
	}

	private bool HasAnyActionForFunctionId(int funcId)
	{
		foreach (KeyValuePair<int, FunctionJumpAction> jumpAction in m_JumpActions)
		{
			if (jumpAction.Value.FunctionId == funcId)
			{
				return true;
			}
		}
		return false;
	}

	private bool HasForbiddenReason(int funcId, ICollection<int> forbidReasons = null)
	{
		if (m_ForbiddenReasons.TryGetValue(funcId, out var value) && value != null && value.Count > 0)
		{
			if (forbidReasons != null)
			{
				foreach (int item in value)
				{
					forbidReasons.Add(item);
				}
			}
			return true;
		}
		return false;
	}

	private void AddForbiddenReason(int targetFuncId, int blockerFuncId)
	{
		if (!m_ForbiddenReasons.TryGetValue(targetFuncId, out var value))
		{
			value = new HashSet<int>();
			m_ForbiddenReasons.set_Item(targetFuncId, value);
		}
		value.Add(blockerFuncId);
	}

	private void RemoveForbiddenReason(int targetFuncId, int blockerFuncId)
	{
		if (m_ForbiddenReasons.TryGetValue(targetFuncId, out var value))
		{
			value.Remove(blockerFuncId);
			if (value.Count == 0)
			{
				m_ForbiddenReasons.Remove(targetFuncId);
			}
		}
	}

	private void RemoveForbiddenEffectsByBlocker(int blockerFuncId)
	{
		List<int> mutexFunctionIds = m_Config.GetMutexFunctionIds(blockerFuncId);
		if (mutexFunctionIds == null || mutexFunctionIds.Count == 0)
		{
			return;
		}
		foreach (int item in mutexFunctionIds)
		{
			if (item != blockerFuncId)
			{
				RemoveForbiddenReason(item, blockerFuncId);
			}
		}
	}

	private void ReapplyForbiddenEffectsByBlocker(int blockerFuncId)
	{
		List<int> mutexFunctionIds = m_Config.GetMutexFunctionIds(blockerFuncId);
		if (mutexFunctionIds == null || mutexFunctionIds.Count == 0)
		{
			return;
		}
		foreach (int item in mutexFunctionIds)
		{
			if (item != blockerFuncId && !m_OpenFunctionIds.Contains(item) && !HasInterruptReason(item))
			{
				AddForbiddenReason(item, blockerFuncId);
			}
		}
	}

	private bool HasInterruptReason(int funcId)
	{
		if (m_InterruptReasons.TryGetValue(funcId, out var value) && value != null)
		{
			return value.Count > 0;
		}
		return false;
	}

	private bool HasInterruptReasonFrom(int funcId, int interrupterFuncId)
	{
		if (m_InterruptReasons.TryGetValue(funcId, out var value) && value != null)
		{
			return value.Contains(interrupterFuncId);
		}
		return false;
	}

	private void AddInterruptReason(int targetFuncId, int interrupterFuncId)
	{
		if (!m_InterruptReasons.TryGetValue(targetFuncId, out var value))
		{
			value = new HashSet<int>();
			m_InterruptReasons.set_Item(targetFuncId, value);
		}
		value.Add(interrupterFuncId);
	}

	private void RemoveInterruptReason(int targetFuncId, int interrupterFuncId)
	{
		if (m_InterruptReasons.TryGetValue(targetFuncId, out var value))
		{
			value.Remove(interrupterFuncId);
			if (value.Count == 0)
			{
				m_InterruptReasons.Remove(targetFuncId);
			}
		}
	}

	private static void SafeInvoke(Action callback, int id, string phase)
	{
		try
		{
			callback?.Invoke();
		}
		catch (Exception)
		{
		}
	}
}
