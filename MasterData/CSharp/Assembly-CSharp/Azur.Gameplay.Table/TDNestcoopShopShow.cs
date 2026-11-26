using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDNestcoopShopShow
{
	public int rowOffset;

	public int id => TDBaseTable<TDNestcoopShopShowTable, TDNestcoopShopShow, int>.GetInstance().GetInt(rowOffset, 0);

	public int shopGroupId => TDBaseTable<TDNestcoopShopShowTable, TDNestcoopShopShow, int>.GetInstance().GetInt(rowOffset, 1);

	public string[] uiperform => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDNestcoopShopShowTable, TDNestcoopShopShow, int>.GetInstance().GetVString(rowOffset, 2));

	public int heroid => TDBaseTable<TDNestcoopShopShowTable, TDNestcoopShopShow, int>.GetInstance().GetInt(rowOffset, 3);

	public string shoptimeline => TDBaseTable<TDNestcoopShopShowTable, TDNestcoopShopShow, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString shoptimelineVStr => TDBaseTable<TDNestcoopShopShowTable, TDNestcoopShopShow, int>.GetInstance().GetVString(rowOffset, 4);

	public string[] shopUibackground => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDNestcoopShopShowTable, TDNestcoopShopShow, int>.GetInstance().GetVString(rowOffset, 5));

	public List<float> shopTimelinePos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDNestcoopShopShowTable, TDNestcoopShopShow, int>.GetInstance().GetVString(rowOffset, 6));

	public List<float> shopTimelineRot => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDNestcoopShopShowTable, TDNestcoopShopShow, int>.GetInstance().GetVString(rowOffset, 7));

	public List<float> shopCharacterPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDNestcoopShopShowTable, TDNestcoopShopShow, int>.GetInstance().GetVString(rowOffset, 8));

	public List<float> shopCharacterRot => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDNestcoopShopShowTable, TDNestcoopShopShow, int>.GetInstance().GetVString(rowOffset, 9));

	public string shopvoice => TDBaseTable<TDNestcoopShopShowTable, TDNestcoopShopShow, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString shopvoiceVStr => TDBaseTable<TDNestcoopShopShowTable, TDNestcoopShopShow, int>.GetInstance().GetVString(rowOffset, 10);

	public static bool operator ==(TDNestcoopShopShow left, TDNestcoopShopShow right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDNestcoopShopShow left, TDNestcoopShopShow right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDNestcoopShopShow? left, TDNestcoopShopShow? right)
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

	public static bool operator !=(TDNestcoopShopShow? left, TDNestcoopShopShow? right)
	{
		return !(left == right);
	}
}
