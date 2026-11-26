using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class CellScenarioFightMainList : UIModule
{
	private const string ATTRIBUTE_ICON = "attributeIcon";

	private const string ATTRIBUTE_TXT_BASE = "attributeTxtBase";

	private const string ATTRIBUTE_TXT_ADD = "attributeTxtAdd";

	private LImage m_attributeIcon;

	private LTextMeshProUGUI m_attributeTxtBase;

	private LTextMeshProUGUI m_attributeTxtAdd;

	private int m_attrId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_attributeIcon = bind.GetComponent<LImage>("attributeIcon");
		m_attributeTxtBase = bind.GetComponent<LTextMeshProUGUI>("attributeTxtBase");
		m_attributeTxtAdd = bind.GetComponent<LTextMeshProUGUI>("attributeTxtAdd");
	}

	public override void Created()
	{
	}

	public void SetData(int attrId, int baseValue, int addValue)
	{
		m_attrId = attrId;
		TDGameEventsCulAttr data = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetData(m_attrId);
		if (data == null)
		{
			MJLog.LogError("CellScenarioFightMainList get attr config failed, attrId:{0}", m_attrId);
			return;
		}
		if (data.icon != null && data.icon.Length != 0)
		{
			m_attributeIcon.LoadSprite(data.icon[0]);
		}
		m_attributeTxtBase.text = baseValue.ToString();
		m_attributeTxtAdd.text = ((addValue >= 0) ? $"+{addValue}" : addValue.ToString());
	}

	public override void OnClose()
	{
	}
}
