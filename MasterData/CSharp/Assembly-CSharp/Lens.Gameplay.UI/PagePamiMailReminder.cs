using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pagePamiMailReminder")]
public class PagePamiMailReminder : Page
{
	private const string ON_CLOSE = "onClick_close";

	private const string ON_DETAIL = "onClick_detail";

	private const string TXT_NAME = "txtName";

	private const string TXT_TITLE = "txtTitleName";

	protected ActionBinderWrap p_clickClose;

	protected ActionBinderWrap p_clickDetail;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitleName;

	private const int KIBO_GROUP_ID = 201;

	public override void BindComponent()
	{
		base.BindComponent();
		p_clickClose = new ActionBinderWrap("onClick_close", bind);
		p_clickDetail = new ActionBinderWrap("onClick_detail", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txtName", bind);
		m_txtTitleName = new LTextMeshProUGUIBinderWrap<string>("txtTitleName", bind);
	}

	public override void Created()
	{
		p_clickDetail += new UnityAction(ClickDetail);
		p_clickClose += new UnityAction(Close);
	}

	public override void Destroy()
	{
		p_clickDetail -= new UnityAction(ClickDetail);
		p_clickClose -= new UnityAction(Close);
		base.Destroy();
	}

	public override void OnPreOpen()
	{
		AudioManager.Play("Play_SFX_System_UI_PamiPost_Mail_Open_GetTask");
	}

	public override void OnOpen()
	{
		TDWords data = TDWordsTable.GetData("ui_pamiletter_reminder_title");
		if (data != null)
		{
			m_txtTitleName.Value = data.words.value;
		}
		data = TDWordsTable.GetData("ui_pamiletter_reminder_text");
		if (data != null)
		{
			m_txtName.Value = data.words.value;
		}
	}

	public void ClickDetail()
	{
		Close();
		CommonUIOptions<int> commonUIOptions = ClassManager.Get<CommonUIOptions<int>>();
		commonUIOptions.value = 201;
		UIManager.Open<PagePamiMailView>(commonUIOptions);
	}

	public void Close()
	{
		UIManager.Close<PagePamiMailReminder>();
	}
}
