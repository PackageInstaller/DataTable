using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AccessoryDescUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	private InstanceBagItem m_accessoryIns;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_bGBlackImage;

	[AutoBind("./Detail/BGImages/BottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/BGImages/BottomGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_confirmButton;

	[AutoBind("./Detail/BGImages/BottomGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_confirmButtonStateCtrl;

	[AutoBind("./Detail/TitleGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Detail/BGImages/WhiteImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	[AutoBind("./Detail/BGImages/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy;

	[AutoBind("./Detail/EquipGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_equipGroup;

	[AutoBind("./Detail/EquipGroup/LimitGroup/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_iconGroup;

	[AutoBind("./Detail/EquipGroup/RecommendButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_recommendButton;

	public event Action<InstanceBagItem> EventOnConfirmBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null);
		m_bGBlackImage.SetActiveSafely(p2: false);
		m_confirmButton.onClick.AddListener(OnConfirmBtnClick);
	}

	public void ShowView(InstanceBagItem p1, bool p2, bool p3 = true)
	{
		m_accessoryIns = p1;
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		m_stateCtrl.SetToUIStateExtra(p2 ? "ConfirmButton" : "Equiped");
		if (p2)
		{
			m_confirmButtonStateCtrl.SetToUIStateExtra(p3 ? "Normal" : "Gray");
		}
		m_recommendButton.SetActiveSafely(p2: false);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataEnchantmentScrollInfo(p1.m_itemId);
		if (configDataEnchantmentScrollInfo == null)
		{
			return;
		}
		m_itemCtrl.SetItemInfo(ItemType.ItemType_EnchantmentScroll, p1.m_itemId, "", p4: false);
		m_descText.text = ConfigDataUtils._0024Shb(configDataEnchantmentScrollInfo.DescStrKey);
		m_nameText.text = ConfigDataUtils._0024Shb(configDataEnchantmentScrollInfo.NameStrKey);
		if (configDataEnchantmentScrollInfo.Careers.Count > m_iconGroup.childCount)
		{
			m_equipGroup.SetToUIStateExtra("All");
			return;
		}
		m_equipGroup.SetToUIStateExtra("Limit");
		for (int i = 0; i < m_iconGroup.childCount; i++)
		{
			Transform child = m_iconGroup.GetChild(i);
			if (i >= configDataEnchantmentScrollInfo.Careers.Count)
			{
				child.SetActiveSafely(p2: false);
				continue;
			}
			child.SetActiveSafely(p2: true);
			Transform child2 = child.GetChild(0);
			if (child2 == null)
			{
				continue;
			}
			Image component = child2.GetComponent<Image>();
			if (!(component == null))
			{
				ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(configDataEnchantmentScrollInfo.Careers.get_Item(i));
				if (careerShowInfo != null && !string.IsNullOrEmpty(careerShowInfo.CareerImg))
				{
					component.SetSpriteSafely(AssetUtility.GetSprite(careerShowInfo.CareerImg));
				}
			}
		}
	}

	public void HideView(bool p1 = true)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p1, p3: false, (bool flag) =>
		{
			m_mainStateCtrl.SetActiveSafely(p2: false);
		});
	}

	private void OnConfirmBtnClick()
	{
		if (EventOnConfirmBtnClick != null)
		{
			EventOnConfirmBtnClick(m_accessoryIns);
		}
	}
}
