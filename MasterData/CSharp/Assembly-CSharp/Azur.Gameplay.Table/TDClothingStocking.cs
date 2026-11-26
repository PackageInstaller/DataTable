using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDClothingStocking
{
	private const string StockingFolder = "Assets/Arts/Character/Common/Texture/Silk/";

	public int rowOffset;

	public int id => TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetVString(rowOffset, 1));

	public string color => TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString colorVStr => TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetVString(rowOffset, 2);

	public string baseMapCfg => TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString baseMapCfgVStr => TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetVString(rowOffset, 3);

	public string denierCfg => TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString denierCfgVStr => TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetVString(rowOffset, 4);

	public List<float> range => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetVString(rowOffset, 5));

	public float initialValue => TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetFloat(rowOffset, 6);

	public string mainColor => TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString mainColorVStr => TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetVString(rowOffset, 7);

	public float fresnelMax => TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetFloat(rowOffset, 8);

	public float fresnelMin => TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetFloat(rowOffset, 9);

	public string matParam => TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString matParamVStr => TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetInstance().GetVString(rowOffset, 10);

	public string GetTexturePath(string textureCfg)
	{
		return "Assets/Arts/Character/Common/Texture/Silk/" + textureCfg + ".tga";
	}

	public static bool operator ==(TDClothingStocking left, TDClothingStocking right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDClothingStocking left, TDClothingStocking right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDClothingStocking? left, TDClothingStocking? right)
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

	public static bool operator !=(TDClothingStocking? left, TDClothingStocking? right)
	{
		return !(left == right);
	}
}
