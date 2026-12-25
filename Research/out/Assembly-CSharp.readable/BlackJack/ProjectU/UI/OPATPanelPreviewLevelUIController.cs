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

	public override void UpdateInfo(ILBOperationalActivityBase p1)
	{
		base.UpdateInfo(p1);
		if (p1 != null)
		{
			if (m_timeText != null)
			{
				m_timeText.text = OperateActivityUIUtil.GetTimeStr(p1);
			}
			int p2 = ((p1._0024Fke().OperationalActivityParms.Count > 0) ? p1._0024Fke().OperationalActivityParms.get_Item(0).P2 : 0);
			int p3 = 0;
			int p4 = 0;
			bool previewLevelRewardCount = PreviewLevelUIUtility.GetPreviewLevelRewardCount(p2, out p3, out p4);
			m_previewLevelBtn.SetActiveSafely(previewLevelRewardCount);
			m_previewLevelRewardGroup.SetActiveSafely(p3 > 0);
			m_previewLevelRewardCount.SetTextSafely(p4 + "/" + p3);
			m_previewLevelBtnFx.SetActiveSafely(p4 < p3);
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
		if (activityInfo != null && activityInfo._0024Fke().OperationalActivityParms.Count > 0)
		{
			int p = activityInfo._0024Fke().OperationalActivityParms.get_Item(0).P2;
			if (p != 0)
			{
				SelectCardPreviewLevelUITask.StartUITask(activityInfo._0024Fke().OperationalActivityParms.get_Item(0).P1, p);
			}
		}
	}
}
