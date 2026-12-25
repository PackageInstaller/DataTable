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

	public override void UpdateInfo(ILBOperationalActivityBase p1)
	{
		base.UpdateInfo(p1);
		if (p1 != null)
		{
			ActivityParam p2 = p1._0024Fke().OperationalActivityParms.get_Item(0);
			OperateActivityUIUtil.SetItemGroup(m_rewardItemGroup, p1, p1._0024Fke().OperationalActivityParms.get_Item(0));
			bool flag = OperateActivityUIUtil.CanMissionGetReward(p1, p2);
			string p3;
			if (OperateActivityUIUtil.GetMissionStatus(p1, p2) == OperationalActivityMissionStatus.GetReward)
			{
				p3 = "Got";
			}
			else
			{
				p3 = (flag ? "Normal" : "Grey");
			}
			m_getBtn.GetComponent<Button>().interactable = flag;
			m_getBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(p3);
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
			m_onPanelItemClickCb(ActivityInfo, ActivityInfo._0024Fke().OperationalActivityParms.get_Item(0));
		}
	}
}
