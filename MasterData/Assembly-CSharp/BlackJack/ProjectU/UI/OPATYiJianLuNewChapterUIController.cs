using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class OPATYiJianLuNewChapterUIController : OPATPanelBaseUIController
{
	private YiJianLuNewChapterPanelUIController m_paneCtrl;

	protected override void OnInit()
	{
		base.OnInit();
		m_paneCtrl = GameObjectUtility.AddControllerToGameObject<YiJianLuNewChapterPanelUIController>(gameObject);
		m_paneCtrl.EventOnGoToButtonClick += OnGoToBtnClick;
		m_paneCtrl.EventOnMissionItemClick += OnMissionItemClick;
	}

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		m_paneCtrl.UpdatePanel(_1);
	}

	private void OnGoToBtnClick()
	{
		ILBOperationalActivityBase activityInfo = ActivityInfo;
		if (activityInfo == null || !activityInfo._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		else if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(activityInfo, null);
		}
	}

	private void OnMissionItemClick(ActivityParam _1)
	{
		ILBOperationalActivityBase info = ActivityInfo;
		if (info == null || !info._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		if (GameStaticVar.gamePlayer._0024RhD())
		{
			TipWindowUITask.ShowTipWindow(3001, TipWindowUITask.TipType.Normal);
			return;
		}
		OperationalActivityGainRewardBatchNetTask operationalActivityGainRewardBatchNetTask = new OperationalActivityGainRewardBatchNetTask(info);
		operationalActivityGainRewardBatchNetTask.EventOnStop += (Task task) =>
		{
			if (task is OperationalActivityGainRewardBatchNetTask operationalActivityGainRewardBatchNetTask2)
			{
				if (operationalActivityGainRewardBatchNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(operationalActivityGainRewardBatchNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				if (operationalActivityGainRewardBatchNetTask2.RewardItems.Count > 0)
				{
					ShowRewardUITask.StartUITask(operationalActivityGainRewardBatchNetTask2.RewardItems);
				}
			}
			info = GameStaticVar.gamePlayer._0024VYD(info._0024pIe());
			if (info != null)
			{
				OperateActivityUITask.UpdateTask(info._0024PIe());
				UpdateInfo(info);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
		};
		operationalActivityGainRewardBatchNetTask.Start();
	}
}
