using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.WorldModule;

public class DungeonContext : IDisposable
{
	private GameData_Dungeon _dungeonGameData;

	private List<int> _killedRoleId = new List<int>();

	private float _dungeonEnterTime;

	private float _dungeonEnterRealTime;

	private bool _isWin;

	private int _dungeonTimeLimit;

	private int _dungeonAutoPassTime;

	private Queue<float> _timeNotifyQueue = new Queue<float>();

	private float _notifyTime;

	private DungeonContext_battleStatisticModule _bsm;

	private DungeonContext_dungeonStarModule _dsm;

	private DungeonContext_endConditionMonitor _ecm;

	private float _recordStopTime;

	private bool _begin;

	public DungeonResult DungeonResult;

	public int EndConditionFlag;

	private bool _btPause;

	private float _btPauseTime;

	private float _lastFrameTime;

	private int _groupRiskPassedDungeonId;

	private int _groupRiskNowDungeonId;

	private int _groupRiskDungeonPart;

	public float DungeonMonsterBonus = 1f;

	private int _canAttMonNum;

	private float _canAttGroupInterval;

	private float _canAttMonInterval;

	private float _canInvokeCounterAttackMonInterval;

	private bool _disposed;

	public GameData_Dungeon DungeonGameData => _dungeonGameData;

	public int DungeonId => _dungeonGameData.ID;

	public EnumDungeonType DungeonType { get; private set; }

	public float DungeonEnterRealTime => _dungeonEnterRealTime;

	public int DungeonPassTime
	{
		get
		{
			float num = 0f;
			num = ((IsRecordStopped || !MonoSingleton<DCombatFramePlayer>.Valid()) ? (_recordStopTime - _dungeonEnterTime) : (GLMisc.GetFrameTime() - _dungeonEnterTime));
			num -= _btPauseTime;
			num = Mathf.Max(0f, num);
			return (int)num;
		}
	}

	public int DungeonTimeScore => Mathf.Max(0, (_dungeonGameData.timeStandard - DungeonPassTime) * GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_DUNGEON_CLEAR_TIME_SCORE));

	public int MasterBeHit => _bsm.GetValue(EnumBattleStatisticListenerType.BeHit);

	public int UseOugi => _bsm.GetValue(EnumBattleStatisticListenerType.UseOugiSkill);

	public int DodgeSeconds => _bsm.GetValue(EnumBattleStatisticListenerType.DodgeSeconds);

	public int HealSum => _bsm.GetValue(EnumBattleStatisticListenerType.Heal);

	public int BeHarm => _bsm.GetValue(EnumBattleStatisticListenerType.BeHarm);

	public int KillEnemy => _bsm.GetValue(EnumBattleStatisticListenerType.KillEnemy);

	public int KillCountInDodge
	{
		get
		{
			if (_bsm.GetListener(EnumBattleStatisticListenerType.DodgeSeconds) is DungeonContext_battleStatisticListener__dodgeSeconds dungeonContext_battleStatisticListener__dodgeSeconds)
			{
				return dungeonContext_battleStatisticListener__dodgeSeconds.GetKillCountInDodge();
			}
			return 0;
		}
	}

	public int XRankSeconds => _bsm.GetValue(EnumBattleStatisticListenerType.XRankSeconds);

	public int MasterBeHitScore => MasterBeHit * GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_DUNGEON_HIT_SCORE);

	public int MasterCombo => _bsm.GetValue(EnumBattleStatisticListenerType.Combo, Singleton<PlayerManager>.Get().Master.UserID);

	public int MasterComboScore => MasterCombo * GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_DUNGEON_COMBO_SCORE);

	public bool IsRecordStopped => _recordStopTime != 0f;

	public bool IsWin => _isWin;

	public ProtoData_ActivityResult ActivityResultProto { get; private set; }

	public int GroupRiskPassedDungeonId => _groupRiskPassedDungeonId;

	public int GroupRiskDungeonId => _groupRiskNowDungeonId;

	public int GroupRiskDungeonPart => _groupRiskDungeonPart;

	public int Mvp { get; set; }

	public int CanAttMonNum
	{
		get
		{
			if (_canAttMonNum > 0)
			{
				return _canAttMonNum;
			}
			if (_dungeonGameData != null)
			{
				return _dungeonGameData.CanAttMonNum;
			}
			return 0;
		}
	}

	public float CanAttGroupInterval
	{
		get
		{
			if (_canAttGroupInterval > 0f)
			{
				return _canAttGroupInterval;
			}
			if (_dungeonGameData != null)
			{
				return _dungeonGameData.CanAttGroupInterval;
			}
			return 0f;
		}
	}

	public float CanAttMonInterval
	{
		get
		{
			if (_canAttMonInterval > 0f)
			{
				return _canAttMonInterval;
			}
			if (_dungeonGameData != null)
			{
				return _dungeonGameData.CanAttMonInterval;
			}
			return 0f;
		}
	}

	public float CanInvokeCounterAttackMonInterval
	{
		get
		{
			if (_canInvokeCounterAttackMonInterval > 0f)
			{
				return _canInvokeCounterAttackMonInterval;
			}
			if (_dungeonGameData != null)
			{
				return _dungeonGameData.CanInvokeCounterAttackCD;
			}
			return 0f;
		}
	}

	public DungeonContext(GameData_Dungeon in_data, EnumDungeonType dungeonType)
	{
		_dungeonGameData = in_data;
		DungeonType = dungeonType;
		_dungeonTimeLimit = DataMisc.GetNowDungeonTimeLimit(_dungeonGameData);
		_dungeonAutoPassTime = DataMisc.GetNowDungeonAutoPassTime(_dungeonGameData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__RemoveCombater>(callback_CombatRemoveCombater);
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__GroupRiskDungeonEnd>(callback_GroupRiskDungeonEnd);
		_bsm = new DungeonContext_battleStatisticModule(this);
		_dsm = new DungeonContext_dungeonStarModule(this, in_data);
		_ecm = new DungeonContext_endConditionMonitor(in_data);
		Mvp = 0;
		Singleton<HoldUpManager>.Get().ResetHoldUpBegin();
		DungeonMonsterBonus = 1f;
		int num = in_data.GetRecommendPlayerLevel;
		if (in_data != null && Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.TeamSubSystem != null && Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current() != null)
		{
			bool flag = false;
			Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(in_data.ID);
			if (team != null)
			{
				if (!in_data.recommendAttribute.IsNullOrEmpty())
				{
					flag = true;
					string[] array = in_data.recommendAttribute.Split('|');
					for (int i = 0; i < array.Length; i++)
					{
						int.TryParse(array[i], out var result);
						bool flag2 = false;
						for (int j = 0; j < team.Count; j++)
						{
							if (team[j] != null && team[j].BindChar != null && team[j].BindChar.Data != null && team[j].BindChar.Data.attackType == result)
							{
								flag2 = true;
								break;
							}
						}
						if (!flag2)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					num = Mathf.FloorToInt((float)num * 0.9f);
				}
				if (num > 0)
				{
					CompTeammateData[] array2 = new CompTeammateData[TeamSystem.TEAM_COUNT_MAX];
					if (team != null)
					{
						for (int k = 0; k < team.Standings.Length; k++)
						{
							if (k < array2.Length)
							{
								TeammateState teammateState = team.GetTeammateState(k);
								array2[k] = new CompTeammateData(team.Standings[k], k == 0, teammateState);
							}
						}
					}
					int allCharactersPower = GLMisc.GetAllCharactersPower(array2);
					DungeonMonsterBonus = GLMisc.GetTeamPowerAttributeBonus((float)allCharactersPower / (float)num);
				}
			}
			_notifyTime = 0f;
			_timeNotifyQueue.Clear();
			string[] array3 = in_data.endNotifySec.Split('|');
			for (int l = 0; l < array3.Length; l++)
			{
				if (!string.IsNullOrEmpty(array3[l]))
				{
					_timeNotifyQueue.Enqueue((float)Convert.ToInt32(array3[l]));
				}
			}
		}
		_dungeonEnterRealTime = Time.realtimeSinceStartup;
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__RemoveCombater>(callback_CombatRemoveCombater);
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__GroupRiskDungeonEnd>(callback_GroupRiskDungeonEnd);
			_bsm.Dispose();
			_dsm.Dispose();
			_ecm.Dispose();
			_timeNotifyQueue.Clear();
		}
	}

	public void UpdateMe()
	{
		if (!_begin || IsRecordStopped)
		{
			return;
		}
		if (_btPause && _lastFrameTime != 0f)
		{
			_btPauseTime += GLMisc.GetFrameTime() - _lastFrameTime;
		}
		_lastFrameTime = GLMisc.GetFrameTime();
		int dungeonPassTime = DungeonPassTime;
		if (_dungeonTimeLimit > 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Play__DungeonRestTime>()?.Invoke(_dungeonTimeLimit - dungeonPassTime);
			if (_notifyTime == 0f && _timeNotifyQueue.Count > 0)
			{
				_notifyTime = _timeNotifyQueue.Dequeue();
			}
			if (dungeonPassTime >= _dungeonTimeLimit)
			{
				Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndEvent>()?.Invoke(DungeonEndEvent.TimeOut);
			}
			else if ((float)dungeonPassTime >= (float)_dungeonTimeLimit - _notifyTime)
			{
				Singleton<SignalManager>.Get().Find<Signal_Play__DungeonRestTimeWarning>()?.Invoke(_notifyTime);
				_notifyTime = 0f;
			}
		}
		if (_dungeonAutoPassTime > 0 && dungeonPassTime >= _dungeonAutoPassTime)
		{
			Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndEvent>()?.Invoke(DungeonEndEvent.TimeOk);
		}
		_bsm.UpdateMe();
		_dsm.UpdateMe();
		_ecm.UpdateMe();
	}

	public void BtPause(bool in_pause)
	{
		_btPause = in_pause;
	}

	public void StopRecord(bool in_win)
	{
		_isWin = in_win;
		_recordStopTime = GLMisc.GetFrameTime();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_Respawn });
	}

	public void SetWin()
	{
		if (!_isWin)
		{
			_isWin = true;
		}
	}

	public int GetTotalScore()
	{
		int b = MasterComboScore - MasterBeHitScore + DungeonTimeScore;
		return Mathf.Max(0, b);
	}

	public string GetDungeonReportJsonStr()
	{
		return _bsm.GetDungeonReportJsonStr();
	}

	public void SetCanAtt(int monNum, float groupInterval, float monInterval)
	{
		_canAttMonNum = monNum;
		_canAttGroupInterval = groupInterval;
		_canAttMonInterval = monInterval;
	}

	public EnumDungeonRank GetDungeonRank()
	{
		EnumDungeonRank result = EnumDungeonRank.D;
		int totalScore = GetTotalScore();
		string[] array = null;
		if (_dungeonGameData != null)
		{
			if (DungeonType == EnumDungeonType.Main)
			{
				GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(_dungeonGameData.ID);
				if (data == null)
				{
					return result;
				}
				array = data.rankScore.Split('|');
			}
			else if (DungeonType == EnumDungeonType.Daily)
			{
				GameData_DungeonGeneral data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(_dungeonGameData.ID);
				if (data2 == null)
				{
					return result;
				}
				array = data2.rankScore.Split('|');
			}
			if (array != null)
			{
				for (int i = 0; i < array.Length; i++)
				{
					int result2 = 0;
					int.TryParse(array[i], out result2);
					if (totalScore >= result2)
					{
						result = (EnumDungeonRank)(i + 1);
						break;
					}
				}
			}
		}
		return result;
	}

	public List<VecInt2> GetDungeonStarNeedReport()
	{
		return _dsm.GetDungeonChallengeNeedReport();
	}

	public void BeginTimeCount()
	{
		_begin = true;
		_dungeonEnterTime = GLMisc.GetFrameTime();
		GameTimer.Create(2f, null, () =>
		{
			DisableUnusedSceneLight();
		});
		if (_dungeonGameData != null)
		{
			_ecm?.Dispose();
			_ecm = new DungeonContext_endConditionMonitor(_dungeonGameData);
		}
	}

	public void DisableUnusedSceneLight()
	{
		if (!MonoSingleton<WorldSceneMgr>.Valid() || !(MonoSingleton<WorldSceneMgr>.Get().CurrentWorldActiveMainCamera != null) || MonoSingleton<WorldSceneMgr>.Get().CurrentWorldActiveLight == null)
		{
			return;
		}
		Quaternion rotation = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldActiveMainCamera.transform.rotation;
		Light[] currentWorldActiveLight = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldActiveLight;
		int num = -1;
		float num2 = 0f;
		for (int i = 0; i < currentWorldActiveLight.Length; i++)
		{
			Light light = currentWorldActiveLight[i];
			if (!(light == null) && light.CompareTag("SceneLight"))
			{
				float num3 = Quaternion.Angle(rotation, light.transform.rotation);
				if (num3 > num2)
				{
					num2 = num3;
					num = i;
				}
			}
		}
		for (int j = 0; j < currentWorldActiveLight.Length; j++)
		{
			Light light2 = currentWorldActiveLight[j];
			if (!(light2 == null) && light2.CompareTag("SceneLight"))
			{
				light2.enabled = j == num;
			}
		}
	}

	public void EndTimeCount()
	{
		_begin = false;
	}

	public void SetDungeonResult(ProtoData_Rogue_challengeStart__base result)
	{
		if (DungeonResult == null)
		{
			DungeonResult = new DungeonResult();
		}
		DungeonResult.RefreshData(result);
		SetDungeonResult();
	}

	public void SetDungeonResult(ProtoData_Tower__dungeonSettle result)
	{
		if (DungeonResult == null)
		{
			DungeonResult = new DungeonResult();
		}
		DungeonResult.RefreshData(result);
		SetDungeonResult();
	}

	public void SetDungeonResult(ProtoData_DungeonDramaResult result)
	{
		if (DungeonResult == null)
		{
			DungeonResult = new DungeonResult();
		}
		DungeonResult.RefreshData(result);
		SetDungeonResult();
	}

	public void SetDungeonResult(ProtoData_DungeonGeneralResult result)
	{
		if (DungeonResult == null)
		{
			DungeonResult = new DungeonResult();
		}
		DungeonResult.RefreshData(result);
		SetDungeonResult();
	}

	public void SetDungeonResult(ProtoData_BountyEvent_DungeonResult result)
	{
		if (DungeonResult == null)
		{
			DungeonResult = new DungeonResult();
		}
		DungeonResult.RefreshData(result);
		SetDungeonResult();
	}

	public void SetDungeonResult(ProtoData_CharacterActivity_Boss_Result result)
	{
		if (DungeonResult == null)
		{
			DungeonResult = new DungeonResult();
		}
		DungeonResult.RefreshData(result);
		SetDungeonResult();
	}

	private void SetDungeonResult()
	{
		if (DungeonResult != null)
		{
			GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(DungeonId);
			if (data != null && data.exp > 0)
			{
				Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(DungeonId);
				if (team != null)
				{
					for (int i = 0; i < team.Count; i++)
					{
						if (team[i] != null)
						{
							team[i].EarnExp(data.exp);
						}
					}
				}
			}
			if (DungeonResult.firstRewards != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(DungeonResult.firstRewards);
			}
			if (DungeonResult.items != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(DungeonResult.items);
			}
			if (DungeonResult.effect != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(DungeonResult.effect);
			}
			if (DungeonResult.extra != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(DungeonResult.extra);
			}
			if (DungeonResult.star != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(DungeonResult.star);
			}
			if (DungeonResult.likeInfo != null)
			{
				Singleton<PlayerManager>.Get().Master.BuddySubSystem.Update_BuddyLike(DungeonResult.likeInfo);
			}
			if (DungeonResult.activityReward != null)
			{
				if (DungeonResult.activityReward.multip != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(DungeonResult.activityReward.multip);
				}
				if (DungeonResult.activityReward.extra != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(DungeonResult.activityReward.extra);
				}
				if (DungeonResult.activityReward.multipNum > 0)
				{
					MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().UpdateDungeonDropRewardCount(data.type, DungeonResult.activityReward.multipNum);
				}
			}
		}
		Singleton<SignalManager>.Get()?.Find<Signal_Dungeon_DungeonMsgEnd>()?.Invoke();
	}

	public int GetDCombatTeamCombo(int in_userId)
	{
		return _bsm.GetValue(EnumBattleStatisticListenerType.Combo, in_userId);
	}

	public int GetDCombatTeamBeHit(int in_userId)
	{
		return _bsm.GetValue(EnumBattleStatisticListenerType.BeHit, in_userId);
	}

	public long GetDCombatHarm(int in_userId)
	{
		long result = 0L;
		if (_bsm.GetListener(EnumBattleStatisticListenerType.Harm, in_userId) is DungeonContext_battleStatisticListener__harm dungeonContext_battleStatisticListener__harm)
		{
			result = dungeonContext_battleStatisticListener__harm.GetTotalHarm();
		}
		return result;
	}

	public int GeLioOugiUseCount()
	{
		int result = 0;
		if (_bsm.GetListener(EnumBattleStatisticListenerType.BreakLioOugi) is DungeonContext_battleStatisticListener__BreakLioOugi dungeonContext_battleStatisticListener__BreakLioOugi)
		{
			result = dungeonContext_battleStatisticListener__BreakLioOugi.GetValue();
		}
		return result;
	}

	public DungeonContext_battleStatisticListener__combatRank GetCombatRankStatistic()
	{
		return _bsm.GetListener(EnumBattleStatisticListenerType.CombatRank) as DungeonContext_battleStatisticListener__combatRank;
	}

	public DungeonContext_battleStatisticListener__elementReaction GetElementReactionStatistic()
	{
		return _bsm.GetListener(EnumBattleStatisticListenerType.ElementReaction) as DungeonContext_battleStatisticListener__elementReaction;
	}

	public DungeonContext_battleStatisticListener__monsterCreate GetMonsterCreateStatistic()
	{
		return _bsm.GetListener(EnumBattleStatisticListenerType.MonsterCrate) as DungeonContext_battleStatisticListener__monsterCreate;
	}

	public int GetAbyssScore()
	{
		int result = 0;
		if (_dungeonGameData != null && _dungeonGameData.subType == 15)
		{
			GameData_AbyssStage abyssStageData = Singleton<AbyssManager>.Get().AbyssStageData;
			if (abyssStageData != null)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int scorePlayerHp = abyssStageData.ScorePlayerHp;
				int scoreNormalEnemy = abyssStageData.ScoreNormalEnemy;
				int scoreNormalWave = abyssStageData.ScoreNormalWave;
				int scoreBossHp = abyssStageData.ScoreBossHp;
				_ = abyssStageData.ScoreBossTime;
				_ = abyssStageData.ScoreBossTimeLimit;
				DCombater combater = Singleton<DCombatManager>.Get().GetCombater(Singleton<CharacterManager>.Get().Target);
				if (combater != null && combater.Team != null)
				{
					DCombater[] allStandingCombater = combater.Team.GetAllStandingCombater();
					if (allStandingCombater != null && allStandingCombater.Length != 0)
					{
						float num5 = 0f;
						for (int i = 0; i < allStandingCombater.Length; i++)
						{
							if (allStandingCombater[i] != null && allStandingCombater[i].MaxHp > 0)
							{
								num5 += Mathf.Clamp01((float)allStandingCombater[i].Hp / (float)allStandingCombater[i].MaxHp);
							}
						}
						num = Mathf.FloorToInt((float)scorePlayerHp * num5 / (float)allStandingCombater.Length);
					}
				}
				if (abyssStageData.DungeonType == 1 || abyssStageData.DungeonType == 2)
				{
					float num6 = 0f;
					List<DCombater> combaters = new List<DCombater>();
					Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Blue, ref combaters);
					if (combaters.Count > 0 && combaters.get_Item(0).MaxHp > 0)
					{
						num6 = Mathf.Clamp01((float)combaters.get_Item(0).Hp / (float)combaters.get_Item(0).MaxHp);
					}
					num4 = Mathf.FloorToInt((float)scoreBossHp * (1f - num6));
					DungeonContext_battleStatisticListener listener = _bsm.GetListener(EnumBattleStatisticListenerType.AbyssWave);
					if (listener != null)
					{
						num3 = scoreNormalWave * listener.GetValue();
					}
					result = num + num4 + num3;
				}
				else
				{
					DungeonContext_battleStatisticListener listener2 = _bsm.GetListener(EnumBattleStatisticListenerType.KillEnemy);
					if (listener2 != null)
					{
						num2 = scoreNormalEnemy * listener2.GetValue();
					}
					listener2 = _bsm.GetListener(EnumBattleStatisticListenerType.AbyssWave);
					if (listener2 != null)
					{
						num3 = scoreNormalWave * listener2.GetValue();
					}
					result = num + num2 + num3;
				}
			}
		}
		return result;
	}

	public RotationScoreData GetRotateScoreData()
	{
		RotationScoreData result = default;
		if (_dungeonGameData != null && _dungeonGameData.subType == 17)
		{
			GameData_RotationDungeon rotationDungeon = Singleton<RotateActivityManager>.Get().RotationDungeon;
			if (rotationDungeon != null)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int score_player_hp = rotationDungeon.Score_player_hp;
				int score_boss_hp = rotationDungeon.Score_boss_hp;
				int score_boss_time = rotationDungeon.Score_boss_time;
				int score_boss_time_limit = rotationDungeon.Score_boss_time_limit;
				DCombater combater = Singleton<DCombatManager>.Get().GetCombater(Singleton<CharacterManager>.Get().Target);
				if (combater != null && combater.Team != null)
				{
					DCombater[] allStandingCombater = combater.Team.GetAllStandingCombater();
					if (allStandingCombater != null && allStandingCombater.Length != 0)
					{
						float num5 = 0f;
						for (int i = 0; i < allStandingCombater.Length; i++)
						{
							if (allStandingCombater[i] != null && allStandingCombater[i].MaxHp > 0)
							{
								num5 += Mathf.Clamp01((float)allStandingCombater[i].Hp / (float)allStandingCombater[i].MaxHp);
							}
						}
						num = Mathf.FloorToInt((float)score_player_hp * num5 / (float)allStandingCombater.Length);
					}
				}
				result.rotationDungeon = rotationDungeon;
				if (rotationDungeon.Dungeon_type == 1)
				{
					float num6 = 0f;
					List<DCombater> combaters = new List<DCombater>();
					Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Blue, ref combaters);
					if (combaters.Count > 0 && combaters.get_Item(0).MaxHp > 0)
					{
						num6 = Mathf.Clamp01((float)combaters.get_Item(0).Hp / (float)combaters.get_Item(0).MaxHp);
					}
					num3 = Mathf.FloorToInt((float)score_boss_hp * (1f - num6));
					if (score_boss_time_limit > 0 && DungeonPassTime < score_boss_time_limit)
					{
						float num7 = Mathf.Clamp01((float)DungeonPassTime / (float)score_boss_time_limit);
						num4 = Mathf.FloorToInt((float)score_boss_time * (1f - num7));
					}
					result.scoreBossHp = num3;
					result.scoreBossTime = num4;
					result.scorePlayerHp = num;
					result.dungeonPassTime = DungeonPassTime;
					result.totalScore = num + num3 + num4;
				}
				else
				{
					DungeonContext_battleStatisticListener listener = _bsm.GetListener(EnumBattleStatisticListenerType.KillRotateActivityEnemy);
					if (listener != null)
					{
						num2 = listener.GetValue();
					}
					if (score_boss_time_limit > 0 && DungeonPassTime < score_boss_time_limit)
					{
						float num8 = Mathf.Clamp01((float)DungeonPassTime / (float)score_boss_time_limit);
						num4 = Mathf.FloorToInt((float)score_boss_time * (1f - num8));
					}
					result.scorePlayerHp = num;
					result.scoreNormalEnemy = num2;
					result.scoreBossTime = num4;
					result.dungeonPassTime = DungeonPassTime;
					result.totalScore = num + num2 + num4;
				}
			}
		}
		return result;
	}

	public AbyssScoreData GetAbyssScoreData()
	{
		AbyssScoreData result = default;
		if (_dungeonGameData != null && _dungeonGameData.subType == 15)
		{
			GameData_AbyssStage abyssStageData = Singleton<AbyssManager>.Get().AbyssStageData;
			if (abyssStageData != null)
			{
				int scorePlayerHp = 0;
				int scoreNormalEnemy = 0;
				int scoreNormalWave = 0;
				int num = 0;
				int scorePlayerHp2 = abyssStageData.ScorePlayerHp;
				int scoreNormalEnemy2 = abyssStageData.ScoreNormalEnemy;
				int scoreNormalWave2 = abyssStageData.ScoreNormalWave;
				int scoreBossHp = abyssStageData.ScoreBossHp;
				_ = abyssStageData.ScoreBossTime;
				_ = abyssStageData.ScoreBossTimeLimit;
				DCombater combater = Singleton<DCombatManager>.Get().GetCombater(Singleton<CharacterManager>.Get().Target);
				if (combater != null && combater.Team != null)
				{
					DCombater[] allStandingCombater = combater.Team.GetAllStandingCombater();
					if (allStandingCombater != null && allStandingCombater.Length != 0)
					{
						float num2 = 0f;
						for (int i = 0; i < allStandingCombater.Length; i++)
						{
							if (allStandingCombater[i] != null && allStandingCombater[i].MaxHp > 0)
							{
								num2 += Mathf.Clamp01((float)allStandingCombater[i].Hp / (float)allStandingCombater[i].MaxHp);
							}
						}
						scorePlayerHp = Mathf.FloorToInt((float)scorePlayerHp2 * num2 / (float)allStandingCombater.Length);
					}
				}
				result.dataStage = abyssStageData;
				if (abyssStageData.DungeonType == 1 || abyssStageData.DungeonType == 2)
				{
					float num3 = 0f;
					List<DCombater> combaters = new List<DCombater>();
					Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Blue, ref combaters);
					if (combaters.Count > 0 && combaters.get_Item(0).MaxHp > 0)
					{
						num3 = Mathf.Clamp01((float)combaters.get_Item(0).Hp / (float)combaters.get_Item(0).MaxHp);
					}
					num = Mathf.FloorToInt((float)scoreBossHp * (1f - num3));
					DungeonContext_battleStatisticListener listener = _bsm.GetListener(EnumBattleStatisticListenerType.AbyssWave);
					if (listener != null)
					{
						scoreNormalWave = scoreNormalWave2 * listener.GetValue();
						result.normalWave = listener.GetValue();
					}
					result.scorePlayerHp = scorePlayerHp;
					result.scoreBossHp = num;
					result.scoreNormalWave = scoreNormalWave;
				}
				else
				{
					DungeonContext_battleStatisticListener listener2 = _bsm.GetListener(EnumBattleStatisticListenerType.KillEnemy);
					if (listener2 != null)
					{
						scoreNormalEnemy = scoreNormalEnemy2 * listener2.GetValue();
						result.normalEnemyNum = listener2.GetValue();
					}
					listener2 = _bsm.GetListener(EnumBattleStatisticListenerType.AbyssWave);
					if (listener2 != null)
					{
						scoreNormalWave = scoreNormalWave2 * listener2.GetValue();
						result.normalWave = listener2.GetValue();
					}
					result.scorePlayerHp = scorePlayerHp;
					result.scoreNormalEnemy = scoreNormalEnemy;
					result.scoreNormalWave = scoreNormalWave;
				}
			}
		}
		return result;
	}

	public ActivityCharacterScoreData GetActivityCharacterScoreData()
	{
		ActivityCharacterScoreData result = default;
		if (_dungeonGameData != null && _dungeonGameData.subType == 21)
		{
			GameData_DungeonGeneralActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneralActivity>(_dungeonGameData.ID);
			if (data != null)
			{
				int scorePlayerHp = 0;
				int num = 0;
				int scoreBossTime = 0;
				int scorePlayerHp2 = data.scorePlayerHp;
				int scoreBossHp = data.scoreBossHp;
				int scoreBossTime2 = data.scoreBossTime;
				int scoreBossTimeLimit = data.scoreBossTimeLimit;
				DCombater combater = Singleton<DCombatManager>.Get().GetCombater(Singleton<CharacterManager>.Get().Target);
				if (combater != null && combater.Team != null)
				{
					DCombater[] allStandingCombater = combater.Team.GetAllStandingCombater();
					if (allStandingCombater != null && allStandingCombater.Length != 0)
					{
						float num2 = 0f;
						for (int i = 0; i < allStandingCombater.Length; i++)
						{
							if (allStandingCombater[i] != null && allStandingCombater[i].MaxHp > 0)
							{
								num2 += Mathf.Clamp01((float)allStandingCombater[i].Hp / (float)allStandingCombater[i].MaxHp);
							}
						}
						scorePlayerHp = Mathf.FloorToInt((float)scorePlayerHp2 * num2 / (float)allStandingCombater.Length);
					}
				}
				result.dataDungeon = data;
				float num3 = 0f;
				List<DCombater> combaters = new List<DCombater>();
				Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Blue, ref combaters);
				if (combaters.Count > 0 && combaters.get_Item(0).MaxHp > 0)
				{
					num3 = Mathf.Clamp01((float)combaters.get_Item(0).Hp / (float)combaters.get_Item(0).MaxHp);
				}
				num = Mathf.FloorToInt((float)scoreBossHp * (1f - num3));
				if (scoreBossTimeLimit > 0 && DungeonPassTime < scoreBossTimeLimit)
				{
					float num4 = Mathf.Clamp01((float)DungeonPassTime / (float)scoreBossTimeLimit);
					scoreBossTime = Mathf.FloorToInt((float)scoreBossTime2 * (1f - num4));
				}
				result.scorePlayerHp = scorePlayerHp;
				result.scoreBossTime = scoreBossTime;
				result.scoreBossHp = num;
				result.dungeonPassTime = DungeonPassTime;
			}
		}
		return result;
	}

	private void callback_CombatRemoveCombater(DCombater in_destroyed)
	{
		if (in_destroyed == null)
		{
			return;
		}
		if (in_destroyed.BindChar != null)
		{
			_killedRoleId.Add(in_destroyed.BindChar.Data.ID);
		}
		if (in_destroyed.InManual)
		{
			DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
			if (manualCombatTeam != null && manualCombatTeam.Hp == 0L)
			{
				Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndEvent>()?.Invoke(DungeonEndEvent.PlayerDead);
				Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndEvent>()?.Invoke(DungeonEndEvent.PlayerDeadWin);
			}
		}
		else if (in_destroyed.Camp == Camp.Red)
		{
			DCombatTeam team = in_destroyed.Team;
			if (team != null && team.Hp == 0L)
			{
				Singleton<SignalManager>.Get().Find<Signal_Play__StartRespawnTimer>()?.Invoke(in_destroyed);
			}
		}
	}

	private void callback_GroupRiskDungeonEnd(int in_dungeonId, int in_dungeonPart, bool b_isWin)
	{
	}
}
