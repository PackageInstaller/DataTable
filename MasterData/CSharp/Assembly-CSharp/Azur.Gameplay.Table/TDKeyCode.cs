using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDKeyCode
{
	public int rowOffset;

	public int id => TDBaseTable<TDKeyCodeTable, TDKeyCode, int>.GetInstance().GetInt(rowOffset, 0);

	public string keyCode => TDBaseTable<TDKeyCodeTable, TDKeyCode, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString keyCodeVStr => TDBaseTable<TDKeyCodeTable, TDKeyCode, int>.GetInstance().GetVString(rowOffset, 1);

	public LangString note => Singleton<TableMgr>.Instance.GetLangStr("keyCode", TDBaseTable<TDKeyCodeTable, TDKeyCode, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString keyName => Singleton<TableMgr>.Instance.GetLangStr("keyCode", TDBaseTable<TDKeyCodeTable, TDKeyCode, int>.GetInstance().GetVString(rowOffset, 3));

	public string shortKey => TDBaseTable<TDKeyCodeTable, TDKeyCode, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString shortKeyVStr => TDBaseTable<TDKeyCodeTable, TDKeyCode, int>.GetInstance().GetVString(rowOffset, 4);

	public int canBeUsed => TDBaseTable<TDKeyCodeTable, TDKeyCode, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDKeyCode left, TDKeyCode right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKeyCode left, TDKeyCode right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKeyCode? left, TDKeyCode? right)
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

	public static bool operator !=(TDKeyCode? left, TDKeyCode? right)
	{
		return !(left == right);
	}
}
