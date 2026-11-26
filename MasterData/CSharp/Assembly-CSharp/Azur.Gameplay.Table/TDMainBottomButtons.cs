using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMainBottomButtons
{
	public int rowOffset;

	public int id => TDBaseTable<TDMainBottomButtonsTable, TDMainBottomButtons, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMainBottomButtonsTable, TDMainBottomButtons, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString text => Singleton<TableMgr>.Instance.GetLangStr("main_bottom_buttons", TDBaseTable<TDMainBottomButtonsTable, TDMainBottomButtons, int>.GetInstance().GetVString(rowOffset, 2));

	public string decorateText => TDBaseTable<TDMainBottomButtonsTable, TDMainBottomButtons, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString decorateTextVStr => TDBaseTable<TDMainBottomButtonsTable, TDMainBottomButtons, int>.GetInstance().GetVString(rowOffset, 3);

	public LangString exitText => Singleton<TableMgr>.Instance.GetLangStr("main_bottom_buttons", TDBaseTable<TDMainBottomButtonsTable, TDMainBottomButtons, int>.GetInstance().GetVString(rowOffset, 4));

	public string exitDecorateText => TDBaseTable<TDMainBottomButtonsTable, TDMainBottomButtons, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString exitDecorateTextVStr => TDBaseTable<TDMainBottomButtonsTable, TDMainBottomButtons, int>.GetInstance().GetVString(rowOffset, 5);

	public int bottomOrder => TDBaseTable<TDMainBottomButtonsTable, TDMainBottomButtons, int>.GetInstance().GetInt(rowOffset, 6);

	public int extendOrder => TDBaseTable<TDMainBottomButtonsTable, TDMainBottomButtons, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDMainBottomButtons left, TDMainBottomButtons right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMainBottomButtons left, TDMainBottomButtons right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMainBottomButtons? left, TDMainBottomButtons? right)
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

	public static bool operator !=(TDMainBottomButtons? left, TDMainBottomButtons? right)
	{
		return !(left == right);
	}
}
