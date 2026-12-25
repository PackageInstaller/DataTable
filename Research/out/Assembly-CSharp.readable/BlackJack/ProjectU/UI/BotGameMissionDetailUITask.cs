using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class BotGameMissionDetailUITask(string p1) : UITask(typeof(BotGameMissionDetailUITask).Name)
{
	private int m_missionId;

	private List<string> m_userIds;

	private bool m_beforeBotGameStage = true;

	private List<UserSummary> m_userSummaries;

	private int m_totalCompleteCount;

	private Action<List<UserSummary>> ActionOnUserSummaryUpdate;

	private BotGameMissionDetailUIController m_missionDetailCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BotGameMissionDetailUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuTaskDetailPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameMissionDetailUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameMissionDetailUIController"),
			m_ctrlName = "BotGameMissionDetailUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BotGameMissionDetailUITask StartUITask(int p1, List<string> p2, int p3, bool p4 = true, UIIntent p5 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p5, "BotGameMissionDetailUITask");
		uIIntentReturnable.SetParam("missionId", p1);
		uIIntentReturnable.SetParam("userIds", p2);
		uIIntentReturnable.SetParam("totalCompleteCount", p3);
		uIIntentReturnable.SetParam("beforeBotGameStage", p4);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as BotGameMissionDetailUITask;
	}

	private void ExtractIntentParam(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_missionId = p1.GetStructParam<int>("missionId");
			m_userIds = p1.GetClassParam<List<string>>("userIds");
			m_totalCompleteCount = p1.GetStructParam<int>("totalCompleteCount");
			m_beforeBotGameStage = p1.GetStructParam<bool>("beforeBotGameStage");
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
		new GetUserSummaryNetTask(m_userIds).Send((GetUserSummaryNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				m_userSummaries = p1.m_summaries;
				if (m_missionDetailCtrl != null)
				{
					ActionOnUserSummaryUpdate?.Invoke(m_userSummaries);
				}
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
		m_missionDetailCtrl = m_uiCtrlArray[0] as BotGameMissionDetailUIController;
		if (m_missionDetailCtrl != null)
		{
			m_missionDetailCtrl.ActionOnQuitBtnClick = OnQuitBtnClick;
			m_missionDetailCtrl.ActionOnPlayerItemBtnClick = OnPlayerItemBtnClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_userSummaries == null)
		{
			ActionOnUserSummaryUpdate = (List<UserSummary> p1) =>
			{
				m_missionDetailCtrl.ShowUI(m_beforeBotGameStage, m_missionId, p1, m_totalCompleteCount);
			};
		}
		m_missionDetailCtrl.ShowUI(m_beforeBotGameStage, m_missionId, m_userSummaries, m_totalCompleteCount);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnQuitBtnClick()
	{
		m_missionDetailCtrl.Close(Stop);
	}

	private void OnPlayerItemBtnClick(UserSummary p1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			List<string> list = new List<string>();
			list.Add(p1.UserId);
			new BotGameGetPlayerInfoNetTask(list).Send((BotGameGetPlayerInfoNetTask botGameGetPlayerInfoNetTask) =>
			{
				if (botGameGetPlayerInfoNetTask.Result != 0 || botGameGetPlayerInfoNetTask.DisplayInfos.Count == 0)
				{
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				}
				else
				{
					UIIntentCustom uIIntentCustom = (CurrentIntent as UIIntentReturnable)?.PrevTaskIntent as UIIntentCustom;
					uIIntentCustom?.SetParam("ShowMissionId", m_missionId);
					if (m_beforeBotGameStage)
					{
						BotGameFormationShowUITask.StartUITask(uIIntentCustom, p1, botGameGetPlayerInfoNetTask.DisplayInfos.get_Item(0), () =>
						{
							Pause();
							UIUtility.UITaskLoadAllResCompleted(typeof(BotGameFormationShowUITask));
						});
					}
					else
					{
						BotGameRecordFormationUITask.StartUITask(uIIntentCustom, p1, null, null, () =>
						{
							Pause();
							UIUtility.UITaskLoadAllResCompleted(typeof(BotGameRecordFormationUITask));
						});
					}
				}
			});
		});
	}
}
