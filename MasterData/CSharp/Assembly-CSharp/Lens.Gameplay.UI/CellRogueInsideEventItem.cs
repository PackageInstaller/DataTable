using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellRogueInsideEventItem : UIModule
{
	private const string ACTIVE_SELECT = "active_select";

	private const string TXT_EVENT_TITLE = "txt_eventTitle";

	private const string TXT_CONTENT = "txt_content";

	private const string BTN_SELECT = "btn_select";

	private const string IMG_ICON = "img_icon";

	private const string BTN_POINTER_ENTER_SELECT = "btn_pointerEnterSelect";

	private const string ACTIVE_ICON = "active_icon";

	private GameObjectBinderWrapBool m_activeSelect;

	private LTextMeshProUGUIBinderWrap<string> m_txtEventTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtContent;

	private LButtonBinderWrap<UnityAction> m_btnSelect;

	private LImageBinderWrap<string> m_imgIcon;

	private LButtonBinderWrap<UnityAction> m_btnPointerEnterSelect;

	private GameObjectBinderWrapBool m_activeIcon;

	private int m_id;

	private int m_gatherId;

	private bool isSatisfy = true;

	private ERogueLikeEventType m_eventType;

	public Action<int, int> OnSelect;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_txtEventTitle = new LTextMeshProUGUIBinderWrap<string>("txt_eventTitle", bind);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
		m_btnSelect = new LButtonBinderWrap<UnityAction>("btn_select", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_btnPointerEnterSelect = new LButtonBinderWrap<UnityAction>("btn_pointerEnterSelect", bind);
		m_activeIcon = new GameObjectBinderWrapBool("active_icon", bind);
	}

	public override void Created()
	{
		m_btnSelect.Add = OnEventClick;
		m_btnPointerEnterSelect.Add = OnEventEnter;
		m_activeSelect.Value = false;
	}

	public void RefreshData(PageRogueInsideDialogue.DialogueEventOption option)
	{
		m_id = option.m_id;
		m_gatherId = option.m_gatherId;
		TDRogueEmergenciesEffectcase data = TDBaseTable<TDRogueEmergenciesEffectcaseTable, TDRogueEmergenciesEffectcase, int>.GetData(TDBaseTable<TDRogueEmergenciesEffectTable, TDRogueEmergenciesEffect, int>.GetData(m_id).effectcasegroup.get_Item(0));
		if ((m_eventType = (ERogueLikeEventType)data.effectcasetype) == ERogueLikeEventType.LoseCurrency)
		{
			List<int> effectcasepara = data.effectcasepara;
			int rogueCurrencyId = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyId;
			int rogueCurrencyNum = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyNum;
			if (rogueCurrencyId == effectcasepara.get_Item(0) && rogueCurrencyNum < effectcasepara.get_Item(1))
			{
				isSatisfy = false;
			}
		}
		if (string.IsNullOrEmpty(option.m_imgIcon))
		{
			m_activeIcon.Value = false;
		}
		else
		{
			m_activeIcon.Value = true;
			m_imgIcon.Value = option.m_imgIcon;
		}
		m_txtEventTitle.Value = TDBaseTable<TDRogueEmergenciesEffectTable, TDRogueEmergenciesEffect, int>.GetData(m_id).name.value;
		m_txtContent.Value = option.m_desc.Replace("\\n", "\n");
	}

	private void OnEventClick()
	{
		if (isSatisfy)
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_Event_Choose_Click");
			OnSelect?.Invoke(m_id, m_gatherId);
		}
		else if (m_eventType == ERogueLikeEventType.LoseCurrency)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("tips_rogue_coin_lack"));
		}
	}

	private void OnEventEnter()
	{
		AudioManager.Play("Play_SFX_System_UI_Roguelike_Event_Choose_Hover");
	}

	public int GetById()
	{
		return m_id;
	}

	public void SetActiveSelect(bool isActive)
	{
		m_activeSelect.Value = isActive;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnSelect.Remove = OnEventClick;
		m_btnPointerEnterSelect.Remove = OnEventEnter;
	}
}
