using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

public class RogueModel : IDataModel
{
	private int _area;

	private int _presetDifficult = -1;

	private int _difficult = 1;

	private List<VecInt2> _previewRewards = new List<VecInt2>();

	private GameData_Rogue _gameDataRogue;

	public int Area => _area;

	public int PresetDifficult => _presetDifficult;

	public int Difficult => _difficult;

	public List<VecInt2> Rewards => _previewRewards;

	public GameData_Rogue GameDataRogue => _gameDataRogue;

	public void Dispose()
	{
		_previewRewards.Clear();
		_previewRewards = null;
	}

	public void Reset()
	{
		_previewRewards.Clear();
		string[] array = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_ROGUE_RANK_REWARD).Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(';');
			if (array2.Length >= 2)
			{
				int.TryParse(array2[0], out var result);
				int.TryParse(array2[1], out var result2);
				_previewRewards.Add(new VecInt2(result, result2));
			}
		}
	}

	public void SetRogueArea(int area)
	{
		_area = area;
	}

	public void SetPresetDifficult(int difficulty)
	{
		_presetDifficult = difficulty;
	}

	public void SetDifficult(int difficulty)
	{
		_difficult = difficulty;
	}

	public void SetGameDataRogue(GameData_Rogue _gameData)
	{
		_gameDataRogue = _gameData;
		_difficult = _gameData.Difficulty;
		_presetDifficult = -1;
	}

	public List<GameData_Rogue> GetRogueDungeonData(int area)
	{
		List<GameData_Rogue> list = new List<GameData_Rogue>();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Rogue> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).Area == area && (dataList.get_Item(i).Special == 0 || !Singleton<RogueManager>.Get().CheckRogueDiffClear(dataList.get_Item(i).Area, dataList.get_Item(i).Difficulty)))
			{
				list.Add(dataList.get_Item(i));
			}
		}
		return list;
	}
}
