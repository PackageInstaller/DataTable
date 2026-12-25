using System;
using System.Collections.Generic;
using System.IO;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameMainAudienceUIController : UIControllerBase
{
	[Serializable]
	private class SerializablePerformanceData
	{
		public List<SimulationGameUtil.AudienceSpawnInfo> AudienceList;

		public List<SimulationGameUtil.EmotionSpawnInfo> EmotionList;

		public List<SimulationGameUtil.EmotionSpawnInfo> GiftList;
	}

	private SimulationGameOperateInfo m_operateInfo;

	private List<SimulationGameUtil.EmotionSpawnInfo> m_giftTipInfoList = new List<SimulationGameUtil.EmotionSpawnInfo>();

	[AutoBind("./AudienceGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_audienceContainer;

	[AutoBind("./Prefab/AudienceItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_audiencePrefab;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_audiencePrefabParent;

	private int m_totalSlotCount;

	private List<int> m_emptySlots = new List<int>();

	private SimulationGameUtil.PerformanceData m_performanceData;

	private GameObjectPool<SimulationGameMainAudienceItemUIController> m_audiencePool;

	private Dictionary<int, SimulationGameMainAudienceItemUIController> m_audienceIndexToCtrlMap = new Dictionary<int, SimulationGameMainAudienceItemUIController>();

	private Dictionary<int, SimulationGameMainAudienceItemUIController> m_slotToCtrlMap = new Dictionary<int, SimulationGameMainAudienceItemUIController>();

	private int m_currentAudienceIndex;

	private int m_currentEmotionIndex;

	private float m_elapsedTime;

	private bool m_isPerforming;

	public event Action EventOnPerformanceEnd;

	public event Action<SimulationGameUtil.EmotionSpawnInfo> EventOnEmotionEnd;

	public bool InitPerformanceData(SimulationGameOperateInfo p1, int p2)
	{
		m_operateInfo = p1;
		if (p1 == null)
		{
			Debug.LogError("[AudienceUIController] InitPerformanceData: operateInfo is null");
			return false;
		}
		if (!InitPerformanceData(SimulationGameUtility.GetCurFrameInfo(), p2))
		{
			return false;
		}
		m_giftTipInfoList.Clear();
		foreach (KeyValuePair<int, int> item in p1.GiftHeadsRT)
		{
			SimulationGameUtil.EmotionSpawnInfo emotionSpawnInfo = new SimulationGameUtil.EmotionSpawnInfo();
			emotionSpawnInfo.Type = SimulationGameUtil.EmotionType.Good;
			emotionSpawnInfo.Income = item.Value;
			emotionSpawnInfo.GiftHeadId = item.Key;
			m_giftTipInfoList.Add(emotionSpawnInfo);
		}
		return true;
	}

	public bool InitPerformanceData(ConfigDataSimulationGameFameInfo p1, int p2)
	{
		if (m_performanceData != null)
		{
			m_performanceData.Clear();
		}
		m_performanceData = SimulationGameUtil.GeneratePerformanceData(p1, p2);
		if (m_performanceData == null)
		{
			Debug.LogError("[AudienceUIController] InitPerformanceData: GeneratePerformanceData failed");
			return false;
		}
		if (!m_performanceData.Validate())
		{
			Debug.LogError("[AudienceUIController] InitPerformanceData: data validation failed");
			m_performanceData = null;
			return false;
		}
		m_currentAudienceIndex = 0;
		m_currentEmotionIndex = 0;
		m_elapsedTime = 0f;
		m_giftTipInfoList.Clear();
		return true;
	}

	private void OutputPerformanceDataAsJson()
	{
		if (m_performanceData == null)
		{
			Debug.LogError("[AudienceUIController] OutputPerformanceDataAsJson: performance data is null");
			return;
		}
		SerializablePerformanceData serializablePerformanceData = new SerializablePerformanceData();
		serializablePerformanceData.AudienceList = new List<SimulationGameUtil.AudienceSpawnInfo>();
		serializablePerformanceData.EmotionList = new List<SimulationGameUtil.EmotionSpawnInfo>();
		serializablePerformanceData.GiftList = new List<SimulationGameUtil.EmotionSpawnInfo>();
		serializablePerformanceData.AudienceList.AddRange(m_performanceData.AudienceList);
		serializablePerformanceData.EmotionList.AddRange(m_performanceData.EmotionList);
		serializablePerformanceData.GiftList.AddRange(m_giftTipInfoList);
		string text = UnityEngine.JsonUtility.ToJson(serializablePerformanceData, prettyPrint: true);
		Debug.Log("[AudienceUIController] Performance Data JSON:\n" + text);
		string text2 = Path.Combine(Application.dataPath, "PerformanceData.json");
		File.WriteAllText(text2, text);
		Debug.Log("[AudienceUIController] Performance Data saved to: " + text2);
	}

	public void StartPerformance()
	{
		m_isPerforming = true;
		m_elapsedTime = 0f;
		m_currentAudienceIndex = 0;
		m_currentEmotionIndex = 0;
		HideAudience();
		for (int i = 0; i < m_performanceData.AudienceList.Count; i++)
		{
			m_performanceData.AudienceList.get_Item(i).Reset();
		}
	}

	public void HideAudience()
	{
		if (m_audiencePool != null)
		{
			m_audiencePool.Deactive();
		}
		m_audienceIndexToCtrlMap.Clear();
		m_slotToCtrlMap.Clear();
	}

	public void OnUpdate(float p1)
	{
		if (m_isPerforming && m_performanceData != null)
		{
			m_elapsedTime += p1;
			UpdateAudienceSpawn();
			UpdateEmotionSpawn();
			CheckPerformanceEnd();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_audiencePool = new GameObjectPool<SimulationGameMainAudienceItemUIController>();
		m_audiencePool.Setup(m_audiencePrefab, m_audienceContainer);
		m_totalSlotCount = m_audienceContainer.transform.childCount;
	}

	private void UpdateAudienceSpawn()
	{
		while (m_currentAudienceIndex < m_performanceData.AudienceList.Count)
		{
			SimulationGameUtil.AudienceSpawnInfo audienceSpawnInfo = m_performanceData.AudienceList.get_Item(m_currentAudienceIndex);
			if (!(m_elapsedTime < audienceSpawnInfo.SpawnTime))
			{
				SpawnAudience(audienceSpawnInfo);
				m_currentAudienceIndex++;
				continue;
			}
			break;
		}
	}

	private void UpdateEmotionSpawn()
	{
		while (m_currentEmotionIndex < m_performanceData.EmotionList.Count)
		{
			SimulationGameUtil.EmotionSpawnInfo emotionSpawnInfo = m_performanceData.EmotionList.get_Item(m_currentEmotionIndex);
			if (m_elapsedTime < emotionSpawnInfo.SpawnTime)
			{
				break;
			}
			SpawnEmotion(emotionSpawnInfo);
			m_currentEmotionIndex++;
		}
		if (m_currentEmotionIndex < m_performanceData.EmotionList.Count || m_giftTipInfoList.Count <= 0)
		{
			return;
		}
		foreach (SimulationGameUtil.EmotionSpawnInfo giftTipInfo in m_giftTipInfoList)
		{
			if (EventOnEmotionEnd != null)
			{
				EventOnEmotionEnd(giftTipInfo);
			}
		}
		m_giftTipInfoList.Clear();
	}

	private void SpawnAudience(SimulationGameUtil.AudienceSpawnInfo p1)
	{
		if (m_totalSlotCount <= 0)
		{
			Debug.LogWarning("[AudienceUIController] SpawnAudience: no slots available");
			return;
		}
		int num = SelectRandomEmptySlot();
		if (num < 0)
		{
			num = SelectRandomOccupiedSlot();
			if (num >= 0 && m_slotToCtrlMap.TryGetValue(num, out var value) && value != null)
			{
				if (value.IsShowingEmotion)
				{
					value.EndEmotion();
				}
				m_audiencePool.DeactiveGoByComp(value);
				int num2 = -1;
				foreach (KeyValuePair<int, SimulationGameMainAudienceItemUIController> item in m_audienceIndexToCtrlMap)
				{
					if (item.Value == value)
					{
						num2 = item.Key;
						break;
					}
				}
				if (num2 >= 0)
				{
					m_audienceIndexToCtrlMap.Remove(num2);
				}
				m_slotToCtrlMap.Remove(num);
			}
		}
		if (num < 0)
		{
			Debug.LogWarning("[AudienceUIController] SpawnAudience: no available slot");
			return;
		}
		Transform child = m_audienceContainer.transform.GetChild(num);
		SimulationGameMainAudienceItemUIController simulationGameMainAudienceItemUIController = m_audiencePool.Allocate(out var p2, child.gameObject);
		if (simulationGameMainAudienceItemUIController != null)
		{
			simulationGameMainAudienceItemUIController.SetSlotIndex(num);
			simulationGameMainAudienceItemUIController.SetShape();
			p1.SlotIndex = num;
			m_audienceIndexToCtrlMap.set_Item(p1.Index, simulationGameMainAudienceItemUIController);
			m_slotToCtrlMap.set_Item(num, simulationGameMainAudienceItemUIController);
			if (p2)
			{
				simulationGameMainAudienceItemUIController.EventOnEmotionEnd += OnAudienceEmotionEnd;
			}
		}
	}

	private int SelectRandomEmptySlot()
	{
		m_emptySlots.Clear();
		for (int i = 0; i < m_totalSlotCount; i++)
		{
			if (!m_slotToCtrlMap.ContainsKey(i))
			{
				m_emptySlots.Add(i);
			}
		}
		if (m_emptySlots.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, m_emptySlots.Count);
			return m_emptySlots.get_Item(index);
		}
		return -1;
	}

	private int SelectRandomOccupiedSlot()
	{
		List<int> list = new List<int>(m_slotToCtrlMap.Keys);
		if (list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			return list.get_Item(index);
		}
		return -1;
	}

	private void SpawnEmotion(SimulationGameUtil.EmotionSpawnInfo p1)
	{
		if (p1.AudienceIndex < 0 || p1.AudienceIndex >= m_performanceData.AudienceList.Count)
		{
			Debug.LogWarning($"[AudienceUIController] SpawnEmotion: invalid AudienceIndex {p1.AudienceIndex}");
			return;
		}
		SimulationGameUtil.AudienceSpawnInfo audienceSpawnInfo = m_performanceData.AudienceList.get_Item(p1.AudienceIndex);
		if (!m_audienceIndexToCtrlMap.TryGetValue(audienceSpawnInfo.Index, out var value) || value == null)
		{
			Debug.LogWarning($"[AudienceUIController] SpawnEmotion: audience controller not found for index {audienceSpawnInfo.Index}");
			return;
		}
		if (audienceSpawnInfo.IsShowingEmotion)
		{
			Debug.Log($"[AudienceUIController] SpawnEmotion: audience {audienceSpawnInfo.Index} is showing emotion, end current emotion first");
			value.EndEmotion();
		}
		audienceSpawnInfo.IsShowingEmotion = true;
		value.ShowEmotion(p1.Type, p1.Income, p1.Index);
	}

	private void OnAudienceEmotionEnd(int p1, int p2)
	{
		if (m_performanceData != null && p1 >= 0 && p1 < m_performanceData.EmotionList.Count)
		{
			SimulationGameUtil.EmotionSpawnInfo emotionSpawnInfo = m_performanceData.EmotionList.get_Item(p1);
			if (emotionSpawnInfo.AudienceIndex >= 0 && emotionSpawnInfo.AudienceIndex < m_performanceData.AudienceList.Count)
			{
				m_performanceData.AudienceList.get_Item(emotionSpawnInfo.AudienceIndex).IsShowingEmotion = false;
			}
			if (EventOnEmotionEnd != null)
			{
				EventOnEmotionEnd(emotionSpawnInfo);
			}
		}
	}

	private void CheckPerformanceEnd()
	{
		bool flag = m_currentAudienceIndex >= m_performanceData.AudienceList.Count;
		bool flag2 = m_currentEmotionIndex >= m_performanceData.EmotionList.Count;
		if (!(flag & flag2))
		{
			return;
		}
		bool flag3 = false;
		foreach (SimulationGameMainAudienceItemUIController item in m_audiencePool.GetList())
		{
			if (item.IsShowingEmotion)
			{
				flag3 = true;
				break;
			}
		}
		if (!flag3)
		{
			StopPerformance();
		}
	}

	private void StopPerformance()
	{
		m_isPerforming = false;
		if (EventOnPerformanceEnd != null)
		{
			EventOnPerformanceEnd();
		}
	}
}
