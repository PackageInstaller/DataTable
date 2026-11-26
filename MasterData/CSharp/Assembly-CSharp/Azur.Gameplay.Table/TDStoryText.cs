using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDStoryText
{
	public int rowOffset;

	public int id => TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString speaker_Name => Singleton<TableMgr>.Instance.GetLangStr("story_text", TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString dialog_Detail => Singleton<TableMgr>.Instance.GetLangStr("story_text", TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().GetVString(rowOffset, 3));

	public string voiceEventId => TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString voiceEventIdVStr => TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().GetVString(rowOffset, 4);

	public LangString option0 => Singleton<TableMgr>.Instance.GetLangStr("story_text", TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString option1 => Singleton<TableMgr>.Instance.GetLangStr("story_text", TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString option2 => Singleton<TableMgr>.Instance.GetLangStr("story_text", TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString option3 => Singleton<TableMgr>.Instance.GetLangStr("story_text", TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString option4 => Singleton<TableMgr>.Instance.GetLangStr("story_text", TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString option5 => Singleton<TableMgr>.Instance.GetLangStr("story_text", TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().GetVString(rowOffset, 10));

	public LangString option6 => Singleton<TableMgr>.Instance.GetLangStr("story_text", TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().GetVString(rowOffset, 11));

	public LangString option7 => Singleton<TableMgr>.Instance.GetLangStr("story_text", TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().GetVString(rowOffset, 12));

	public List<StoryBranchOption> GetBranchOption(List<int> nextIDList)
	{
		List<StoryBranchOption> list = new List<StoryBranchOption>();
		if (!string.IsNullOrEmpty(option0.value))
		{
			list.Add(new StoryBranchOption(option0.value, nextIDList.get_Item(0), 0));
		}
		if (!string.IsNullOrEmpty(option1.value))
		{
			list.Add(new StoryBranchOption(option1.value, nextIDList.get_Item(1), 1));
		}
		if (!string.IsNullOrEmpty(option2.value))
		{
			list.Add(new StoryBranchOption(option2.value, nextIDList.get_Item(2), 2));
		}
		if (!string.IsNullOrEmpty(option3.value))
		{
			list.Add(new StoryBranchOption(option3.value, nextIDList.get_Item(3), 3));
		}
		if (!string.IsNullOrEmpty(option4.value))
		{
			list.Add(new StoryBranchOption(option4.value, nextIDList.get_Item(4), 4));
		}
		if (!string.IsNullOrEmpty(option5.value))
		{
			list.Add(new StoryBranchOption(option5.value, nextIDList.get_Item(5), 5));
		}
		if (!string.IsNullOrEmpty(option6.value))
		{
			list.Add(new StoryBranchOption(option6.value, nextIDList.get_Item(6), 6));
		}
		if (!string.IsNullOrEmpty(option7.value))
		{
			list.Add(new StoryBranchOption(option7.value, nextIDList.get_Item(7), 7));
		}
		return list;
	}

	public static bool operator ==(TDStoryText left, TDStoryText right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDStoryText left, TDStoryText right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDStoryText? left, TDStoryText? right)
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

	public static bool operator !=(TDStoryText? left, TDStoryText? right)
	{
		return !(left == right);
	}
}
