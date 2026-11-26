using Azur.Gameplay.Table;

namespace Azur.Gameplay.UI;

public class CellRogueAttr : UIModule
{
	private const string IMG_ATTR = "img_attr";

	private const string TXT_ATTR_DES = "txt_attrDes";

	private LImageBinderWrap<string> m_imgAttr;

	private LTextMeshProUGUIBinderWrap<string> m_txtAttrDes;

	private CellRogueAttrOptions m_params;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgAttr = new LImageBinderWrap<string>("img_attr", bind);
		m_txtAttrDes = new LTextMeshProUGUIBinderWrap<string>("txt_attrDes", bind);
	}

	public override void Created()
	{
		InitUIEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	private void InitUIEvents()
	{
	}

	public void RefreshByData(CellRogueAttrOptions param)
	{
		m_params = param;
		RefreshUI();
	}

	private void RefreshUI()
	{
		TDBattleInfo data = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(m_params.attrId);
		if (!(data == default(TDBattleInfo)))
		{
			m_imgAttr.Value = data.icon[0];
			string value = data.name.value;
			m_txtAttrDes.Value = $"{value}+{m_params.buffValue}";
		}
	}
}
