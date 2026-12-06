using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Model;

public class DungeonEntranceModel : IDataModel
{
	private List<GameData_DungeonDrama> _listDrama = new List<GameData_DungeonDrama>();

	private GameData_DungeonChapter _chapter;

	public bool FinishRewardGot { get; set; }

	public List<GameData_DungeonDrama> DramaList => _listDrama;

	public GameData_DungeonChapter Chapter => _chapter;

	public GameData_DungeonDrama Current { get; set; }

	public void RefreshChapterData(CompChapter chapterData)
	{
		if (!chapterData.Valid())
		{
			return;
		}
		_listDrama.Clear();
		_chapter = chapterData.Chapter;
		for (int i = 0; i < chapterData.DramaList.Count; i++)
		{
			if (chapterData.DramaList.get_Item(i) != null)
			{
				_listDrama.Add(chapterData.DramaList.get_Item(i));
			}
		}
		_listDrama.Sort((GameData_DungeonDrama x, GameData_DungeonDrama y) => x.ID - y.ID);
		SetDefaultCurrent();
	}

	public void SetCurrent(GameData_DungeonDrama target)
	{
		if (target != null)
		{
			Current = target;
		}
	}

	public void SetDefaultCurrent()
	{
		Current = null;
		Dictionary<int, DungeonHistory> dungeonHistory = Singleton<DungeonDataManager>.Get().DungeonHistory;
		if (IsAllMainPassed())
		{
			for (int i = 0; i < _listDrama.Count; i++)
			{
				GameData_DungeonDrama gameData_DungeonDrama = _listDrama.get_Item(i);
				if (gameData_DungeonDrama.mainJudge == 1 && gameData_DungeonDrama.ID > 0 && !dungeonHistory.ContainsKey(gameData_DungeonDrama.ID))
				{
					Current = gameData_DungeonDrama;
					break;
				}
			}
			for (int num = _listDrama.Count - 1; num >= 0; num--)
			{
				GameData_DungeonDrama gameData_DungeonDrama2 = _listDrama.get_Item(num);
				if (gameData_DungeonDrama2.mainJudge != 1)
				{
					if (Current != null)
					{
						break;
					}
					Current = gameData_DungeonDrama2;
				}
			}
			return;
		}
		for (int num2 = _listDrama.Count - 1; num2 >= 0; num2--)
		{
			GameData_DungeonDrama gameData_DungeonDrama3 = _listDrama.get_Item(num2);
			if (gameData_DungeonDrama3.mainJudge != 1)
			{
				bool flag = false;
				string[] array = gameData_DungeonDrama3.preLevel.Split('|');
				for (int j = 0; j < array.Length; j++)
				{
					int.TryParse(array[j], out var result);
					if (result > 0 && !dungeonHistory.ContainsKey(result))
					{
						flag = true;
						break;
					}
				}
				if (!flag && Current == null)
				{
					Current = gameData_DungeonDrama3;
				}
			}
		}
	}

	public int GetAllMainCount()
	{
		int num = 0;
		if (_listDrama != null && _listDrama.Count > 0)
		{
			for (int num2 = _listDrama.Count - 1; num2 >= 0; num2--)
			{
				if (_listDrama.get_Item(num2).mainJudge != 1)
				{
					num++;
				}
			}
		}
		return num;
	}

	private bool IsAllMainPassed()
	{
		bool result = true;
		if (_listDrama != null && _listDrama.Count > 0)
		{
			Dictionary<int, DungeonHistory> dungeonHistory = Singleton<DungeonDataManager>.Get().DungeonHistory;
			for (int i = 0; i < _listDrama.Count; i++)
			{
				GameData_DungeonDrama gameData_DungeonDrama = _listDrama.get_Item(i);
				if (gameData_DungeonDrama.mainJudge != 1 && gameData_DungeonDrama.ID > 0 && !dungeonHistory.ContainsKey(gameData_DungeonDrama.ID))
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	public void Reset()
	{
		FinishRewardGot = false;
	}

	public void Dispose()
	{
		_chapter = null;
		_listDrama.Clear();
		_listDrama = null;
		Current = null;
	}
}
