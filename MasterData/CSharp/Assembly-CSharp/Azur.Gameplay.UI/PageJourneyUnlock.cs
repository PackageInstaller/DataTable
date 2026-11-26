using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageJourneyUnlock")]
public class PageJourneyUnlock : Page
{
	protected const string TIP_LIST = "tip_List";

	protected const string ON_CLICK_BLOCK = "OnClick_Block";

	protected const string TXT_TITLE = "txt_title";

	protected const string TXT_DESC = "txt_desc";

	protected LListBinderModuleWrap<CellTipShowTab> m_tipList;

	protected LButtonBinderWrap<UnityAction> m_onClickBlock;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tipList = new LListBinderModuleWrap<CellTipShowTab>("tip_List", bind, this);
		m_onClickBlock = new LButtonBinderWrap<UnityAction>("OnClick_Block", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_tipList.Dispose();
	}

	public override void Created()
	{
		m_onClickBlock.Add = OnClickCloseTip;
		m_tipList.SetOnAddAction(OnTipShowTabAction);
	}

	public override void OnPreOpen()
	{
		m_tipList.Count = StoreManager.GetStore<JourneyStore>().GetUnTabIds().Count;
		m_txtTitle.Value = TDWordsTable.GetData("ui_journeytask_stage_unlock_title").words.value;
		m_txtDesc.Value = TDWordsTable.GetData("ui_journeytask_stage_unlock_text").words.value;
		AudioManager.Play("Play_SFX_System_HUD_StarJourney_NewPhase_Unlock_L1");
	}

	public override void OnClose()
	{
		m_onClickBlock.Remove = OnClickCloseTip;
	}

	private void OnTipShowTabAction(GameObject go, int index, bool isReload, CellTipShowTab cell)
	{
		List<int> unTabIds = StoreManager.GetStore<JourneyStore>().GetUnTabIds();
		if (cell != null && index >= 0 && index < unTabIds.Count)
		{
			TDJourneyTab data = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(unTabIds.get_Item(index));
			if (data.stageUnlockIcon != null && data.stageUnlockIcon.Length != 0)
			{
				string path = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(unTabIds.get_Item(index)).stageUnlockIcon[0];
				string value = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(unTabIds.get_Item(index)).name.value;
				cell.InitData(path, value);
			}
			else
			{
				go.SetActive(value: false);
			}
		}
	}

	private void OnClickCloseTip()
	{
		UIManager.Close(name);
	}
}
