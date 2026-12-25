using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class BotGameBattleDamageRewardUITask(string p1) : UITask(typeof(BotGameBattleDamageRewardUITask).Name)
{
	private BotGameGSEntryInfo m_entryInfo;

	private bool m_previewMode = true;

	private BotGameBottedInfo m_bottedInfo;

	private UserSummary m_showUserSummaryInfo;

	private long m_showUserRank;

	private long m_maxScore;

	private bool m_isSelf;

	private long m_botNum;

	private Action<long, UserSummary, long, long, bool> m_actionOnUserSummaryUpdate;

	private BotGameBattleDamageRewardPreviewUIController m_rewardPreviewCtrl;

	private BotGameBattleDamageRewardGotUIController m_rewardGotCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "BotGameRewardPreviewUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuRewardDetailUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BotGameRewardGotUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuDamageRewardUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameRewardPreviewUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameBattleDamageRewardPreviewUIController"),
			m_ctrlName = "BotGameBattleDamageRewardPreviewUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameRewardGotUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameBattleDamageRewardGotUIController"),
			m_ctrlName = "BotGameBattleDamageRewardGotUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BotGameBattleDamageRewardUITask StartUITask(bool p1 = true, BotGameBottedInfo p2 = null, UIIntent p3 = null, Action<bool> p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, "BotGameBattleDamageRewardUITask");
		uIIntentReturnable.SetParam("previewMode", p1);
		uIIntentReturnable.SetParam("bottedInfo", p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: false, p3: false, null, p4) as BotGameBattleDamageRewardUITask;
	}

	private void ExtractIntentParam(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_previewMode = p1.GetStructParam<bool>("previewMode");
			m_bottedInfo = p1.GetClassParam<BotGameBottedInfo>("bottedInfo");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ExtractIntentParam(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		ExtractIntentParam(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_entryInfo = GameStaticVar.gamePlayer._0024WlD();
		if (m_bottedInfo?.BeBottedScoreMax >= m_entryInfo.HisBattleScore)
		{
			BotGameBottedInfo bottedInfo = m_bottedInfo;
			if (bottedInfo != null && bottedInfo.BotUserInfos?.Count > 0)
			{
				string showUserId = ((m_bottedInfo.BeBottedScoreMax > 0) ? m_bottedInfo.BeBottedScoreMaxUserId : m_bottedInfo.BotUserInfos.Aggregate((KeyValuePair<string, int> p1, KeyValuePair<string, int> p2) => (p1.Value <= p2.Value) ? p2 : p1).Key);
				m_botNum = m_bottedInfo._0024sFb(showUserId);
				GuildNetworkUtil.GetUserSummaryList(showUserId, (bool p1, List<UserSummary> p2) =>
				{
					if (p1)
					{
						m_showUserSummaryInfo = ((p2.Count > 0) ? p2.get_Item(0) : null);
						new BotGameRankQueryNetTask(m_entryInfo.EntryId, new List<string> { showUserId }).Send((BotGameRankQueryNetTask botGameRankQueryNetTask) =>
						{
							if (botGameRankQueryNetTask != null && botGameRankQueryNetTask.UserRanks.ContainsKey(showUserId))
							{
								m_showUserRank = botGameRankQueryNetTask.UserRanks.get_Item(showUserId);
								m_maxScore = GameStaticVar.gamePlayer._0024Dvd();
								m_isSelf = false;
								m_actionOnUserSummaryUpdate?.Invoke(m_maxScore, m_showUserSummaryInfo, m_showUserRank, m_botNum, m_isSelf);
							}
						});
					}
				});
				return;
			}
		}
		m_showUserSummaryInfo = GameStaticVar.gamePlayer._0024izD();
		m_botNum = m_bottedInfo?._0024sFb(m_showUserSummaryInfo.UserId) ?? 0;
		m_isSelf = true;
		new BotGameRankQueryNetTask(m_entryInfo.EntryId, new List<string> { m_showUserSummaryInfo.UserId }).Send((BotGameRankQueryNetTask p1) =>
		{
			if (p1 != null && p1.UserRanks.ContainsKey(m_showUserSummaryInfo.UserId))
			{
				m_showUserRank = p1.UserRanks.get_Item(m_showUserSummaryInfo.UserId);
				m_maxScore = GameStaticVar.gamePlayer._0024Dvd();
				m_actionOnUserSummaryUpdate?.Invoke(m_maxScore, m_showUserSummaryInfo, m_showUserRank, m_botNum, m_isSelf);
			}
		});
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_rewardPreviewCtrl = m_uiCtrlArray[0] as BotGameBattleDamageRewardPreviewUIController;
		if (m_rewardPreviewCtrl != null)
		{
			m_rewardPreviewCtrl.ActionOnQuitBtnClick = OnPreviewCtrlQuitBtnClick;
			m_rewardPreviewCtrl.ActionOnDetailBtnClick = OnJumpBetting;
		}
		m_rewardGotCtrl = m_uiCtrlArray[1] as BotGameBattleDamageRewardGotUIController;
		if (m_rewardGotCtrl != null)
		{
			m_rewardGotCtrl.ActionOnQuitBtnClick = OnGotCtrlQuitBtnClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_previewMode)
		{
			ShowOrHideLayer(p1: false, m_layerArray[1]);
			ShowOrHideLayer(p1: true, m_layerArray[0]);
			m_rewardPreviewCtrl.ShowUI(m_entryInfo.Conf.BattleRewardInfo, 0L);
			return;
		}
		ShowOrHideLayer(p1: false, m_layerArray[0]);
		ShowOrHideLayer(p1: true, m_layerArray[1]);
		m_rewardGotCtrl.ShowUI(m_entryInfo.Conf.BattleRewardInfo, m_maxScore, m_showUserSummaryInfo, m_showUserRank, m_botNum, m_isSelf);
		m_actionOnUserSummaryUpdate = (long p1, UserSummary p2, long p3, long p4, bool p5) =>
		{
			m_rewardGotCtrl.ShowUI(m_entryInfo.Conf.BattleRewardInfo, p1, p2, p3, p4, p5);
		};
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnPreviewCtrlQuitBtnClick()
	{
		m_rewardPreviewCtrl.Close(Stop);
	}

	private void OnGotCtrlQuitBtnClick()
	{
		m_rewardGotCtrl.Close(Stop);
	}

	private void OnJumpBetting()
	{
		UIIntentReturnable obj = CurrentIntent as UIIntentReturnable;
		if (obj?.PrevTaskIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("OpenDamageRewardUITask", true);
		}
		BotGameBetListUITask.StartUITask(obj?.PrevTaskIntent);
		Stop();
	}
}
