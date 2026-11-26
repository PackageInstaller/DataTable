using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageSoulEssenceDecomposeConfirm")]
public class PageSoulEssenceDecomposeConfirm : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem
{
	protected const string INTERACTABLE_BTN_CONFIRM = "interactable_btn_confirm";

	protected LButtonBinderWrapBool m_interactableBtnConfirm;

	protected const string GRID_VIEW_SOUL_ESSENCE = "gridView_soulEssence";

	protected const string GRID_VIEW_REWARD = "gridView_reward";

	protected const string TRAN_COMMON_TIP = "tran_commonTip";

	protected LGridView m_gridViewSoulEssence;

	protected LGridView m_gridViewReward;

	protected RectTransform m_tranCommonTip;

	private TableComponent<CellBasicItem> m_soulEssenceTable;

	private TableComponent<CellIconBag> m_rewardTable;

	private ModuleCommonTip m_moduleCommonTip;

	private PageSoulEssenceDecomposeConfirmParams m_params;

	private List<CellBasicItemParams> m_soulEssenceItemParams;

	private bool m_isReqing;

	public override void BindComponent()
	{
		base.BindComponent();
		m_gridViewSoulEssence = bind.GetComponent<LGridView>("gridView_soulEssence");
		m_gridViewReward = bind.GetComponent<LGridView>("gridView_reward");
		m_tranCommonTip = bind.GetComponent<RectTransform>("tran_commonTip");
		m_interactableBtnConfirm = new LButtonBinderWrapBool("interactable_btn_confirm", bind);
	}

	public override void Created()
	{
		m_soulEssenceTable = AddComponent<TableComponent<CellBasicItem>>();
		m_rewardTable = AddComponent<TableComponent<CellIconBag>>();
		m_moduleCommonTip = AddModule<ModuleCommonTip, GameObject>(this, m_tranCommonTip.gameObject);
		CommonTipParams commonTipParams = ClassManager.Get<CommonTipParams>();
		commonTipParams.txtTitle = TDWordsTable.GetValue("ui_soulessence_resolve_ui_text_title");
		m_moduleCommonTip.InitModule(commonTipParams);
		ClassManager.Free(commonTipParams);
		LGridView gridViewSoulEssence = m_gridViewSoulEssence;
		gridViewSoulEssence.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridViewSoulEssence.cellOnUseDelegate, new CellOnUseDelegate(_OnSoulEssenceGridAddCell));
		LGridView gridViewReward = m_gridViewReward;
		gridViewReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridViewReward.cellOnUseDelegate, new CellOnUseDelegate(_OnRewardsGridAddCell));
		m_params = options as PageSoulEssenceDecomposeConfirmParams;
		_Refresh();
	}

	public override void OnClose()
	{
		LGridView gridViewSoulEssence = m_gridViewSoulEssence;
		gridViewSoulEssence.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(gridViewSoulEssence.cellOnUseDelegate, new CellOnUseDelegate(_OnSoulEssenceGridAddCell));
		LGridView gridViewReward = m_gridViewReward;
		gridViewReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(gridViewReward.cellOnUseDelegate, new CellOnUseDelegate(_OnRewardsGridAddCell));
		List<CellBasicItemParams> soulEssenceItemParams = m_soulEssenceItemParams;
		if (soulEssenceItemParams != null && soulEssenceItemParams.Count > 0)
		{
			for (int i = 0; i < m_soulEssenceItemParams.Count; i++)
			{
				ClassManager.Free(m_soulEssenceItemParams.get_Item(i));
			}
			m_soulEssenceItemParams = null;
		}
		if (m_params != null)
		{
			ClassManager.Free(m_params);
		}
		base.OnClose();
	}

	private void _Refresh()
	{
		if (m_params != null)
		{
			int num = m_params.soulEssenceList?.Count ?? 0;
			m_interactableBtnConfirm.Value = num > 0;
			if (m_soulEssenceItemParams == null)
			{
				m_soulEssenceItemParams = new List<CellBasicItemParams>(num);
			}
			for (int i = 0; i < num; i++)
			{
				SoulEssenceDecomposeData soulEssenceDecomposeData = m_params.soulEssenceList.get_Item(i);
				CellBasicItemParams cellBasicItemParams = ClassManager.Get<CellBasicItemParams>();
				cellBasicItemParams.OnReset();
				cellBasicItemParams.index = i;
				cellBasicItemParams.itemType = soulEssenceDecomposeData.itemType;
				cellBasicItemParams.itemId = soulEssenceDecomposeData.itemId;
				cellBasicItemParams.guid = (ulong)soulEssenceDecomposeData.guid;
				cellBasicItemParams.noTip = true;
				cellBasicItemParams.noReddot = true;
				cellBasicItemParams.callback = _OnClickSoulEssence;
				m_soulEssenceItemParams.Add(cellBasicItemParams);
			}
			m_gridViewSoulEssence.totalCount = num;
			m_gridViewSoulEssence.ReloadData();
			m_gridViewReward.totalCount = m_params.rewards?.Count ?? 0;
			m_gridViewReward.ReloadData();
		}
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		switch (eventId)
		{
		case EModuleCommonTipEvent.ClickConfirm:
			_OnClickConfirm();
			break;
		case EModuleCommonTipEvent.ClickCancel:
		case EModuleCommonTipEvent.ClickClose:
		case EModuleCommonTipEvent.ClickBg:
			_OnClickClose();
			break;
		}
	}

	private void _OnSoulEssenceGridAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id >= 0 && id < m_soulEssenceItemParams.Count)
		{
			m_soulEssenceTable.Spawn(cell.gameObject, id).SetDataContent(m_soulEssenceItemParams.get_Item(id), id);
		}
	}

	private void _OnRewardsGridAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id >= 0 && id < m_params.rewards.Count)
		{
			RewardData rewardData = m_params.rewards.get_Item(id);
			m_rewardTable.Spawn(cell.gameObject, id).SetGeneralContentWithNoAccess(rewardData.itemType, rewardData.itemId, rewardData.itemNum);
			_CheckSrcollContent();
		}
	}

	private void _OnClickClose()
	{
		UIManager.Close(name);
	}

	private void _OnClickConfirm()
	{
		List<SoulEssenceDecomposeData> list = m_params?.soulEssenceList;
		if (list == null || list.Count <= 0 || m_isReqing)
		{
			return;
		}
		List<uint> list2 = new List<uint>(m_params.soulEssenceList.Count);
		for (int i = 0; i < m_params.soulEssenceList.Count; i++)
		{
			list2.Add((uint)m_params.soulEssenceList.get_Item(i).guid);
		}
		AzurWorld.SoulEssenceMgr.req_decomposeSoulEssence(list2.ToArray(), (int errorCode, object obj) =>
		{
			m_isReqing = false;
			if (errorCode == 0)
			{
				_OnClickClose();
			}
		});
	}

	private void _OnClickSoulEssence(CellBasicItemParams itemParams)
	{
		pageSoulEssencePreviewOptions pageSoulEssencePreviewOptions2 = new pageSoulEssencePreviewOptions();
		pageSoulEssencePreviewOptions2.OnReset();
		pageSoulEssencePreviewOptions2.soulEssenceGuid = itemParams.itemId;
		UIManager.Open("pageSoulEssencePreview", pageSoulEssencePreviewOptions2);
	}

	private void _CheckSrcollContent()
	{
		if (m_gridViewReward.horizontalNormalizedPosition > 1000000f && m_gridViewReward.verticalNormalizedPosition < -1000000f)
		{
			m_gridViewReward.horizontalNormalizedPosition = 0f;
		}
	}
}
