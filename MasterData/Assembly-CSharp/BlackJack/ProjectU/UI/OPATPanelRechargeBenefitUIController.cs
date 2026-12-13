using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelRechargeBenefitUIController : OPATPanelBaseUIController
{
	private UIGraphicGrayComponent m_getGrey;

	private ButtonEx m_getBtn;

	private Text m_moneyTxt;

	private Text m_voucherTxt;

	private Text m_crystalTxt;

	private Transform m_itemGroup;

	private Toggle m_toggle;

	private List<ItemInfo> m_tempList = new List<ItemInfo>();

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		if (_1 != null && _1 is LBRechargeBenefitOperationalActivityBase lBRechargeBenefitOperationalActivityBase && lBRechargeBenefitOperationalActivityBase._0024ydc() is RechargeBenefitOperationActivityInfo { LinkInfo: not null } rechargeBenefitOperationActivityInfo)
		{
			m_moneyTxt.text = rechargeBenefitOperationActivityInfo.LinkInfo.RechargeMoneyCount.ToString();
			m_voucherTxt.text = GetVoucherCount(rechargeBenefitOperationActivityInfo.LinkInfo.Rewards).ToString();
			m_crystalTxt.text = GetCrystalCount(rechargeBenefitOperationActivityInfo.LinkInfo.Rewards).ToString();
			m_tempList.Clear();
			m_tempList.AddRange(rechargeBenefitOperationActivityInfo.LinkInfo.Rewards);
			SortItems(m_tempList);
			OperateActivityUIUtil.SetItemGroup(m_itemGroup, m_tempList);
			UpdateBtn(m_toggle.isOn);
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_getBtn = transform.Find("GetButton").GetComponent<ButtonEx>();
		m_getGrey = m_getBtn.GetComponent<UIGraphicGrayComponent>();
		m_getBtn.onClick.AddListener(OnGetBtnClick);
		m_crystalTxt = transform.Find("GetDescGroup/ValueText3").GetComponent<Text>();
		m_moneyTxt = transform.Find("ValueText1").GetComponent<Text>();
		m_voucherTxt = transform.Find("GetDescGroup/ValueText2").GetComponent<Text>();
		m_itemGroup = transform.Find("ItemListScrollView/Viewport/Content");
		m_toggle = transform.Find("Toggle").GetComponent<Toggle>();
		m_toggle.onValueChanged.AddListener(UpdateBtn);
	}

	private void UpdateBtn(bool _1)
	{
		LBRechargeBenefitOperationalActivityBase lBRechargeBenefitOperationalActivityBase = ((ActivityInfo != null) ? (ActivityInfo as LBRechargeBenefitOperationalActivityBase) : null);
		RechargeBenefitOperationActivityInfo rechargeBenefitOperationActivityInfo = ((lBRechargeBenefitOperationalActivityBase != null && lBRechargeBenefitOperationalActivityBase._0024ydc() != null) ? (lBRechargeBenefitOperationalActivityBase._0024ydc() as RechargeBenefitOperationActivityInfo) : null);
		bool flag = rechargeBenefitOperationActivityInfo != null && rechargeBenefitOperationActivityInfo.LinkInfo != null && rechargeBenefitOperationActivityInfo.LinkInfo.IsCanGet;
		m_getBtn.interactable = m_toggle.isOn & flag;
		m_getGrey.SetGrayState(!m_getBtn.interactable);
		Transform transform = m_getBtn.transform.Find("Text");
		if (null != transform)
		{
			transform.GetComponent<Text>().text = (flag ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_GetBtnText) : ConfigDataUtils._0024nGb(StringTableId.StringTableId_GotBtnText));
		}
	}

	private void SortItems(List<ItemInfo> _1)
	{
		if (_1 == null || _1.Count < 2)
		{
			return;
		}
		_1.Sort((ItemInfo itemInfo, ItemInfo itemInfo2) =>
		{
			if (itemInfo.ItemType == itemInfo2.ItemType)
			{
				if (itemInfo.ItemId != itemInfo2.ItemId)
				{
					return itemInfo2.ItemId - itemInfo.ItemId;
				}
				return itemInfo2.Count - itemInfo.Count;
			}
			if (itemInfo.ItemType == ItemType.ItemType_Currency)
			{
				return -1;
			}
			return (itemInfo2.ItemType == ItemType.ItemType_Currency) ? 1 : 0;
		});
	}

	private int GetVoucherCount(List<ItemInfo> _1)
	{
		int num = 0;
		if (_1 == null)
		{
			return num;
		}
		foreach (ItemInfo item in _1)
		{
			if (item.ItemType == ItemType.ItemType_Voucher)
			{
				int num2 = ConfigDataLoader.Instance.GetConfigDataVoucherInfo(item.ItemId).Amount / 100;
				num += num2 * item.Count;
			}
		}
		return num;
	}

	private int GetCrystalCount(List<ItemInfo> _1)
	{
		int num = 0;
		if (_1 == null)
		{
			return num;
		}
		foreach (ItemInfo item in _1)
		{
			if (item.ItemType == ItemType.ItemType_Currency && item.ItemId == 2)
			{
				num += item.Count;
			}
		}
		return num;
	}

	protected void OnGetBtnClick()
	{
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, null);
		}
	}
}
