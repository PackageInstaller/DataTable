using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDEscLefttopButtons
{
	public int rowOffset;

	public int id => TDBaseTable<TDEscLefttopButtonsTable, TDEscLefttopButtons, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDEscLefttopButtonsTable, TDEscLefttopButtons, int>.GetInstance().GetVString(rowOffset, 1));

	public int bottomOrder => TDBaseTable<TDEscLefttopButtonsTable, TDEscLefttopButtons, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString comment => Singleton<TableMgr>.Instance.GetLangStr("esc_lefttop_buttons", TDBaseTable<TDEscLefttopButtonsTable, TDEscLefttopButtons, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDEscLefttopButtons left, TDEscLefttopButtons right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEscLefttopButtons left, TDEscLefttopButtons right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEscLefttopButtons? left, TDEscLefttopButtons? right)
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

	public static bool operator !=(TDEscLefttopButtons? left, TDEscLefttopButtons? right)
	{
		return !(left == right);
	}
}
