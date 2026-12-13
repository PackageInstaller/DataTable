using System;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardSweepUITask(string _1) : UITask(typeof(SoulAbyssNewHardSweepUITask).Name)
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

	public static SoulAbyssNewHardSweepUITask StartUITask(int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulAbyssNewHardSweepUITask).Name);
		uIIntentCustom.SetParam("newHardSweepGroupId", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as SoulAbyssNewHardSweepUITask;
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

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainCtrl.ShowUI(m_newHardSweepGroupId, flag);
	}

	private void OnGotoSweepBtnClick()
	{
		int roundId = GameStaticVar.gamePlayer._0024FbD();
		if (!GameStaticVar.gamePlayer._0024ibD(roundId, out var ))
		{
			if ( == 2005)
			{
				BuyEnergyUITask.StartUITask();
			}
			TipWindowUITask.ShowTipWindow(, TipWindowUITask.TipType.Normal);
			return;
		}
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		int prevBagSoulCount = GameStaticVar.gamePlayer._0024McD<SoulItemInfo>().Count();
		AbyssChallengeNewHardSweepNetTask netTask = new AbyssChallengeNewHardSweepNetTask(roundId);
		netTask.Send((AbyssChallengeNewHardSweepNetTask abyssChallengeNewHardSweepNetTask) =>
		{
			if (abyssChallengeNewHardSweepNetTask.Result == 0)
			{
				collection.CollectFromTaskAfterReceive(netTask);
				SweepResultUITask.StartSweepTask(SweepResultUITask.ESweepType.SoulAbyssNewHard, roundId, collection, null, (bool flag) =>
				{
					Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
					m_mainCtrl.ShowUI(m_newHardSweepGroupId, _1: false);
					if (flag && GameStaticVar.gamePlayer._0024McD<SoulItemInfo>().Count() > prevBagSoulCount)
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

	private void OnSweepAccumulateRewardClick(int _1)
	{
		int num = GameStaticVar.gamePlayer._0024FbD();
		if (!GameStaticVar.gamePlayer._0024JbD(num, _1, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		new AbyssChallengeNewHardSweepAccumulateRewardNetTask(num, _1).Send((AbyssChallengeNewHardSweepAccumulateRewardNetTask abyssChallengeNewHardSweepAccumulateRewardNetTask) =>
		{
			if (abyssChallengeNewHardSweepAccumulateRewardNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(abyssChallengeNewHardSweepAccumulateRewardNetTask.Rewards, _1: false, () =>
				{
					m_mainCtrl.ShowUI(m_newHardSweepGroupId, _1: false);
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_newHardSweepGroupId = uIIntentCustom.GetStructParam<int>("newHardSweepGroupId");
		}
	}
}
