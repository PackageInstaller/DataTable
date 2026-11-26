using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageAbbysTips")]
public class pageAbbysTips : Page, IEscSystem, IUISystem
{
	private const string BTN_CLOSE = "btn_close";

	private const string TXT_TITLE = "txt_title";

	private const string TXT_CONTENT = "txt_content";

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtContent;

	private AbbysStore m_abbysStore;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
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
	}

	private void InitFields()
	{
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
	}

	private void InitUIEvents()
	{
		m_btnClose.Add = ClosePage;
	}

	public void OnEsc()
	{
		ClosePage();
	}

	private void ClosePage()
	{
		UIManager.Close(name, null, () =>
		{
			TDAbbysTime rotateModeTimeCfg = m_abbysStore.GetRotateModeTimeCfg();
			if (!(rotateModeTimeCfg == null) && rotateModeTimeCfg.id != 0 && !GameUtil.GetLocalBoolValue("HAS_SHOWED_BUFF" + rotateModeTimeCfg.id) && !m_abbysStore.IsBrowsedRoattionMode)
			{
				int buff = rotateModeTimeCfg.buff;
				UIManager.Open<pageAbbysBuffInfoRotation>(new pageAbbysBuffInfoOption
				{
					buffId = buff
				});
				m_abbysStore.IsBrowsedRoattionMode = true;
				m_abbysStore.RegistRotationReddot();
			}
		});
	}

	private void RefreshUI()
	{
		if (options is pageAbbysTipsOptions pageAbbysTipsOptions2)
		{
			m_txtTitle.Value = pageAbbysTipsOptions2.title;
			m_txtContent.Value = pageAbbysTipsOptions2.content;
		}
	}
}
