using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldAreaUnitDefine
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().GetInt(rowOffset, 0);

	public int sceneId => TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().GetInt(rowOffset, 1);

	public int isTemplate => TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().GetInt(rowOffset, 2);

	public int useTemplateId => TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().GetInt(rowOffset, 3);

	public List<string> gamePlayTagCondt => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().GetVString(rowOffset, 4));

	public int autoCreate => TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().GetInt(rowOffset, 5);

	public int triggerActionId => TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().GetInt(rowOffset, 6);

	public int type => TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().GetInt(rowOffset, 7);

	public float height => TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().GetFloat(rowOffset, 8);

	public List<float> areaPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().GetVString(rowOffset, 9));

	public string vertices => TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString verticesVStr => TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().GetVString(rowOffset, 10);

	public int checkPriority => TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().GetInt(rowOffset, 11);

	public int callbackPriority => TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().GetInt(rowOffset, 12);

	public static bool operator ==(TDWorldAreaUnitDefine left, TDWorldAreaUnitDefine right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldAreaUnitDefine left, TDWorldAreaUnitDefine right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldAreaUnitDefine? left, TDWorldAreaUnitDefine? right)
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

	public static bool operator !=(TDWorldAreaUnitDefine? left, TDWorldAreaUnitDefine? right)
	{
		return !(left == right);
	}
}
