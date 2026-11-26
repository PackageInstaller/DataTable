using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeBlock
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("home_block", TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetVString(rowOffset, 1));

	public int groupType => TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetInt(rowOffset, 2);

	public int level => TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetInt(rowOffset, 3);

	public int sequence => TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetInt(rowOffset, 4);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("home_block", TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetVString(rowOffset, 6));

	public int worldmapId => TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetInt(rowOffset, 7);

	public int blockType => TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetInt(rowOffset, 8);

	public string unlockCondi => TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString unlockCondiVStr => TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetVString(rowOffset, 9);

	public int fieldType => TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetInt(rowOffset, 10);

	public List<int> blockStartPos => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetVString(rowOffset, 11));

	public List<int> blockEndPos => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetVString(rowOffset, 12));

	public List<int> buildingBlockSize => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetVString(rowOffset, 13));

	public string[] grassAsset => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetVString(rowOffset, 14));

	public List<float> boxPosition => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetVString(rowOffset, 15));

	public List<float> petPlantPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetVString(rowOffset, 16));

	public List<float> petWaterPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetVString(rowOffset, 17));

	public List<float> petHarvestPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetVString(rowOffset, 18));

	public List<float> blockLens => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetInstance().GetVString(rowOffset, 19));

	public static bool operator ==(TDHomeBlock left, TDHomeBlock right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeBlock left, TDHomeBlock right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeBlock? left, TDHomeBlock? right)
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

	public static bool operator !=(TDHomeBlock? left, TDHomeBlock? right)
	{
		return !(left == right);
	}
}
