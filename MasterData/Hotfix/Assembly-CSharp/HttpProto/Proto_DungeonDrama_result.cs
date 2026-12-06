using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.WorldModule;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_DungeonDrama_result : Proto_Base
{
	private delegate void delegateCreateForm(int in_result, int in_dungeonId, DungeonContext in_dungeonContext);

	public ProtoData_DungeonDramaResult DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/dungeon/drama/end" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_DungeonDrama_result()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int in_result, int in_dungeonId, DungeonContext in_dungeonContext)
	{
		_form = new WWWForm();
		AddValue("result", in_result.ToString());
		AddValue("dungeonId", in_dungeonId.ToString());
		if (Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.TeamSubSystem != null && Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(in_dungeonId, setTeam: false) != null && in_result == 2)
		{
			Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(in_dungeonId, setTeam: false);
			if (team != null)
			{
				CompTeammateData[] array = new CompTeammateData[TeamSystem.TEAM_COUNT_MAX];
				if (team != null)
				{
					for (int i = 0; i < team.Standings.Length; i++)
					{
						if (i < array.Length)
						{
							TeammateState teammateState = team.GetTeammateState(i);
							array[i] = new CompTeammateData(team.Standings[i], i == 0, teammateState);
						}
					}
				}
				AddValue("teamPower", GLMisc.GetAllCharactersPower(array).ToString());
				if (!Singleton<DungeonDataManager>.Get().IsDungeonPassed(in_dungeonId))
				{
					GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(in_dungeonId);
					if (data != null)
					{
						GLMisc.GetDungeonCurrentRecommendLevel(array, data, out var decrease);
						AddValue("teamRight", decrease ? "yes" : "no");
					}
				}
			}
		}
		if (in_dungeonContext == null)
		{
			AddValue("score", "0");
			AddValue("attackCnt", "1");
			AddValue("sufferCnt", "1");
			AddValue("finishTime", "1");
			AddValue("totalScore", "1");
			AddValue("useOugi", "0");
			AddValue("seasonScore", "0");
			AddValue("finishRealTime", "0");
		}
		else
		{
			AddValue("score", (int)in_dungeonContext.GetDungeonRank());
			AddValue("attackCnt", in_dungeonContext.MasterCombo);
			AddValue("sufferCnt", in_dungeonContext.MasterBeHit);
			AddValue("finishTime", in_dungeonContext.DungeonPassTime);
			AddValue("totalScore", in_dungeonContext.GetTotalScore());
			AddValue("useOugi", in_dungeonContext.UseOugi);
			AddValue("seasonScore", "1");
			AddValue("finishRealTime", (Time.realtimeSinceStartup - in_dungeonContext.DungeonEnterRealTime).ToString());
		}
	}
}
