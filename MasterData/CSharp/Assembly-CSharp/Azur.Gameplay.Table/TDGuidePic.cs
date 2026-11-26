using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGuidePic
{
	public int rowOffset;

	public int id => TDBaseTable<TDGuidePicTable, TDGuidePic, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDGuidePicTable, TDGuidePic, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString title => Singleton<TableMgr>.Instance.GetLangStr("guide_pic", TDBaseTable<TDGuidePicTable, TDGuidePic, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGuidePicTable, TDGuidePic, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] phoneIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGuidePicTable, TDGuidePic, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] gameConsoleIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGuidePicTable, TDGuidePic, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] video => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGuidePicTable, TDGuidePic, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("guide_pic", TDBaseTable<TDGuidePicTable, TDGuidePic, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString phoneDesc => Singleton<TableMgr>.Instance.GetLangStr("guide_pic", TDBaseTable<TDGuidePicTable, TDGuidePic, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString gameDesc => Singleton<TableMgr>.Instance.GetLangStr("guide_pic", TDBaseTable<TDGuidePicTable, TDGuidePic, int>.GetInstance().GetVString(rowOffset, 9));

	public static bool operator ==(TDGuidePic left, TDGuidePic right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGuidePic left, TDGuidePic right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGuidePic? left, TDGuidePic? right)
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

	public static bool operator !=(TDGuidePic? left, TDGuidePic? right)
	{
		return !(left == right);
	}
}
