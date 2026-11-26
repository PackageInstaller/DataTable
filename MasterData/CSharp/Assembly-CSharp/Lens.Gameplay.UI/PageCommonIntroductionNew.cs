using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageCommonIntroductionNew")]
public class PageCommonIntroductionNew : Page
{
	protected const string TITLE = "title";

	protected const string DESC = "desc";

	protected const string ON_CLICK_CLOSE_BTN = "onClick_closeBtn";

	protected const string ON_CLICK_MASK = "onClick_mask";

	protected LTextMeshProUGUIBinderWrap<string> m_title;

	protected LTextMeshProUGUIBinderWrap<string> m_desc;

	protected LButtonBinderWrap<UnityAction> m_onClickCloseBtn;

	protected LButtonBinderWrap<UnityAction> m_onClickMask;

	protected const string PAGE_ANIMATION = "page_Animation";

	protected Animation m_pageAnimation;

	private int m_groupId;

	private int currentIndex;

	private int maxPageNum;

	private IReadOnlyList<TDIntroduction> introductionList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_pageAnimation = bind.GetComponent<Animation>("page_Animation");
		m_title = new LTextMeshProUGUIBinderWrap<string>("title", bind);
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_onClickCloseBtn = new LButtonBinderWrap<UnityAction>("onClick_closeBtn", bind);
		m_onClickMask = new LButtonBinderWrap<UnityAction>("onClick_mask", bind);
	}

	public override void Created()
	{
		m_onClickCloseBtn.Add = OnClickClose;
		m_onClickMask.Add = OnClickClose;
	}

	public override void Destroy()
	{
		m_onClickCloseBtn.Remove = OnClickClose;
		m_onClickMask.Remove = OnClickClose;
		base.Destroy();
	}

	public override void OnPreOpen()
	{
		if (options != null)
		{
			if (options is PageCommonIntroductionNewParams)
			{
				if (options is PageCommonIntroductionNewParams pageCommonIntroductionNewParams)
				{
					m_groupId = pageCommonIntroductionNewParams.groupId;
				}
			}
			else if (options is LuaUIOptions luaUIOptions)
			{
				m_groupId = luaUIOptions.Get<int>("groupId");
			}
		}
		GameAudioManager.PlaySound("Play_SFX_System_UI_General_Frame_Open");
		introductionList = TDBaseTable<TDIntroductionTable, TDIntroduction, int>.GetInstance().GetTDIntroductions(m_groupId);
		RefreshPage();
	}

	public override void OnClose()
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_General_Frame_Close");
		base.OnClose();
	}

	private void RefreshPage()
	{
		TDIntroduction tDIntroduction = introductionList.get_Item(currentIndex);
		m_desc.Value = tDIntroduction.content.value;
		m_title.Value = tDIntroduction.title.value;
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}
}
