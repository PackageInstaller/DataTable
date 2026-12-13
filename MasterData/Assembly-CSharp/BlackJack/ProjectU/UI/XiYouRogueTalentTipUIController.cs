using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueTalentTipUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./PopUpGroup/MiddleGroup/ItemPrefab/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./PopUpGroup/MiddleGroup/TextScrollView/ViewPort/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./PopUpGroup/DownGroup/ValueGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currencyText;

	[AutoBind("./PopUpGroup/DownGroup/ValueGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyImage;

	[AutoBind("./PopUpGroup/MiddleGroup/ItemPrefab/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./PopUpGroup/DownGroup/ActivateButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_activeButton;

	[AutoBind("./PopUpGroup/DownGroup/ActivateButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_activeButtonStateCtrl;

	[AutoBind("./PopUpGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BgButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBgButton;

	[AutoBind("./PopUpGroup/DownGroup/ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_valueRoot;

	[AutoBind("./PopUpGroup/UpGroup/LineImage1/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	public void ShowOrCloseTip(bool _1, bool _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", _1);
	}

	public void UpdateTip(int _1)
	{
		ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(_1);
		ConfigDataXiyouFacultyGroupInfo configDataXiyouFacultyGroupInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyGroupInfo(configDataXiyouFacultyInfo.GroupId);
		m_image.sprite = AssetUtility.GetSprite(configDataXiyouFacultyInfo.Icon);
		m_nameText.text = configDataXiyouFacultyInfo.Name;
		m_descText.text = configDataXiyouFacultyInfo.Desc;
		ItemInfo itemInfo = ((configDataXiyouFacultyInfo.NeedItems.Count > 0) ? configDataXiyouFacultyInfo.NeedItems.get_Item(0) : null);
		m_titleText.SetTextSafely(configDataXiyouFacultyGroupInfo.Name);
		int _2 = 0;
		GameStaticVar.gamePlayer._0024PZD(_1, out _2);
		bool flag = _2 == 14580;
		if (itemInfo != null && !flag)
		{
			m_valueRoot.SetActiveSafely(_1: true);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
			m_currencyImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			long num = ((configDataItemInfo.ItemType == ItemType.ItemType_Currency) ? GameStaticVar.gamePlayer._0024BeD((CurrencyType)configDataItemInfo.ID) : GameStaticVar.gamePlayer._0024MOd(configDataItemInfo.ID, configDataItemInfo.ItemType));
			m_currencyText.text = $"{num}/{itemInfo.Count.ToString()}";
			m_activeButtonStateCtrl.SetToUIStateExtra((num >= itemInfo.Count) ? "Normal" : "Gray");
		}
		else
		{
			m_valueRoot.SetActiveSafely(_1: false);
			m_activeButtonStateCtrl.SetToUIStateExtra("Normal");
		}
		m_activeButton.SetActiveSafely(!flag);
	}
}
