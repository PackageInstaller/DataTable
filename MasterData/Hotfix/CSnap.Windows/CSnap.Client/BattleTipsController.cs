#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;
using cfg.client;

namespace CSnap.Client;

public class BattleTipsController : MonoBehaviour
{
	private Dictionary<int, BattleAudioWrapper> audioMap = new Dictionary<int, BattleAudioWrapper>();

	private Queue<int> _addAudioQueue = new Queue<int>();

	private uint cur_audioToken;

	private BattleAudioData cur_audioData;

	private bool shutdown;

	private static BattleTipsController m_instance = new BattleTipsController();

	private Dictionary<int, List<BroadCastTraceData>> _dicTraceDataQueue = new Dictionary<int, List<BroadCastTraceData>>();

	private Queue<BroadcastParamData> _tipsDataQueue = new Queue<BroadcastParamData>();

	public static BattleTipsController Instance
	{
		get
		{
			if (m_instance == null)
			{
				new GameObject("BattleTipsController", typeof(BattleTipsController));
			}
			return m_instance;
		}
	}

	public void AddAudio(TipsConfig cfg, int idx)
	{
		int num = cfg.AudioId.Length;
		if (num > 0)
		{
			if (num > idx)
			{
				AddAudio(cfg.AudioId[idx]);
			}
			else
			{
				AddAudio(cfg.AudioId[0]);
			}
		}
	}

	public void AddAudio(int audioId)
	{
		if (audioId > 0)
		{
			_addAudioQueue.Enqueue(audioId);
		}
	}

	private void RealAddAudio(int cfgId)
	{
		AudioConfig audioConfig = PbConfigManager.GetTables().TbAudioConfig.Get(cfgId);
		if (audioConfig == null)
		{
			return;
		}
		if (audioConfig.Shutdown)
		{
			shutdown = true;
			ClearAllAudio();
			StopAudio();
			PlayAudio(audioConfig.AudioKey);
		}
		if (!shutdown)
		{
			BattleAudioWrapper value = null;
			if (!audioMap.TryGetValue(audioConfig.Queue, out value))
			{
				value = new BattleAudioWrapper();
				audioMap.set_Item((int)audioConfig.Queue, value);
			}
			TryEnqueAudio(value, audioConfig);
		}
	}

	private bool TryEnqueAudio(BattleAudioWrapper audioWrapper, AudioConfig audioCfg)
	{
		BattleAudioData item = new BattleAudioData(audioCfg);
		if (audioCfg.ConflictType > audioWrapper.conflictFlag)
		{
			audioWrapper.nextAudioLst.Clear();
			audioWrapper.nextAudioLst.Add(item);
			audioWrapper.conflictFlag = audioCfg.ConflictType;
			return true;
		}
		if (audioCfg.ConflictType == audioWrapper.conflictFlag)
		{
			int num = audioWrapper.nextAudioLst.Count;
			int num2 = num - 1;
			int num3 = num2;
			while (num3 >= 0 && item.priority > audioWrapper.nextAudioLst.get_Item(num3).priority)
			{
				num = num2;
				num3--;
			}
			audioWrapper.nextAudioLst.Insert(num, item);
			return true;
		}
		return false;
	}

	private BattleAudioData TryDequeAudio(BattleAudioWrapper audioWrapper)
	{
		if (audioWrapper.nextAudioLst.Count > 0)
		{
			BattleAudioData result = audioWrapper.nextAudioLst.get_Item(0);
			audioWrapper.nextAudioLst.RemoveAt(0);
			if (audioWrapper.nextAudioLst.Count == 0)
			{
				audioWrapper.conflictFlag = -1;
			}
			return result;
		}
		return default;
	}

	private void UpdateAudioData()
	{
		while (_addAudioQueue.Count > 0)
		{
			int cfgId = _addAudioQueue.Dequeue();
			RealAddAudio(cfgId);
		}
		if (cur_audioToken != 0)
		{
			return;
		}
		if (cur_audioData.audioCfgId == 0)
		{
			int num = 0;
			float num2 = 0f;
			int num3 = -1;
			foreach (KeyValuePair<int, BattleAudioWrapper> item in audioMap)
			{
				if (item.Value.conflictFlag >= 0)
				{
					int priority = item.Value.nextAudioLst.get_Item(0).priority;
					float delayStartTimeStamp = item.Value.nextAudioLst.get_Item(0).delayStartTimeStamp;
					if (priority > num)
					{
						num = priority;
						num2 = delayStartTimeStamp;
						num3 = item.Key;
					}
					else if (priority == num && delayStartTimeStamp < num2)
					{
						num = priority;
						num2 = delayStartTimeStamp;
						num3 = item.Key;
					}
				}
			}
			if (num3 >= 0)
			{
				cur_audioData = TryDequeAudio(audioMap.get_Item(num3));
			}
		}
		if (cur_audioData.audioCfgId > 0 && Time.realtimeSinceStartup > cur_audioData.delayStartTimeStamp)
		{
			AudioConfig audioConfig = PbConfigManager.GetTables().TbAudioConfig.Get(cur_audioData.audioCfgId);
			PlayAudio(audioConfig.AudioKey);
		}
	}

	private void ClearAllAudio()
	{
		_addAudioQueue.Clear();
		audioMap.Clear();
		if (cur_audioToken == 0)
		{
			cur_audioData = default;
		}
	}

	private void PlayAudio(string audioKey)
	{
		cur_audioToken = AudioManager.Instance.PostVFXEvent(audioKey, OnAudioComplete);
	}

	private void OnAudioComplete()
	{
		cur_audioToken = 0u;
		cur_audioData = default;
	}

	private void StopAudio()
	{
		AudioManager.Instance.StopPlayingID(cur_audioToken);
		cur_audioToken = 0u;
		cur_audioData = default;
	}

	private void Awake()
	{
		if (m_instance != null)
		{
			Log.Error("BattleTipsController Not Null");
		}
		m_instance = this;
		shutdown = false;
	}

	private void OnDestroy()
	{
		ClearInGameTips();
		ClearAllAudio();
		StopAudio();
	}

	private void Update()
	{
		UpdateTraceData(Time.deltaTime);
		UpdateAudioData();
	}

	public void AddInGameTips(E_INGAME_TIPS_TYPE type, BroadcastParamData data)
	{
		switch (type)
		{
		case E_INGAME_TIPS_TYPE.Add:
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("InGameWindowController"))
			{
				_tipsDataQueue.Enqueue(data);
				DoBattleTips();
			}
			break;
		case E_INGAME_TIPS_TYPE.Clear:
			ClearInGameTips();
			break;
		case E_INGAME_TIPS_TYPE.Play:
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("InGameWindowController"))
			{
				while (_tipsDataQueue.Count > 0)
				{
					DoBattleTips();
				}
			}
			break;
		case E_INGAME_TIPS_TYPE.Remove:
			RemoveBattleTips(data.tipsConfigId);
			break;
		}
	}

	private void AddTraceData(BroadcastParamData paramData)
	{
		TipsConfig tipsConfig = PbConfigManager.GetTables().TbTipsConfig.Get(paramData.tipsConfigId);
		if (tipsConfig != null)
		{
			switch (tipsConfig.Type)
			{
			case 1:
				if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BattlePlayerStatTipPanelController"))
				{
					MonoSingleton<UIViewManager>.Instance.OpenScreen("BattlePlayerStatTipPanelController");
				}
				Signals.Get<InGamePlayerStatTipsSignal>().Dispatch(paramData, arg2: true);
				return;
			case 8:
			case 9:
				return;
			}
			List<BroadCastTraceData> value = null;
			if (!_dicTraceDataQueue.TryGetValue(tipsConfig.Queue, out value))
			{
				value = CollectionPool<List<BroadCastTraceData>, BroadCastTraceData>.Get();
				_dicTraceDataQueue.set_Item(tipsConfig.Queue, value);
			}
			int num = -1;
			int i = 0;
			for (int count = value.Count; i < count; i++)
			{
				BroadCastTraceData broadCastTraceData = value.get_Item(i);
				if (broadCastTraceData.tbTipConfig.Priority < tipsConfig.Priority)
				{
					num = i;
					if (i == 0)
					{
						ShowTipsPanel(bValue: false, broadCastTraceData);
					}
					break;
				}
				if (broadCastTraceData.tbTipConfig.Priority != tipsConfig.Priority)
				{
					continue;
				}
				if (broadCastTraceData.tbTipConfig.ConflictType > 0 && broadCastTraceData.tbTipConfig.ConflictType == tipsConfig.ConflictType)
				{
					BroadCastTraceData broadCastTraceData2 = value.get_Item(i);
					if (i == 0)
					{
						ShowTipsPanel(bValue: false, broadCastTraceData2);
					}
					GenericPool<BroadCastTraceData>.Release(broadCastTraceData2);
					BroadCastTraceData traceData = GetTraceData(paramData);
					if (traceData != null)
					{
						value.set_Item(i, traceData);
					}
					return;
				}
				if (broadCastTraceData.tbTipConfig.ConflictType < 0 && broadCastTraceData.tbTipConfig.ConflictType == tipsConfig.ConflictType)
				{
					return;
				}
			}
			BroadCastTraceData traceData2 = GetTraceData(paramData);
			if (traceData2 == null)
			{
				return;
			}
			if (tipsConfig.Id == 400)
			{
				if (value.Count > 0)
				{
					value.set_Item(0, traceData2);
				}
				else
				{
					value.Add(traceData2);
				}
			}
			else if (num == -1)
			{
				value.Add(traceData2);
			}
			else
			{
				value.Insert(num, traceData2);
			}
		}
		else
		{
			Log.Error($"[ModeBroadCast] TipsConfig Error : {paramData.tipsConfigId}");
		}
	}

	private BroadCastTraceData GetTraceData(BroadcastParamData paramData)
	{
		TipsConfig tbTipConfig = PbConfigManager.GetTables().TbTipsConfig.Get(paramData.tipsConfigId);
		BroadCastTraceData broadCastTraceData = GenericPool<BroadCastTraceData>.Get();
		broadCastTraceData.tipsConfigId = paramData.tipsConfigId;
		broadCastTraceData.tbTipConfig = tbTipConfig;
		broadCastTraceData.state = 0;
		broadCastTraceData.time = 0;
		broadCastTraceData.userData = paramData.userData;
		broadCastTraceData.iParam1 = paramData.iParam1;
		broadCastTraceData.uiParam1 = paramData.uiParam1;
		broadCastTraceData.audioIdx = paramData.audioIdx;
		return broadCastTraceData;
	}

	public void UpdateTraceData(float deltaTime)
	{
		foreach (KeyValuePair<int, List<BroadCastTraceData>> item in _dicTraceDataQueue)
		{
			List<BroadCastTraceData> value = item.Value;
			if (value.Count == 0)
			{
				continue;
			}
			BroadCastTraceData broadCastTraceData = value.get_Item(0);
			if (broadCastTraceData.tbTipConfig.Content == 0)
			{
				ShowTipsPanel(bValue: false, broadCastTraceData);
				GenericPool<BroadCastTraceData>.Release(broadCastTraceData);
				value.RemoveAt(0);
			}
			else if (broadCastTraceData.state == 0)
			{
				string screenId = GetScreenId(broadCastTraceData.tbTipConfig);
				if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(screenId))
				{
					ShowTipsPanel(bValue: true, broadCastTraceData);
					if (!string.IsNullOrEmpty(broadCastTraceData.tbTipConfig.Fadeinsfx))
					{
						AudioManager.Instance.PostVFXEvent(broadCastTraceData.tbTipConfig.Fadeinsfx);
					}
					broadCastTraceData.state = 1;
				}
			}
			else if (broadCastTraceData.state == 1)
			{
				if (broadCastTraceData.tbTipConfig.Duration == 0)
				{
					continue;
				}
				broadCastTraceData.time += (int)(deltaTime * 1000f);
				if (broadCastTraceData.time >= broadCastTraceData.tbTipConfig.Duration)
				{
					if (!string.IsNullOrEmpty(broadCastTraceData.tbTipConfig.Fadeoutsfx))
					{
						AudioManager.Instance.PostVFXEvent(broadCastTraceData.tbTipConfig.Fadeoutsfx);
					}
					ShowTipsPanel(bValue: false, broadCastTraceData);
					broadCastTraceData.state = 2;
					broadCastTraceData.time = 0;
				}
			}
			else if (broadCastTraceData.state == 2)
			{
				string screenId2 = GetScreenId(broadCastTraceData.tbTipConfig);
				if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(screenId2))
				{
					value.RemoveAt(0);
					GenericPool<BroadCastTraceData>.Release(broadCastTraceData);
				}
			}
		}
	}

	private void ShowTipsPanel(bool bValue, BroadCastTraceData data)
	{
		string screenId = GetScreenId(data.tbTipConfig);
		if (string.IsNullOrEmpty(screenId))
		{
			return;
		}
		if (bValue)
		{
			AddAudio(data.tbTipConfig, data.audioIdx);
			if (data.tbTipConfig.Type > 0 || !string.IsNullOrEmpty(data.tbTipConfig.Prefab))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen(screenId, data);
				if (screenId == "ModeBroadcastPanelController")
				{
					Signals.Get<InGameBroadCastSignal>().Dispatch(data);
				}
			}
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen(screenId);
		}
	}

	private string GetScreenId(TipsConfig tbTC)
	{
		return ((eInGameTipType)tbTC.Type) switch
		{
			eInGameTipType.PlayerStatTips => "BattlePlayerStatTipPanelController", 
			eInGameTipType.NormalTips => "ModeBroadcastPanelController", 
			eInGameTipType.ModeTips => "BattleTextTipsNormalPanelController", 
			eInGameTipType.AssistKillTips => "BattleAssistKillTipsPanelController", 
			eInGameTipType.KillBriefTips => "BattleKillBriefTipsPanelController", 
			eInGameTipType.CoundDown => "BattleTargetLeftTimeTipsPanelController", 
			eInGameTipType.Pa15BigSkill => "BattleSkillTipsPa15PanelController", 
			eInGameTipType.GuideTips => "BattleGuideTipsPanelController", 
			eInGameTipType.ModeTips2 => "BattleTextTipsDragonPanelController", 
			_ => "ModeBroadcastPanelController", 
		};
	}

	public void ClearInGameTips()
	{
		_tipsDataQueue.Clear();
		foreach (KeyValuePair<int, List<BroadCastTraceData>> item in _dicTraceDataQueue)
		{
			foreach (BroadCastTraceData item2 in item.Value)
			{
				GenericPool<BroadCastTraceData>.Release(item2);
			}
			CollectionPool<List<BroadCastTraceData>, BroadCastTraceData>.Release(item.Value);
		}
		_dicTraceDataQueue.Clear();
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BattlePlayerStatTipPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("BattlePlayerStatTipPanelController");
		}
	}

	public void DoBattleTips()
	{
		if (_tipsDataQueue.Count > 0)
		{
			BroadcastParamData paramData = _tipsDataQueue.Dequeue();
			AddTraceData(paramData);
		}
	}

	public void RemoveBattleTips(int id)
	{
		TipsConfig tipsConfig = PbConfigManager.GetTables().TbTipsConfig.Get(id);
		if (tipsConfig == null)
		{
			return;
		}
		if (_dicTraceDataQueue.TryGetValue(tipsConfig.Queue, out var value))
		{
			value.RemoveAll((BroadCastTraceData data) => data.tipsConfigId == id);
		}
		string screenId = GetScreenId(tipsConfig);
		if (!string.IsNullOrEmpty(screenId))
		{
			if (screenId == "BattlePlayerStatTipPanelController")
			{
				Signals.Get<InGamePlayerStatTipsSignal>().Dispatch(new BroadcastParamData
				{
					tipsConfigId = id
				}, arg2: false);
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen(screenId);
				Signals.Get<InGameCloseBoradcastSignal>().Dispatch(id);
			}
		}
	}
}
