using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDBattlePassResource
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetInstance().GetInt(rowOffset, 1);

	public string[] backgroundPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] backgroundSPPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] notselectPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] selectPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] optionPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetInstance().GetVString(rowOffset, 6));

	public int soulessenceId => TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetInstance().GetInt(rowOffset, 7);

	public int isdark => TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetInstance().GetInt(rowOffset, 8);

	public static bool operator ==(TDBattlePassResource left, TDBattlePassResource right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattlePassResource left, TDBattlePassResource right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattlePassResource? left, TDBattlePassResource? right)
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

	public static bool operator !=(TDBattlePassResource? left, TDBattlePassResource? right)
	{
		return !(left == right);
	}
}
