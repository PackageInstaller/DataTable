using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;

namespace GameLogic.GameModules.MessageModule;

public struct CompChapter : IDynamicData
{
	private GameData_DungeonChapter _chapter;

	private List<GameData_DungeonDrama> _listDrama;

	public static CompChapter Default => new CompChapter(null);

	public GameData_DungeonChapter Chapter => _chapter;

	public List<GameData_DungeonDrama> DramaList => _listDrama;

	public CompChapter(int chapterId)
	{
		_chapter = Singleton<DataHub>.Get().GetData<GameData_DungeonChapter>(chapterId);
		_listDrama = DataMisc.GetDramaByChapter(chapterId);
	}

	public CompChapter(GameData_DungeonChapter data)
	{
		_chapter = data;
		if (data != null)
		{
			_listDrama = DataMisc.GetDramaByChapter(_chapter.ID);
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
