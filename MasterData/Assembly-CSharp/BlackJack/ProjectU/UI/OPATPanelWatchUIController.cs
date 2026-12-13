using SystemClipboard;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelWatchUIController : OPATPanelBaseUIController
{
	public Text m_wechatCode;

	public ButtonEx m_codeCopyBtn;

	public ButtonEx m_getBtn;

	public Transform m_rewardItemGroup;

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		if (_1 != null)
		{
			ActivityParam activityParam = _1._0024ECe().OperationalActivityParms.get_Item(0);
			OperateActivityUIUtil.SetItemGroup(m_rewardItemGroup, _1, _1._0024ECe().OperationalActivityParms.get_Item(0));
			bool flag = OperateActivityUIUtil.CanMissionGetReward(_1, activityParam);
			string text;
			if (OperateActivityUIUtil.GetMissionStatus(_1, activityParam) == OperationalActivityMissionStatus.GetReward)
			{
				text = "Got";
			}
			else
			{
				text = (flag ? "Normal" : "Grey");
			}
			m_getBtn.GetComponent<Button>().interactable = flag;
			m_getBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(text);
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_wechatCode = transform.Find("CodeText").GetComponent<Text>();
		m_wechatCode.text = Singleton<SDKProxy>.Instance.GetWeiXinCode();
		m_codeCopyBtn = transform.Find("CopyButton").GetComponent<ButtonEx>();
		m_codeCopyBtn.onClick.AddListener(OnCodeCopyBtnClick);
		m_rewardItemGroup = transform.Find("ItemGroup");
		m_getBtn = transform.Find("GetButton").GetComponent<ButtonEx>();
		m_getBtn.onClick.AddListener(OnGetBtnClick);
	}

	protected void OnCodeCopyBtnClick()
	{
		Clipboard.Text = m_wechatCode.text;
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_OperationalCopyWechat);
	}

	private void OnGetBtnClick()
	{
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, ActivityInfo._0024ECe().OperationalActivityParms.get_Item(0));
		}
	}
}
