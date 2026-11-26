using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.GamePermission;

public class GamePermissionManager : BasePlay
{
	private readonly Dictionary<EPermissionType, BasePermissionSlot> m_Slots = new Dictionary<EPermissionType, BasePermissionSlot>();

	protected override void OnCreate()
	{
		RegisterAllSlots();
	}

	protected override void OnInit()
	{
		if (m_Slots.Count == 0)
		{
			RegisterAllSlots();
		}
	}

	protected override void OnDispose()
	{
		foreach (BasePermissionSlot value in m_Slots.Values)
		{
			value?.Dispose();
		}
		m_Slots.Clear();
	}

	private void RegisterAllSlots()
	{
		RegisterSlot(new CameraSlot());
		RegisterSlot(new MicrophoneSlot());
	}

	public void RegisterSlot(BasePermissionSlot slot)
	{
		if (slot == null)
		{
			MJLog.LogError("GamePermissionManager: RegisterSlot got null.");
		}
		else if (!m_Slots.ContainsKey(slot.PermissionType))
		{
			slot.Initialize();
			m_Slots.Add(slot.PermissionType, slot);
		}
	}

	private BasePermissionSlot GetSlot(EPermissionType type)
	{
		m_Slots.TryGetValue(type, out var value);
		return value;
	}

	public void RequestPermission(EPermissionType type, Action<EPermissionType, bool> onceCallback = null)
	{
		BasePermissionSlot slot = GetSlot(type);
		if (slot == null)
		{
			MJLog.LogError("GamePermissionManager: Slot {0} not registered.", type);
			onceCallback?.Invoke(type, arg2: false);
		}
		else
		{
			slot.RequestPermission(onceCallback);
		}
	}

	public void RequestPermissions(EPermissionType[] types, Action<EPermissionType[], bool[]> allDone = null)
	{
		if (types == null || types.Length == 0)
		{
			MJLog.LogError("GamePermissionManager: RequestPermissions got empty array.");
			return;
		}
		bool[] results = new bool[types.Length];
		int completedFlag = 0;
		int total = types.Length;
		for (int i = 0; i < total; i++)
		{
			int index = i;
			RequestPermission(types[i], (EPermissionType t, bool granted) =>
			{
				results[index] = granted;
				int num = completedFlag;
				completedFlag = num + 1;
				if (completedFlag == total)
				{
					allDone?.Invoke(types, results);
				}
			});
		}
	}

	public bool HasPermission(EPermissionType type)
	{
		return GetSlot(type)?.HasPermission() ?? false;
	}

	public void RegisterGrantedCallback(EPermissionType type, Action<EPermissionType, bool> callback)
	{
		BasePermissionSlot slot = GetSlot(type);
		if (slot == null)
		{
			MJLog.LogError("GamePermissionManager: RegisterGrantedCallback slot {0} not registered.", type);
		}
		else
		{
			slot.RegisterGrantedCallback(callback);
		}
	}

	public void UnregisterGrantedCallback(EPermissionType type, Action<EPermissionType, bool> callback)
	{
		GetSlot(type)?.UnregisterGrantedCallback(callback);
	}
}
