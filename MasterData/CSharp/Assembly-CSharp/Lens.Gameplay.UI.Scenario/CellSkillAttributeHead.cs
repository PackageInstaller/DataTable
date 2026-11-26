using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI.Scenario;

public class CellSkillAttributeHead : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string TXT_VALUE = "txt_value";

	protected const string TXT_TITLE = "txt_title";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtValue;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	public int AttributeID { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtValue = new LTextMeshProUGUIBinderWrap<string>("txt_value", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
	}

	public override void Created()
	{
	}

	public void SetAttribute(int attributeID)
	{
		TDGameEventsCulAttr data = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetData(attributeID);
		if (!(data == null))
		{
			AttributeID = attributeID;
			AzurWorld.scenarioManager.RuntimeData.attributeValue.TryGetValue(attributeID, out var value);
			m_imgIcon.Value = ((data.icon.Length > 1) ? data.icon[1] : string.Empty);
			m_txtTitle.Value = data.name.value;
			m_txtValue.Value = value.ToString();
		}
	}

	public void SetValue(int value)
	{
		m_txtValue.Value = value.ToString();
	}
}
