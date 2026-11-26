using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Gameplay.Modules.DialogueInteract;
using Gameplay.Modules.DialogueInteract.Datas;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("PageDialogueInteract")]
internal class PageDialogueInteract : Page
{
	private const string PageName = "PageDialogueInteract";

	private CanvasGroup m_boardCanvasGroup;

	private int m_selectedIndex;

	private List<BaseDialogueInteract> m_baseDialogueInteractList = new List<BaseDialogueInteract>();

	private List<InteractItemData> m_dialogueInteractItemDataList;

	public ModuleCommonInteract moduleCommonInteract { get; private set; }

	private void ReleaseDialogueInteractItemDataList()
	{
		if (m_dialogueInteractItemDataList != null && m_dialogueInteractItemDataList.Count != 0)
		{
			for (int i = 0; i < m_dialogueInteractItemDataList.Count; i++)
			{
				ClassManager.Free(m_dialogueInteractItemDataList.get_Item(i));
			}
			m_dialogueInteractItemDataList.Clear();
		}
	}

	public override void Created()
	{
		m_boardCanvasGroup = bind.GetComponent<CanvasGroup>("boardCanvasGroup");
		moduleCommonInteract = AddModuleMulti<ModuleCommonInteract, GameObject>(this, bind.GetComponent<RectTransform>("moduleCommonInteract").gameObject);
		m_dialogueInteractItemDataList = new List<InteractItemData>();
		Singleton<UIEventManager>.GetInstance().RegisterEvent("OnPageStoryRefreshButtonsActive", OnPageStoryRefreshButtonsActive);
		OnPageStoryRefreshButtonsActive();
	}

	public override void OnPreOpen()
	{
		AzurWorld.DialogueInteractMgr.RegisterEvent(EDialogueInteractEvents.OnCurDialogueInteractLayerChanged, OnCurDialogueInteractLayerChanged);
		RefreshDialogueInteractBtn();
		if (raycaster != null)
		{
			raycaster.enabled = true;
		}
		Page page = UIManager.GetPage("dialogWindow_NewStory");
		if (page != null && page.canvas != null)
		{
			canvas.sortingOrder = page.canvas.sortingOrder + 9;
		}
	}

	public override void OnOpen()
	{
	}

	public override void OnHide()
	{
		m_boardCanvasGroup.alpha = 0f;
	}

	public override void OnClose()
	{
		m_boardCanvasGroup = null;
		RemoveModuleMulti<ModuleCommonInteract>(moduleCommonInteract.gameObject);
		moduleCommonInteract = null;
		for (int i = 0; i < m_baseDialogueInteractList.Count; i++)
		{
			ClassManager.Free(m_baseDialogueInteractList.get_Item(i));
		}
		m_baseDialogueInteractList.Clear();
		m_baseDialogueInteractList = null;
		ReleaseDialogueInteractItemDataList();
		AzurWorld.DialogueInteractMgr.UnregisterEvent(EDialogueInteractEvents.OnCurDialogueInteractLayerChanged, OnCurDialogueInteractLayerChanged);
		AzurWorld.DialogueInteractMgr.Dispatch(EDialogueInteractEvents.OnPageDialogueInteractClose);
		Singleton<UIEventManager>.GetInstance().UnRegisterEvent("OnPageStoryRefreshButtonsActive", OnPageStoryRefreshButtonsActive);
	}

	public void OnPageStoryRefreshButtonsActive(VarList varList = null)
	{
		PageStory pageStory = StoryManager.GetPageStory();
		if (pageStory != null)
		{
			m_boardCanvasGroup.alpha = (pageStory.GetIsButtonsActive() ? 1 : 0);
		}
	}

	private void OnCurDialogueInteractLayerChanged(EDialogueInteractEvents eDialogueInteractEvents, VarList varList)
	{
		RefreshDialogueInteractBtn();
	}

	private void RefreshDialogueInteractBtn()
	{
		if (AzurWorld.DialogueInteractMgr.GetCurDialogueInteractDataList().Count == 0)
		{
			MJLog.LogError("没获取到对应的对话交互节点数据, head:{0}, interactId: {1}", AzurWorld.DialogueInteractMgr.GetHeadDialogueInteractData()?.InteractType ?? DialogueInteractType.None, AzurWorld.DialogueInteractMgr.GetCurDialogueInteractId(), ELogModule.Home);
			return;
		}
		for (int i = 0; i < m_baseDialogueInteractList.Count; i++)
		{
			ClassManager.Free(m_baseDialogueInteractList.get_Item(i));
		}
		m_baseDialogueInteractList.Clear();
		foreach (DialogueInteractData curDialogueInteractData in AzurWorld.DialogueInteractMgr.GetCurDialogueInteractDataList())
		{
			BaseDialogueInteract baseDialogueInteract = DialogueInteractFactory.CreateDialogueInteract(curDialogueInteractData.InteractType, curDialogueInteractData);
			if (baseDialogueInteract == null)
			{
				MJLog.LogError("创建了一个空的baseDialogueInteract interactType:{0}", curDialogueInteractData.InteractType);
			}
			else if (baseDialogueInteract.IsCanTrigger())
			{
				m_baseDialogueInteractList.Add(baseDialogueInteract);
			}
			else
			{
				ClassManager.Free(baseDialogueInteract);
			}
		}
		ReleaseDialogueInteractItemDataList();
		List<InteractItemData> dialogueInteractItemDataList = m_dialogueInteractItemDataList;
		for (int j = 0; j < m_baseDialogueInteractList.Count; j++)
		{
			InteractItemData interactItemData = ClassManager.Get<InteractItemData>();
			try
			{
				interactItemData.txt_content = m_baseDialogueInteractList.get_Item(j).GetContentDesc();
			}
			catch (Exception ex)
			{
				HomeUtil.LogError("PageDialogueInteract BaseDialogueInteract.GetContentDesc报错");
				HomeUtil.LogError(ex.ToString());
				interactItemData.txt_content = "error";
			}
			interactItemData.noReddot = true;
			interactItemData.isGray = false;
			interactItemData.icon = "Icon/Interact/tex_story_icon_chat.png";
			dialogueInteractItemDataList.Add(interactItemData);
		}
		moduleCommonInteract.setData(2, 0, dialogueInteractItemDataList, OnSelectConfirm);
	}

	private void OnSelectConfirm(int index)
	{
		m_selectedIndex = index;
		if (AzurWorld.DialogueInteractMgr.CanTriggerInteract)
		{
			BaseDialogueInteract baseDialogueInteract = m_baseDialogueInteractList.SafeGetData(m_selectedIndex);
			if (baseDialogueInteract == null)
			{
				MJLog.LogError("[家园宿舍] [宿舍对话] baseDialogueInteract为空", ELogModule.Home);
			}
			else
			{
				baseDialogueInteract.OnExecute();
			}
		}
	}
}
