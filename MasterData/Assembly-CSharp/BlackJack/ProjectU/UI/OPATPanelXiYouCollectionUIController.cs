using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelXiYouCollectionUIController : OPATPanelBaseUIController
{
	private GameObjectPool<OPATPanelCollectionItemUICtrl> m_itemPools = new GameObjectPool<OPATPanelCollectionItemUICtrl>();

	private Transform m_itemProto;

	private Transform m_itemRoot;

	private Text m_activityTime;

	private Button m_gotoBtn;

	protected override void OnInit()
	{
		base.OnInit();
		m_itemRoot = transform.Find("BottomGroup/ScrollView/Viewport/Content");
		m_itemProto = transform.Find("BottomGroup/ScrollView/Viewport/Content/Item1");
		m_activityTime = transform.Find("TimeText").GetComponent<Text>();
		m_gotoBtn = transform.Find("BottomGroup/GotoButton").GetComponent<ButtonEx>();
		m_gotoBtn.onClick.AddListener(OnGotoBtnClick);
		m_itemPools.Setup(m_itemProto.gameObject, m_itemRoot.gameObject);
		m_itemProto.SetActiveSafely(_1: false);
	}

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		RepeatedField<ActivityParam> operationalActivityParms = _1._0024ECe().OperationalActivityParms;
		m_itemPools.Deactive();
		foreach (ActivityParam item in operationalActivityParms)
		{
			if (item.P1 > 0)
			{
				m_itemPools.Allocate().FillInfo(item.P1, item.P2);
			}
		}
		m_activityTime.SetTextSafely(OperateActivityUIUtil.GetTimeStr(_1));
	}

	private void OnGotoBtnClick()
	{
		if (m_onPanelItemClickCb != null && m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, null);
		}
	}
}
