using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelAppointUIController : OPATPanelBaseUIController
{
	public ButtonEx m_getBtn;

	public Transform m_rewardItemGroup;

	public Text m_numTxt;

	public Text m_timeTxt;

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		if (_1 != null)
		{
			ActivityParam activityParam = _1._0024QIe().OperationalActivityParms.get_Item(0);
			OperateActivityUIUtil.SetItemGroup(m_rewardItemGroup, _1, _1._0024QIe().OperationalActivityParms.get_Item(0));
			m_numTxt.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityAppointment), activityParam.P1);
			OperateActivityUIUtil.CanMissionGetReward(_1, activityParam);
			bool flag = OperateActivityUIUtil.GetMissionStatus(_1, activityParam) == OperationalActivityMissionStatus.GetReward;
			string text = (flag ? "Grey" : "Normal");
			m_getBtn.GetComponent<Button>().interactable = !flag;
			m_getBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(text);
			m_getBtn.transform.Find("Text").GetComponent<Text>().text = ((!flag) ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_GetBtnText) : ConfigDataUtils._0024nGb(StringTableId.StringTableId_GotBtnText));
			m_timeTxt.text = OperateActivityUIUtil.GetTimeStr(_1);
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_rewardItemGroup = transform.Find("ItemGroup");
		m_getBtn = transform.Find("BuyButton").GetComponent<ButtonEx>();
		m_numTxt = transform.Find("Text2").GetComponent<Text>();
		m_timeTxt = transform.Find("Text1").GetComponent<Text>();
		m_getBtn.onClick.AddListener(OnGetBtnClick);
	}

	private void OnGetBtnClick()
	{
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, ActivityInfo._0024QIe().OperationalActivityParms.get_Item(0));
		}
	}
}
