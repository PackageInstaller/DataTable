using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI.Home;

public class HomeStoreModule_ProductAccessory : HomeStoreModuleBase
{
	private const int Buff_TechnologyTreeId = 10093;

	private int m_heroId;

	public override void OnInit()
	{
	}

	public override void OnSyncHomeStore(SCHomeSync data)
	{
	}

	public override void OnClear()
	{
		m_heroId = 0;
	}

	public void SetHeroId(int heroId)
	{
		m_heroId = heroId;
		EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeProductAccessoryHero, VarList.Get() < m_heroId);
	}

	public int GetHeroId()
	{
		return m_heroId;
	}

	public void ReqProductOrnamentStart(uint buildGuid, uint productId, uint designatedItemId, uint[] selectMaterials, uint count = 1u, Action callBack = null)
	{
		CSProductOrnament cSProductOrnament = ProtoFactory.Get<CSProductOrnament>();
		cSProductOrnament.buildGuid = buildGuid;
		cSProductOrnament.productId = productId;
		cSProductOrnament.ornamentGuid = 0u;
		cSProductOrnament.designatedItemId = designatedItemId;
		cSProductOrnament.count = count;
		cSProductOrnament.selectMaterials = selectMaterials;
		NetManager.SendMessage(CSProtoIDType.CSProtoProductOrnamentStart, cSProductOrnament, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				callBack?.Invoke();
			}
		});
	}

	public int GetDungeonUnlockDifficulty(int dungeonOptionId)
	{
		List<int> dungeonOptionDifficultyList = TDAccessoryProductTable.GetDungeonOptionDifficultyList(dungeonOptionId);
		if (dungeonOptionDifficultyList != null && dungeonOptionDifficultyList.Count > 0)
		{
			for (int num = dungeonOptionDifficultyList.Count - 1; num >= 0; num--)
			{
				if (TDAccessoryProductTable.CheckUnlockDungeonDifficulty(dungeonOptionId, dungeonOptionDifficultyList.get_Item(num)))
				{
					return dungeonOptionDifficultyList.get_Item(num);
				}
			}
		}
		return 0;
	}

	public List<List<int>> GetTechnologyBuffInfo()
	{
		if (!StoreManager.GetStore<TechnologyStore>().isTechnologyUnlock(10093))
		{
			return null;
		}
		TechnologyData technologyInfo = StoreManager.GetStore<TechnologyStore>().getTechnologyInfo(10093);
		TDHomeTechnology data = TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(1009300 + technologyInfo.subLevel);
		if (data == null)
		{
			return null;
		}
		return data.buffParams;
	}

	public int GetTechnologyBuffValuedOfItemId(int itemId)
	{
		List<List<int>> technologyBuffInfo = GetTechnologyBuffInfo();
		if (technologyBuffInfo == null || technologyBuffInfo.Count <= 0)
		{
			return 0;
		}
		List<int> list = technologyBuffInfo.get_Item(0);
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (list.get_Item(i) == itemId && i < count - 1)
			{
				return list.get_Item(i + 1);
			}
		}
		return 0;
	}
}
