using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class BotGameMissionDetailUITask(string _1) : UITask(typeof(BotGameMissionDetailUITask).Name)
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

	public static BotGameMissionDetailUITask StartUITask(int _1, List<string> _1, int _1, bool _1 = true, UIIntent _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "BotGameMissionDetailUITask");
		uIIntentReturnable.SetParam("missionId", _1);
		uIIntentReturnable.SetParam("userIds", _1);
		uIIntentReturnable.SetParam("totalCompleteCount", _1);
		uIIntentReturnable.SetParam("beforeBotGameStage", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as BotGameMissionDetailUITask;
	}

	private void ExtractIntentParam(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_missionId = _1.GetStructParam<int>("missionId");
			m_userIds = _1.GetClassParam<List<string>>("userIds");
			m_totalCompleteCount = _1.GetStructParam<int>("totalCompleteCount");
			m_beforeBotGameStage = _1.GetStructParam<bool>("beforeBotGameStage");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractIntentParam(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		ExtractIntentParam(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		new GetUserSummaryNetTask(m_userIds).Send((GetUserSummaryNetTask getUserSummaryNetTask) =>
		{
			if (getUserSummaryNetTask.Result == 0)
			{
				m_userSummaries = getUserSummaryNetTask.m_summaries;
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
			ActionOnUserSummaryUpdate = (List<UserSummary> list) =>
			{
				m_missionDetailCtrl.ShowUI(m_beforeBotGameStage, m_missionId, list, m_totalCompleteCount);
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

	private void OnPlayerItemBtnClick(UserSummary _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			List<string> list = new List<string>();
			list.Add(_1.UserId);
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
						BotGameFormationShowUITask.StartUITask(uIIntentCustom, _1, botGameGetPlayerInfoNetTask.DisplayInfos.get_Item(0), () =>
						{
							Pause();
							UIUtility.UITaskLoadAllResCompleted(typeof(BotGameFormationShowUITask));
						});
					}
					else
					{
						BotGameRecordFormationUITask.StartUITask(uIIntentCustom, _1, null, null, () =>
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
