using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelFirstRechargeUIController : OPATPanelBaseUIController
{
	public ButtonEx m_buyBtn;

	public UIGraphicGrayComponent m_buyGrey;

	public Transform m_itemGroup;

	public GameObject m_voucherImage;

	public GameObject m_voucherText;

	public GameObject m_buyText;

	public Text m_symbolText;

	public Text m_valueText;

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		if (_1 != null)
		{
			ActivityParam activityParam = _1._0024QIe().OperationalActivityParms.get_Item(0);
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(activityParam.P1);
			if (configDataGiftStoreItemInfo != null)
			{
				OperateActivityUIUtil.SetItemGroup(m_itemGroup, configDataGiftStoreItemInfo.Reward);
				OperationalActivityMissionStatus missionStatus = OperateActivityUIUtil.GetMissionStatus(_1, activityParam);
				bool flag = GameDoPay.HaveVoucher(configDataGiftStoreItemInfo);
				bool flag2 = missionStatus == OperationalActivityMissionStatus.Completed || missionStatus == OperationalActivityMissionStatus.GetReward;
				m_voucherImage.SetActiveSafely(flag);
				m_voucherText.SetActiveSafely(flag);
				m_buyText.SetActiveSafely(!flag);
				m_buyBtn.GetComponent<Button>().interactable = !flag2;
				m_buyGrey.SetGrayState(flag2);
			}
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_buyBtn = base.transform.Find("BuyButton").GetComponent<ButtonEx>();
		m_voucherImage = base.transform.Find("BuyButton/VoucherImage").gameObject;
		m_voucherText = base.transform.Find("BuyButton/TextGroup").gameObject;
		m_buyText = base.transform.Find("BuyButton/BuyText").gameObject;
		m_buyGrey = m_buyBtn.transform.GetComponent<UIGraphicGrayComponent>();
		m_itemGroup = base.transform.Find("ItemGroup");
		m_buyBtn.OnClick.AddListener(OnBuyBtnClick);
		Transform transform = base.transform.Find("BuyButton/SymbolText/SymbolText");
		if (transform != null)
		{
			m_symbolText = transform.GetComponent<Text>();
		}
		Transform transform2 = base.transform.Find("BuyButton/ValueText");
		if (null != transform2)
		{
			m_valueText = transform2.GetComponent<Text>();
		}
	}

	protected void OnBuyBtnClick()
	{
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, ActivityInfo._0024QIe().OperationalActivityParms.get_Item(0));
		}
	}
}
