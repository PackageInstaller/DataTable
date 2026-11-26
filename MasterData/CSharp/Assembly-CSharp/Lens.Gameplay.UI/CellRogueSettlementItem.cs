using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellRogueSettlementItem : UIModule
{
	private const string TXT_TITLE = "txt_title";

	private const string TXT_NUM = "txt_num";

	private const string GO_TXTNUM = "go_txtNum";

	private const string GO_ListFORMATION = "go_list_formation";

	private const string List_FORMATION = "list_formation";

	private const string LIST_REWARD = "list_Reward";

	private const string ACTIVE_REWARD = "active_reward";

	private const string BTN_CHECK = "btn_check";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private GameObjectBinderWrapBool m_goListFormation;

	private GameObjectBinderWrapBool m_goNum;

	private GameObjectBinderWrapBool m_activeReward;

	private LButtonBinderWrap<UnityAction> m_btnCheck;

	private LList m_listFormation;

	private LList m_listReward;

	private RogueLikeDungeon m_RogueDungeon;

	private ERogueItemType m_itemType;

	private Formation m_formation;

	private TableComponent<CellRogueSettleItems> m_tebleSettleItem;

	private TableComponent<CellRogueSettleFormation> m_tebleFormation;

	private List<int> m_IdLst = new List<int>();

	public new void BindComponent()
	{
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_goListFormation = new GameObjectBinderWrapBool("go_list_formation", bind);
		m_goNum = new GameObjectBinderWrapBool("go_txtNum", bind);
		m_activeReward = new GameObjectBinderWrapBool("active_reward", bind);
		m_btnCheck = new LButtonBinderWrap<UnityAction>("btn_check", bind);
	}

	public override void Created()
	{
		BindComponent();
		m_listFormation = bind.Get<LList>("list_formation");
		m_listReward = bind.Get<LList>("list_Reward");
		m_tebleSettleItem = AddComponent<TableComponent<CellRogueSettleItems>>();
		m_tebleFormation = AddComponent<TableComponent<CellRogueSettleFormation>>();
		LList listFormation = m_listFormation;
		listFormation.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listFormation.onAddHandler, new Action<GameObject, int, bool>(AddFormation));
		LList listReward = m_listReward;
		listReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listReward.onAddHandler, new Action<GameObject, int, bool>(AddRewardItem));
		m_btnCheck.Add = OnBtnClickOpenCheck;
	}

	public override void Destroy()
	{
		LList listFormation = m_listFormation;
		listFormation.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listFormation.onAddHandler, new Action<GameObject, int, bool>(AddFormation));
		LList listReward = m_listReward;
		listReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listReward.onAddHandler, new Action<GameObject, int, bool>(AddRewardItem));
		m_btnCheck.Remove = OnBtnClickOpenCheck;
		base.Destroy();
	}

	private void OnBtnClickOpenCheck()
	{
		UIManager.Open<PageRogueInsideCheckDragon>();
	}

	private void AddFormation(GameObject go, int index, bool isAnim)
	{
		CellRogueSettleFormation cellRogueSettleFormation = m_tebleFormation.Spawn(go, index);
		HeroData hero = AzurWorld.heroMgr.GetHero(m_formation.posData.get_Item(index));
		if (hero != null)
		{
			CSWearPet cSWearPet = ProtoFactory.Get<CSWearPet>();
			cSWearPet.heroGuid = hero.guid;
			cSWearPet.petGuid = hero.GetWearPet();
			cellRogueSettleFormation.Refresh(cSWearPet);
		}
	}

	private void AddRewardItem(GameObject go, int index, bool isAnim)
	{
		m_tebleSettleItem.Spawn(go, index).Refresh(m_itemType, m_IdLst.get_Item(index));
	}

	public void Refresh(RogueLikeDungeon rogueLikeDungeon, int index)
	{
		m_RogueDungeon = rogueLikeDungeon;
		m_itemType = (ERogueItemType)index;
		m_goListFormation.Value = false;
		m_goNum.Value = true;
		m_activeReward.Value = true;
		if (m_itemType == ERogueItemType.CarpItem)
		{
			m_IdLst = m_RogueDungeon.m_Dungeon_Carps;
			m_txtNum.Value = m_IdLst.Count.ToString();
			m_txtTitle.Value = TDWordsTable.GetValue("residual_code_cellroguesettlementitem_01");
			m_listReward.totalCount = m_IdLst.Count;
			m_listReward.ReloadData();
		}
		else if (m_itemType == ERogueItemType.DragonItem)
		{
			m_IdLst = m_RogueDungeon.m_Dungeon_Dragons;
			m_txtNum.Value = m_IdLst.Count.ToString();
			m_txtTitle.Value = TDWordsTable.GetValue("residual_code_cellroguesettlementitem_02");
			m_listReward.totalCount = m_IdLst.Count;
			m_listReward.ReloadData();
		}
		else
		{
			if (m_itemType != ERogueItemType.FormationItem)
			{
				return;
			}
			m_goListFormation.Value = true;
			m_goNum.Value = false;
			m_activeReward.Value = false;
			m_txtTitle.Value = TDWordsTable.GetValue("residual_code_cellroguesettlementitem_03");
			m_formation = AzurWorld.formationMgr.GetFormation(3u, 1u);
			int num = 0;
			foreach (ulong posDatum in m_formation.posData)
			{
				if (posDatum != 0L)
				{
					num++;
				}
			}
			m_listFormation.totalCount = num;
			m_listFormation.ReloadData();
		}
	}
}
