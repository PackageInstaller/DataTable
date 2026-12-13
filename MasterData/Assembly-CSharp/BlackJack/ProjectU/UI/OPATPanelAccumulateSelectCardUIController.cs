using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelAccumulateSelectCardUIController : OPATPanelBaseUIController
{
	private int m_viewPhaseId;

	private AccumulateSelectCardPhaseUIController m_phaseCtrl;

	private bool m_isUpdate4Reward;

	private ButtonEx m_leftButton;

	private ButtonEx m_rightButton;

	private ButtonEx m_explainButton;

	private Text m_summonCountText;

	private ButtonEx m_summonButton;

	private CommonUIStateController m_summonUIStateCtrl;

	protected override void OnInit()
	{
		base.OnInit();
		m_leftButton = transform.Find("ArrowButton (1)").GetComponent<ButtonEx>();
		m_rightButton = transform.Find("ArrowButton").GetComponent<ButtonEx>();
		m_summonCountText = transform.Find("SummonGroup/Text").GetComponent<Text>();
		m_summonButton = transform.Find("SummonGroup/Button").GetComponent<ButtonEx>();
		m_summonUIStateCtrl = transform.Find("SummonGroup").GetComponent<CommonUIStateController>();
		m_phaseCtrl = GameObjectUtility.AddControllerToGameObject<AccumulateSelectCardPhaseUIController>(gameObject);
		m_phaseCtrl.ActionOnItemClick = OnItemClick;
		m_leftButton.OnClick.AddListener(OnPreButtonClick);
		m_rightButton.OnClick.AddListener(OnNextButtonClick);
		m_summonButton.OnClick.AddListener(OnSummonButtonClick);
	}

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		if (!(_1 is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase))
		{
			return;
		}
		int num;
		if (m_isUpdate4Reward)
		{
			num = m_viewPhaseId;
			m_isUpdate4Reward = false;
		}
		else
		{
			num = AccumulateSelectCardHelper.ReceivableNewRewardPhaseIdGet(iLBAccumulateSelectCardOperationalActivityBase);
			if (num == 0)
			{
				num = iLBAccumulateSelectCardOperationalActivityBase._0024sce();
			}
			List<AccumulateSelectCardPhaseInfo> list = iLBAccumulateSelectCardOperationalActivityBase._0024Qce();
			if (num == 0 && list != null && list.Count > 0)
			{
				num = list.get_Item(0).PhaseId;
			}
		}
		UpdatePhasePanel(num);
	}

	private void UpdatePhasePanel(int _1)
	{
		if (ActivityInfo is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase)
		{
			m_viewPhaseId = _1;
			List<AccumulateSelectCardPhaseInfo> list = iLBAccumulateSelectCardOperationalActivityBase._0024Qce();
			int num = list.FindIndex((AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo2) => accumulateSelectCardPhaseInfo2.PhaseId == m_viewPhaseId);
			m_leftButton.gameObject.SetActiveSafely(num > 0);
			m_rightButton.gameObject.SetActiveSafely(num < list.Count - 1);
			int num2 = iLBAccumulateSelectCardOperationalActivityBase._0024sce();
			m_summonUIStateCtrl.SetToUIStateExtra((num2 == m_viewPhaseId) ? "Button" : "Text");
			AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = iLBAccumulateSelectCardOperationalActivityBase._0024rce(m_viewPhaseId);
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_AccumulateSelectCardPhaseTip4);
			string arg = $"{accumulateSelectCardPhaseInfo.PhaseSelectCardCount}/{accumulateSelectCardPhaseInfo.ConfigData.PhaseMaxSelectCardCountGet()}";
			m_summonCountText.text = string.Format(format, arg);
			m_phaseCtrl.UpdatePanel(ActivityInstanceId, _1);
		}
	}

	public void OnPreButtonClick()
	{
		if (ActivityInfo is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase)
		{
			List<AccumulateSelectCardPhaseInfo> list = iLBAccumulateSelectCardOperationalActivityBase._0024Qce();
			int num = list.FindIndex((AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo) => accumulateSelectCardPhaseInfo.PhaseId == m_viewPhaseId);
			if (num > 0)
			{
				UpdatePhasePanel(list.get_Item(num - 1).PhaseId);
			}
		}
	}

	public void OnNextButtonClick()
	{
		if (ActivityInfo is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase)
		{
			List<AccumulateSelectCardPhaseInfo> list = iLBAccumulateSelectCardOperationalActivityBase._0024Qce();
			int num = list.FindIndex((AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo) => accumulateSelectCardPhaseInfo.PhaseId == m_viewPhaseId);
			if (num != -1 && num < list.Count - 1)
			{
				UpdatePhasePanel(list.get_Item(num + 1).PhaseId);
			}
		}
	}

	private void OnSummonButtonClick()
	{
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, null);
		}
	}

	private void OnItemClick(ActivityParam _1)
	{
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, _1);
			m_isUpdate4Reward = true;
		}
	}
}
