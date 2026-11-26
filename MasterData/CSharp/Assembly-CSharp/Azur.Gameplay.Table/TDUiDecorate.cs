using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDUiDecorate
{
	public int rowOffset;

	public int id => TDBaseTable<TDUiDecorateTable, TDUiDecorate, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString chinese => Singleton<TableMgr>.Instance.GetLangStr("ui_decorate", TDBaseTable<TDUiDecorateTable, TDUiDecorate, int>.GetInstance().GetVString(rowOffset, 1));

	public string decoEnglish => TDBaseTable<TDUiDecorateTable, TDUiDecorate, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString decoEnglishVStr => TDBaseTable<TDUiDecorateTable, TDUiDecorate, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDUiDecorate left, TDUiDecorate right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDUiDecorate left, TDUiDecorate right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDUiDecorate? left, TDUiDecorate? right)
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

	public static bool operator !=(TDUiDecorate? left, TDUiDecorate? right)
	{
		return !(left == right);
	}
}
