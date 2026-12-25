using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameRandomStoreCurrencyUIController : UIControllerBase
{
	public ConfigDataItemInfo m_itemConfig;

	[AutoBind("./CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_coinIcon;

	[AutoBind("./ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickAreaButton;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	public void InitItem(int p1)
	{
		m_itemConfig = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (m_itemConfig != null)
		{
			UIUtility.SetItemIcon(m_coinIcon, m_itemConfig.ID, m_itemConfig.ItemType);
		}
		UpdateView();
	}

	public void UpdateView()
	{
		m_valueText.text = GameStaticVar.gamePlayer._0024Sud(m_itemConfig.ID, m_itemConfig.ItemType).ToString();
	}
}
