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

	public void Show(int _1, ItemType _1, int _1)
	{
		m_itemId = _1;
		m_itemType = _1;
		m_suHunItemIcon.sprite = AssetUtility.GetSprite(UIUtility.GetItemIcon(_1, _1));
		m_suHunItemNum.text = _1.ToString();
	}

	private void TipButtonClick()
	{
		CommonItemIconUIController.ShowDefaultItemClickDesc(m_itemType, m_itemId, gameObject);
	}
}
