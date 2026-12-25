using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TreasureBoxDecomposedItemUIController : UIControllerBase
{
	private ItemInfo m_decomposedItem;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIcon;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCount;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBtn.AddClickListener(OnItemClick);
	}

	public void FillInfo(ItemInfo p1)
	{
		m_decomposedItem = p1;
		UIUtility.SetItemIcon(m_itemIcon, p1.ItemId, p1.ItemType);
		m_itemCount.SetTextSafely(p1.Count.ToString());
	}

	private void OnItemClick()
	{
		if (m_decomposedItem != null)
		{
			CommonUITask.Instance.ShowItemDescView(m_decomposedItem.ItemType, m_decomposedItem.ItemId, gameObject);
		}
	}
}
