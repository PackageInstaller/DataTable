using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class CellPetEggAffixItem : UIModule
{
	private const string TXT_AFFIX_NAME = "txt_affixName";

	private const string TXT_AFFIX_DES = "txt_affixDes";

	private const string IMG_ICON = "img_icon";

	private LTextMeshProUGUIBinderWrap<string> m_txtAffixName;

	private LTextMeshProUGUIBinderWrap<string> m_txtAffixDes;

	private LImageBinderWrap<string> m_imgIcon;

	private const string TXT_NAME_FONTSIZE = "txt_name_color";

	private LTextMeshProUGUI m_txtNameColor;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtNameColor = bind.GetComponent<LTextMeshProUGUI>("txt_name_color");
		m_txtAffixName = new LTextMeshProUGUIBinderWrap<string>("txt_affixName", bind);
		m_txtAffixDes = new LTextMeshProUGUIBinderWrap<string>("txt_affixDes", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(uint affixId)
	{
		TDEggAffix data = TDBaseTable<TDEggAffixTable, TDEggAffix, int>.GetData((int)affixId);
		m_txtAffixName.Value = data.affixname.value;
		m_txtAffixDes.Value = data.affixtxt.value;
		if (data.affixicon.Length != 0)
		{
			m_imgIcon.Value = data.affixicon[0];
		}
	}
}
