using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class ProtoData_Dispatch_fullData
{
	public string id;

	public int dispatchId;

	public int seat;

	public int[] conds;

	public int rewardIndex;

	public long startAt;

	public int[] team;

	public GameData_Dispatch dispatchData;

	public GameData_DispatchCharacter dispatchShardData;

	public int reduceTime;

	public List<(int type, int cItemId, int count)> listExtReward = new List<(int, int, int)>();

	public void Init(ProtoData_Dispatch_team teamProto, GameData_Dispatch data)
	{
		if (teamProto != null && teamProto.id == id)
		{
			startAt = teamProto.startAt;
			if (teamProto.team != null)
			{
				team = new int[teamProto.team.Length];
				for (int i = 0; i < teamProto.team.Length; i++)
				{
					team[i] = teamProto.team[i];
				}
			}
		}
		if (data != null)
		{
			dispatchData = data;
			string[] array = data.extRewardShow.Split("<>");
			if (array != null && rewardIndex < array.Length)
			{
				string[] array2 = array[rewardIndex].Split('|');
				for (int j = 0; j < array2.Length; j++)
				{
					if (!string.IsNullOrEmpty(array2[j]))
					{
						string[] array3 = array2[j].Split(';');
						if (array3.Length >= 3)
						{
							int.TryParse(array3[0], out var result);
							int.TryParse(array3[1], out var result2);
							int.TryParse(array3[2], out var result3);
							listExtReward.Add((result, result2, result3));
						}
						else if (array3.Length >= 2)
						{
							int.TryParse(array3[0], out var result4);
							int.TryParse(array3[1], out var result5);
							listExtReward.Add((result4, 0, result5));
						}
					}
				}
			}
		}
		SetReduceTime();
	}

	public void Init(ProtoData_Dispatch_team teamProto, GameData_DispatchCharacter data)
	{
		if (teamProto != null && teamProto.id == id)
		{
			startAt = teamProto.startAt;
			if (teamProto.team != null)
			{
				team = new int[teamProto.team.Length];
				for (int i = 0; i < teamProto.team.Length; i++)
				{
					team[i] = teamProto.team[i];
				}
			}
		}
		if (data != null)
		{
			dispatchShardData = data;
		}
	}

	public void Refresh(ProtoData_Dispatch_team teamProto)
	{
		if (teamProto != null && teamProto.id == id)
		{
			startAt = teamProto.startAt;
			if (teamProto.team != null)
			{
				team = new int[teamProto.team.Length];
				for (int i = 0; i < teamProto.team.Length; i++)
				{
					team[i] = teamProto.team[i];
				}
			}
		}
		SetReduceTime();
	}

	public void Refresh(long startAt, int[] team)
	{
		this.startAt = startAt;
		if (team != null)
		{
			this.team = new int[team.Length];
			for (int i = 0; i < team.Length; i++)
			{
				this.team[i] = team[i];
			}
		}
		else
		{
			this.team = null;
		}
		SetReduceTime();
	}

	public void Reset()
	{
		startAt = 0L;
		team = null;
		reduceTime = 0;
		listExtReward.Clear();
	}

	private void SetReduceTime()
	{
		reduceTime = 0;
		if (dispatchData == null || team == null)
		{
			return;
		}
		List<Buddy> list = new List<Buddy>();
		BuddySystem buddySubSystem = Singleton<PlayerManager>.Get().Master.BuddySubSystem;
		for (int i = 0; i < team.Length; i++)
		{
			Buddy buddy = buddySubSystem.GetBuddy(team[i]);
			if (buddy != null)
			{
				list.Add(buddy);
			}
		}
		if (conds == null)
		{
			return;
		}
		for (int j = 0; j < listExtReward.Count; j++)
		{
			if (listExtReward.get_Item(j).Item1 == 2 && j < conds.Length)
			{
				GameData_DispatchCondition data = Singleton<DataHub>.Get().GetData<GameData_DispatchCondition>(conds[j]);
				if (data != null && Singleton<DispatchManager>.Get().CheckDispatchCond((DispatchCondType)data.type, data.key, data.value, list))
				{
					reduceTime += listExtReward.get_Item(j).Item3;
				}
			}
		}
	}
}
