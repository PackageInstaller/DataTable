using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelGDChallengeUIController : OPATPanelBaseUIController
{
	private GameObject m_rankItemProto;

	private ButtonEx m_gotoBtn;

	private readonly GameObjectPool<OPATPanelGDChallengeRankItem> m_rankItemPool = new GameObjectPool<OPATPanelGDChallengeRankItem>();

	private readonly GameObjectPool<OPATPanelGDChallengeRewardUIController> m_missionRewardPool = new GameObjectPool<OPATPanelGDChallengeRewardUIController>();

	private ConfigDataGDTribulationChallengeInfo m_challengeConf;

	private Text m_timeText;

	private Text m_timeTextReward;

	private Text m_totalRankCoutText;

	private CommonUIStateController m_rankCountFinishState;

	private GameObject m_rewardItemPrefab;

	private GameObject m_rewardItemsParent;

	private Image m_progress;

	protected override void OnInit()
	{
		base.OnInit();
		m_rankItemProto = transform.Find("ScrollView/Viewport/Content/Item").gameObject;
		m_rankItemProto.SetActiveSafely(_1: false);
		m_gotoBtn = transform.Find("GotoButton")?.GetComponent<ButtonEx>();
		m_gotoBtn?.onClick.RemoveListener(OnGotoBtnClick);
		m_gotoBtn?.onClick.AddListener(OnGotoBtnClick);
		m_rankItemPool.Setup(m_rankItemProto, m_rankItemProto.transform.parent.gameObject);
		m_rewardItemPrefab = transform.Find("BottomGorup/ItemGroup/Item1").gameObject;
		m_rewardItemPrefab.SetActiveSafely(_1: false);
		m_rewardItemsParent = transform.Find("BottomGorup/ItemGroup").gameObject;
		m_timeText = transform.Find("TextGroup/TimeText")?.GetComponent<Text>();
		m_timeTextReward = transform.Find("TextGroup/TimeTextReward")?.GetComponent<Text>();
		m_missionRewardPool.Setup(m_rewardItemPrefab, m_rewardItemsParent);
		m_totalRankCoutText = transform.Find("BottomGorup/GotGroup/CountText")?.GetComponent<Text>();
		m_rankCountFinishState = transform.Find("BottomGorup/GotGroup")?.GetComponent<CommonUIStateController>();
		m_progress = transform.Find("BottomGorup/ItemGroup/ProgressBroup/ProgressBar")?.GetComponent<Image>();
	}

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		int p = _1._0024QIe().OperationalActivityParms.get_Item(0).P1;
		ConfigDataGDTribulationChallengeInfo challengeConf = ConfigDataLoader.Instance.GetConfigDataGDTribulationChallengeInfo(p);
		string passKey = RankingListHelper._0024Ykb(RankingListType.RankingListType_GDTribulationChallengeLS, challengeConf.JoinLevelId);
		string rewardKey = RankingListHelper._0024Ykb(RankingListType.RankingListType_GDTribulationChallengeLS2, challengeConf.JoinLevelId);
		RankingListInfo rewardRankInfo = GameStaticVar.gamePlayer._0024Lzd(rewardKey);
		RankingListInfo passRankInfo = GameStaticVar.gamePlayer._0024Lzd(passKey);
		RefreshRankList(passRankInfo);
		RefreshRewardList(_1, rewardRankInfo?.RankCount ?? 0);
		if (passRankInfo != null)
		{
			return;
		}
		CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_GDTribulationChallengeLS, challengeConf.JoinLevelId, (bool flag) =>
		{
			if (flag)
			{
				passRankInfo = GameStaticVar.gamePlayer._0024Lzd(passKey);
				RefreshRankList(passRankInfo);
			}
			if (rewardRankInfo == null)
			{
				CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_GDTribulationChallengeLS2, challengeConf.JoinLevelId, (bool flag2) =>
				{
					if (flag2)
					{
						rewardRankInfo = GameStaticVar.gamePlayer._0024Lzd(rewardKey);
						RefreshRewardList(_1, rewardRankInfo?.RankCount ?? 0);
					}
				});
			}
		});
	}

	private void RefreshRankList(RankingListInfo _1)
	{
		string text = GameStaticVar.gamePlayer._0024ojD();
		m_rankItemPool.Deactive();
		List<RankingListPlayerInfo> list = _1?.PlayerList.Take(10).ToList() ?? new List<RankingListPlayerInfo>();
		while (list.Count < 10)
		{
			list.Add(null);
		}
		for (int i = 0; i < list.Count; i++)
		{
			RankingListPlayerInfo rankPlayer = list.get_Item(i);
			OPATPanelGDChallengeRankItem oPATPanelGDChallengeRankItem = m_rankItemPool.Allocate();
			oPATPanelGDChallengeRankItem.ActionOnRankItemClick = OnRankItemClick;
			if (rankPlayer == null)
			{
				oPATPanelGDChallengeRankItem.ShowEmptyState(i + 1);
				continue;
			}
			string text2 = LoginUITask.ServerList.Find((LoginUIServerInfo.ServerInfo serverInfo) => serverInfo.m_channelId == rankPlayer.UserSummary.CurrChannelId)?.m_serverName ?? "";
			int num = 99999 - rankPlayer.Score;
			oPATPanelGDChallengeRankItem.UpdateInfo(rankPlayer.UserSummary, i + 1, text2, num, rankPlayer.UserSummary.UserId == text);
		}
	}

	private void RefreshRewardList(ILBOperationalActivityBase _1, int _1)
	{
		int p = _1._0024QIe().OperationalActivityParms.get_Item(0).P1;
		m_challengeConf = ConfigDataLoader.Instance.GetConfigDataGDTribulationChallengeInfo(p);
		DateTime dateTime = _1._0024RIe();
		if (null != m_timeText)
		{
			DateTime dateTime2 = dateTime.AddDays(m_challengeConf.JoinDays);
			DateTime dateTime3 = GameStaticVar.gamePlayer._0024NTd();
			if (dateTime3 > dateTime2)
			{
				m_timeText.text = StringTableId.StringTableId_GDRankEndTime.GetString() + StringTableId.StringTableId_GuildBattleStageEndTip.GetString();
			}
			else
			{
				m_timeText.text = StringTableId.StringTableId_GDRankEndTime.GetString() + UIUtility.TimeSpanToString(dateTime2 - dateTime3);
			}
		}
		if (null != m_timeTextReward)
		{
			m_timeTextReward.text = OperateActivityUIUtil.GetRewardTimeStr(_1);
		}
		bool flag = _1 >= m_challengeConf.Rewards.LastOrDefault()?.UserNum;
		m_rankCountFinishState.SetToUIStateExtra(flag ? "Finish" : "Normal");
		m_totalRankCoutText.SetTextSafely(flag ? StringTableId.StringTableId_AlreadyFinished.GetString() : _1.ToString());
		int count = m_challengeConf.Rewards.Count;
		int num = m_challengeConf.Rewards.FindLastIndex((GDCRewardItem gDCRewardItem2) => gDCRewardItem2.UserNum <= _1);
		int num2 = ((num >= 0) ? m_challengeConf.Rewards.get_Item(num).UserNum : 0);
		float fillAmount = ((num + 1 < count) ? (1f * (float)(_1 - num2) / (float)(m_challengeConf.Rewards.get_Item(num + 1).UserNum - num2)) : 0f) / (float)count + 1f * (float)(num + 1) / (float)count;
		m_progress.fillAmount = fillAmount;
		m_missionRewardPool.Deactive();
		for (int num3 = 0; num3 < m_challengeConf.Rewards.Count; num3++)
		{
			GDCRewardItem gDCRewardItem = m_challengeConf.Rewards.get_Item(num3);
			OPATPanelGDChallengeRewardUIController oPATPanelGDChallengeRewardUIController = m_missionRewardPool.Allocate();
			GDCRewardState gDCRewardState = GDCRewardState.HighLight;
			if (!GameStaticVar.gamePlayer._0024LUD(num3 + 1, _1, out var _2))
			{
				gDCRewardState = _2 switch
				{
					15287 => GDCRewardState.Got, 
					15288 => GDCRewardState.Normal, 
					_ => GDCRewardState.Normal, 
				};
			}
			oPATPanelGDChallengeRewardUIController.UpdateInfo(gDCRewardItem, gDCRewardState);
			int rwdIdx = num3;
			oPATPanelGDChallengeRewardUIController.ActionOnGetRewardClick = () =>
			{
				OnMissionItemClick(rwdIdx);
			};
		}
	}

	private void OnRankItemClick(string _1)
	{
		GDChallengeRankRecordUITask.StartTask(GDTribulationMainUtil.GetCurEntryId(), _1, m_challengeConf.JoinLevelId);
	}

	private void OnGotoBtnClick()
	{
		ILBOperationalActivityBase arg = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_GDTribulation);
		m_onPanelItemClickCb?.Invoke(arg, null);
	}

	private void OnMissionItemClick(int _1)
	{
		m_onPanelItemClickCb?.Invoke(ActivityInfo, new ActivityParam
		{
			P1 = _1 + 1
		});
	}
}
