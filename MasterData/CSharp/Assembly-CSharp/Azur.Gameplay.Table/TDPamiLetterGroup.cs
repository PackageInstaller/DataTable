using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPamiLetterGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDPamiLetterGroupTable, TDPamiLetterGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public int categoryId => TDBaseTable<TDPamiLetterGroupTable, TDPamiLetterGroup, int>.GetInstance().GetInt(rowOffset, 1);

	public int heroId => TDBaseTable<TDPamiLetterGroupTable, TDPamiLetterGroup, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("pami_letter_group", TDBaseTable<TDPamiLetterGroupTable, TDPamiLetterGroup, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPamiLetterGroupTable, TDPamiLetterGroup, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDPamiLetterGroup left, TDPamiLetterGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPamiLetterGroup left, TDPamiLetterGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPamiLetterGroup? left, TDPamiLetterGroup? right)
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

	public static bool operator !=(TDPamiLetterGroup? left, TDPamiLetterGroup? right)
	{
		return !(left == right);
	}
}
