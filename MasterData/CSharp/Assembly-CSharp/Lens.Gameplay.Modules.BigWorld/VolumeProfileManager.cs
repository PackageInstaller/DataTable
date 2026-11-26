using System.Collections.Generic;
using System.Linq;
using Lens.Framework.Core;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class VolumeProfileManager : Singleton<VolumeProfileManager>
{
	private struct VolumeProfileInfo
	{
		public VolumeProfile profile;

		public Volume volume;

		public List<int> priorities;

		public List<int> handleIds;

		public List<EPriorityType> priorityTypes;
	}

	private const string GO_NAME = "[GameProfile]";

	private GameObject m_ProfileGo;

	private Dictionary<int, VolumeProfileInfo> m_VolumeProfileInfos = new Dictionary<int, VolumeProfileInfo>();

	private Dictionary<int, int> m_HandleIdProfileKeys = new Dictionary<int, int>();

	private int m_RecordHandleId;

	public static GameObject profileGo
	{
		get
		{
			if (Singleton<VolumeProfileManager>.p_instance == null)
			{
				Singleton<VolumeProfileManager>.GetInstance().Ctor();
			}
			if (Singleton<VolumeProfileManager>.p_instance.m_ProfileGo == null)
			{
				Singleton<VolumeProfileManager>.p_instance.InitProfileGo();
			}
			return Singleton<VolumeProfileManager>.p_instance.m_ProfileGo;
		}
	}

	public override void Ctor()
	{
		base.Ctor();
	}

	public override void Dispose()
	{
		base.Dispose();
		m_VolumeProfileInfos.Clear();
		m_HandleIdProfileKeys.Clear();
		if (m_ProfileGo != null)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(m_ProfileGo);
			}
			else
			{
				Object.DestroyImmediate(m_ProfileGo);
			}
			m_ProfileGo = null;
		}
	}

	private int GetNextHandleId()
	{
		if (m_RecordHandleId == int.MaxValue)
		{
			m_RecordHandleId = 0;
		}
		m_RecordHandleId++;
		return m_RecordHandleId;
	}

	public static void Release()
	{
		if (Singleton<VolumeProfileManager>.p_instance != null)
		{
			Singleton<VolumeProfileManager>.p_instance.Dispose();
		}
	}

	private void InitProfileGo()
	{
		if (!(m_ProfileGo == null))
		{
			return;
		}
		m_ProfileGo = GameObject.Find("[GameProfile]");
		if (m_ProfileGo != null)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(m_ProfileGo);
			}
			else
			{
				Object.DestroyImmediate(m_ProfileGo);
			}
		}
		m_ProfileGo = new GameObject("[GameProfile]");
		if (Application.isPlaying)
		{
			Object.DontDestroyOnLoad(m_ProfileGo);
		}
	}

	public static int Add(VolumeProfile profile, EPriorityType type = EPriorityType.Default, int priorityOffset = 0)
	{
		if (Singleton<VolumeProfileManager>.p_instance == null)
		{
			Singleton<VolumeProfileManager>.GetInstance().Ctor();
		}
		return Singleton<VolumeProfileManager>.p_instance.AddInternal(profile, type, priorityOffset);
	}

	private int AddInternal(VolumeProfile profile, EPriorityType type = EPriorityType.Default, int priorityOffset = 0)
	{
		if (profile == null)
		{
			return -1;
		}
		int nextHandleId = GetNextHandleId();
		int instanceID = profile.GetInstanceID();
		int num = (int)(type + priorityOffset);
		m_HandleIdProfileKeys.set_Item(nextHandleId, instanceID);
		if (m_VolumeProfileInfos.TryGetValue(instanceID, out var value))
		{
			value.handleIds.Add(nextHandleId);
			value.priorities.Add(num);
			value.priorityTypes.Add(type);
			int num2 = value.priorities.get_Item(0);
			for (int i = 1; i < value.priorities.Count; i++)
			{
				if (value.priorities.get_Item(i) > num2)
				{
					num2 = value.priorities.get_Item(i);
				}
			}
			value.volume.Priority = num2;
		}
		else
		{
			Volume volume = profileGo.AddComponent<Volume>();
			volume.sharedProfile = profile;
			volume.Priority = num;
			value = new VolumeProfileInfo
			{
				profile = profile,
				volume = volume,
				priorities = new List<int> { num },
				handleIds = new List<int> { nextHandleId },
				priorityTypes = new List<EPriorityType> { type }
			};
			m_VolumeProfileInfos.Add(instanceID, value);
		}
		return nextHandleId;
	}

	public static bool Remove(int handleId)
	{
		if (Singleton<VolumeProfileManager>.p_instance == null)
		{
			return false;
		}
		return Singleton<VolumeProfileManager>.p_instance.RemoveInternal(handleId);
	}

	private bool RemoveInternal(int handleId)
	{
		if (handleId <= 0)
		{
			return false;
		}
		if (!m_HandleIdProfileKeys.TryGetValue(handleId, out var value))
		{
			return false;
		}
		m_HandleIdProfileKeys.Remove(handleId);
		if (!m_VolumeProfileInfos.TryGetValue(value, out var value2))
		{
			return false;
		}
		int num = value2.handleIds.IndexOf(handleId);
		if (num != -1)
		{
			value2.handleIds.RemoveAt(num);
			value2.priorities.RemoveAt(num);
			value2.priorityTypes.RemoveAt(num);
		}
		RefreshVolume(value2);
		if (value2.handleIds.Count == 0)
		{
			m_VolumeProfileInfos.Remove(value);
		}
		return true;
	}

	private void RefreshVolume(VolumeProfileInfo profileInfo)
	{
		if (profileInfo.handleIds.Count == 0)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(profileInfo.volume);
			}
			else
			{
				Object.DestroyImmediate(profileInfo.volume);
			}
			return;
		}
		int num = profileInfo.priorities.get_Item(0);
		for (int i = 1; i < profileInfo.priorities.Count; i++)
		{
			if (profileInfo.priorities.get_Item(i) > num)
			{
				num = profileInfo.priorities.get_Item(i);
			}
		}
		profileInfo.volume.Priority = num;
	}

	public static bool RemoveAll(VolumeProfile profile)
	{
		if (Singleton<VolumeProfileManager>.p_instance == null)
		{
			return false;
		}
		return Singleton<VolumeProfileManager>.p_instance.RemoveAllInternal(profile);
	}

	private bool RemoveAllInternal(VolumeProfile profile)
	{
		if (profile == null)
		{
			return false;
		}
		int instanceID = profile.GetInstanceID();
		if (!m_VolumeProfileInfos.TryGetValue(instanceID, out var value))
		{
			return false;
		}
		foreach (int handleId in value.handleIds)
		{
			m_HandleIdProfileKeys.Remove(handleId);
		}
		value.handleIds.Clear();
		value.priorities.Clear();
		if (Application.isPlaying)
		{
			Object.Destroy(value.volume);
		}
		else
		{
			Object.DestroyImmediate(value.volume);
		}
		m_VolumeProfileInfos.Remove(instanceID);
		return true;
	}

	public static bool RemoveAll(EPriorityType type)
	{
		if (Singleton<VolumeProfileManager>.p_instance == null)
		{
			return false;
		}
		return Singleton<VolumeProfileManager>.p_instance.RemoveAllInternal(type);
	}

	private bool RemoveAllInternal(EPriorityType type)
	{
		bool result = false;
		int[] array = m_VolumeProfileInfos.Keys.ToArray();
		foreach (int key in array)
		{
			VolumeProfileInfo profileInfo = m_VolumeProfileInfos.get_Item(key);
			for (int num = profileInfo.handleIds.Count - 1; num >= 0; num--)
			{
				if (profileInfo.priorityTypes.get_Item(num) == type)
				{
					m_HandleIdProfileKeys.Remove(profileInfo.handleIds.get_Item(num));
					profileInfo.handleIds.RemoveAt(num);
					profileInfo.priorities.RemoveAt(num);
					profileInfo.priorityTypes.RemoveAt(num);
					result = true;
				}
			}
			RefreshVolume(profileInfo);
			if (profileInfo.handleIds.Count == 0)
			{
				m_VolumeProfileInfos.Remove(key);
			}
		}
		return result;
	}

	public static Volume GetVolume(int handleId)
	{
		if (Singleton<VolumeProfileManager>.p_instance == null)
		{
			return null;
		}
		if (Singleton<VolumeProfileManager>.p_instance.m_HandleIdProfileKeys.TryGetValue(handleId, out var value) && Singleton<VolumeProfileManager>.p_instance.m_VolumeProfileInfos.TryGetValue(value, out var value2))
		{
			return value2.volume;
		}
		return null;
	}

	public static bool Contains(VolumeProfile profile)
	{
		if (Singleton<VolumeProfileManager>.p_instance == null)
		{
			return false;
		}
		if (profile == null)
		{
			return false;
		}
		return Singleton<VolumeProfileManager>.p_instance.m_VolumeProfileInfos.ContainsKey(profile.GetInstanceID());
	}

	public static bool Contains(int handleId)
	{
		if (Singleton<VolumeProfileManager>.p_instance == null)
		{
			return false;
		}
		return Singleton<VolumeProfileManager>.p_instance.m_HandleIdProfileKeys.ContainsKey(handleId);
	}
}
