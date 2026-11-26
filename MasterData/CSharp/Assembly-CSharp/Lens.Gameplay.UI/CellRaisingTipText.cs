using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellRaisingTipText : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_DESC = "txt_desc";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
	}

	public override void Created()
	{
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (options is CellRaisingTipTextParams cellRaisingTipTextParams)
		{
			m_txtName.Value = cellRaisingTipTextParams.txtTitle;
			m_txtDesc.Value = cellRaisingTipTextParams.txtDesc;
		}
	}

	public void Init(string name, string desc)
	{
		m_txtName.Value = name;
		m_txtDesc.Value = desc;
	}
}
