using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPhotoTab
{
	public int rowOffset;

	public int areaId => TDBaseTable<TDPhotoTabTable, TDPhotoTab, int>.GetInstance().GetInt(rowOffset, 0);

	public int sortID => TDBaseTable<TDPhotoTabTable, TDPhotoTab, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString areaName => Singleton<TableMgr>.Instance.GetLangStr("photo_tab", TDBaseTable<TDPhotoTabTable, TDPhotoTab, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPhotoTabTable, TDPhotoTab, int>.GetInstance().GetVString(rowOffset, 3));

	public string unlockCondition => TDBaseTable<TDPhotoTabTable, TDPhotoTab, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString unlockConditionVStr => TDBaseTable<TDPhotoTabTable, TDPhotoTab, int>.GetInstance().GetVString(rowOffset, 4);

	public List<float> coordinate => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPhotoTabTable, TDPhotoTab, int>.GetInstance().GetVString(rowOffset, 5));

	public int mapExpand => TDBaseTable<TDPhotoTabTable, TDPhotoTab, int>.GetInstance().GetInt(rowOffset, 6);

	public List<float> jumpCoordinate => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPhotoTabTable, TDPhotoTab, int>.GetInstance().GetVString(rowOffset, 7));

	public int worldAreaId => TDBaseTable<TDPhotoTabTable, TDPhotoTab, int>.GetInstance().GetInt(rowOffset, 8);

	public int sceneId => TDBaseTable<TDPhotoTabTable, TDPhotoTab, int>.GetInstance().GetInt(rowOffset, 9);

	public LangString domainDesc => Singleton<TableMgr>.Instance.GetLangStr("photo_tab", TDBaseTable<TDPhotoTabTable, TDPhotoTab, int>.GetInstance().GetVString(rowOffset, 10));

	public bool isShowName => TDBaseTable<TDPhotoTabTable, TDPhotoTab, int>.GetInstance().GetBool(rowOffset, 11);

	public static bool operator ==(TDPhotoTab left, TDPhotoTab right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPhotoTab left, TDPhotoTab right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPhotoTab? left, TDPhotoTab? right)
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

	public static bool operator !=(TDPhotoTab? left, TDPhotoTab? right)
	{
		return !(left == right);
	}
}
