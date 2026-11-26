using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPamiLetterCategory
{
	public int rowOffset;

	public int id => TDBaseTable<TDPamiLetterCategoryTable, TDPamiLetterCategory, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("pami_letter_category", TDBaseTable<TDPamiLetterCategoryTable, TDPamiLetterCategory, int>.GetInstance().GetVString(rowOffset, 1));

	public int systemId => TDBaseTable<TDPamiLetterCategoryTable, TDPamiLetterCategory, int>.GetInstance().GetInt(rowOffset, 2);

	public int show => TDBaseTable<TDPamiLetterCategoryTable, TDPamiLetterCategory, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDPamiLetterCategory left, TDPamiLetterCategory right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPamiLetterCategory left, TDPamiLetterCategory right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPamiLetterCategory? left, TDPamiLetterCategory? right)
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

	public static bool operator !=(TDPamiLetterCategory? left, TDPamiLetterCategory? right)
	{
		return !(left == right);
	}
}
