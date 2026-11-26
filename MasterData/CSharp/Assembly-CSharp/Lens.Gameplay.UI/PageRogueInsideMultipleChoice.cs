using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageRogueInsideMultipleChoice")]
public class PageRogueInsideMultipleChoice : Page, IEscSystem, IUISystem
{
	protected class Const
	{
		public const string rect_moduleRogueMultipleChoice = "rect_moduleRogueMultipleChoice";

		public const string rect_moduleRogueCostRefresh = "moduleRogueCostRefresh";

		public const string BG_LOSE = "bg_Lose";
	}

	public class PageRogueInsideCheckOptionsItem : UIOptions
	{
		public bool isCard;

		public override void OnReset()
		{
			base.OnReset();
			isCard = true;
		}
	}

	private ModuleRogueInsideMultipleChoice m_RectModuleRogueInsideMultipleChoice;

	private ModuleRogueCostRefresh m_ModuleRogueCostRefresh;

	private GameObject m_bgLose;

	private int m_refreshCount;

	private int m_maxCount;

	private int m_currencyNum;

	public override void Created()
	{
		m_RectModuleRogueInsideMultipleChoice = AddModule<ModuleRogueInsideMultipleChoice, GameObject>(this, bind.GetComponent<RectTransform>("rect_moduleRogueMultipleChoice").gameObject);
		m_ModuleRogueCostRefresh = AddModule<ModuleRogueCostRefresh, GameObject>(this, bind.GetComponent<RectTransform>("moduleRogueCostRefresh").gameObject);
		m_bgLose = bind.GetComponent<RectTransform>("bg_Lose").gameObject;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RogueInsideRefreshCount, RefreshRefreshCount);
		RefreshPage();
	}

	public override void OnClose()
	{
		base.OnClose();
		OnCloseCallback();
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RogueInsideRefreshCount, RefreshRefreshCount);
	}

	public void RefreshPage()
	{
		PageRogueInsideGetItems pageRogueInsideGetItems = options as PageRogueInsideGetItems;
		if (m_RectModuleRogueInsideMultipleChoice != null && pageRogueInsideGetItems != null)
		{
			m_RectModuleRogueInsideMultipleChoice.InitModule(pageRogueInsideGetItems);
			m_bgLose.SetActive(!pageRogueInsideGetItems.is_Add);
			if (AzurWorld.rogueMgr.rogueRuntimeData.dialogueEvent.GetEffectTypeRefresh(2) && pageRogueInsideGetItems.m_itemsType == ERogueItemType.CarpItem && pageRogueInsideGetItems.is_Add)
			{
				OnRefreshCount();
			}
			else
			{
				m_ModuleRogueCostRefresh?.SetActive(isActive: false);
			}
		}
	}

	private void RefreshRefreshCount(ERogueEvent id, VarList args)
	{
		OnRefreshCount();
	}

	private void OnRefreshCount()
	{
		RogueRoom curRogueRoom = AzurWorld.rogueMgr.rogueRuntimeData.GetCurRogueRoom();
		RefreshData refreshData = null;
		int num = 0;
		if (curRogueRoom.curRefreshData != null)
		{
			foreach (RefreshData curRefreshDatum in curRogueRoom.curRefreshData)
			{
				if (curRefreshDatum.type == RogueSelectionType.RstCarp)
				{
					refreshData = curRefreshDatum;
					break;
				}
			}
		}
		if (refreshData != null && refreshData.infos.Count > 0)
		{
			num = (int)refreshData.infos.get_Item(0).times;
		}
		m_maxCount = AzurWorld.rogueMgr.rogueRuntimeData.dialogueEvent.GetEffectTypeRefreshCount(2);
		m_refreshCount = m_maxCount - num;
		m_ModuleRogueCostRefresh?.SetActive(isActive: true);
		IReadOnlyList<int> readOnlyList = TDGameTable.QueryList(ConstType.ROGUE_CARP_REFRESH_PRICE);
		int num2 = m_maxCount - m_refreshCount;
		if (readOnlyList != null)
		{
			int count = readOnlyList.Count;
			if (count > num2)
			{
				m_currencyNum = readOnlyList.get_Item(num2);
			}
			else
			{
				m_currencyNum = readOnlyList.get_Item(count - 1);
			}
		}
		m_ModuleRogueCostRefresh?.InitModule(m_maxCount, m_refreshCount, m_currencyNum, RogueSelectionType.RstCarp);
	}

	public void OnEsc()
	{
	}
}
