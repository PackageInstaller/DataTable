using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.Model;

public class ActivityCharacterSupModel : IDataModel
{
	private CompActivityChapter _compActChapter = CompActivityChapter.Default;

	private int _activityId;

	private List<GameData_DungeonChapterActivity> _listChapter;

	private List<GameData_DungeonDramaActivity> _listDrama = new List<GameData_DungeonDramaActivity>();

	private GameData_DungeonChapterActivity _chapter;

	public int ActivityId
	{
		get
		{
			return _activityId;
		}
		set
		{
			_activityId = value;
			int actId = 0;
			_listDrama.Clear();
			List<int> allAcitvityChapterActId = DataMisc.GetAllAcitvityChapterActId();
			if (allAcitvityChapterActId != null)
			{
				for (int i = 0; i < allAcitvityChapterActId.Count; i++)
				{
					if (Singleton<ActivityCharacterManager>.Get().IsInActivity(value, allAcitvityChapterActId.get_Item(i)))
					{
						actId = allAcitvityChapterActId.get_Item(i);
						break;
					}
				}
			}
			_listChapter = DataMisc.GetAcitvityChapter(actId);
			if (_listChapter == null || _listChapter.Count <= 0)
			{
				return;
			}
			_chapter = _listChapter.get_Item(0);
			RefreshDramaList();
			for (int j = 0; j < _listChapter.Count; j++)
			{
				if (_listChapter.get_Item(j).diff == 0)
				{
					_compActChapter = new CompActivityChapter(_listChapter.get_Item(j));
					break;
				}
			}
			SetDefaultCurrent();
		}
	}

	public CompActivityChapter CompActChapter => _compActChapter;

	public List<GameData_DungeonChapterActivity> ChapterList => _listChapter;

	public bool FinishRewardGot { get; set; }

	public List<GameData_DungeonDramaActivity> DramaList => _listDrama;

	public GameData_DungeonChapterActivity Chapter => _chapter;

	public GameData_DungeonDramaActivity Current { get; set; }

	public void SetCurrent(GameData_DungeonDramaActivity target)
	{
		if (target != null)
		{
			Current = target;
		}
	}

	public GameData_DungeonChapterActivity GetChapter(int chapterId, int diff)
	{
		GameData_DungeonChapterActivity result = null;
		if (_listChapter != null)
		{
			for (int i = 0; i < _listChapter.Count; i++)
			{
				if (_listChapter.get_Item(i).chapterId == chapterId && _listChapter.get_Item(i).diff == diff)
				{
					result = _listChapter.get_Item(i);
					break;
				}
			}
		}
		return result;
	}

	public void SwitchDiff(int diff)
	{
		if (_listChapter == null)
		{
			return;
		}
		_chapter = null;
		for (int i = 0; i < _listChapter.Count; i++)
		{
			if (_listChapter.get_Item(i).diff == diff && (_chapter == null || _chapter.chapterId > _listChapter.get_Item(i).chapterId))
			{
				_chapter = _listChapter.get_Item(i);
			}
		}
		RefreshDramaList();
		SetDefaultCurrent();
	}

	public void SwitchPreOrNext(int target)
	{
		if (_chapter == null || _listChapter == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < _listChapter.Count; i++)
		{
			if (_listChapter.get_Item(i).chapterId == target && _listChapter.get_Item(i).diff == _chapter.diff)
			{
				_chapter = _listChapter.get_Item(i);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			if (_listChapter.Count > 0)
			{
				_chapter = _listChapter.get_Item(0);
			}
			else
			{
				_chapter = null;
			}
		}
		RefreshDramaList();
		SetDefaultCurrent();
	}

	public GameData_DungeonDramaActivity GetFirstDungeonByDiff(int diff)
	{
		GameData_DungeonDramaActivity result = null;
		GameData_DungeonChapterActivity gameData_DungeonChapterActivity = null;
		for (int i = 0; i < _listChapter.Count; i++)
		{
			if (_listChapter.get_Item(i).diff == diff && (gameData_DungeonChapterActivity == null || gameData_DungeonChapterActivity.chapterId > _listChapter.get_Item(i).chapterId))
			{
				gameData_DungeonChapterActivity = _listChapter.get_Item(i);
				break;
			}
		}
		if (gameData_DungeonChapterActivity != null)
		{
			List<GameData_DungeonDramaActivity> acitvityDungeonByChapter = DataMisc.GetAcitvityDungeonByChapter(gameData_DungeonChapterActivity.ID);
			if (acitvityDungeonByChapter != null && acitvityDungeonByChapter.Count > 0)
			{
				acitvityDungeonByChapter.Sort((GameData_DungeonDramaActivity x, GameData_DungeonDramaActivity y) => x.ID - y.ID);
				result = acitvityDungeonByChapter.get_Item(0);
			}
		}
		return result;
	}

	public void SetDefaultCurrent()
	{
		Current = null;
		Dictionary<int, DungeonHistory> dungeonHistory = Singleton<DungeonDataManager>.Get().DungeonHistory;
		if (IsAllMainPassed())
		{
			for (int i = 0; i < _listDrama.Count; i++)
			{
				GameData_DungeonDramaActivity gameData_DungeonDramaActivity = _listDrama.get_Item(i);
				if (gameData_DungeonDramaActivity.mainJudge == 1 && gameData_DungeonDramaActivity.ID > 0 && !dungeonHistory.ContainsKey(gameData_DungeonDramaActivity.ID))
				{
					Current = gameData_DungeonDramaActivity;
					break;
				}
			}
			for (int num = _listDrama.Count - 1; num >= 0; num--)
			{
				GameData_DungeonDramaActivity gameData_DungeonDramaActivity2 = _listDrama.get_Item(num);
				if (gameData_DungeonDramaActivity2.mainJudge != 1)
				{
					if (Current != null)
					{
						break;
					}
					Current = gameData_DungeonDramaActivity2;
				}
			}
			return;
		}
		for (int num2 = _listDrama.Count - 1; num2 >= 0; num2--)
		{
			GameData_DungeonDramaActivity gameData_DungeonDramaActivity3 = _listDrama.get_Item(num2);
			if (gameData_DungeonDramaActivity3.mainJudge != 1)
			{
				bool flag = false;
				string[] array = gameData_DungeonDramaActivity3.preLevel.Split('|');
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
					Current = gameData_DungeonDramaActivity3;
				}
			}
		}
		if (Current == null && _listDrama.Count > 0)
		{
			Current = _listDrama.get_Item(0);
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

	public CommonActivityData GetBossFightActivity()
	{
		return Singleton<ActivityCharacterManager>.Get().GetBossFightActivity(ActivityId);
	}

	public CommonActivityData GetExploreActivity()
	{
		return Singleton<ActivityCharacterManager>.Get().GetExploreActivity(ActivityId);
	}

	public CommonActivityData GetTaskActivity()
	{
		return Singleton<ActivityCharacterManager>.Get().GetTaskActivity(ActivityId);
	}

	public CommonActivityData GetShopActivity()
	{
		return Singleton<ActivityCharacterManager>.Get().GetActivityShopType(ActivityId).Item2;
	}

	public CommonActivityData GetDungeonActivity()
	{
		if (Current != null)
		{
			return Singleton<ActivityCharacterManager>.Get().GetCommonActivityData(Current.activityId);
		}
		return null;
	}

	private bool IsAllMainPassed()
	{
		bool result = true;
		if (_listDrama != null && _listDrama.Count > 0)
		{
			Dictionary<int, DungeonHistory> dungeonHistory = Singleton<DungeonDataManager>.Get().DungeonHistory;
			for (int i = 0; i < _listDrama.Count; i++)
			{
				GameData_DungeonDramaActivity gameData_DungeonDramaActivity = _listDrama.get_Item(i);
				if (gameData_DungeonDramaActivity.mainJudge != 1 && gameData_DungeonDramaActivity.ID > 0 && !dungeonHistory.ContainsKey(gameData_DungeonDramaActivity.ID))
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	private void RefreshDramaList()
	{
		_listDrama.Clear();
		if (_chapter == null)
		{
			return;
		}
		List<GameData_DungeonDramaActivity> acitvityDungeonByChapter = DataMisc.GetAcitvityDungeonByChapter(_chapter.ID);
		if (acitvityDungeonByChapter == null)
		{
			return;
		}
		for (int i = 0; i < acitvityDungeonByChapter.Count; i++)
		{
			if (acitvityDungeonByChapter.get_Item(i) != null)
			{
				_listDrama.Add(acitvityDungeonByChapter.get_Item(i));
			}
		}
		_listDrama.Sort((GameData_DungeonDramaActivity x, GameData_DungeonDramaActivity y) => x.ID - y.ID);
	}

	public void Reset()
	{
		FinishRewardGot = false;
		_activityId = 0;
		_listChapter = null;
		_compActChapter.Dispose();
	}

	public void Dispose()
	{
		_activityId = 0;
		_listChapter = null;
		_chapter = null;
		_listDrama.Clear();
		_listDrama = null;
		Current = null;
		FinishRewardGot = false;
		_compActChapter.Dispose();
	}
}
