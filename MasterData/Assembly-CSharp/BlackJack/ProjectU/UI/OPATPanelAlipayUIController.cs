using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class OPATPanelAlipayUIController : OPATPanelBaseUIController
{
	public ButtonEx m_getButton;

	public ButtonEx m_buyButton;

	public override void UpdateInfo(ILBOperationalActivityBase p1)
	{
		base.UpdateInfo(p1);
		if (p1 != null)
		{
			ActivityParam activityParam = ((p1._0024Fke().OperationalActivityParms.Count > 1) ? p1._0024Fke().OperationalActivityParms.get_Item(1) : null);
			bool flag = activityParam == null || OperateActivityUIUtil.IsGiftStoreItemSellOut(activityParam.P1);
			m_buyButton.SetActiveSafely(!flag);
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_getButton = transform.Find("GetButton").GetComponent<ButtonEx>();
		m_buyButton = transform.Find("BuyButton").GetComponent<ButtonEx>();
		m_buyButton.onClick.AddListener(OnBuyBtnClick);
		m_getButton.onClick.AddListener(OnGetBtnClick);
	}

	private void OnGetBtnClick()
	{
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, null);
		}
	}

	private void OnBuyBtnClick()
	{
		if (m_onPanelItemClickCb != null && ActivityInfo._0024Fke().OperationalActivityParms.Count > 1)
		{
			m_onPanelItemClickCb(ActivityInfo, ActivityInfo._0024Fke().OperationalActivityParms.get_Item(1));
		}
	}
}
