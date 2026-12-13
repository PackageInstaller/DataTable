using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class BotGameMyBonusUITask(string _1) : UITask(typeof(BotGameMyBonusUITask).Name)
{
	private BotGameGSEntryInfo m_entryInfo;

	private int m_curIndex;

	private string m_userId;

	private List<BotGamePreviewBotItemInfo> m_playerBottedInfos;

	private Dictionary<string, UserSummary> m_playerBaseInfos;

	private BotGameMyBonusUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BotGameMyBonusUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuExpectedBonusUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameMyBonusUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameMyBonusUIController"),
			m_ctrlName = "BotGameMyBonusUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(Action<bool> _1 = null, Action<bool> _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("BotGameMyBonusUITask");
		UIManager.Instance.StartUITaskWithPrepare(uIIntentCustom, _1, _1: true, _1);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (!(_1 is UIIntentCustom))
		{
			return;
		}
		m_curIndex = 0;
		m_entryInfo = GameStaticVar.gamePlayer._0024wfD();
		BotGamePreviewBotNetTask botGamePreviewBotNetTask = new BotGamePreviewBotNetTask();
		Action<BotGamePreviewBotNetTask> action = (BotGamePreviewBotNetTask botGamePreviewBotNetTask2) =>
		{
			if (botGamePreviewBotNetTask2 == null || botGamePreviewBotNetTask2.Result != 0)
			{
				if (_1 != null)
				{
					_1(obj: false);
				}
			}
			else if (botGamePreviewBotNetTask2.PreviewInfos != null && botGamePreviewBotNetTask2.PreviewInfos.Count > 0 && botGamePreviewBotNetTask2.UsersSummary != null && botGamePreviewBotNetTask2.UsersSummary.Count > 0)
			{
				m_playerBottedInfos = botGamePreviewBotNetTask2.PreviewInfos;
				m_playerBaseInfos = botGamePreviewBotNetTask2.UsersSummary;
				_1(obj: true);
			}
			else
			{
				_1(obj: false);
			}
		};
		botGamePreviewBotNetTask.Send(action);
	}

	private void ExtractIntentParam(UIIntentCustom _1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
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
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		base.UpdateDataCache();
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
		m_mainCtrl = m_uiCtrlArray[0] as BotGameMyBonusUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_detailButton", OnDetailBtnClick);
			m_mainCtrl.SetButtonClickListener("m_leftButton", OnLeftClick);
			m_mainCtrl.SetButtonClickListener("m_rightButton", OnRightClick);
			m_mainCtrl.SetButtonClickListener("m_betRuleBtn", OnBetRuleBtnClick);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		if (m_playerBaseInfos.Count <= 1)
		{
			m_mainCtrl.HideLRButton();
		}
		m_userId = m_playerBottedInfos.get_Item(m_curIndex).DisplayInfo.UserId;
		m_mainCtrl.UpdateView(m_entryInfo, m_playerBottedInfos.get_Item(m_curIndex), m_playerBaseInfos.get_Item(m_userId));
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnDetailBtnClick(UIControllerBase _1)
	{
		m_userId = m_playerBottedInfos.get_Item(m_curIndex).DisplayInfo.UserId;
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(BotGamePrizePoolUITask).Name);
		BotGameRecordFormationUITask.StartUITask(uITaskBase.CurrentIntent, m_playerBaseInfos.get_Item(m_userId));
		Stop();
		uITaskBase.Pause();
	}

	private void OnLeftClick(UIControllerBase _1)
	{
		m_curIndex = (m_curIndex - 1 + m_playerBottedInfos.Count) % m_playerBottedInfos.Count;
		UpdateView();
	}

	private void OnRightClick(UIControllerBase _1)
	{
		m_curIndex = (m_curIndex + 1 + m_playerBottedInfos.Count) % m_playerBottedInfos.Count;
		UpdateView();
	}

	private void OnBetRuleBtnClick(UIControllerBase _1)
	{
		BotGameBetRuleUITask.StartUITask();
	}
}
