using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleSoulEssenceRecommend : UIModule
{
	protected const string LIST_RECOMMEND = "list_recommend";

	protected const string BTN_CLOSE = "btn_close";

	protected LTableViewBinderWrapTable m_listRecommend;

	protected LButtonBinderWrap<UnityAction> m_closeBtn;

	private UnityAction<GameObject, int, bool, CellSoulEssenceRecommendItem> m_list_recommend_CellSoulEssenceRecommendItemParams_action;

	private TableComponent<CellSoulEssenceRecommendItem> m_list_recommendCellSoulEssenceRecommendItemParamsTable;

	private readonly List<CellSoulEssenceRecommendItemParams> m_recItemList = new List<CellSoulEssenceRecommendItemParams>();

	private Action<int> m_onClickRecommendItem;

	private Action m_onClickClose;

	private ulong m_heroGuid;

	private string m_recommendListJson = string.Empty;

	private void AddlistRecommendAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "CellSoulEssenceRecommendItem")
		{
			CellSoulEssenceRecommendItem cellSoulEssenceRecommendItem = m_list_recommendCellSoulEssenceRecommendItemParamsTable.Spawn(go, index);
			m_list_recommend_CellSoulEssenceRecommendItemParams_action?.Invoke(go, index, isAn, cellSoulEssenceRecommendItem);
			cellSoulEssenceRecommendItem.RefreshUI(m_recItemList.get_Item(index));
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_listRecommend = new LTableViewBinderWrapTable("list_recommend", bind);
		m_closeBtn = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_list_recommendCellSoulEssenceRecommendItemParamsTable = AddComponent<TableComponent<CellSoulEssenceRecommendItem>>();
		m_listRecommend.SetOnAddAction(AddlistRecommendAction);
	}

	public override void Created()
	{
		m_closeBtn.Add = OnClickClose;
	}

	public override void OnClose()
	{
		m_closeBtn.Remove = OnClickClose;
		ClearData();
	}

	public void RefreshData()
	{
		ClearData();
		if (options is ModuleSoulEssenceRecommendParams moduleSoulEssenceRecommendParams)
		{
			m_heroGuid = moduleSoulEssenceRecommendParams.heroGuid;
			m_onClickRecommendItem = moduleSoulEssenceRecommendParams.onClickRecommendItem;
			m_onClickClose = moduleSoulEssenceRecommendParams.onClickClose;
		}
		HeroData hero = AzurWorld.heroMgr.GetHero(m_heroGuid);
		if (hero != null)
		{
			TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(hero.configId);
			AddSoulessenceRecItems(m_recItemList, data.recommend_soulessence1, bRecommend: true);
			AddSoulessenceRecItems(m_recItemList, data.recommend_soulessence2, bRecommend: false);
			m_recommendListJson = AzurWorld.SoulEssenceMgr.getsoulessenceRecommend(m_heroGuid);
		}
		m_listRecommend.Count = m_recItemList.Count;
	}

	private void ClearData()
	{
		m_recItemList.Clear();
		m_onClickRecommendItem = null;
		m_onClickClose = null;
		m_heroGuid = 0uL;
		m_recommendListJson = string.Empty;
	}

	private void AddSoulessenceRecItems(List<CellSoulEssenceRecommendItemParams> target, List<int> idList, bool bRecommend)
	{
		if (idList == null || target == null)
		{
			return;
		}
		for (int i = 0; i < idList.Count; i++)
		{
			int num = idList.get_Item(i);
			if (num > 0)
			{
				target.Add(new CellSoulEssenceRecommendItemParams
				{
					heroGuid = m_heroGuid,
					itemType = 9,
					itemId = num,
					bRecommend = bRecommend,
					onClickItem = onClickSoulItem
				});
			}
		}
	}

	private void onClickSoulItem(int itemId, int actType)
	{
		if (actType == 4)
		{
			m_onClickRecommendItem?.Invoke(itemId);
		}
		AzurWorld.AccessoryMgr.AddWeaponRecommendPoint(m_heroGuid, actType, 2, m_recommendListJson, new List<int> { itemId });
	}

	private void OnClickClose()
	{
		m_onClickClose?.Invoke();
	}
}
