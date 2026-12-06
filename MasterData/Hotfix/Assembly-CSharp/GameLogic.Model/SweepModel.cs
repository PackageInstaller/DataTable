using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

namespace GameLogic.Model;

public class SweepModel : IDataModel
{
	private GameData_Dungeon _dungeonData;

	private int _sweepCount;

	private ProtoData_LikeResult[] _likeCache;

	public List<ProtoData_Item> RewardCache { get; private set; } = new List<ProtoData_Item>();

	public List<ProtoData_Item> RewardExtra { get; private set; } = new List<ProtoData_Item>();

	public ProtoData_LikeResult[] LikeCache => _likeCache;

	public GameData_Dungeon DungeonData => _dungeonData;

	public void UpdateDungeon(GameData_Dungeon dungeonData, int sweepCount)
	{
		_dungeonData = dungeonData;
		_sweepCount = sweepCount;
	}

	public int GetSweepExp()
	{
		if (_dungeonData == null || _sweepCount == 0)
		{
			return 0;
		}
		int result = 0;
		GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(_dungeonData.ID);
		if (data != null)
		{
			result = data.playerExp * _sweepCount;
		}
		return result;
	}

	public void CacheLikeBeforeSweep()
	{
		if (_dungeonData == null || _sweepCount == 0)
		{
			return;
		}
		Buddy[] standings = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(_dungeonData.ID).Standings;
		_likeCache = new ProtoData_LikeResult[standings.Length];
		for (int i = 0; i < standings.Length; i++)
		{
			if (standings[i] != null)
			{
				ProtoData_LikeResult protoData_LikeResult = new ProtoData_LikeResult();
				protoData_LikeResult.id = standings[i].ID;
				Archive archive = standings[i].Archive;
				protoData_LikeResult.newLevel = archive.Like;
				protoData_LikeResult.curExp = archive.LikeExp;
				protoData_LikeResult.addExp = 0;
				_likeCache[i] = protoData_LikeResult;
			}
		}
	}

	public void Dispose()
	{
		RewardCache.Clear();
		RewardCache = null;
		RewardExtra.Clear();
		RewardExtra = null;
		_likeCache = null;
	}

	public void Reset()
	{
		RewardCache.Clear();
		RewardExtra.Clear();
		_likeCache = null;
	}
}
