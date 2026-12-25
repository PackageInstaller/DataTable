using System;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardSweepUITask(string p1) : UITask(typeof(SoulAbyssNewHardSweepUITask).Name)
{
	private int m_newHardSweepGroupId;

	private SoulAbyssNewHardSweepUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulAbyssNewHardSweepUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/SweepUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulAbyssNewHardSweepUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulAbyssNewHardSweepUIController"),
			m_ctrlName = "SoulAbyssNewHardSweepUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SoulAbyssNewHardSweepUITask StartUITask(int p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulAbyssNewHardSweepUITask).Name);
		uIIntentCustom.SetParam("newHardSweepGroupId", p1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as SoulAbyssNewHardSweepUITask;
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

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SoulAbyssNewHardSweepUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnSweepBtnClick = OnGotoSweepBtnClick;
			m_mainCtrl.ActionOnCloseBtnClick = OnCloseBtnClick;
			m_mainCtrl.ActionOnSweepRewardItemClick = OnSweepAccumulateRewardClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		bool p = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainCtrl.ShowUI(m_newHardSweepGroupId, p);
	}

	private void OnGotoSweepBtnClick()
	{
		int roundId = GameStaticVar.gamePlayer._0024ghD();
		if (!GameStaticVar.gamePlayer._0024IhD(roundId, out var p))
		{
			if (p == 2005)
			{
				BuyEnergyUITask.StartUITask();
			}
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
			return;
		}
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		int prevBagSoulCount = GameStaticVar.gamePlayer._0024niD<SoulItemInfo>().Count();
		AbyssChallengeNewHardSweepNetTask netTask = new AbyssChallengeNewHardSweepNetTask(roundId);
		netTask.Send((AbyssChallengeNewHardSweepNetTask abyssChallengeNewHardSweepNetTask) =>
		{
			if (abyssChallengeNewHardSweepNetTask.Result == 0)
			{
				collection.CollectFromTaskAfterReceive(netTask);
				SweepResultUITask.StartSweepTask(SweepResultUITask.ESweepType.SoulAbyssNewHard, roundId, collection, null, (bool flag) =>
				{
					Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
					m_mainCtrl.ShowUI(m_newHardSweepGroupId, p2: false);
					if (flag && GameStaticVar.gamePlayer._0024niD<SoulItemInfo>().Count() > prevBagSoulCount)
					{
						BagUtilty.TryShowBagSoulFullWarning(CurrentIntent);
					}
				});
			}
			else
			{
				TipWindowUITask.ShowTipWindow(abyssChallengeNewHardSweepNetTask.Result, TipWindowUITask.TipType.Normal);
			}
		});
	}

	private void OnSweepAccumulateRewardClick(int p1)
	{
		int p2 = GameStaticVar.gamePlayer._0024ghD();
		if (!GameStaticVar.gamePlayer._0024khD(p2, p1, out var p3))
		{
			TipWindowUITask.ShowTipWindow(p3, TipWindowUITask.TipType.Normal);
			return;
		}
		new AbyssChallengeNewHardSweepAccumulateRewardNetTask(p2, p1).Send((AbyssChallengeNewHardSweepAccumulateRewardNetTask abyssChallengeNewHardSweepAccumulateRewardNetTask) =>
		{
			if (abyssChallengeNewHardSweepAccumulateRewardNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(abyssChallengeNewHardSweepAccumulateRewardNetTask.Rewards, p2: false, () =>
				{
					m_mainCtrl.ShowUI(m_newHardSweepGroupId, p2: false);
				});
			}
			else
			{
				TipWindowUITask.ShowTipWindow(abyssChallengeNewHardSweepAccumulateRewardNetTask.Result, TipWindowUITask.TipType.Normal);
			}
		});
	}

	private void OnCloseBtnClick()
	{
		m_mainCtrl.CloseUI(Pause);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_newHardSweepGroupId = uIIntentCustom.GetStructParam<int>("newHardSweepGroupId");
		}
	}
}
