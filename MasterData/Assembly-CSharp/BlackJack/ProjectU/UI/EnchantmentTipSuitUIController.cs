using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EnchantmentTipSuitUIController : UIControllerBase
{
	private bool m_isValid;

	private List<int> m_haveItemIds = new List<int>();

	private bool m_bSecondEffect;

	private Color32 m_activeCol = new Color32(123, 85, 66, byte.MaxValue);

	private Color32 m_inActiveCol = new Color32(123, 85, 66, 203);

	[AutoBind("./Detail/TitleItemTextGroup/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/TitleItemTextGroup/TitleGroup/GrayTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_grayTitleText;

	[AutoBind("./Detail/TitleItemTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleItemTextGroup;

	[AutoBind("./Detail/TitleItemTextGroup/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1;

	[AutoBind("./Detail/TitleItemTextGroup/ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item2;

	[AutoBind("./Detail/TitleItemTextGroup/ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item3;

	[AutoBind("./Detail/TitleItemTextGroup/ItemGroup/Item4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item4;

	[AutoBind("./Detail/TitleItemTextGroup/TextGroup/TextScrollView/TextViewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descContent;

	[AutoBind("./Detail/TitleItemTextGroup/TextGroup/TextScrollView/TextViewport/Content/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_descCtrl;

	[AutoBind("./Detail/TitleItemTextGroup/TextGroup/TextScrollView/TextViewport/Content/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText1;

	[AutoBind("./Detail/TitleItemTextGroup/TextGroup/TextScrollView/TextViewport/Content/TextGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_descIcon1;

	[AutoBind("./Detail/TitleItemTextGroup/TextGroup/TextScrollView/TextViewport/Content/TextGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_desc2Ctrl;

	[AutoBind("./Detail/TitleItemTextGroup/TextGroup/TextScrollView/TextViewport/Content/TextGroup2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText2;

	[AutoBind("./Detail/TitleItemTextGroup/TextGroup/TextScrollView/TextViewport/Content/TextGroup2/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_descIcon2;

	[AutoBind("./Detail/TitleItemTextGroup/TextGroup/TextScrollView/TextViewport/Content/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descObj1;

	[AutoBind("./Detail/TitleItemTextGroup/TextGroup/TextScrollView/TextViewport/Content/TextGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descObj2;

	public bool IsShow { get; private set; }

	public void ShowView(ConfigDataJewelrySuitInfo _1, int _1, StaticActor _1)
	{
		IsShow = true;
		m_isValid = false;
		m_bSecondEffect = false;
		m_haveItemIds.Clear();
		_1?._0024hhd(_1, out m_isValid, out _1, out m_haveItemIds, out m_bSecondEffect);
		gameObject.SetActiveSafely(_1: true);
		UpdateItem(_1);
		UpdateSuit(_1);
	}

	public void ShowPreviewView(int _1, List<int> _1)
	{
		ConfigDataJewelrySuitInfo configDataJewelrySuitInfo = ConfigDataLoader.Instance.GetConfigDataJewelrySuitInfo(_1);
		IsShow = true;
		m_isValid = false;
		m_bSecondEffect = false;
		m_haveItemIds.Clear();
		if (_1 == null)
		{
			m_haveItemIds.AddRange(configDataJewelrySuitInfo.Jewelries);
		}
		else
		{
			m_haveItemIds.AddRange(_1.Intersect(configDataJewelrySuitInfo.Jewelries));
		}
		if (configDataJewelrySuitInfo.JewelryNum1 <= m_haveItemIds.Count)
		{
			m_isValid = true;
		}
		if (configDataJewelrySuitInfo.HaveSecondEffect() && configDataJewelrySuitInfo.JewelryNum2 <= m_haveItemIds.Count)
		{
			m_bSecondEffect = true;
		}
		UpdateItem(configDataJewelrySuitInfo);
		UpdateSuit(configDataJewelrySuitInfo);
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(_1: false);
		IsShow = false;
	}

	private void UpdateEnchantItem(GameObject _1, ConfigDataEnchantmentScrollInfo _1, bool _1 = true)
	{
		if (_1 == null)
		{
			_1.SetActiveSafely(_1: false);
			return;
		}
		CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
		Image image = UIUtility.FindChildComponent<Image>(_1, "IconImage");
		Image image2 = UIUtility.FindChildComponent<Image>(_1, "GrayIconImage");
		Text text = UIUtility.FindChildComponent<Text>(_1, "NameText");
		Text text2 = UIUtility.FindChildComponent<Text>(_1, "GrayNameText");
		if (image == null || image2 == null || text == null || text2 == null)
		{
			Debug.LogError("in UpdateItem, get conf error!!!");
			return;
		}
		_1.SetActiveSafely(_1: true);
		image.sprite = AssetUtility.GetSprite(_1.Icon);
		text.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		image2.sprite = AssetUtility.GetSprite(_1.Icon);
		text2.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		image.SetActiveSafely(_1: false);
		image2.SetActiveSafely(_1: false);
		text.SetActiveSafely(_1: false);
		text2.SetActiveSafely(_1: false);
		component.SetToUIStateExtra(_1 ? "Normal" : "Gray");
	}

	private void UpdateItem(ConfigDataJewelrySuitInfo _1)
	{
		m_titleText.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		m_grayTitleText.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		m_titleItemTextGroup.SetToUIStateExtra(m_isValid ? "Normal" : "Inactivated");
		RepeatedField<int> jewelries = _1.Jewelries;
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = null;
		UpdateEnchantItem(m_item1, ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(jewelries.get_Item(0)), m_haveItemIds.Contains(jewelries.get_Item(0)));
		UpdateEnchantItem(m_item2, ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(jewelries.get_Item(1)), m_haveItemIds.Contains(jewelries.get_Item(1)));
		configDataEnchantmentScrollInfo = ((jewelries.Count >= 3) ? ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(jewelries.get_Item(2)) : null);
		bool flag = configDataEnchantmentScrollInfo != null && m_haveItemIds.Contains(configDataEnchantmentScrollInfo.ID);
		UpdateEnchantItem(m_item3, configDataEnchantmentScrollInfo, flag);
		configDataEnchantmentScrollInfo = ((jewelries.Count > 3) ? ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(jewelries.get_Item(3)) : null);
		flag = configDataEnchantmentScrollInfo != null && m_haveItemIds.Contains(configDataEnchantmentScrollInfo.ID);
		UpdateEnchantItem(m_item4, configDataEnchantmentScrollInfo, flag);
	}

	private void UpdateSuit(ConfigDataJewelrySuitInfo _1)
	{
		m_descText1.text = ConfigDataUtils._0024kGb(_1.Effect1NameStrKey);
		m_descObj1.SetActiveSafely(_1: true);
		m_descCtrl.SetToUIStateExtra(m_isValid ? "Normal" : "Grey");
		m_descObj2.SetActiveSafely(_1.EffectBuffId2.Count > 0);
		m_descText2.text = ConfigDataUtils._0024kGb(_1.Effect2NameStrKey);
		if (_1.EffectBuffId2.Count > 0)
		{
			m_desc2Ctrl.SetToUIStateExtra(m_bSecondEffect ? "Normal" : "Grey");
		}
		m_descContent.transform.localPosition = Vector3.one;
	}
}
