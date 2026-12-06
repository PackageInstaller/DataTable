using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using GameLogic.WorldModule;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class RotateActivityManager : IDisposable
{
	private static readonly string ROTATE_TEAM_TAG = "Rotate_Dungeon_Team_";

	private static readonly string ROTATE_CHIP_TAG = "Rotate_Chip_Setting_";

	private List<int> _recordIdList = new List<int>();

	private CommonActivityData _rotateActivityData;

	private GameData_RotationDungeon _rotationDungeon;

	private List<Buddy> _upperTeam = new List<Buddy>();

	private List<Buddy> _lowerTeam = new List<Buddy>();

	private List<float> _listWaveHpUpper = new List<float>();

	private List<float> _listWaveHpLower = new List<float>();

	private int _waveNumber;

	private RotationScoreData _upperScoreData;

	private RotationScoreData _lowerScoreData;

	private ProtoData_RotationActivity_Info _rotationActivityInfo;

	public List<int> RecordList => _recordIdList;

	public CommonActivityData RotateActivityData => _rotateActivityData;

	public GameData_RotationDungeon RotationDungeon => _rotationDungeon;

	public List<Buddy> UpperTeam => _upperTeam;

	public List<Buddy> LowerTeam => _lowerTeam;

	private RotateActivityManager()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_DungeonDesignGraph__waveCounter>(callBack_Signal_DungeonDesignGraph__waveCounter);
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DungeonDesignGraph__waveCounter>(callBack_Signal_DungeonDesignGraph__waveCounter);
	}

	public void InitRotateActivityData(Action action = null)
	{
		CommonActivityData activatedData = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetActivatedData(EnumActivitySubType.Rotation, refreshBeforeGet: true);
		if (activatedData == null || activatedData.csvData == null)
		{
			action?.Invoke();
			return;
		}
		_rotateActivityData = activatedData;
		proto_RotationActivity_Info(activatedData.csvData.ID, action);
	}

	public int GetRotateActivityId()
	{
		if (_rotateActivityData != null && _rotateActivityData.csvData != null)
		{
			return _rotateActivityData.csvData.ID;
		}
		return -1;
	}

	public bool CheckRotationRewardGot(int rewardId)
	{
		if (_rotationActivityInfo != null && _rotationActivityInfo.rewards != null)
		{
			return _rotationActivityInfo.rewards.Contains(rewardId);
		}
		return false;
	}

	public ProtoData_RotationActivity_ScoreInfo GetScoreInfo(int rotationDungeonId)
	{
		if (_rotationActivityInfo != null && _rotationActivityInfo.rotations != null)
		{
			for (int i = 0; i < _rotationActivityInfo.rotations.Length; i++)
			{
				if (rotationDungeonId == _rotationActivityInfo.rotations[i].rdId)
				{
					return _rotationActivityInfo.rotations[i];
				}
			}
		}
		return null;
	}

	public int GetScore(int rotationDungeonId)
	{
		if (_rotationActivityInfo != null && _rotationActivityInfo.rotations != null)
		{
			for (int i = 0; i < _rotationActivityInfo.rotations.Length; i++)
			{
				if (rotationDungeonId == _rotationActivityInfo.rotations[i].rdId)
				{
					return _rotationActivityInfo.rotations[i].totalScore;
				}
			}
		}
		return 0;
	}

	public bool CheckRotationDungeonPassed(int rotationDungeonId)
	{
		List<GameData_RotationReward> rotationRewards = DataMisc.GetRotationRewards(rotationDungeonId);
		bool result = true;
		for (int i = 0; i < rotationRewards.Count; i++)
		{
			if (!CheckRotationRewardGot(rotationRewards.get_Item(i).ID))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public int GetRotationDungeonGrade(int rotationDungeonId, int score)
	{
		int num = 0;
		List<GameData_RotationReward> rotationRewards = DataMisc.GetRotationRewards(rotationDungeonId);
		if (rotationRewards != null)
		{
			for (int i = 0; i < rotationRewards.Count; i++)
			{
				if (score >= rotationRewards.get_Item(i).Score && num < rotationRewards.get_Item(i).Grade)
				{
					num = rotationRewards.get_Item(i).Grade;
				}
			}
		}
		return num;
	}

	public List<int> GetRotationDungeonTeam(int dungeonId)
	{
		return GLMisc.GetPlayerPrefsValue(ROTATE_TEAM_TAG + dungeonId).ParseIntFromStr_noCache();
	}

	public void SetRotationDungeonTeam(int dungeonId, List<int> team)
	{
		if (team != null)
		{
			string value = string.Join("|", team);
			GLMisc.SetPlayerPrefsValue(ROTATE_TEAM_TAG + dungeonId, value);
		}
	}

	public List<int> GetRotateChipSetting(int id)
	{
		return GLMisc.GetPlayerPrefsValue(ROTATE_CHIP_TAG + id).ParseIntFromStr_noCache();
	}

	public void SetRotateChipSetting(int id, List<int> list)
	{
		if (list != null)
		{
			string value = string.Join("|", list);
			GLMisc.SetPlayerPrefsValue(ROTATE_CHIP_TAG + id, value);
		}
	}

	public float GetEnemyWaveHpBonus()
	{
		if (IsNowDungeonIsRotate())
		{
			List<float> list = _listWaveHpUpper;
			if (!IsNowRotateDungeonIsUpper())
			{
				list = _listWaveHpLower;
			}
			int a = _waveNumber - 1;
			a = Mathf.Min(a, list.Count - 1);
			if (a >= 0 && a < list.Count)
			{
				return list.get_Item(a);
			}
		}
		return 1f;
	}

	public void CreateRotateTeam(int dungeonId, List<Buddy> standings)
	{
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		STeamCondition dungeonCondition = Singleton<TeamManager>.Get().GetDungeonCondition(dungeonId);
		int[] array = new int[TeamSystem.TEAM_COUNT_MAX];
		if (standings != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (i < standings.Count && standings.get_Item(i) != null)
				{
					array[i] = standings.get_Item(i).ID;
				}
				else
				{
					array[i] = 0;
				}
			}
		}
		Team teamPool = master.TeamSubSystem.CreateTeam(dungeonId, "", array, dungeonCondition);
		master.TeamSubSystem.SetTeamPool(teamPool);
	}

	public void RP_EnterRotationDungeon(GameData_RotationDungeon rotationData, List<int> chips, List<Buddy> upperTeam, List<Buddy> lowerTeam)
	{
		if (rotationData == null || rotationData.DungeonIdList.IsNullOrEmpty())
		{
			return;
		}
		List<int> list = rotationData.DungeonIdList.ParseIntFromStr_noCache();
		if (list.Count != 2)
		{
			return;
		}
		_rotationDungeon = rotationData;
		_recordIdList = chips;
		_upperTeam = upperTeam;
		_lowerTeam = lowerTeam;
		_listWaveHpUpper.Clear();
		_listWaveHpLower.Clear();
		if (_rotationDungeon != null)
		{
			if (!_rotationDungeon.UpperMonster_HP_wave_value.IsNullOrEmpty())
			{
				string[] array = _rotationDungeon.UpperMonster_HP_wave_value.Split(';');
				for (int i = 0; i < array.Length; i++)
				{
					float item = array[i].ToFloat();
					_listWaveHpUpper.Add(item);
				}
			}
			if (!_rotationDungeon.LowerMonster_HP_wave_value.IsNullOrEmpty())
			{
				string[] array2 = _rotationDungeon.LowerMonster_HP_wave_value.Split(';');
				for (int j = 0; j < array2.Length; j++)
				{
					float item2 = array2[j].ToFloat();
					_listWaveHpLower.Add(item2);
				}
			}
		}
		_waveNumber = 0;
		MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(list.get_Item(0), EnumDungeonType.Rotation);
	}

	public void BeginUpperBattle()
	{
		if (_rotationDungeon != null && !_rotationDungeon.DungeonIdList.IsNullOrEmpty())
		{
			List<int> list = _rotationDungeon.DungeonIdList.ParseIntFromStr_noCache();
			if (list.Count == 2)
			{
				_waveNumber = 0;
				MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(list.get_Item(0), EnumDungeonType.Rotation);
			}
		}
	}

	public void BeginLowerBattle()
	{
		if (_rotationDungeon != null && !_rotationDungeon.DungeonIdList.IsNullOrEmpty())
		{
			List<int> list = _rotationDungeon.DungeonIdList.ParseIntFromStr_noCache();
			if (list.Count == 2)
			{
				_waveNumber = 0;
				MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(list.get_Item(1), EnumDungeonType.Rotation);
			}
		}
	}

	public bool IsNowDungeonIsRotate()
	{
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData != null)
		{
			return MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.subType == 17;
		}
		return false;
	}

	public bool IsNowRotateDungeonIsUpper()
	{
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData != null && _rotationDungeon != null)
		{
			int dungeonId = _rotationDungeon.GetDungeonId(0);
			return MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.ID == dungeonId;
		}
		return false;
	}

	public void UpdateRotationScoreData(bool isUpper)
	{
		if (!MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			return;
		}
		DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
		if (dungeonContext != null)
		{
			if (isUpper)
			{
				_upperScoreData = dungeonContext.GetRotateScoreData();
			}
			else
			{
				_lowerScoreData = dungeonContext.GetRotateScoreData();
			}
		}
	}

	public RotationScoreData GetRotationScoreData(bool isUpper)
	{
		if (isUpper)
		{
			return _upperScoreData;
		}
		return _lowerScoreData;
	}

	public void proto_RotationActivity_Info(int activity_id, Action action = null)
	{
		string url = Proto_RotationActivity_Info.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_RotationActivity_Info proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				_rotationActivityInfo = proto.DATA;
				if (_rotationActivityInfo.rotations != null)
				{
					for (int i = 0; i < _rotationActivityInfo.rotations.Length; i++)
					{
						_rotationActivityInfo.rotations[i].historyScore = _rotationActivityInfo.rotations[i].totalScore;
					}
				}
				action?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, activity_id);
	}

	public void proto_RotationActivity_GetReward(int activity_id, List<int> list, Action action = null)
	{
		string url = Proto_RotationActivity_GetReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_RotationActivity_GetReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				UpdateRotationRewardInfo(list);
				Singleton<RedManager>.Get().UpdateRotationActivityRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_RotationActivity_RewardCanGetRed>()?.Invoke();
				if (proto.DATA != null && proto.DATA.Length != 0)
				{
					CommonUI.ShowRewardList(proto.DATA);
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
					action?.Invoke();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, activity_id, list);
	}

	public void proto_RotationActivity_DungeonEnd(int rotationId, int upperScore, int lowerScore, Action action = null)
	{
		int num = upperScore + lowerScore;
		if (num == 0)
		{
			return;
		}
		ProtoData_RotationActivity_ScoreInfo scoreInfo = GetScoreInfo(rotationId);
		if (scoreInfo != null && scoreInfo.totalScore >= num)
		{
			action?.Invoke();
			return;
		}
		string url = Proto_RotationActivity_DungeonEnd.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_RotationActivity_DungeonEnd proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				UpdateScoreInfo(rotationId, upperScore, lowerScore);
				Singleton<RedManager>.Get().UpdateRotationActivityRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_RotationActivity_RewardCanGetRed>()?.Invoke();
				action?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, rotationId, new List<int> { upperScore, lowerScore });
	}

	private void UpdateScoreInfo(int rotationId, int upperScore, int lowerScore)
	{
		ProtoData_RotationActivity_ScoreInfo scoreInfo = GetScoreInfo(rotationId);
		if (scoreInfo == null)
		{
			ProtoData_RotationActivity_ScoreInfo protoData_RotationActivity_ScoreInfo = new ProtoData_RotationActivity_ScoreInfo();
			protoData_RotationActivity_ScoreInfo.rdId = rotationId;
			protoData_RotationActivity_ScoreInfo.scoreList = new int[2] { upperScore, lowerScore };
			protoData_RotationActivity_ScoreInfo.historyScore = 0;
			scoreInfo = protoData_RotationActivity_ScoreInfo;
			if (_rotationActivityInfo != null && _rotationActivityInfo.rotations != null)
			{
				List<ProtoData_RotationActivity_ScoreInfo> list = new List<ProtoData_RotationActivity_ScoreInfo>(_rotationActivityInfo.rotations);
				list.Add(scoreInfo);
				_rotationActivityInfo.rotations = list.ToArray();
			}
		}
		else
		{
			int totalScore = scoreInfo.totalScore;
			scoreInfo.scoreList = new int[2] { upperScore, lowerScore };
			scoreInfo.historyScore = totalScore;
		}
	}

	private void UpdateRotationRewardInfo(List<int> list)
	{
		if (_rotationActivityInfo != null && list != null)
		{
			List<int> list2 = new List<int>(_rotationActivityInfo.rewards);
			list2.AddRange(list);
			_rotationActivityInfo.rewards = list2.ToArray();
		}
	}

	private void callBack_Signal_DungeonDesignGraph__waveCounter(int waveAdd)
	{
		if (waveAdd > 0)
		{
			_waveNumber += waveAdd;
		}
	}
}
