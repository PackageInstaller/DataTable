using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeSweepUITask(string p1) : UITask(typeof(NewBossChallengeSweepUITask).Name)
{
	private NewBossChallengeSweepUIController m_mainCtrl;

	private BossChallengeExEntryInfo m_exEntryInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "NewBossChallengeSweepUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BossChallengePrefab_ABS/BossChallengeRaidUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "NewBossChallengeSweepUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.NewBossChallengeSweepUIController"),
			m_ctrlName = "NewBossChallengeSweepUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnConfirmButtonClick;

	public static NewBossChallengeSweepUITask StartSweepUITask(BossChallengeExEntryInfo p1, UIIntent p2, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(NewBossChallengeSweepUITask).Name);
		uIIntentReturnable.SetParam("BossChallengeExEntryInfo", p1);
		NewBossChallengeSweepUITask newBossChallengeSweepUITask = UIManager.Instance.StartUITask(uIIntentReturnable) as NewBossChallengeSweepUITask;
		if (newBossChallengeSweepUITask != null)
		{
			newBossChallengeSweepUITask.EventOnConfirmButtonClick += p3;
		}
		return newBossChallengeSweepUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		_ = m_mainCtrl != null;
		EventOnConfirmButtonClick = null;
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as NewBossChallengeSweepUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_bGBlackImage", OnBackButtonClick);
		}
		m_mainCtrl.EventOnSweepCb += OnEventSweep;
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnSweepCb -= OnEventSweep;
		}
		base.ClearAllContextAndRes();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_exEntryInfo);
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Stop();
	}

	private void OnEventSweep(BossChallengeExLevelInfo p1)
	{
		StartBossLevelSweepNetTask(p1.Id);
	}

	private void StartBossLevelSweepNetTask(int p1, Action p2 = null, ItemGetApproachData p3 = null)
	{
		int p4 = 0;
		if (!m_playerContext.GamePlayer._0024glD(p1, out p4))
		{
			WorldMapUtil.HanleEnterLevelError(p4);
			return;
		}
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		NewBossChallengeSweepNetTask newBossChallengeSweepNetTask = new NewBossChallengeSweepNetTask(p1);
		newBossChallengeSweepNetTask.EventOnStop += (Task task) =>
		{
			NewBossChallengeSweepNetTask newBossChallengeSweepNetTask2 = task as NewBossChallengeSweepNetTask;
			if (newBossChallengeSweepNetTask2.Result == 0)
			{
				if (State == TaskState.Running)
				{
					collection.CollectFromTaskAfterReceive(task);
					SweepResultUITask.StartTaskBossChallengeEx(p1, collection, p3, (bool flag) =>
					{
						Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
					});
				}
			}
			else
			{
				WorldMapUtil.HanleEnterLevelError(newBossChallengeSweepNetTask2.Result);
			}
		};
		newBossChallengeSweepNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_exEntryInfo = uIIntentCustom.GetClassParam<BossChallengeExEntryInfo>("BossChallengeExEntryInfo");
		}
	}
}
