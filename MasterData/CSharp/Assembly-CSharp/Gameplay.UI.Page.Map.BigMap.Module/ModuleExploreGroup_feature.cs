using Azur.Gameplay.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleExploreGroup_feature : UIModule
{
	private const string TOGGLE_FINISH = "toggle_finish";

	private const string TXT_NAME_ON = "txt_nameOn";

	private const string TXT_NAME_OFF = "txt_nameOff";

	private const string LIST_DETAIL = "list_detail";

	private LToggleBinderWrapBool m_toggleFinish;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOn;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOff;

	private LListBinderModuleWrap<CellExploreDetail> m_listDetail;

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleFinish = new LToggleBinderWrapBool("toggle_finish", bind);
		m_txtNameOn = new LTextMeshProUGUIBinderWrap<string>("txt_nameOn", bind);
		m_txtNameOff = new LTextMeshProUGUIBinderWrap<string>("txt_nameOff", bind);
		m_listDetail = new LListBinderModuleWrap<CellExploreDetail>("list_detail", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listDetail.Dispose();
	}

	public override void Created()
	{
	}
}
