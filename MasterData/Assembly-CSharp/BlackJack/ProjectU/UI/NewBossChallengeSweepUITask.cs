using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeSweepUITask(string _1) : UITask(typeof(NewBossChallengeSweepUITask).Name)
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

	public static NewBossChallengeSweepUITask StartSweepUITask(BossChallengeExEntryInfo _1, UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(NewBossChallengeSweepUITask).Name);
		uIIntentReturnable.SetParam("BossChallengeExEntryInfo", _1);
		NewBossChallengeSweepUITask newBossChallengeSweepUITask = UIManager.Instance.StartUITask(uIIntentReturnable) as NewBossChallengeSweepUITask;
		if (newBossChallengeSweepUITask != null)
		{
			newBossChallengeSweepUITask.EventOnConfirmButtonClick += _1;
		}
		return newBossChallengeSweepUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Stop();
	}

	private void OnEventSweep(BossChallengeExLevelInfo _1)
	{
		StartBossLevelSweepNetTask(_1.Id);
	}

	private void StartBossLevelSweepNetTask(int _1, Action _1 = null, ItemGetApproachData _1 = null)
	{
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024FfD(_1, out _2))
		{
			WorldMapUtil.HanleEnterLevelError(_2);
			return;
		}
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		NewBossChallengeSweepNetTask newBossChallengeSweepNetTask = new NewBossChallengeSweepNetTask(_1);
		newBossChallengeSweepNetTask.EventOnStop += (Task task) =>
		{
			NewBossChallengeSweepNetTask newBossChallengeSweepNetTask2 = task as NewBossChallengeSweepNetTask;
			if (newBossChallengeSweepNetTask2.Result == 0)
			{
				if (State == TaskState.Running)
				{
					collection.CollectFromTaskAfterReceive(task);
					SweepResultUITask.StartTaskBossChallengeEx(_1, collection, _1, delegate
					{
						Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_exEntryInfo = uIIntentCustom.GetClassParam<BossChallengeExEntryInfo>("BossChallengeExEntryInfo");
		}
	}
}
