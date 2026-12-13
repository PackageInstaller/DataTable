using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WishJewelryRewardRecordItemUIController : UIControllerBase
{
	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./DescText (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	public void UpdateItem(WishJewelrySelectRecordInfo _1)
	{
		ConfigDataWishJewelryItemInfo configDataWishJewelryItemInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryItemInfo(_1.WishJewelryItemId);
		ConfigDataWishJewelryGroupInfo configDataWishJewelryGroupInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryGroupInfo(_1.GroupId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataWishJewelryItemInfo.Items.get_Item(0).ItemId);
		string arg = (configDataWishJewelryGroupInfo.IsRare ? $"<color=#F16C24>{configDataItemInfo.ItemName}</color>" : configDataItemInfo.ItemName);
		m_nameText.SetTextSafely($"{arg}x{configDataWishJewelryItemInfo.Items.get_Item(0).Count}");
		m_timeText.SetTextSafely(_1.SelectedTime.ToString("yyyy-M-d HH:mm:ss"));
	}
}
