using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionStyleSelectBufItemUIController : UIControllerBase
{
	private int m_bufId;

	private CommonItemIconUIController m_itemCtrl;

	private CommonItemIconUIController m_relateItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./CiTiaoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propStateCtrl;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_selectObj;

	[AutoBind("./ItemGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./ItemGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bufName;

	[AutoBind("./DescScrollView/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_bufDesc;

	[AutoBind("./ItemGroup/LianGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_relateGroup;

	[AutoBind("./ItemGroup/LianGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_relatelv;

	[AutoBind("./ItemGroup/LianGroup/CommonItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_relateItemDummy;

	[AutoBind("./ItemGroup/WeiJieGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_weiJieCtrl;

	[AutoBind("./ItemGroup/WeiJieGroup/WeiJie/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lv;

	[AutoBind("./ItemGroup/WeiJieGroup/WeiJie1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lvUp1;

	[AutoBind("./ItemGroup/WeiJieGroup/WeiJie1/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lvUp2;

	public void Init(Action<int> p1)
	{
		m_itemCtrl = m_itemDummy.GetComponentInChildren<CommonItemIconUIController>();
		if (null == m_itemCtrl)
		{
			m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemDummy.transform, p2: false, p3: false);
		}
		m_btn.onClick.AddListener(() =>
		{
			p1(m_bufId);
		});
		m_bufDesc.SetContentAutoData(new LinkClickAutoShowData(p1: true));
		m_bufDesc.NeedPassClickEvent = true;
	}

	public void UpdateItem(int p1, int p2)
	{
		m_bufId = p1;
		ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(p1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCTriditionalStyleBufInfo?.ItemId ?? 0);
		if (configDataItemInfo != null)
		{
			m_itemCtrl.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID, "", p4: false);
		}
		m_bufName.text = ((configDataItemInfo != null) ? configDataItemInfo.ItemName : string.Empty);
		m_bufDesc.text = ((configDataCTriditionalStyleBufInfo != null) ? configDataCTriditionalStyleBufInfo.BuffDesc : string.Empty);
		m_itemStateCtrl.SetToUIStateExtra(BattleCTriditionalStyleBufBagUITask.GetBufStateName(p1));
		m_weiJieCtrl.SetToUIStateExtra((configDataCTriditionalStyleBufInfo == null || configDataCTriditionalStyleBufInfo.Level == 1) ? "Normal" : "Up");
		if (configDataCTriditionalStyleBufInfo != null)
		{
			Text lv = m_lv;
			string text = (m_lvUp2.text = configDataCTriditionalStyleBufInfo.Level.ToString());
			lv.text = text;
			m_lvUp1.text = ((configDataCTriditionalStyleBufInfo.Level > 1) ? (configDataCTriditionalStyleBufInfo.Level - 1).ToString() : string.Empty);
		}
		UpdateRelateItem(p2);
		UpdateProp();
	}

	public void UpdateSelect(int p1)
	{
		m_selectObj.SetActiveSafely(p1 == m_bufId);
	}

	private void UpdateRelateItem(int p1)
	{
		ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(p1);
		m_relateGroup.SetActiveSafely(configDataCTriditionalStyleBufInfo != null);
		if (configDataCTriditionalStyleBufInfo == null)
		{
			return;
		}
		m_relatelv.text = configDataCTriditionalStyleBufInfo.Level.ToString();
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCTriditionalStyleBufInfo.ItemId);
		if (configDataItemInfo != null)
		{
			m_relateItemCtrl = m_relateItemDummy.GetComponentInChildren<CommonItemIconUIController>();
			if (null == m_relateItemCtrl)
			{
				m_relateItemCtrl = UIUtility.AttachCommonItemIconCtrl(m_relateItemDummy.transform, p2: false, p3: false);
			}
			m_relateItemCtrl.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID, "", p4: false);
		}
	}

	private void UpdateProp()
	{
		ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(m_bufId);
		if (configDataCTriditionalStyleBufInfo != null)
		{
			int num = ((!string.IsNullOrEmpty(configDataCTriditionalStyleBufInfo.PropAddDesc1)) ? 1 : 0);
			num += ((!string.IsNullOrEmpty(configDataCTriditionalStyleBufInfo.PropAddDesc2)) ? 1 : 0);
			m_propStateCtrl.SetToUIStateExtra(num switch
			{
				1 => "One", 
				0 => "None", 
				_ => "All", 
			});
			Transform child = m_propStateCtrl.transform.GetChild(0);
			Transform child2 = m_propStateCtrl.transform.GetChild(1);
			if (null != child && num > 0)
			{
				Text component = child.Find("Text").GetComponent<Text>();
				Text component2 = child.Find("Text1").GetComponent<Text>();
				component.text = configDataCTriditionalStyleBufInfo.PropName1;
				component2.text = configDataCTriditionalStyleBufInfo.PropAddDesc1;
			}
			if (null != child2 && num > 1)
			{
				Text component3 = child2.Find("Text").GetComponent<Text>();
				Text component4 = child2.Find("Text1").GetComponent<Text>();
				component3.text = configDataCTriditionalStyleBufInfo.PropName2;
				component4.text = configDataCTriditionalStyleBufInfo.PropAddDesc2;
			}
		}
	}
}
