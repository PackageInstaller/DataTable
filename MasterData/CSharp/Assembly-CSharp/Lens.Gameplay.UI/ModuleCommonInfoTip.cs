using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleCommonInfoTip : UIModule
{
	protected const string BTN_CLOSE = "btn_close";

	protected const string TXT_TITLE = "txt_title";

	protected const string TXT_CONTENT = "txt_content";

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtContent;

	private static string DEFAULT_TXT_TITLE => TDWordsTable.GetValue("notice_title_hint");

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
	}

	public override void Created()
	{
		InitDefaultInfo();
	}

	public override void OnOpen()
	{
		m_btnClose.Add = OnClickClose;
	}

	public override void OnShow()
	{
	}

	public override void OnClose()
	{
	}

	public void InitModule(CommonInfoTipParams param = null)
	{
		if (param == null)
		{
			InitDefaultInfo();
			return;
		}
		m_txtTitle.Value = (string.IsNullOrEmpty(param.Title) ? DEFAULT_TXT_TITLE : param.Title);
		m_txtContent.Value = param.Content ?? string.Empty;
	}

	private void InitDefaultInfo()
	{
		m_txtTitle.Value = DEFAULT_TXT_TITLE;
		m_txtContent.Value = string.Empty;
	}

	private void OnClickClose()
	{
		Emit(EModuleCommonInfoTipEvent.ClickClose);
	}
}
