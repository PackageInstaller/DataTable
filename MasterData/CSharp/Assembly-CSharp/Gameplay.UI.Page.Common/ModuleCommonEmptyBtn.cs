using Azur.Gameplay.UI;

namespace Gameplay.UI.Page.Common;

public class ModuleCommonEmptyBtn : UIModule
{
	private const string TXT_NAME = "txt_name";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private ModuleCommonEmptyBtnParams m_params;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
	}

	public override void Created()
	{
	}

	public void SetName(string name)
	{
		m_txtName.Value = name ?? string.Empty;
	}

	public void setName(string name)
	{
		SetName(name);
	}

	public void SetData(ModuleCommonEmptyBtnParams param)
	{
		m_params = param ?? new ModuleCommonEmptyBtnParams();
		SetName(m_params.txtName);
	}

	public void setData(ModuleCommonEmptyBtnParams param)
	{
		SetData(param);
	}
}
