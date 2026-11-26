using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using XLua;

namespace Lens.Gameplay.UI;

public class CellCurrency : UIModule
{
	private const string TXT_NUM = "txt_num";

	private const string IMG_ICON = "img_icon";

	private const string BTN_ADD = "btn_add";

	public LTextMeshProUGUI m_txt_num;

	public LImage m_img_icon;

	public LButton m_btn_add;

	public LButton m_btn_Icon;

	private int m_id;

	private int m_num;

	private bool m_isRogueInside;

	public override void Created()
	{
		m_txt_num = bind.GetComponent<LTextMeshProUGUI>("txt_num");
		m_img_icon = bind.GetComponent<LImage>("img_icon");
		m_btn_add = bind.GetComponent<LButton>("btn_add");
		m_btn_Icon = m_img_icon.GetComponent<LButton>();
		m_btn_Icon.onClick.AddListener(() =>
		{
			LuaTable table = LuaShitManager.GetTable("L_ItemTplManager");
			if (m_isRogueInside)
			{
				table.DoAction("showInfoTipRogueInside", 10, m_id, m_isRogueInside, m_num);
			}
			else
			{
				table.DoAction("showInfoTip", 10, m_id);
			}
		});
	}

	public void SetCurrency(int id, int num, bool isRogueInside = false)
	{
		m_id = id;
		m_num = num;
		m_isRogueInside = isRogueInside;
		TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(id);
		if (data != null)
		{
			m_img_icon.LoadSprite(data.iconSmall[0]);
		}
		m_txt_num.text = num.ToString();
		m_btn_add.gameObject.SetActive(value: false);
	}
}
