using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageRogueSkillUpTips")]
public class PageRogueSkillUpTips : Page, IEscSystem, IUISystem
{
	private const string BTN_CLOSE = "btn_close";

	private const string BTN_CANCEL = "btn_cancel";

	private const string BTN_CONFIRM = "btn_confirm";

	private const string TXT_RETURN_NUM = "txt_returnNum";

	private const string TXT_TITLE = "txt_title";

	private const string TXT_CONTENT = "txt_content";

	private const string TXT_TIPS = "txt_tips";

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LButtonBinderWrap<UnityAction> m_btnCancel;

	private LButtonBinderWrap<UnityAction> m_btnConfirm;

	private LTextMeshProUGUIBinderWrap<string> m_txtReturnNum;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtContent;

	private LTextMeshProUGUIBinderWrap<string> m_txtTips;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_btnCancel = new LButtonBinderWrap<UnityAction>("btn_cancel", bind);
		m_btnConfirm = new LButtonBinderWrap<UnityAction>("btn_confirm", bind);
		m_txtReturnNum = new LTextMeshProUGUIBinderWrap<string>("txt_returnNum", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txt_tips", bind);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RefreshOptions();
		RefreshUI();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void Created()
	{
		InitFields();
		InitUIEvents();
		InitUIShow();
	}

	private void InitFields()
	{
	}

	private void OnClickEnsure()
	{
		if (AzurWorld.rogueMgr.rogueGlobalData.rogueSkillData.GetCurUnlockedSkillCount() <= 0)
		{
			string value = TDWordsTable.GetValue("ui_rogue_skill_reset_unable");
			if (!string.IsNullOrEmpty(value))
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(value);
			}
		}
		else
		{
			AzurWorld.rogueMgr.netReq.ReqResetRogueSkill();
			ClosePage();
		}
	}

	private void InitUIEvents()
	{
		m_btnClose.Add = ClosePage;
		m_btnCancel.Add = ClosePage;
		m_btnConfirm.Add = OnClickEnsure;
	}

	private void InitUIShow()
	{
		m_txtTitle.Value = TDWordsTable.GetValue("ui_rogue_skill_reset_title");
		m_txtContent.Value = TDWordsTable.GetValue("ui_rogue_skill_reset_description1");
		m_txtTips.Value = TDWordsTable.GetValue("ui_rogue_skill_reset_description2");
	}

	public void OnEsc()
	{
		ClosePage();
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	private void RefreshOptions()
	{
		_ = options is PageRogueSkillUpTipsOptions;
	}

	private void RefreshUI()
	{
		int curUsePointCount = AzurWorld.rogueMgr.rogueGlobalData.rogueSkillData.GetCurUsePointCount();
		m_txtReturnNum.Value = curUsePointCount.ToString();
	}
}
