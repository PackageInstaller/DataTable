using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelPreviewLevelUIController : OPATPanelBaseUIController
{
	public Text m_timeText;

	public ButtonEx m_goBtn;

	public ButtonEx m_previewLevelBtn;

	public Transform m_previewLevelRewardGroup;

	public Text m_previewLevelRewardCount;

	public Transform m_previewLevelBtnFx;

	protected override void OnInit()
	{
		base.OnInit();
		m_timeText = base.transform.Find("TextGroup/TimeText").GetComponent<Text>();
		Transform transform = base.transform.Find("GotoButton");
		if (null != transform)
		{
			m_goBtn = transform.GetComponent<ButtonEx>();
			m_goBtn.AddClickListener(OnClickGoBtn);
		}
		transform = base.transform.Find("TryoutButton");
		if (transform != null)
		{
			m_previewLevelBtn = transform.GetComponent<ButtonEx>();
			m_previewLevelBtn.AddClickListener(OnClickOpenLevelGroup);
			m_previewLevelRewardCount = base.transform.Find("TryoutButton/BubbleGroup/Text").GetComponent<Text>();
			m_previewLevelRewardGroup = base.transform.Find("TryoutButton/BubbleGroup");
			m_previewLevelBtnFx = base.transform.Find("TryoutButton/Fx");
		}
	}

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		if (_1 != null)
		{
			if (m_timeText != null)
			{
				m_timeText.text = OperateActivityUIUtil.GetTimeStr(_1);
			}
			int num = ((_1._0024QIe().OperationalActivityParms.Count > 0) ? _1._0024QIe().OperationalActivityParms.get_Item(0).P2 : 0);
			int _2 = 0;
			int _3 = 0;
			bool previewLevelRewardCount = PreviewLevelUIUtility.GetPreviewLevelRewardCount(num, out _2, out _3);
			m_previewLevelBtn.SetActiveSafely(previewLevelRewardCount);
			m_previewLevelRewardGroup.SetActiveSafely(_2 > 0);
			m_previewLevelRewardCount.SetTextSafely(_3 + "/" + _2);
			m_previewLevelBtnFx.SetActiveSafely(_3 < _2);
		}
	}

	protected void OnClickGoBtn()
	{
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, null);
		}
	}

	protected void OnClickOpenLevelGroup()
	{
		ILBOperationalActivityBase activityInfo = ActivityInfo;
		if (activityInfo != null && activityInfo._0024QIe().OperationalActivityParms.Count > 0)
		{
			int p = activityInfo._0024QIe().OperationalActivityParms.get_Item(0).P2;
			if (p != 0)
			{
				SelectCardPreviewLevelUITask.StartUITask(activityInfo._0024QIe().OperationalActivityParms.get_Item(0).P1, p);
			}
		}
	}
}
