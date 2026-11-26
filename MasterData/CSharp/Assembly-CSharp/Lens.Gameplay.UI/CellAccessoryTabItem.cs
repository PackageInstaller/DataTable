using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellAccessoryTabItem : UIModule
{
	protected const string IMG_ICON_ON = "img_iconOn";

	protected const string TXT_NAME_EN = "txt_nameEn";

	protected const string ACTIVE_LINE = "active_line";

	protected const string IMG_ICON_OFF = "img_iconOff";

	protected LImageBinderWrap<string> m_imgIconOn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameEn;

	protected GameObjectBinderWrapBool m_activeLine;

	protected LImageBinderWrap<string> m_imgIconOff;

	public int m_tabId = -1;

	public int m_index = -1;

	private const int ALLTAB = 99999999;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIconOn = new LImageBinderWrap<string>("img_iconOn", bind);
		m_txtNameEn = new LTextMeshProUGUIBinderWrap<string>("txt_nameEn", bind);
		m_activeLine = new GameObjectBinderWrapBool("active_line", bind);
		m_imgIconOff = new LImageBinderWrap<string>("img_iconOff", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(int TabId, int index, bool bLast)
	{
		m_tabId = TabId;
		m_index = index;
		m_activeLine.Value = !bLast;
		if (m_tabId == 99999999)
		{
			m_txtNameEn.Value = "BUTE";
			m_imgIconOn.Value = "UI/Icon/ResType/tex_sidebar_btn_quanbu.png";
			m_imgIconOff.Value = "UI/Icon/ResType/tex_sidebar_btn_quanbu.png";
		}
		else
		{
			_ = TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetData(m_tabId).name.value;
			m_txtNameEn.Value = "BUTE";
			m_imgIconOn.Value = TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetData(m_tabId).icon[0];
			m_imgIconOff.Value = TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetData(m_tabId).icon[0];
		}
	}
}
