using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellRogueInsideAttr : UIModule
{
	private const string IMG_ICON = "img_icon";

	private const string TXT_ATTRIBUTE_BONUS = "txt_attributeBonus";

	private const string TXT_NAME = "txt_name";

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtAttributeBonus;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtAttributeBonus = new LTextMeshProUGUIBinderWrap<string>("txt_attributeBonus", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
	}

	public override void Created()
	{
	}

	public void RefreshAttr(RogueItemBattleAttribute attr)
	{
		TDBattleInfo data = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(attr.Id);
		m_imgIcon.Value = data.icon[0];
		if (attr.isRatio == 0)
		{
			m_txtAttributeBonus.Value = "+" + attr.Value;
		}
		else
		{
			m_txtAttributeBonus.Value = "+" + (float)attr.Value / 100f + "%";
		}
		m_txtName.Value = data.name.value;
	}
}
