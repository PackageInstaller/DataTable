#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class TeamScoreDispatchComponent : BaseComponent
{
	private int mDispatchType;

	private List<int> mBDScoreList = new List<int>();

	private List<int> mNextScoreIndexList = new List<int>();

	private List<int> mBDTimeList = new List<int>();

	private int mNextTimeIndex = -1;

	private float mTimeCount;

	private List<int> mDispatchLevelList = new List<int>();

	public void Init(World _world)
	{
		mDispatchType = 0;
		_InitDispatchLevelList(_world);
		ModeSceneConfig modeSceneConfig = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbModeSceneConfig.Get(LevelUtils.GetModeId(_world));
		if (modeSceneConfig == null)
		{
			Log.Error($"[BD]TeamScoreDispatchComponent Error!!! Not Get ModeSceneConfig Xls!!! ModeId : 【{LevelUtils.GetModeId(_world)}】");
			return;
		}
		TbSceneModeBDConfig tbSceneModeBDConfig = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbSceneModeBDConfig;
		foreach (int item in modeSceneConfig.BDDispatchType)
		{
			SceneModeBDConfig sceneModeBDConfig = tbSceneModeBDConfig.Get(item);
			if (sceneModeBDConfig == null)
			{
				Log.Error($"[BD]TeamScoreDispatchComponent Error!!! Not Get SceneModeBDConfig Xls!!! ModeId : 【{LevelUtils.GetModeId(_world)}】 SceneModeBDConfigId : 【{item}】");
			}
			else if (sceneModeBDConfig.AllocateValueType == 1)
			{
				_InitTimeList(sceneModeBDConfig);
			}
			else if (sceneModeBDConfig.AllocateValueType == 2)
			{
				_InitTeamScoreList(_world, sceneModeBDConfig);
			}
		}
		Log.Publish($"[BD]TeamScoreDispatchComponent Type : {Convert.ToString(mDispatchType, 2)} ModeId : {LevelUtils.GetModeId(_world)}");
	}

	private void _InitDispatchLevelList(World _world)
	{
		VersionList<int> groupIDs = GameConfigManager.GetCurModeConfigData(_world).GroupIDs;
		int num = groupIDs.get_Item(groupIDs.Count - 1);
		for (int i = 0; i < num; i++)
		{
			mDispatchLevelList.Add(0);
		}
	}

	private void _InitTeamScoreList(World _world, SceneModeBDConfig _xls)
	{
		mDispatchType |= 1 << _xls.AllocateValueType;
		foreach (int item in _xls.BDAllocateValue)
		{
			mBDScoreList.Add(item);
		}
		mBDScoreList.Sort();
		VersionList<int> groupIDs = GameConfigManager.GetCurModeConfigData(_world).GroupIDs;
		int num = groupIDs.get_Item(groupIDs.Count - 1);
		for (int i = 0; i < num; i++)
		{
			mNextScoreIndexList.Add(0);
		}
	}

	private void _InitTimeList(SceneModeBDConfig _xls)
	{
		mDispatchType |= 1 << _xls.AllocateValueType;
		foreach (int item in _xls.BDAllocateValue)
		{
			mBDTimeList.Add(item);
		}
		mBDTimeList.Sort();
		mNextTimeIndex = 0;
	}

	public bool CheckBDDispatchTriggerType(EBDDispatchTriggerType _checkType)
	{
		return (mDispatchType & (1 << (int)_checkType)) > 0;
	}

	public (int, int, int) GetTeamBDLevelInfo(World world, int teamIndex)
	{
		int item = 0;
		int item2 = 0;
		int item3 = 0;
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>();
		if (teamIndex >= 0)
		{
			if (mDispatchLevelList.Count > teamIndex)
			{
				item = mDispatchLevelList[teamIndex];
			}
			if (singletonComponent.TeamPointsList.Count > teamIndex)
			{
				item2 = singletonComponent.TeamPointsList.get_Item(teamIndex);
			}
			if (mNextScoreIndexList.Count > teamIndex && mBDScoreList.Count > 0)
			{
				if (mBDScoreList.Count > mNextScoreIndexList[teamIndex])
				{
					item3 = mBDScoreList[mNextScoreIndexList[teamIndex]];
				}
				else
				{
					List<int> list = mBDScoreList;
					item3 = list[list.Count - 1];
				}
			}
		}
		return (item, item2, item3);
	}

	public int GetTeamScoreBDValue(int _index, int _curTeamScore)
	{
		if (!CheckBDDispatchTriggerType(EBDDispatchTriggerType.TeamScore))
		{
			return -1;
		}
		if (_index < 0)
		{
			return -1;
		}
		if (_index >= mNextScoreIndexList.Count)
		{
			return -1;
		}
		int num = mNextScoreIndexList[_index];
		if (-1 == num)
		{
			return -1;
		}
		if (num > mBDScoreList.Count)
		{
			return -1;
		}
		int num2 = mBDScoreList[num];
		if (_curTeamScore >= num2)
		{
			mDispatchLevelList[_index]++;
			if (++num >= mBDScoreList.Count)
			{
				num = -1;
			}
			mNextScoreIndexList[_index] = num;
			Log.Publish($"[BD]TeamScoreDispatchComponent TeamScore Dispatch BD!!! TeamIndex:【{_index}】 CurTeamScore:【{_curTeamScore}】 TargetTeamScore:【{num2}】 DispatchLevel:【{mDispatchLevelList[_index]}】");
			return mDispatchLevelList[_index];
		}
		return -1;
	}

	public int GetScoreNextBDValue(int teamId, int _curTeamScore)
	{
		if (teamId < 0)
		{
			return -1;
		}
		if (teamId > mNextScoreIndexList.Count)
		{
			return -1;
		}
		int index = teamId - 1;
		int num = mNextScoreIndexList[index];
		if (-1 == num)
		{
			return -1;
		}
		if (num >= mBDScoreList.Count)
		{
			return -1;
		}
		int num2 = mBDScoreList[num];
		if (_curTeamScore < num2)
		{
			return num2;
		}
		return -1;
	}

	public bool CheckTimeBDValue(float _dt)
	{
		if (!CheckBDDispatchTriggerType(EBDDispatchTriggerType.Time))
		{
			return false;
		}
		if (mDispatchLevelList.Count == 0)
		{
			return false;
		}
		if (mNextTimeIndex < 0)
		{
			return false;
		}
		if (mNextTimeIndex >= mBDTimeList.Count)
		{
			mNextTimeIndex = -1;
			return false;
		}
		int num = mBDTimeList[mNextTimeIndex];
		mTimeCount += _dt;
		if (mTimeCount > (float)num)
		{
			for (int i = 0; i < mDispatchLevelList.Count; i++)
			{
				mDispatchLevelList[i]++;
			}
			if (++mNextTimeIndex >= mBDTimeList.Count)
			{
				mNextTimeIndex = -1;
			}
			return true;
		}
		return false;
	}

	public int GetTimeBDLevel(int _index)
	{
		if (!CheckBDDispatchTriggerType(EBDDispatchTriggerType.Time))
		{
			return -1;
		}
		if (mDispatchLevelList.Count == 0)
		{
			return -1;
		}
		if (_index >= mDispatchLevelList.Count)
		{
			return -1;
		}
		int num;
		if (mNextTimeIndex >= 0)
		{
			num = mBDTimeList[mNextTimeIndex - 1];
		}
		else
		{
			List<int> list = mBDTimeList;
			num = list[list.Count - 1];
		}
		int num2 = num;
		Log.Publish($"[BD]TeamScoreDispatchComponent Time Dispatch BD!!! TeamIndex : 【{_index}】 CurTime:【{mTimeCount}】 TargetTime:【{num2}】 DispatchLevel:【{mDispatchLevelList[_index]}】");
		return mDispatchLevelList[_index];
	}

	public override void OnReset()
	{
		mDispatchLevelList.Clear();
		mBDScoreList.Clear();
		mNextScoreIndexList.Clear();
		mBDTimeList.Clear();
		mNextTimeIndex = -1;
		mTimeCount = 0f;
		mDispatchType = 0;
	}
}
