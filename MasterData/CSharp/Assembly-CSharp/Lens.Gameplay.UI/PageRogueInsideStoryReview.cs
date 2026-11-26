using System;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageRogueInsideStoryReview")]
public class PageRogueInsideStoryReview : Page
{
	private const string TXT_TITLE = "txt_title";

	private const string HIDE_BTN = "HideBtn";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LButtonBinderWrap<UnityAction> m_hideBtn;

	private const string DIALOGUE_LST = "dialogueLst";

	private LList m_dialogueLst;

	private TableComponent<CellRogueInsideStoryDialogue> m_tableDialogue;

	private PageRogueInsideDialogue.DialogueStoryOptions m_dialogueStory;

	public override void BindComponent()
	{
		base.BindComponent();
		m_dialogueLst = bind.GetComponent<LList>("dialogueLst");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_hideBtn = new LButtonBinderWrap<UnityAction>("HideBtn", bind);
	}

	public override void Created()
	{
		m_hideBtn.Add = OnClickClose;
		m_tableDialogue = AddComponent<TableComponent<CellRogueInsideStoryDialogue>>();
		LList dialogueLst = m_dialogueLst;
		dialogueLst.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(dialogueLst.onAddHandler, new Action<GameObject, int, bool>(AddDialogueStory));
	}

	public override void OnClose()
	{
		base.OnClose();
		m_dialogueStory?.m_onClose?.Invoke();
		m_hideBtn.Remove = OnClickClose;
		LList dialogueLst = m_dialogueLst;
		dialogueLst.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(dialogueLst.onAddHandler, new Action<GameObject, int, bool>(AddDialogueStory));
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_dialogueStory = options as PageRogueInsideDialogue.DialogueStoryOptions;
		if (m_dialogueStory != null)
		{
			m_dialogueLst.totalCount = m_dialogueStory.m_dialogueIdLst.Count;
			m_dialogueLst.ReloadData();
		}
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void AddDialogueStory(GameObject go, int index, bool isAnim)
	{
		m_tableDialogue.Spawn(go, index).SetByDialogueId(m_dialogueStory.m_dialogueIdLst.get_Item(index), m_dialogueStory.m_eventIndexLst.get_Item(index));
	}
}
