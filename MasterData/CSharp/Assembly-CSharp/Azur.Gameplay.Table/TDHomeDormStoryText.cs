using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeDormStoryText
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeDormStoryTextTable, TDHomeDormStoryText, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString speaker_Name => Singleton<TableMgr>.Instance.GetLangStr("home_dorm_story_text", TDBaseTable<TDHomeDormStoryTextTable, TDHomeDormStoryText, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString dialog_Detail => Singleton<TableMgr>.Instance.GetLangStr("home_dorm_story_text", TDBaseTable<TDHomeDormStoryTextTable, TDHomeDormStoryText, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDHomeDormStoryText left, TDHomeDormStoryText right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeDormStoryText left, TDHomeDormStoryText right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeDormStoryText? left, TDHomeDormStoryText? right)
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

	public static bool operator !=(TDHomeDormStoryText? left, TDHomeDormStoryText? right)
	{
		return !(left == right);
	}
}
