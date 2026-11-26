using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDStory
{
	public int rowOffset;

	public int id => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 0);

	public string storyName => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString storyNameVStr => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetVString(rowOffset, 1);

	public int storyType => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 2);

	public int isSkip => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 3);

	public int isSpeed => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 4);

	public LangString synopsis => Singleton<TableMgr>.Instance.GetLangStr("story", TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetVString(rowOffset, 5));

	public int coverdTime => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 6);

	public int inBlack => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 7);

	public int endCover => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 8);

	public int outBlack => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 9);

	public int unlockTime => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 10);

	public int isAuto => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 11);

	public int hideNPC => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 12);

	public string shouNPC => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString shouNPCVStr => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetVString(rowOffset, 13);

	public int isRepeat => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 14);

	public int hideStoryUI => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 15);

	public int hideHud => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 16);

	public int prepareType => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 17);

	public int mapId => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 18);

	public int isViewLog => TDBaseTable<TDStoryTable, TDStory, int>.GetInstance().GetInt(rowOffset, 19);

	public static bool operator ==(TDStory left, TDStory right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDStory left, TDStory right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDStory? left, TDStory? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDStory? left, TDStory? right)
	{
		return !(left == right);
	}
}
