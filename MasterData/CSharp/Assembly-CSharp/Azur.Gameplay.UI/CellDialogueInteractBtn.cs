using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellDialogueInteractBtn : UIModule
{
	private CellDialogueInteractBtnData m_UIData;

	private PageStoryBranchItem m_pageStoryBranchItem;

	public override void Created()
	{
		m_pageStoryBranchItem = AddModule<PageStoryBranchItem, GameObject>(this, bind.GetComponent<RectTransform>("pageStoryBranchItemRectTrans").gameObject);
	}

	public override void OnClose()
	{
		m_UIData.Dispose();
		m_UIData = null;
		m_pageStoryBranchItem = null;
	}

	public void SetData(CellDialogueInteractBtnData cellDialogueInteractBtnData)
	{
		m_UIData = cellDialogueInteractBtnData;
		string contentDesc = m_UIData.BaseDialogueInteract.GetContentDesc();
		m_UIData.PageStoryBranchItemData.dialogButtonSelectText = contentDesc;
		m_UIData.PageStoryBranchItemData.dialogButtonUnSelectText = contentDesc;
		m_UIData.PageStoryBranchItemData.clickCallback = () =>
		{
			OnClickCellDialogueInteractBtn();
		};
		m_pageStoryBranchItem.SetData(m_UIData.PageStoryBranchItemData);
	}

	public void RefreshSelectState(int length, int selectedIndex)
	{
		m_pageStoryBranchItem.RefreshState(length, selectedIndex);
	}

	public void OnSelectConfirm()
	{
		OnClickCellDialogueInteractBtn();
	}

	private void OnClickCellDialogueInteractBtn()
	{
		if (AzurWorld.DialogueInteractMgr.CanTriggerInteract)
		{
			if (m_UIData.BaseDialogueInteract == null)
			{
				MJLog.LogError("baseDialogueInteract为空", ELogModule.Home);
			}
			else
			{
				m_UIData.BaseDialogueInteract.OnExecute();
			}
		}
	}
}
