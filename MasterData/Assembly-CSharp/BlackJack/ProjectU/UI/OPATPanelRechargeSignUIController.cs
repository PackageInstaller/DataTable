using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelRechargeSignUIController : OPATPanelBaseUIController
{
	public Transform m_downSign;

	public Text m_timeTxt;

	public Transform m_content;

	private GameObjectPoolIns m_giftPool;

	protected override void OnInit()
	{
		base.OnInit();
		m_downSign = transform.Find("Detail/Sign");
		m_timeTxt = transform.Find("Text").GetComponent<Text>();
		m_content = transform.Find("Detail/ScrollView/Viewport/Content");
		Transform child = m_content.GetChild(0);
		m_giftPool = new GameObjectPoolIns();
		m_giftPool.Setup(child.gameObject, m_content.gameObject);
		child.SetActiveSafely(_1: false);
		m_content.parent.parent.GetComponent<ScrollRect>().onValueChanged.AddListener(OnScrollValueChange);
	}

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		if (_1 == null)
		{
			return;
		}
		if (null != m_timeTxt)
		{
			m_timeTxt.text = OperateActivityUIUtil.GetTimeStr(_1);
		}
		m_giftPool.Deactive();
		bool _2 = false;
		for (int i = 0; i < _1._0024QIe().OperationalActivityParms.Count; i++)
		{
			ActivityParam activityParam = _1._0024QIe().OperationalActivityParms.get_Item(i);
			GameObject gameObject = m_giftPool.Allocate(out _2);
			if (_2)
			{
				gameObject.AddComponent<OPATRechargeSignGiftUIController>();
			}
			OPATRechargeSignGiftUIController component = gameObject.GetComponent<OPATRechargeSignGiftUIController>();
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(activityParam.P1);
			if (null != component && configDataGiftStoreItemInfo != null)
			{
				component.m_onPanelItemClickCb = m_onPanelItemClickCb;
				component.UpdateView(_1._0024PIe(), configDataGiftStoreItemInfo.ID, configDataGiftStoreItemInfo.GiftParams1);
			}
		}
	}

	private void OnScrollValueChange(Vector2 _1)
	{
		m_downSign.SetActiveSafely(_1.y > 0.1f);
	}
}
