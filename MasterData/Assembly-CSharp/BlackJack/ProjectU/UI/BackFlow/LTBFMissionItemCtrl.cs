using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFMissionItemCtrl : UIControllerBase
{
	public Action<int> ActionOnMissionBtnClick;

	private int m_missionId;

	private CommonItemIconUIController m_rewardIconCtrl;

	private readonly List<BagItem> m_rewardBagItems = new List<BagItem>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnStateCtrl;

	[AutoBind("./LinQuButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getRewardBtn;

	[AutoBind("./LinQuButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getRewardBtnState;

	[AutoBind("./GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gotoBtn;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressText;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_missionTitle;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rewardDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_gotoBtn.AddClickListener(OnMissionBtnClick);
		m_getRewardBtn.AddClickListener(OnMissionBtnClick);
		m_rewardIconCtrl = CommonItemIconUIController.CreateItemIcon(m_rewardDummy, null, p3: true, p4: true);
	}

	public void UpdateInfo(int p1)
	{
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p1);
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || configDataMissionInfo == null)
		{
			return;
		}
		m_missionId = p1;
		bool isComplete = OperateBackFlowUtil.CanGetMissionReward(p1);
		bool isGet = OperateBackFlowUtil.IsMissionComplete(p1);
		int num = configDataMissionInfo._0024zJb(0);
		bool canGoto = configDataMissionInfo.CompleteCondList.Count > 0 && !IsNotGotoMission(configDataMissionInfo.CompleteCondList.get_Item(0));
		m_getRewardBtnState.SetToUIStateExtra("Normal");
		CommonUIStateController btnStateCtrl = m_btnStateCtrl;
		string p2;
		if (isGet)
		{
			p2 = "Complete";
		}
		else
		{
			p2 = (isComplete ? "Available" : "Unavailable");
		}
		btnStateCtrl.SetToUIStateExtra(p2, p2: false, p3: true, (bool flag) =>
		{
			if (!isGet && !isComplete)
			{
				m_gotoBtn.SetActiveSafely(canGoto);
				if (!canGoto)
				{
					m_getRewardBtn.SetActiveSafely(p2: true);
					m_getRewardBtnState.SetToUIStateExtra("Grey");
				}
			}
		});
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024oyD(p1);
		m_missionTitle.SetTextSafely(ConfigDataUtils._0024Shb(configDataMissionInfo.TitleStrKey));
		string arg;
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			arg = iLBGamePlayerProcessingMissionBase._0024Ije().ToString();
		}
		else
		{
			arg = ((isGet | isComplete) ? num.ToString() : "0");
		}
		m_progressText.SetTextSafely($"{arg}/{num.ToString()}");
		m_rewardBagItems.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(configDataMissionInfo.DropReward, m_rewardBagItems);
		if (m_rewardBagItems.Count > 0)
		{
			m_rewardIconCtrl.SetActiveSafely(p2: true);
			m_rewardIconCtrl.SetItemInfo(m_rewardBagItems.get_Item(0));
		}
		else
		{
			m_rewardIconCtrl.SetActiveSafely(p2: false);
		}
	}

	private bool IsNotGotoMission(MissionCompleteCondInfo p1)
	{
		if (p1.CondType == MissionCompleteCondType.MissionCompleteCondType_PlayerLoginDays)
		{
			return true;
		}
		if (p1.CondType == MissionCompleteCondType.MissionCompleteCondType_ConsumeCurrency)
		{
			return true;
		}
		if (p1.CondType == MissionCompleteCondType.MissionCompleteCondType_GuildWarJoinCount)
		{
			return true;
		}
		if (p1.CondType == MissionCompleteCondType.MissionCompleteCondType_CharacterHomeAchievementCompletedCount)
		{
			return true;
		}
		return false;
	}

	private void OnMissionBtnClick()
	{
		if (ActionOnMissionBtnClick != null)
		{
			ActionOnMissionBtnClick(m_missionId);
		}
	}
}
