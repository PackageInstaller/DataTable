using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;

namespace GameLogic.Model;

public class ChapterModel : IDataModel
{
	private List<CompChapter> _listChapter = new List<CompChapter>();

	private int _currentIndex;

	public int Diff { get; set; }

	public List<CompChapter> Chapters => _listChapter;

	public CompChapter Current
	{
		get
		{
			if (_listChapter != null && _listChapter.Count > 0)
			{
				if (_currentIndex >= _listChapter.Count)
				{
					_currentIndex = 0;
				}
				return _listChapter.get_Item(_currentIndex);
			}
			return CompChapter.Default;
		}
	}

	public CompChapter Latest
	{
		get
		{
			List<GameData_DungeonChapter> mainChapterList = DataMisc.GetMainChapterList();
			if (mainChapterList == null)
			{
				return CompChapter.Default;
			}
			List<GameData_DungeonChapter> list = new List<GameData_DungeonChapter>();
			for (int i = 0; i < mainChapterList.Count; i++)
			{
				if (mainChapterList.get_Item(i).diff == 0)
				{
					list.Add(mainChapterList.get_Item(i));
				}
			}
			list.Sort((GameData_DungeonChapter x, GameData_DungeonChapter y) => x.chapterId - y.chapterId);
			GameData_DungeonChapter data = null;
			if (list != null && list.Count > 0)
			{
				for (int num = list.Count - 1; num >= 0; num--)
				{
					if (!GLMisc.CheckChapterLock(list.get_Item(num)))
					{
						data = list.get_Item(num);
						break;
					}
				}
			}
			return new CompChapter(data);
		}
	}

	public int CurrentIndex => _currentIndex;

	public void RefreshChapterList()
	{
		_listChapter.Clear();
		List<GameData_DungeonChapter> mainChapterList = DataMisc.GetMainChapterList();
		if (mainChapterList == null)
		{
			return;
		}
		for (int i = 0; i < mainChapterList.Count; i++)
		{
			if (mainChapterList.get_Item(i).diff == Diff)
			{
				CompChapter item = new CompChapter(mainChapterList.get_Item(i));
				if (item.Valid())
				{
					_listChapter.Add(item);
				}
			}
		}
		_listChapter.Sort((CompChapter x, CompChapter y) => x.Chapter.sort - y.Chapter.sort);
	}

	public void SetDefaultCurrent()
	{
		for (int num = _listChapter.Count - 1; num >= 0; num--)
		{
			if (!GLMisc.CheckChapterLock(_listChapter.get_Item(num).Chapter))
			{
				_currentIndex = num;
				break;
			}
		}
	}

	public void RefreshCurrent(GameData_DungeonChapter chapterData)
	{
		if (chapterData == null || _listChapter == null)
		{
			return;
		}
		for (int i = 0; i < _listChapter.Count; i++)
		{
			if (_listChapter.get_Item(i).Valid() && _listChapter.get_Item(i).Chapter.ID == chapterData.ID)
			{
				_currentIndex = i;
				break;
			}
		}
	}

	public void GotoCurrent(int chapterId, int diff)
	{
		Diff = diff;
		RefreshChapterList();
		_currentIndex = 0;
		int num = 0;
		for (int i = 0; i < _listChapter.Count; i++)
		{
			if (_listChapter.get_Item(i).Chapter.chapterId == chapterId)
			{
				_currentIndex = i;
				break;
			}
			if (num < i && !GLMisc.CheckChapterLock(_listChapter.get_Item(i).Chapter))
			{
				num = i;
			}
		}
		if (num != 0 && _currentIndex == 0)
		{
			_currentIndex = num;
		}
	}

	public void Dispose()
	{
		_listChapter = null;
	}

	public void Reset()
	{
		Diff = 0;
		RefreshChapterList();
		SetDefaultCurrent();
	}
}
