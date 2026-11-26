using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class cellSoulEssenceAttItem : UIModule
{
	private const string TXT_NAME = "txt_name";

	private const string TXT_VALUE = "txt_value";

	private const string ACTIVE_BG = "active_bg";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtValue;

	private GameObjectBinderWrapBool m_activeBg;

	private const string TXT_VALUE_FONTSIZE = "txt_value_fontsize";

	private const string TXT_NAME_FONTSIZE = "txt_name_fontsize";

	private LTextMeshProUGUI m_txtValueFontsize;

	private LTextMeshProUGUI m_txtNameFontsize;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtValueFontsize = bind.GetComponent<LTextMeshProUGUI>("txt_value_fontsize");
		m_txtNameFontsize = bind.GetComponent<LTextMeshProUGUI>("txt_name_fontsize");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtValue = new LTextMeshProUGUIBinderWrap<string>("txt_value", bind);
		m_activeBg = new GameObjectBinderWrapBool("active_bg", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(cellSoulEssenceAttItemParam data)
	{
		m_txtName.Value = data.name ?? string.Empty;
		m_txtValue.Value = data.value ?? string.Empty;
		m_activeBg.Value = data.showBg;
	}
}
