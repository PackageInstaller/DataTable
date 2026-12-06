using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;

namespace GameLogic.GameModules.MessageModule;

public struct CompActivityChapter : IDynamicData
{
	private GameData_DungeonChapterActivity _chapter;

	private List<GameData_DungeonDramaActivity> _listDrama;

	public static CompActivityChapter Default => new CompActivityChapter(null);

	public GameData_DungeonChapterActivity Chapter => _chapter;

	public List<GameData_DungeonDramaActivity> DramaList => _listDrama;

	public CompActivityChapter(int chapterId)
	{
		_chapter = Singleton<DataHub>.Get().GetData<GameData_DungeonChapterActivity>(chapterId);
		_listDrama = DataMisc.GetAcitvityDungeonByChapter(chapterId);
	}

	public CompActivityChapter(GameData_DungeonChapterActivity data)
	{
		_chapter = data;
		if (data != null)
		{
			_listDrama = DataMisc.GetAcitvityDungeonByChapter(_chapter.ID);
		}
		else
		{
			_listDrama = null;
		}
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.Chapter;
	}

	public bool Valid()
	{
		if (_chapter != null)
		{
			return _listDrama != null;
		}
		return false;
	}

	public void Dispose()
	{
		_chapter = null;
		_listDrama = null;
	}
}
