using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class cellAccSet : UIModule
{
	protected const string TXT_SET_NAME = "txt_setName";

	protected const string TXT_SET_DESC = "txt_setDesc";

	protected LTextMeshProUGUIBinderWrap<string> m_txtSetName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSetDesc;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtSetName = new LTextMeshProUGUIBinderWrap<string>("txt_setName", bind);
		m_txtSetDesc = new LTextMeshProUGUIBinderWrap<string>("txt_setDesc", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(cellAccSetOptions row)
	{
		m_txtSetName.Value = row.SetName;
		m_txtSetDesc.Value = row.SkillDesc;
	}
}
