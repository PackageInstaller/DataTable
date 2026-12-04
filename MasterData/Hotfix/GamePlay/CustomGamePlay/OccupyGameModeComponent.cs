#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
[ResetSingletonRound]
public class OccupyGameModeComponent : BaseComponent
{
	public int OwnedTeamGroupId = -1;

	public int CompeteTeamGroupId = -1;

	public float ProgressUnlockTimeStamp;

	public float ProgressRollbackTimeStamp;

	public float NeedOverTime;

	public float StartOverTime;

	public float TeamCompeteProgress;

	public float TeamVictoryProgress1;

	public float TeamVictoryProgress2;

	public float LastCompeteChangeTime = -1f;

	public float LastVictoryChangeTime = -1f;

	[DontSerialize]
	public float TeamOccupyTime1 = -1f;

	[DontSerialize]
	public float TeamOccupyTime2 = -1f;

	[DontSerialize]
	public OccupyStateEnum CurrentState = OccupyStateEnum.NoOccupation;

	[DontSerialize]
	private List<int> competeSpeedList = new List<int>();

	[DontSerialize]
	private int competeMaxValue;

	[DontSerialize]
	private float competeAutoBackUnlockTime;

	[DontSerialize]
	private int competeAutoBackSpeed;

	[DontSerialize]
	private int victorySpeed;

	[DontSerialize]
	private int victoryMaxValue;

	[DontSerialize]
	private float occupyUnlockTime;

	[DontSerialize]
	private int checkOverTimeByVictoryProgress = -1;

	[DontSerialize]
	private List<float> overTimeList;

	[DontSerialize]
	private List<float> overTimeDurationStage;

	[DontSerialize]
	private Dictionary<int, int> gmVictoryValue = new Dictionary<int, int>();

	[DontSerialize]
	private Dictionary<int, int> gmMember = new Dictionary<int, int>();

	[DontSerialize]
	private Dictionary<int, List<float>> occupyProgressOverCheck = new Dictionary<int, List<float>>();

	public void SetTableConfig(List<int> cSList, int cMValue, float cTime, int cSpeed, int vSpeed, int vMValue, float oTime, int cOTimeByVProgress, List<float> oTimeList, List<float> oTimeDStage)
	{
		competeSpeedList = cSList;
		competeMaxValue = cMValue;
		competeAutoBackUnlockTime = cTime;
		competeAutoBackSpeed = cSpeed;
		victorySpeed = vSpeed;
		victoryMaxValue = vMValue;
		occupyUnlockTime = oTime;
		checkOverTimeByVictoryProgress = cOTimeByVProgress;
		overTimeList = oTimeList;
		overTimeDurationStage = oTimeDStage;
		gmVictoryValue.Clear();
		gmMember.Clear();
		Log.Publish($"[OccupyGameModeSystem] 设置参数 competeSpeedList:{competeSpeedList} competeMaxValue:{competeMaxValue} competeAutoBackUnlockTime:{competeAutoBackUnlockTime} competeAutoBackSpeed:{competeAutoBackSpeed} victorySpeed:{victorySpeed} victoryMaxValue:{victoryMaxValue} occupyUnlockTime:{occupyUnlockTime} checkOverTimeByVictoryProgress:{checkOverTimeByVictoryProgress} overTimeList:{overTimeList} overTimeDurationStage:{overTimeDurationStage}");
	}

	public void SetCompeteAutoBackUnlockTime(float time)
	{
		ProgressRollbackTimeStamp = time + competeAutoBackUnlockTime;
	}

	public void SetPlayUnlockTime(float time)
	{
		ProgressUnlockTimeStamp = time + occupyUnlockTime;
	}

	public float GetCurrentOverTimeMax(float time)
	{
		float num = time - StartOverTime;
		int num2 = int.MaxValue;
		for (int i = 0; i < overTimeDurationStage.Count; i++)
		{
			if (num < overTimeDurationStage[i])
			{
				num2 = i;
				break;
			}
		}
		if (overTimeList.Count > 0)
		{
			if (num2 >= overTimeList.Count)
			{
				num2 = overTimeList.Count - 1;
			}
			return overTimeList[num2];
		}
		return 0f;
	}

	public float GetCheckOverTimeByVictoryProgress()
	{
		return checkOverTimeByVictoryProgress;
	}

	public bool CheckInOverTime(float time)
	{
		if (checkOverTimeByVictoryProgress < 0)
		{
			return false;
		}
		if (GetTeamVictoryProgress(1) >= (float)checkOverTimeByVictoryProgress || GetTeamVictoryProgress(2) >= (float)checkOverTimeByVictoryProgress)
		{
			if (StartOverTime <= 0f)
			{
				StartOverTime = time;
			}
			if (CurrentState == OccupyStateEnum.Contention || OwnedTeamGroupId != CompeteTeamGroupId)
			{
				NeedOverTime = time + GetCurrentOverTimeMax(time);
				if (GetTeamVictoryProgress(OwnedTeamGroupId) >= (float)(GetVictoryMax() - 1))
				{
					int value = 0;
					gmVictoryValue.TryGetValue(OwnedTeamGroupId, out value);
					if (OwnedTeamGroupId == 1)
					{
						TeamVictoryProgress1 = (float)(GetVictoryMax() - value) - 0.1f;
					}
					else
					{
						TeamVictoryProgress2 = (float)(GetVictoryMax() - value) - 0.1f;
					}
					return true;
				}
			}
			if (GetTeamVictoryProgress(OwnedTeamGroupId) >= (float)(GetVictoryMax() - 1))
			{
				return NeedOverTime > time;
			}
			return false;
		}
		return false;
	}

	public float GetCompeteAutoBackUnlockTime()
	{
		return competeAutoBackUnlockTime;
	}

	public int GetAutoBackChangeSpeed()
	{
		return competeAutoBackSpeed;
	}

	public int GetVictoryChangeSpeed()
	{
		return victorySpeed;
	}

	public int GetVictoryMax()
	{
		return victoryMaxValue;
	}

	public int GetCompeteChangeSpeed(int count)
	{
		if (competeSpeedList.Count < count)
		{
			List<int> list = competeSpeedList;
			return list[list.Count - 1];
		}
		return competeSpeedList[count - 1];
	}

	public int GetCompeteMax()
	{
		return competeMaxValue;
	}

	public float CompeteNeedReduce(int playerCount, float timeDis)
	{
		return (float)((playerCount == 0) ? GetAutoBackChangeSpeed() : GetCompeteChangeSpeed(playerCount)) * timeDis;
	}

	public float CompeteNeedIncrease(int playerCount, float timeDis)
	{
		return (float)GetCompeteChangeSpeed(playerCount) * timeDis;
	}

	public float VictoryNeedChange(World world, float timeDis)
	{
		bool flag = CheckInOverTime(world.CommandFrameTime);
		float num = (float)GetVictoryChangeSpeed() * timeDis;
		float y = (flag ? ((float)(GetVictoryMax() - 1)) : float.MaxValue);
		float teamVictoryProgress = GetTeamVictoryProgress(OwnedTeamGroupId);
		return math.min(teamVictoryProgress + num, y) - teamVictoryProgress;
	}

	public float GetTeamVictoryProgress(int teamId)
	{
		if (teamId == 1)
		{
			if (gmVictoryValue.TryGetValue(teamId, out var value))
			{
				return TeamVictoryProgress1 + (float)value;
			}
			return TeamVictoryProgress1;
		}
		if (gmVictoryValue.TryGetValue(2, out var value2))
		{
			return TeamVictoryProgress2 + (float)value2;
		}
		return TeamVictoryProgress2;
	}

	public void CheckOccupyProgressOverCheck(World world)
	{
		foreach (KeyValuePair<int, List<float>> item in occupyProgressOverCheck)
		{
			for (int num = item.Value.Count - 1; num >= 0; num--)
			{
				float num2 = item.Value[num];
				if (!(GetTeamVictoryProgress(item.Key) / (float)GetVictoryMax() >= num2))
				{
					break;
				}
				world.GetService<IMessageSystem>("MessageService").DoBroadCast(3355u, item.Key, num2);
				item.Value.RemoveAt(num);
			}
		}
	}

	public void SetOccupyProgressOverCheck(int teamId, float progress)
	{
		if (occupyProgressOverCheck.TryGetValue(teamId, out List<float> value))
		{
			if (!value.Contains(progress))
			{
				value.Add(progress);
				value.Sort((float a, float b) => b.CompareTo(a));
			}
		}
		else
		{
			occupyProgressOverCheck.Add(teamId, new List<float> { progress });
		}
	}

	public void ClearOccupyProgressOverCheck(int teamId, float progress)
	{
		if (occupyProgressOverCheck.TryGetValue(teamId, out List<float> value) && value.Contains(progress))
		{
			value.Remove(progress);
		}
	}

	public void SetGMVictoryValue()
	{
		gmVictoryValue.Clear();
	}

	public void SetGMVictoryValue(int teamId, int value)
	{
		if (gmVictoryValue.TryGetValue(teamId, out var _))
		{
			gmVictoryValue[teamId] += value;
		}
		else
		{
			gmVictoryValue[teamId] = value;
		}
	}

	public Dictionary<int, int> GetGMMemberCount()
	{
		return gmMember;
	}

	public void SetGMMemberCount()
	{
		gmMember.Clear();
	}

	public void SetGMMemberCount(int teamId, int value)
	{
		if (gmMember.TryGetValue(teamId, out var _))
		{
			gmMember[teamId] += value;
		}
		else
		{
			gmMember[teamId] = value;
		}
		if (gmMember[teamId] == 0)
		{
			gmMember.Remove(teamId);
		}
	}

	public override void OnReset()
	{
		gmVictoryValue.Clear();
		gmMember.Clear();
		occupyProgressOverCheck.Clear();
		checkOverTimeByVictoryProgress = -1;
		CurrentState = OccupyStateEnum.NoOccupation;
		OwnedTeamGroupId = -1;
		CompeteTeamGroupId = -1;
		TeamCompeteProgress = 0f;
		TeamVictoryProgress1 = 0f;
		TeamVictoryProgress2 = 0f;
		LastCompeteChangeTime = -1f;
		LastVictoryChangeTime = -1f;
		ProgressUnlockTimeStamp = 0f;
		ProgressRollbackTimeStamp = 0f;
		NeedOverTime = 0f;
		StartOverTime = 0f;
		TeamOccupyTime1 = -1f;
		TeamOccupyTime2 = -1f;
	}
}
