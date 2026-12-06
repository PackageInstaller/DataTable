using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;
using UnityEngine;

namespace GameLogic.Model;

public class AbyssAreaModel : IDataModel
{
	private GameData_AbyssStage gameData_AbyssStage;

	private int _rank = 1;

	public GameData_AbyssStage GameData_AbyssStage => gameData_AbyssStage;

	public int Rank => _rank;

	public int SeasonId => Singleton<AbyssManager>.Get().GetSeasonId();

	public void Reset()
	{
		_rank = 1;
	}

	public void Dispose()
	{
	}

	public void SetGamedata_AbyssStage(GameData_AbyssStage abyssStage)
	{
		gameData_AbyssStage = abyssStage;
	}

	public void SetRank(int rank)
	{
		_rank = rank;
		if (_rank < 1)
		{
			_rank = 1;
		}
		ProtoData_Abyss_season abyssSeasonInfo = Singleton<AbyssManager>.Get().GetAbyssSeasonInfo();
		if (_rank > abyssSeasonInfo.rank + 1)
		{
			_rank = abyssSeasonInfo.rank + 1;
		}
		_rank = Mathf.Min(_rank, GlobalConfig.ABYSS_RANK_MAX);
	}
}
