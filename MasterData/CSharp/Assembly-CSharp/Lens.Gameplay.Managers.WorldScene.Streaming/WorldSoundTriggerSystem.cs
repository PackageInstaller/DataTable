using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class WorldSoundTriggerSystem
{
	private struct SoundTagExitData
	{
		public VString ExitEventVString;

		public VString ExitAuxBusVString;

		public bool isExitNoneState;

		public bool isRegionGroup;

		public VString ExitGroupVString;

		public VString ExitStateVString;

		public VString EnterStateVString;
	}

	private HashSet<Transform> m_playersTransforms;

	private float m_checkInterval = 0.5f;

	private LayerMask m_detectionLayer;

	private int m_maxResultsPerPlayer = 5;

	private Dictionary<Transform, Collider[]> m_resultMap;

	private Dictionary<Transform, Dictionary<int, Collider>> m_previousOverlaps;

	private Dictionary<Transform, Dictionary<int, Collider>> m_currentOverlaps;

	private Dictionary<VString, List<VString>> m_regionStateInfoMap;

	private Dictionary<Transform, Dictionary<int, SoundTagExitData>> m_activeSoundTags;

	private float m_timer;

	private float m_radius = 0.1f;

	private bool m_isChecking = true;

	private AkAuxSendArray m_enterAkAuxSendArray;

	private AkAuxSendArray m_exitAkAuxSendArray;

	public void Init(LayerMask detectionLayer, float checkInterval, int maxResultsPerPlayer)
	{
		m_detectionLayer = detectionLayer;
		m_checkInterval = checkInterval;
		m_maxResultsPerPlayer = maxResultsPerPlayer;
		m_resultMap = new Dictionary<Transform, Collider[]>();
		m_previousOverlaps = new Dictionary<Transform, Dictionary<int, Collider>>();
		m_currentOverlaps = new Dictionary<Transform, Dictionary<int, Collider>>();
		m_playersTransforms = new HashSet<Transform>();
		m_regionStateInfoMap = new Dictionary<VString, List<VString>>();
		m_activeSoundTags = new Dictionary<Transform, Dictionary<int, SoundTagExitData>>();
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnTransmitStart, OnTransmitStart);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnTransmitOver, OnTransmitOver);
	}

	private void OnTransmitOver(EWorldEvent id, VarList args)
	{
		ResumeDetection();
	}

	private void OnTransmitStart(EWorldEvent id, VarList args)
	{
		StopDetection();
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		ResumeDetection();
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		StopDetection();
	}

	private void StopDetection()
	{
		if (m_isChecking)
		{
			FlushActiveSoundTags();
			m_isChecking = false;
			AudioManager.SetState("State_Music_Region_Loading", "Active");
		}
	}

	private void ResumeDetection()
	{
		if (!m_isChecking)
		{
			m_isChecking = true;
			m_timer = 0f;
			CheckAllPlayers();
			AudioManager.SetState("State_Music_Region_Loading", "InActive");
		}
	}

	private void FlushActiveSoundTags()
	{
		if (m_activeSoundTags == null)
		{
			return;
		}
		int num = 0;
		foreach (Dictionary<int, SoundTagExitData> value in m_activeSoundTags.Values)
		{
			if (value == null)
			{
				continue;
			}
			foreach (SoundTagExitData value2 in value.Values)
			{
				OnTriggerExit(value2);
				num++;
			}
			value.Clear();
		}
		if (m_previousOverlaps != null)
		{
			foreach (Dictionary<int, Collider> value3 in m_previousOverlaps.Values)
			{
				value3?.Clear();
			}
		}
		if (m_currentOverlaps == null)
		{
			return;
		}
		foreach (Dictionary<int, Collider> value4 in m_currentOverlaps.Values)
		{
			value4?.Clear();
		}
	}

	public void AddCheckTransform(Transform playerTransform)
	{
		if (playerTransform == null)
		{
			MJLog.LogError("[WorldSoundTriggerSystem] AddCheckTransform playerTransform=null", ELogModule.Audio);
		}
		else if (!m_playersTransforms.Contains(playerTransform))
		{
			m_playersTransforms.Add(playerTransform);
			m_resultMap.Add(playerTransform, new Collider[m_maxResultsPerPlayer]);
			m_currentOverlaps.Add(playerTransform, new Dictionary<int, Collider>());
			m_previousOverlaps.Add(playerTransform, new Dictionary<int, Collider>());
		}
		else
		{
			MJLog.LogError("[WorldSoundTriggerSystem] {0} 已经添加过了", playerTransform.name, ELogModule.Audio);
		}
	}

	public void RemoveCheckTransform(Transform playerTransform, bool ignoreExit = false)
	{
		if (playerTransform == null)
		{
			MJLog.LogError("[WorldSoundTriggerSystem] RemoveCheckTransform playerTransform=null", ELogModule.Audio);
		}
		else if (m_playersTransforms.Remove(playerTransform))
		{
			if (!ignoreExit)
			{
				CheckSpecialPlayerStatus(playerTransform);
			}
			m_activeSoundTags.Remove(playerTransform);
			m_resultMap.Remove(playerTransform);
			m_currentOverlaps.Remove(playerTransform);
			m_previousOverlaps.Remove(playerTransform);
		}
		else
		{
			MJLog.LogError("[WorldSoundTriggerSystem] {0} 不存在检测列表中", playerTransform.name, ELogModule.Audio);
		}
	}

	public void Update()
	{
		if (m_isChecking)
		{
			m_timer += Time.deltaTime;
			if (!(m_timer < m_checkInterval))
			{
				m_timer = 0f;
				CheckAllPlayers();
			}
		}
	}

	private void CheckAllPlayers()
	{
		foreach (Transform playersTransform in m_playersTransforms)
		{
			if (playersTransform == null || !playersTransform.gameObject.activeSelf)
			{
				CheckSpecialPlayerStatus(playersTransform);
			}
			else
			{
				CheckOverlapFor(playersTransform);
			}
		}
	}

	private void CheckSpecialPlayerStatus(Transform player)
	{
		if (!m_previousOverlaps.TryGetValue(player, out var value) || !m_activeSoundTags.TryGetValue(player, out var value2))
		{
			return;
		}
		foreach (KeyValuePair<int, Collider> item in value)
		{
			int key = item.Key;
			_ = item.Value;
			if (value2.TryGetValue(key, out var value3))
			{
				_ = player != null;
				OnTriggerExit(value3);
				value2.Remove(key);
			}
		}
		value.Clear();
	}

	private static bool IsInsideCollider(Collider col, Vector3 point)
	{
		return (col.ClosestPoint(point) - point).sqrMagnitude < 0.0001f;
	}

	private static bool ContainsCollider(Collider outer, Collider inner)
	{
		Bounds bounds = outer.bounds;
		Bounds bounds2 = inner.bounds;
		float num = bounds.size.x * bounds.size.z;
		if (bounds2.size.x * bounds2.size.z >= num)
		{
			return false;
		}
		Vector3 center = bounds2.center;
		Vector3 extents = bounds2.extents;
		float num2 = Mathf.Sqrt(extents.x * extents.x + extents.z * extents.z) + 0.1f;
		float y = bounds.center.y;
		Vector3 vector = inner.ClosestPoint(center + new Vector3(num2, 0f, 0f));
		if (!IsInsideCollider(outer, new Vector3(vector.x, y, vector.z)))
		{
			return false;
		}
		vector = inner.ClosestPoint(center + new Vector3(0f - num2, 0f, 0f));
		if (!IsInsideCollider(outer, new Vector3(vector.x, y, vector.z)))
		{
			return false;
		}
		vector = inner.ClosestPoint(center + new Vector3(0f, 0f, num2));
		if (!IsInsideCollider(outer, new Vector3(vector.x, y, vector.z)))
		{
			return false;
		}
		vector = inner.ClosestPoint(center + new Vector3(0f, 0f, 0f - num2));
		if (!IsInsideCollider(outer, new Vector3(vector.x, y, vector.z)))
		{
			return false;
		}
		float num3 = num2 * 0.7071f;
		vector = inner.ClosestPoint(center + new Vector3(num3, 0f, num3));
		if (!IsInsideCollider(outer, new Vector3(vector.x, y, vector.z)))
		{
			return false;
		}
		vector = inner.ClosestPoint(center + new Vector3(0f - num3, 0f, num3));
		if (!IsInsideCollider(outer, new Vector3(vector.x, y, vector.z)))
		{
			return false;
		}
		vector = inner.ClosestPoint(center + new Vector3(num3, 0f, 0f - num3));
		if (!IsInsideCollider(outer, new Vector3(vector.x, y, vector.z)))
		{
			return false;
		}
		vector = inner.ClosestPoint(center + new Vector3(0f - num3, 0f, 0f - num3));
		if (!IsInsideCollider(outer, new Vector3(vector.x, y, vector.z)))
		{
			return false;
		}
		return true;
	}

	private static void SortByContainmentDepth(Collider[] results, int hitCount)
	{
		Span<int> span = stackalloc int[hitCount];
		for (int i = 0; i < hitCount; i++)
		{
			span.get_Item(i) = 0;
		}
		for (int j = 0; j < hitCount; j++)
		{
			for (int k = j + 1; k < hitCount; k++)
			{
				if (ContainsCollider(results[k], results[j]))
				{
					span.get_Item(j)++;
				}
				else if (ContainsCollider(results[j], results[k]))
				{
					span.get_Item(k)++;
				}
			}
		}
		for (int l = 1; l < hitCount; l++)
		{
			int num = span.get_Item(l);
			Collider collider = results[l];
			int num2 = l - 1;
			while (num2 >= 0 && span.get_Item(num2) > num)
			{
				span.get_Item(num2 + 1) = span.get_Item(num2);
				results[num2 + 1] = results[num2];
				num2--;
			}
			span.get_Item(num2 + 1) = num;
			results[num2 + 1] = collider;
		}
	}

	private void CheckOverlapFor(Transform transform)
	{
		Dictionary<int, Collider> dictionary = m_currentOverlaps.get_Item(transform);
		dictionary.Clear();
		Vector3 position = transform.position;
		Collider[] array = m_resultMap.get_Item(transform);
		int num = Physics.OverlapSphereNonAlloc(position, m_radius, array, m_detectionLayer);
		SortByContainmentDepth(array, num);
		Dictionary<int, Collider> dictionary2 = m_previousOverlaps.get_Item(transform);
		for (int i = 0; i < num; i++)
		{
			Collider collider = array[i];
			int instanceID = collider.GetInstanceID();
			dictionary.set_Item(instanceID, collider);
			if (!dictionary2.ContainsKey(instanceID))
			{
				OnTriggerEnter(collider, transform);
			}
		}
		foreach (KeyValuePair<int, Collider> item in dictionary2)
		{
			int key = item.Key;
			Collider value = item.Value;
			if (dictionary.ContainsKey(key) && !(value == null) && value.enabled && value.gameObject.activeInHierarchy)
			{
				continue;
			}
			if (value != null)
			{
				_ = value.name;
			}
			if (m_activeSoundTags.TryGetValue(transform, out var value2))
			{
				if (value2.TryGetValue(key, out var value3))
				{
					OnTriggerExit(value3);
					value2.Remove(key);
				}
			}
			else
			{
				MJLog.LogError("[WorldSoundTriggerSystem] 找不到 instanceId={0} 的缓存 SoundTag", key, ELogModule.Audio);
			}
		}
		Dictionary<Transform, Dictionary<int, Collider>> previousOverlaps = m_previousOverlaps;
		Dictionary<Transform, Dictionary<int, Collider>> currentOverlaps = m_currentOverlaps;
		Dictionary<int, Collider> dictionary3 = m_currentOverlaps.get_Item(transform);
		Dictionary<int, Collider> dictionary4 = m_previousOverlaps.get_Item(transform);
		Dictionary<int, Collider> dictionary5;
		previousOverlaps.set_Item(transform, dictionary5 = dictionary3);
		currentOverlaps.set_Item(transform, dictionary5 = dictionary4);
	}

	private void OnTriggerEnter(Collider other, Transform playerTransform)
	{
		if (other == null || !other.enabled || !other.gameObject.activeInHierarchy)
		{
			return;
		}
		CollisionSoundTag component = WorldSceneManager.GetSoundTagComponent(other);
		if (component == null)
		{
			other.TryGetComponent<CollisionSoundTag>(out component);
		}
		if (component != null)
		{
			int instanceID = other.GetInstanceID();
			if (!m_activeSoundTags.TryGetValue(playerTransform, out var value))
			{
				value = new Dictionary<int, SoundTagExitData>();
				m_activeSoundTags.set_Item(playerTransform, value);
			}
			value.set_Item(instanceID, new SoundTagExitData
			{
				ExitEventVString = component.ExitEventVString,
				ExitAuxBusVString = component.ExitAuxBusVString,
				isExitNoneState = component.isExitNoneState,
				isRegionGroup = component.isRegionGroup,
				ExitGroupVString = component.ExitGroupVString,
				ExitStateVString = component.ExitStateVString,
				EnterStateVString = component.EnterStateVString
			});
			PlayEnterNames(component);
		}
		else
		{
			MJLog.LogError("[WorldSoundTriggerSystem] {0} 没有烘焙SoundTag组件", other.name, ELogModule.Audio);
		}
	}

	private void OnTriggerExit(SoundTagExitData data)
	{
		PlayExitNames(data);
	}

	private void PlayExitNames(SoundTagExitData data)
	{
		string value = data.ExitEventVString.value;
		if (!string.IsNullOrEmpty(value))
		{
			PlayEvent(value);
		}
		string value2 = data.ExitAuxBusVString.value;
		if (!string.IsNullOrEmpty(value2))
		{
			EnterAuxBusNames(value2);
		}
		if (data.ExitGroupVString.isValid && data.ExitStateVString.isValid)
		{
			SetState(data.ExitGroupVString, data.ExitStateVString, data.isRegionGroup, data.isExitNoneState, enter: false, data.EnterStateVString);
		}
	}

	private void PlayEnterNames(CollisionSoundTag tag)
	{
		string value = tag.EnterEventVString.value;
		if (!string.IsNullOrEmpty(value))
		{
			PlayEvent(value);
		}
		string value2 = tag.EnterAuxBusVString.value;
		if (!string.IsNullOrEmpty(value2))
		{
			EnterAuxBusNames(value2);
		}
		bool isEnterNoneState = tag.isEnterNoneState;
		bool isRegionGroup = tag.isRegionGroup;
		if (tag.EnterGroupVString.isValid && tag.EnterStateVString.isValid)
		{
			SetState(tag.EnterGroupVString, tag.EnterStateVString, isRegionGroup, isEnterNoneState, enter: true, default);
		}
	}

	private void PlayEvent(string eventName)
	{
		AudioManager.Play(eventName);
	}

	private void EnterAuxBusNames(string auxBusName)
	{
		uint auxBusID = AudioManager.GetAuxBusID(auxBusName);
		EnterAuxBusNames(auxBusID);
	}

	private void EnterAuxBusNames(uint auxBusId)
	{
		if (m_enterAkAuxSendArray == null)
		{
			m_enterAkAuxSendArray = new AkAuxSendArray();
		}
		else
		{
			m_enterAkAuxSendArray.Reset();
		}
		m_enterAkAuxSendArray.Add(auxBusId, 1f);
		AudioManager.SetGameObjectAuxSendValues(m_enterAkAuxSendArray, 1u);
	}

	private void SetState(VString groupNameVString, VString stateNameVString, bool isRegionGroup, bool isNoneState, bool enter, VString tagEnterStateNameVString)
	{
		if (!enter)
		{
			if (isRegionGroup && isNoneState && m_regionStateInfoMap.TryGetValue(groupNameVString, out var value) && value != null)
			{
				value.Remove(tagEnterStateNameVString);
				if (value.Count > 0)
				{
					List<VString> list = value;
					string value2 = list.get_Item(list.Count - 1).value;
					AudioManager.SetState(groupNameVString.value, value2);
				}
				else
				{
					AudioManager.SetState(groupNameVString.value, stateNameVString.value);
				}
			}
			else
			{
				AudioManager.SetState(groupNameVString.value, stateNameVString.value);
			}
		}
		else if (isRegionGroup)
		{
			if (!m_regionStateInfoMap.TryGetValue(groupNameVString, out var value3))
			{
				value3 = new List<VString>();
				m_regionStateInfoMap.Add(groupNameVString, value3);
			}
			value3.Add(stateNameVString);
			AudioManager.SetState(groupNameVString.value, stateNameVString.value);
		}
		else
		{
			AudioManager.SetState(groupNameVString.value, stateNameVString.value);
		}
	}

	public void Clear()
	{
		if (m_previousOverlaps != null)
		{
			foreach (KeyValuePair<Transform, Dictionary<int, Collider>> previousOverlap in m_previousOverlaps)
			{
				previousOverlap.Value?.Clear();
			}
		}
		if (m_currentOverlaps != null)
		{
			foreach (KeyValuePair<Transform, Dictionary<int, Collider>> currentOverlap in m_currentOverlaps)
			{
				currentOverlap.Value?.Clear();
			}
		}
		if (m_resultMap != null)
		{
			foreach (KeyValuePair<Transform, Collider[]> item in m_resultMap)
			{
				for (int i = 0; i < item.Value.Length; i++)
				{
					item.Value[i] = null;
				}
			}
		}
		m_activeSoundTags?.Clear();
		m_regionStateInfoMap?.Clear();
		m_timer = 0f;
	}

	public void Dispose()
	{
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnTransmitStart, OnTransmitStart);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnTransmitOver, OnTransmitOver);
		m_resultMap?.Clear();
		m_resultMap = null;
		m_previousOverlaps?.Clear();
		m_previousOverlaps = null;
		m_currentOverlaps?.Clear();
		m_currentOverlaps = null;
		m_playersTransforms?.Clear();
		m_playersTransforms = null;
		m_activeSoundTags?.Clear();
		m_activeSoundTags = null;
		m_regionStateInfoMap?.Clear();
		m_regionStateInfoMap = null;
		m_enterAkAuxSendArray = null;
		m_exitAkAuxSendArray = null;
	}
}
