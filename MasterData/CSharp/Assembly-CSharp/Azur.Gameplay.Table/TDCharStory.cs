using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCharStory
{
	public int rowOffset;

	public int id => TDBaseTable<TDCharStoryTable, TDCharStory, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString title => Singleton<TableMgr>.Instance.GetLangStr("char_story", TDBaseTable<TDCharStoryTable, TDCharStory, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString text => Singleton<TableMgr>.Instance.GetLangStr("char_story", TDBaseTable<TDCharStoryTable, TDCharStory, int>.GetInstance().GetVString(rowOffset, 2));

	public string unlockCondition => TDBaseTable<TDCharStoryTable, TDCharStory, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString unlockConditionVStr => TDBaseTable<TDCharStoryTable, TDCharStory, int>.GetInstance().GetVString(rowOffset, 3);

	public List<LangString> unlockConditionText => Singleton<TableMgr>.Instance.GetListLangStr("char_story", TDBaseTable<TDCharStoryTable, TDCharStory, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDCharStory left, TDCharStory right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCharStory left, TDCharStory right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCharStory? left, TDCharStory? right)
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

	public static bool operator !=(TDCharStory? left, TDCharStory? right)
	{
		return !(left == right);
	}
}
