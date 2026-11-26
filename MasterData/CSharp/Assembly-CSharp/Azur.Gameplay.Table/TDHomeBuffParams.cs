using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeBuffParams
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeBuffParamsTable, TDHomeBuffParams, int>.GetInstance().GetInt(rowOffset, 0);

	public List<List<int>> buffCondition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeBuffParamsTable, TDHomeBuffParams, int>.GetInstance().GetVString(rowOffset, 1));

	public int buffConditionLogic => TDBaseTable<TDHomeBuffParamsTable, TDHomeBuffParams, int>.GetInstance().GetInt(rowOffset, 2);

	public List<List<int>> buffParams => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeBuffParamsTable, TDHomeBuffParams, int>.GetInstance().GetVString(rowOffset, 3));

	public List<int> buffId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBuffParamsTable, TDHomeBuffParams, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString buffDes => Singleton<TableMgr>.Instance.GetLangStr("home_buff_params", TDBaseTable<TDHomeBuffParamsTable, TDHomeBuffParams, int>.GetInstance().GetVString(rowOffset, 5));

	public string GetFormatBuffDesc()
	{
		string text = buffDes.value ?? string.Empty;
		List<string> list = new List<string>();
		int num = 0;
		if (buffId != null && buffId.Count > 0)
		{
			num = buffId.get_Item(0);
		}
		switch (num)
		{
		case 2001:
			ParseProductTimeReduceDesc(list);
			break;
		case 2028:
			ParseProductCollectionUnlockDesc(list);
			break;
		case 4006:
			ParseHomeCollectionStorageLimitDesc(list);
			break;
		case 5011:
			ParseParticleStorageLimitDesc(list);
			break;
		}
		if (list.Count == 0)
		{
			return text;
		}
		try
		{
			object[] args = list.ToArray();
			return string.Format(text, args);
		}
		catch (Exception)
		{
			MJLog.LogError("HomeBuffParams: {0} 描述参数解析不对 请检查配置", id, ELogModule.Home);
			return text;
		}
	}

	private void ParseProductTimeReduceDesc(List<string> args)
	{
		if (buffCondition == null || buffCondition.Count == 0 || buffCondition.get_Item(0).Count == 0)
		{
			return;
		}
		switch (buffCondition.get_Item(0).get_Item(0))
		{
		case 2034:
		{
			List<string> list5 = new List<string>();
			for (int k = 0; k < buffCondition.Count; k++)
			{
				List<int> list6 = buffCondition.get_Item(k);
				if (list6.Count < 2)
				{
					MJLog.LogError("HomeBuffParams:id {0} 配置的buffCondition有误", id, ELogModule.Home);
					continue;
				}
				string value = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(TDHomeBuildingHomecollectionTable.GetDefaultHomeCollectionIdByGroupId(list6.get_Item(1))).name.value;
				list5.Add(value);
			}
			args.Add(ConnectStrList(list5));
			List<string> list7 = new List<string>();
			for (int l = 0; l < buffParams.Count; l++)
			{
				List<int> list8 = buffParams.get_Item(l);
				if (list8.Count == 0)
				{
					MJLog.LogError("HomeBuffParams:id {0} 配置的buffParams有误", id, ELogModule.Home);
				}
				else
				{
					list7.Add((list8.get_Item(0) / 100).ToString());
				}
			}
			args.Add(ConnectStrList(list7));
			break;
		}
		case 2012:
		{
			List<string> list = new List<string>();
			for (int i = 0; i < buffCondition.Count; i++)
			{
				List<int> list2 = buffCondition.get_Item(i);
				if (list2.Count < 2)
				{
					MJLog.LogError("HomeBuffParams:id {0} 配置的buffCondition有误", id, ELogModule.Home);
					continue;
				}
				string dropShow = TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetData(list2.get_Item(1)).dropShow;
				List<List<int>> retList = new List<List<int>>();
				dropShow.ToListList(ref retList);
				if (retList.Count > 0 && retList.get_Item(0).Count > 0)
				{
					string name = AzurWorld.ItemMgr.getItemConfig(retList.get_Item(0).get_Item(0), retList.get_Item(0).get_Item(1)).name;
					list.Add(name);
				}
			}
			args.Add(ConnectStrList(list));
			List<string> list3 = new List<string>();
			for (int j = 0; j < buffParams.Count; j++)
			{
				List<int> list4 = buffParams.get_Item(j);
				if (list4.Count == 0)
				{
					MJLog.LogError("HomeBuffParams:id {0} 配置的buffParams有误", id, ELogModule.Home);
				}
				else
				{
					list3.Add((list4.get_Item(0) / 100).ToString());
				}
			}
			args.Add(ConnectStrList(list3));
			break;
		}
		}
	}

	private void ParseProductCollectionUnlockDesc(List<string> args)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < buffCondition.Count; i++)
		{
			List<int> list2 = buffCondition.get_Item(i);
			if (list2.Count < 2)
			{
				MJLog.LogError("HomeBuffParams:id {0} 配置的buffCondition有误", id, ELogModule.Home);
				continue;
			}
			switch (list2.get_Item(0))
			{
			case 2034:
			{
				string value2 = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(TDHomeBuildingHomecollectionTable.GetDefaultHomeCollectionIdByGroupId(list2.get_Item(1))).name.value;
				list.Add(value2);
				break;
			}
			case 2036:
			{
				string value = TDBaseTable<TDHomeBuildingCollectionplanTable, TDHomeBuildingCollectionplan, int>.GetData(list2.get_Item(1)).name.value;
				list.Add(value);
				break;
			}
			}
		}
		args.Add(ConnectStrList(list));
		List<string> list3 = new List<string>();
		for (int j = 0; j < buffParams.Count; j++)
		{
			List<int> list4 = buffParams.get_Item(j);
			if (list4.Count == 0)
			{
				MJLog.LogError("HomeBuffParams:id {0} 配置的buffParams有误", id, ELogModule.Home);
				continue;
			}
			string dropShow = TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetData(list4.get_Item(0)).dropShow;
			List<List<int>> retList = new List<List<int>>();
			dropShow.ToListList(ref retList);
			if (retList.Count > 0 && retList.get_Item(0).Count > 0)
			{
				string name = AzurWorld.ItemMgr.getItemConfig(retList.get_Item(0).get_Item(0), retList.get_Item(0).get_Item(1)).name;
				list3.Add(name);
			}
		}
		args.Add(ConnectStrList(list3));
	}

	private void ParseProductCollectionConstDesc(List<string> args)
	{
	}

	private void ParseHomeCollectionStorageLimitDesc(List<string> args)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < buffCondition.Count; i++)
		{
			List<int> list2 = buffCondition.get_Item(i);
			if (list2.Count < 2)
			{
				MJLog.LogError("HomeBuffParams:id {0} 配置的buffCondition有误", id, ELogModule.Home);
				continue;
			}
			string value = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(TDHomeBuildingHomecollectionTable.GetDefaultHomeCollectionIdByGroupId(list2.get_Item(1))).name.value;
			list.Add(value);
		}
		args.Add(ConnectStrList(list));
		int num = 0;
		if (buffParams != null && buffParams.Count > 0)
		{
			List<int> list3 = buffParams.get_Item(0);
			if (list3.Count > 0)
			{
				num = list3.get_Item(0);
			}
		}
		args.Add(num.ToString());
	}

	private void ParseParticleStorageLimitDesc(List<string> args)
	{
		int num = 0;
		if (buffParams != null && buffParams.Count > 0)
		{
			List<int> list = buffParams.get_Item(0);
			if (list.Count > 0)
			{
				num = list.get_Item(0);
			}
		}
		args.Add(num.ToString());
	}

	private string ConnectStrList(List<string> strList)
	{
		if (strList.Count == 0)
		{
			return "";
		}
		if (strList.Count == 1)
		{
			return strList.get_Item(0);
		}
		return string.Join(TDWordsTable.Get("ui_home_collection_8"), strList);
	}

	public static bool operator ==(TDHomeBuffParams left, TDHomeBuffParams right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeBuffParams left, TDHomeBuffParams right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeBuffParams? left, TDHomeBuffParams? right)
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

	public static bool operator !=(TDHomeBuffParams? left, TDHomeBuffParams? right)
	{
		return !(left == right);
	}
}
