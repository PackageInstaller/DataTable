using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellAccessoryQuality : UIModule
{
	protected const string TXT_QUALITY = "TXT_quality";

	protected const string CELL_ACCESSORY_QUALITY = "cellAccessoryQuality";

	protected const string ACTIVE_SELF = "active_self";

	protected LTextMeshProUGUIBinderWrap<string> m_txtQuality;

	protected LImageBinderWrap<string> m_cellAccessoryQuality;

	protected GameObjectBinderWrapBool m_activeSelf;

	private List<string> m_listQualityPath = new List<string> { "UI/Atlas/AccessoryStrength/tex_soulessence_decompose_equip_gary01.png", "UI/Atlas/AccessoryStrength/tex_soulessence_decompose_equip_green01.png", "UI/Atlas/AccessoryStrength/tex_soulessence_decompose_equip_blue01.png", "UI/Atlas/AccessoryStrength/tex_soulessence_decompose_equip_purple01.png", "UI/Atlas/AccessoryStrength/tex_soulessence_decompose_equip_gold01.png" };

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtQuality = new LTextMeshProUGUIBinderWrap<string>("TXT_quality", bind);
		m_cellAccessoryQuality = new LImageBinderWrap<string>("cellAccessoryQuality", bind);
		m_activeSelf = new GameObjectBinderWrapBool("active_self", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(int quality)
	{
		if (quality > 0 && quality <= m_listQualityPath.Count)
		{
			m_activeSelf.Value = true;
			m_txtQuality.Value = TDBaseTable<TDAccessoryQualityTable, TDAccessoryQuality, int>.GetData(quality).name.ToString();
			m_cellAccessoryQuality.Value = m_listQualityPath.get_Item(quality - 1);
		}
		else
		{
			m_activeSelf.Value = false;
		}
	}
}
