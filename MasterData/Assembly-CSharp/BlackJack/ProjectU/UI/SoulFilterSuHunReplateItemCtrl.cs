using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulFilterSuHunReplateItemCtrl : UIControllerBase
{
	private int m_itemId;

	private ItemType m_itemType;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_suHunItemIcon;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_suHunItemTipBtn;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suHunItemNum;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_suHunItemTipBtn.onClick.AddListener(TipButtonClick);
	}

	public void Show(int p1, ItemType p2, int p3)
	{
		m_itemId = p1;
		m_itemType = p2;
		m_suHunItemIcon.sprite = AssetUtility.GetSprite(UIUtility.GetItemIcon(p1, p2));
		m_suHunItemNum.text = p3.ToString();
	}

	private void TipButtonClick()
	{
		CommonItemIconUIController.ShowDefaultItemClickDesc(m_itemType, m_itemId, gameObject);
	}
}
