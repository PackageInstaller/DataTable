using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoSoulChangeGridUICtrl : UIControllerBase
{
	private FaBaoSlotIconUIController m_itemCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./TitleGroup/QualityGroup/Font", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_font;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	public void ShowItem(FaBaoLinbaoHandBookInfo _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.LinbaoId);
		ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(_1.LinbaoId);
		UIUtility.SetRareImg(m_font, configDataItemInfo.Rarity);
		m_font.SetActiveSafely(_1: false);
		m_text.text = ConfigDataUtils._0024MGb(configDataItemInfo.ItemDescStrKey);
		m_nameText.text = ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey);
		m_itemCtrl.ShowItem(_1, configDataFaBaoLinbaoInfo);
	}

	public void ShowNoneState()
	{
		m_font.SetActiveSafely(_1: false);
		m_text.text = "";
		m_nameText.text = "";
		m_itemCtrl.ShowAddState();
	}

	protected override void OnBindFiledsCompleted()
	{
		m_itemCtrl = FaBaoSlotIconUIController.CreateItemIcon(m_itemDummy.transform);
	}
}
