using Azur.Gameplay.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class CellExploreDetail : UIModule
{
	private const string TOGGLE_FINISH = "toggle_finish";

	private const string TXT_DETAIL_ON = "txt_detailOn";

	private const string TXT_NUM_ON = "txt_numOn";

	private const string TXT_DETAIL_OFF = "txt_detailOff";

	private const string TXT_NUM_OFF = "txt_numOff";

	private LToggleBinderWrapBool m_toggleFinish;

	private LTextMeshProUGUIBinderWrap<string> m_txtDetailOn;

	private LTextMeshProUGUIBinderWrap<string> m_txtNumOn;

	private LTextMeshProUGUIBinderWrap<string> m_txtDetailOff;

	private LTextMeshProUGUIBinderWrap<string> m_txtNumOff;

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleFinish = new LToggleBinderWrapBool("toggle_finish", bind);
		m_txtDetailOn = new LTextMeshProUGUIBinderWrap<string>("txt_detailOn", bind);
		m_txtNumOn = new LTextMeshProUGUIBinderWrap<string>("txt_numOn", bind);
		m_txtDetailOff = new LTextMeshProUGUIBinderWrap<string>("txt_detailOff", bind);
		m_txtNumOff = new LTextMeshProUGUIBinderWrap<string>("txt_numOff", bind);
	}

	public override void Created()
	{
	}

	public void SetDataContent(ExploreDetailCellData data, int index = -1)
	{
		if (data == null)
		{
			data = new ExploreDetailCellData();
		}
		m_toggleFinish.Value = data.toggle_finish;
		m_txtDetailOn.Value = data.txt_detailOn ?? string.Empty;
		m_txtNumOn.Value = data.txt_numOn ?? string.Empty;
		m_txtDetailOff.Value = data.txt_detailOff ?? string.Empty;
		m_txtNumOff.Value = data.txt_numOff ?? string.Empty;
	}

	public void setDataContent(ExploreDetailCellData data, int index = -1)
	{
		SetDataContent(data, index);
	}
}
