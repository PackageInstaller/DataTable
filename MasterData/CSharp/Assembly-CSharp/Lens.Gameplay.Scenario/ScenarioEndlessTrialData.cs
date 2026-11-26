using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Scenario;

public sealed class ScenarioEndlessTrialData
{
	private const float RankRequestCooldownSeconds = 30f;

	private readonly ScenarioManager _manager;

	private readonly Dictionary<int, GrowupActivitySaveData> _scenarioSaves = new Dictionary<int, GrowupActivitySaveData>();

	private readonly Dictionary<int, float> _lastRankRequestTimeByActivity = new Dictionary<int, float>(1);

	public Dictionary<int, GrowupActivitySaveData> ScenarioSaves => _scenarioSaves;

	public bool IsEndlessOpen
	{
		get
		{
			if (TryGetCurActivitySave(out var data))
			{
				return data.ArchiveDic.Count > 0;
			}
			return false;
		}
	}

	public ScenarioEndlessTrialData(ScenarioManager manager)
	{
		_manager = manager;
	}

	public bool TryGetCurActivitySave(out GrowupActivitySaveData data)
	{
		return TryGetActivitySave(_manager.GlobalData.CurSelectionID, out data);
	}

	public bool TryGetActivitySave(int activityId, out GrowupActivitySaveData data)
	{
		return _scenarioSaves.TryGetValue(activityId, out data);
	}

	public bool TryGetEndlessSaveData(int index, out ScenarioEndlessSave data)
	{
		return TryGetEndlessSaveData(_manager.GlobalData.CurSelectionID, index, out data);
	}

	public bool TryGetEndlessSaveData(int activityId, int index, out ScenarioEndlessSave data)
	{
		data = null;
		if (TryGetActivitySave(activityId, out var data2))
		{
			return data2.ArchiveDic.TryGetValue(index, out data);
		}
		return false;
	}

	public bool Sync(SyncArchiveGrowupData data)
	{
		if (data == null)
		{
			return false;
		}
		List<EndlessCultTrial> datas = data.datas;
		if (datas != null)
		{
			for (int i = 0; i < datas.Count; i++)
			{
				EndlessCultTrial endlessCultTrial = datas.get_Item(i);
				if (endlessCultTrial != null)
				{
					int activityId = (int)endlessCultTrial.activityId;
					if (!_scenarioSaves.TryGetValue(activityId, out var value))
					{
						value = ClassManager.Get<GrowupActivitySaveData>();
						value.OnReset();
						_scenarioSaves.Add(activityId, value);
					}
					RebuildActivitySave(value, endlessCultTrial);
				}
			}
		}
		uint[] delActivitys = data.delActivitys;
		if (delActivitys != null)
		{
			for (int j = 0; j < delActivitys.Length; j++)
			{
				int key = (int)delActivitys[j];
				if (_scenarioSaves.TryGetValue(key, out var value2))
				{
					_scenarioSaves.Remove(key);
					_lastRankRequestTimeByActivity.Remove(key);
					RecycleActivitySave(value2);
				}
			}
		}
		return true;
	}

	public void SetRank(int activityId, int permyriad)
	{
		if (!_scenarioSaves.TryGetValue(activityId, out var value))
		{
			value = ClassManager.Get<GrowupActivitySaveData>();
			value.OnReset();
			_scenarioSaves.Add(activityId, value);
		}
		value.Permyriad = permyriad;
	}

	public int RequestRank()
	{
		return RequestRank(_manager.GlobalData.CurSelectionID);
	}

	public int RequestRank(int activityId)
	{
		if (!TryGetActivitySave(activityId, out var data))
		{
			return 0;
		}
		return RequestRank(data, refreshStateDuringCooldown: false);
	}

	public bool GetEndlessIsOpen(int activityId)
	{
		if (_scenarioSaves.TryGetValue(activityId, out var value))
		{
			return value.ArchiveDic.Count > 0;
		}
		return false;
	}

	public int GetHighestGlobalRank()
	{
		return GetHighestGlobalRank(_manager.GlobalData.CurSelectionID);
	}

	public int GetHighestGlobalRank(int activityId)
	{
		if (!TryGetActivitySave(activityId, out var data))
		{
			return 0;
		}
		return GetHighestGlobalRank(data);
	}

	private static int GetHighestGlobalRank(GrowupActivitySaveData data)
	{
		if (!data.ShowRank)
		{
			return 0;
		}
		if (data.IsRank)
		{
			int num = 100 - data.PredictPercent;
			return Mathf.Max(1, Mathf.CeilToInt((float)(num * data.Permyriad) / 10000f));
		}
		return Mathf.Max(1, 100 - data.PredictPercent);
	}

	public bool CanShowRank()
	{
		return CanShowRank(_manager.GlobalData.CurSelectionID);
	}

	public bool CanShowRank(int activityId)
	{
		if (TryGetActivitySave(activityId, out var data))
		{
			return data.ShowRank;
		}
		return false;
	}

	public void Dispose()
	{
		foreach (GrowupActivitySaveData value in _scenarioSaves.Values)
		{
			RecycleActivitySave(value);
		}
		_scenarioSaves.Clear();
		_lastRankRequestTimeByActivity.Clear();
	}

	private void RebuildActivitySave(GrowupActivitySaveData activitySaveData, EndlessCultTrial source)
	{
		foreach (ScenarioEndlessSave archive in activitySaveData.Archives)
		{
			ClassManager.Free(archive);
		}
		activitySaveData.ArchiveDic.Clear();
		activitySaveData.Archives.Clear();
		activitySaveData.TrialDungeonData.Clear();
		activitySaveData.ActivityId = (int)source.activityId;
		activitySaveData.HistoryTrailStage = (int)source.historyTrailStage;
		activitySaveData.EndlessMaxScore = (int)source.endlessMaxScore;
		activitySaveData.MaxWave = (int)source.endlessMaxWave;
		RequestRank(activitySaveData, refreshStateDuringCooldown: true);
		if (source.trails != null)
		{
			foreach (GrowUpTrailData trail in source.trails)
			{
				activitySaveData.TrialDungeonData.set_Item((int)trail.trailId, new TrialDungeonSave
				{
					TrialId = (int)trail.trailId,
					Score = trail.score,
					Star = (int)trail.star
				});
			}
		}
		if (source.archives == null)
		{
			return;
		}
		for (int i = 0; i < source.archives.Count; i++)
		{
			CultTrialArchive cultTrialArchive = source.archives.get_Item(i);
			if (cultTrialArchive == null)
			{
				continue;
			}
			ScenarioEndlessSave scenarioEndlessSave = ClassManager.Get<ScenarioEndlessSave>();
			scenarioEndlessSave.OnReset();
			scenarioEndlessSave.ArchiveId = (int)cultTrialArchive.archiveId;
			scenarioEndlessSave.ActivityId = (int)source.activityId;
			scenarioEndlessSave.FinalScore = cultTrialArchive.finalScore;
			scenarioEndlessSave.EndingId = (int)cultTrialArchive.endingId;
			scenarioEndlessSave.SaveTime = (int)cultTrialArchive.archiveTime;
			scenarioEndlessSave.StartingId = (int)cultTrialArchive.startingId;
			foreach (KeyValuePair<int, TDGameEventsCulAttr> item in TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetInstance())
			{
				if (item.Value.systemId == (int)source.activityId)
				{
					TrainEndlessAttrSave trainEndlessAttrSave = new TrainEndlessAttrSave
					{
						ID = item.Key,
						Value = 0,
						Node = 0
					};
					scenarioEndlessSave.AttributeDic.set_Item(trainEndlessAttrSave.ID, trainEndlessAttrSave);
					scenarioEndlessSave.Attributes.Add(trainEndlessAttrSave);
				}
			}
			List<GrowUpTrainAttr> growupTrainAttrs = cultTrialArchive.growupTrainAttrs;
			if (growupTrainAttrs != null)
			{
				if (scenarioEndlessSave.Attributes.Capacity < growupTrainAttrs.Count)
				{
					scenarioEndlessSave.Attributes.Capacity = growupTrainAttrs.Count;
				}
				for (int j = 0; j < growupTrainAttrs.Count; j++)
				{
					GrowUpTrainAttr growUpTrainAttr = growupTrainAttrs.get_Item(j);
					if (growUpTrainAttr != null)
					{
						scenarioEndlessSave.AttributeDic.set_Item((int)growUpTrainAttr.attrId, new TrainEndlessAttrSave
						{
							ID = (int)growUpTrainAttr.attrId,
							Value = (int)growUpTrainAttr.attrValue,
							Node = (int)growUpTrainAttr.curNode
						});
					}
				}
			}
			GrowUpSkillTreeData skillTreeData = cultTrialArchive.skillTreeData;
			if (skillTreeData?.chains != null)
			{
				for (int k = 0; k < skillTreeData.chains.Count; k++)
				{
					SkillTreeChainData skillTreeChainData = skillTreeData.chains.get_Item(k);
					if (skillTreeChainData != null)
					{
						scenarioEndlessSave.Skills.set_Item((int)skillTreeChainData.headNodeId, (int)skillTreeChainData.curNodeId);
					}
				}
			}
			List<GrowUpTrainAssistCharData> assistChars = cultTrialArchive.assistChars;
			if (assistChars != null)
			{
				for (int l = 0; l < assistChars.Count; l++)
				{
					GrowUpTrainAssistCharData growUpTrainAssistCharData = assistChars.get_Item(l);
					if (growUpTrainAssistCharData != null)
					{
						CulAssistCharData value = default;
						value.MergeFrom(growUpTrainAssistCharData);
						scenarioEndlessSave.AssistCharDic.set_Item(value.id, value);
					}
				}
			}
			activitySaveData.ArchiveDic.set_Item(scenarioEndlessSave.ArchiveId, scenarioEndlessSave);
			activitySaveData.Archives.Add(scenarioEndlessSave);
		}
	}

	private int RequestRank(GrowupActivitySaveData activitySaveData, bool refreshStateDuringCooldown)
	{
		int highestGlobalRank = GetHighestGlobalRank(activitySaveData);
		if (!refreshStateDuringCooldown && !activitySaveData.IsRank)
		{
			return highestGlobalRank;
		}
		int activityId = activitySaveData.ActivityId;
		if (IsRankRequestInCooldown(activityId))
		{
			if (refreshStateDuringCooldown)
			{
				RefreshRankState(activitySaveData);
				highestGlobalRank = GetHighestGlobalRank(activitySaveData);
			}
			return highestGlobalRank;
		}
		RefreshRankState(activitySaveData);
		highestGlobalRank = GetHighestGlobalRank(activitySaveData);
		if (!activitySaveData.IsRank)
		{
			return highestGlobalRank;
		}
		_lastRankRequestTimeByActivity.set_Item(activityId, Time.realtimeSinceStartup);
		SendRankRequest((uint)activityId, RankType.RtActivityEndless);
		return highestGlobalRank;
	}

	private static void RefreshRankState(GrowupActivitySaveData activitySaveData)
	{
		activitySaveData.IsRank = IsGetRank(activitySaveData.ActivityId, activitySaveData.EndlessMaxScore, out var predictPercent, out var showRank);
		activitySaveData.PredictPercent = predictPercent;
		activitySaveData.ShowRank = showRank;
	}

	private bool IsRankRequestInCooldown(int activityId)
	{
		if (!_lastRankRequestTimeByActivity.TryGetValue(activityId, out var value))
		{
			return false;
		}
		float num = Time.realtimeSinceStartup - value;
		if (num >= 0f)
		{
			return num < 30f;
		}
		return false;
	}

	private static bool IsGetRank(int activityId, int score, out int predictPercent, out bool showRank)
	{
		IReadOnlyList<TDGameEventsCulServerrank> configs = TDBaseTable<TDGameEventsCulServerrankTable, TDGameEventsCulServerrank, int>.GetInstance().GetConfigs(activityId);
		int num = -1;
		if (configs != null)
		{
			for (int i = 0; i < configs.Count && score >= configs.get_Item(i).needscore; i++)
			{
				num = i;
			}
		}
		predictPercent = 0;
		if (num < 0)
		{
			showRank = false;
			return false;
		}
		showRank = true;
		TDGameEventsCulServerrank tDGameEventsCulServerrank = configs.get_Item(num);
		int needscore = tDGameEventsCulServerrank.needscore;
		float num2 = 100f - (float)tDGameEventsCulServerrank.predictpercent / 100f;
		if (tDGameEventsCulServerrank.isrank == 1)
		{
			predictPercent = Mathf.Max(1, Mathf.CeilToInt(num2));
			return true;
		}
		int num3 = num + 1;
		if (num3 >= configs.Count)
		{
			MJLog.LogError("Invalid growup activity rank configuration", ELogModule.Scenario);
			predictPercent = Mathf.Max(1, Mathf.CeilToInt(num2));
			return false;
		}
		float num4 = 100f - (float)configs.get_Item(num3).predictpercent / 100f;
		int num5 = configs.get_Item(num3).needscore - needscore;
		float num6 = ((num5 > 0) ? ((float)(score - needscore) / (float)num5) : 0f);
		predictPercent = Mathf.Max(1, Mathf.CeilToInt(num2 + (num4 - num2) * num6));
		return false;
	}

	private static void SendRankRequest(uint activityId, RankType type)
	{
		GetRankDetailReq getRankDetailReq = ProtoFactory.Get<GetRankDetailReq>();
		RankKey rankKey = ProtoFactory.Get<RankKey>();
		rankKey.activityId = activityId;
		rankKey.typ = type;
		getRankDetailReq.rankKey = rankKey;
		NetManager.SendMessage(CSProtoIDType.CSProtoGetRankDetail, getRankDetailReq);
	}

	private static void RecycleActivitySave(GrowupActivitySaveData activitySaveData)
	{
		foreach (ScenarioEndlessSave archive in activitySaveData.Archives)
		{
			ClassManager.Free(archive);
		}
		ClassManager.Free(activitySaveData);
	}
}
