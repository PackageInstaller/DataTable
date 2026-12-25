using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class JiuRuCompanionLevelDescUITask(string p1) : UITask(typeof(JiuRuCompanionLevelDescUITask).Name)
{
	protected const string ParamKey_Level = "Level";

	private JiuRuCompanionLevelDescUIController m_mainCtrl;

	private int m_level;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JiuRuCompanionLevelDescUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiuRuZhiJing_ABS/JiuRuZhiJingFightUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JiuRuCompanionLevelDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JiuRuCompanionLevelDescUIController"),
			m_ctrlName = "JiuRuCompanionLevelDescUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static JiuRuCompanionLevelDescUITask StartUITask(UIIntent p1, int p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(JiuRuCompanionLevelDescUITask).Name);
		uIIntentReturnable.SetParam("Level", p2);
		JiuRuCompanionLevelDescUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as JiuRuCompanionLevelDescUITask;
		if (obj == null)
		{
			Debug.LogError("start JiuRuCompanionLevelDescUITask failed.");
		}
		return obj;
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
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_battleButton", null);
			m_mainCtrl.SetButtonClickListener("m_sweepButton", null);
			m_mainCtrl.EventOnAffixTabDescButtonClick -= OnAffixTabDescButtonClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JiuRuCompanionLevelDescUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_battleButton", OnBattleButtonClick);
			m_mainCtrl.SetButtonClickListener("m_sweepButton", OnBattleButtonClick);
			m_mainCtrl.EventOnAffixTabDescButtonClick += OnAffixTabDescButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(m_level);
		m_mainCtrl.UpdatePanel(m_level);
		m_mainCtrl.UpdateAffixDescPanel(configDataJiuruCompanionLevelInfo.AffixList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected void OnBattleButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuCompanionLevelDescUITask.OnBattleButtonClick");
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_JiuruCompanion);
		if (iLBOperationalActivityBase == null || iLBOperationalActivityBase._0024jke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		int p2 = 0;
		if (!GameStaticVar.gamePlayer._0024DDe(m_level, out p2))
		{
			JiuRuTowerCompanionStartBattleNetTask jiuRuTowerCompanionStartBattleNetTask = new JiuRuTowerCompanionStartBattleNetTask(m_level);
			jiuRuTowerCompanionStartBattleNetTask.EventOnStop += (Task task) =>
			{
				if (task is JiuRuTowerCompanionStartBattleNetTask jiuRuTowerCompanionStartBattleNetTask2)
				{
					if (jiuRuTowerCompanionStartBattleNetTask2.IsNetworkError)
					{
						Debug.LogError("JiuRuCompanionResetNetTask.IsNetworkError");
					}
					else if (jiuRuTowerCompanionStartBattleNetTask2.Result == 0)
					{
						ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(m_level);
						Singleton<BattleManager>.Instance.StartBattle(configDataJiuruCompanionLevelInfo.BattleSceneId);
					}
				}
			};
			jiuRuTowerCompanionStartBattleNetTask.Start();
			return;
		}
		JiuRuCompanionSweepNetTask jiuRuCompanionSweepNetTask = new JiuRuCompanionSweepNetTask(m_level);
		jiuRuCompanionSweepNetTask.EventOnStop += (Task task) =>
		{
			if (task is JiuRuCompanionSweepNetTask jiuRuCompanionSweepNetTask2)
			{
				if (jiuRuCompanionSweepNetTask2.IsNetworkError)
				{
					Debug.LogError("JiuRuCompanionSweepNetTask.IsNetworkError");
				}
				else if (jiuRuCompanionSweepNetTask2.Result == 0)
				{
					OnBackButtonClick(null);
				}
			}
		};
		jiuRuCompanionSweepNetTask.Start();
	}

	private void OnAffixTabDescButtonClick(int p1)
	{
		Debug.Log("JiuRuCompanionLevelDescUITask.OnAffixTabDescButtonClick");
		m_mainCtrl.ShowOrCloseAffixDescPanel(p1: true);
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuCompanionLevelDescUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	protected void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_level = uIIntentCustom.GetStructParam<int>("Level");
		}
	}
}
