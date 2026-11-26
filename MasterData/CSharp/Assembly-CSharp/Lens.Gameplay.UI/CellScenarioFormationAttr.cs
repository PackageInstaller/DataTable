using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellScenarioFormationAttr : UIModule
{
	private const string IMG_ICON = "img_icon";

	private const string TXT_NAME = "txt_name";

	private const string TXT_NUMBER = "txt_number";

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtNumber;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtNumber = new LTextMeshProUGUIBinderWrap<string>("txt_number", bind);
	}

	public override void Created()
	{
	}

	public void RefreshAttr(string icon, string name, string number)
	{
		RefreshIcon(icon);
		RefreshName(name);
		RefreshNumber(number);
	}

	private void RefreshIcon(string icon)
	{
		if (!string.IsNullOrEmpty(icon))
		{
			m_imgIcon.Value = icon;
		}
	}

	private void RefreshName(string name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			m_txtName.Value = name;
		}
	}

	private void RefreshNumber(string number)
	{
		if (!string.IsNullOrEmpty(number))
		{
			m_txtNumber.Value = number;
		}
	}
}
