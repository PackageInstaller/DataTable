using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Jump;

public class JumpTypeBigMapCollection : JumpTypeBase
{
	private const string PAGE_BIG_MAP_NAME = "pageBigMap";

	public override DataConst.CommonJumpType jumpType => DataConst.CommonJumpType.BigMapCollection;

	public override bool Jump(TDCommonJump jumpCfg, JumpParamBase extraParam, bool ignoreProxyType)
	{
		List<string> param = jumpCfg.param;
		if (param == null || param.Count == 0)
		{
			return false;
		}
		if (!int.TryParse(param.get_Item(0), out var collectionId))
		{
			return false;
		}
		int traceAreaId = 0;
		if (UIManager.GetPage("pageBigMap") != null)
		{
			OpenMapCollection(b: false);
		}
		else
		{
			UIManager.Open("pageBigMap", null, OpenMapCollection);
		}
		return true;
		void OnBigMapCollectionCallBack(bool b)
		{
			MapStore store = StoreManager.GetStore<MapStore>();
			store.SetMapCollectionTrace(collectionId);
			TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(traceAreaId);
			if (data != null && data.sceneId == AzurWorld.Instance.CurWorldId)
			{
				store.TraceNearestCollection(collectionId);
			}
		}
		void OpenMapCollection(bool b)
		{
			(bool, string, int) tuple = AzurWorld.MapMgr.CheckCanTraceCollection(collectionId, 0);
			if (tuple.Item1)
			{
				MapStore store = StoreManager.GetStore<MapStore>();
				store.SetMapCollectionTrace(collectionId);
				store.TraceNearestCollection(collectionId);
			}
			else if (tuple.Item3 != 0)
			{
				int areaId = (traceAreaId = tuple.Item3);
				if (UIManager.GetPage("pageBigMap") is PageBigMap pageBigMap)
				{
					pageBigMap.RebuildMapForArea(areaId);
				}
				PageBigMapOptions pageBigMapOptions = ClassManager.Get<PageBigMapOptions>();
				pageBigMapOptions.areaId = areaId;
				UIManager.Open("pageBigMap", pageBigMapOptions, OnBigMapCollectionCallBack);
			}
			else
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(tuple.Item2);
			}
		}
	}
}
