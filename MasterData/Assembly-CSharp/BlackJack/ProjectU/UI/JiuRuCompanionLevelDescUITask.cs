using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class JiuRuCompanionLevelDescUITask(string _1) : UITask(typeof(JiuRuCompanionLevelDescUITask).Name)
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

	public static JiuRuCompanionLevelDescUITask StartUITask(UIIntent _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(JiuRuCompanionLevelDescUITask).Name);
		uIIntentReturnable.SetParam("Level", _1);
		JiuRuCompanionLevelDescUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as JiuRuCompanionLevelDescUITask;
		if (obj == null)
		{
			Debug.LogError("start JiuRuCompanionLevelDescUITask failed.");
		}
		return obj;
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	protected void OnBattleButtonClick(UIControllerBase _1)
	{
		Debug.Log("JiuRuCompanionLevelDescUITask.OnBattleButtonClick");
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_JiuruCompanion);
		if (iLBOperationalActivityBase == null || iLBOperationalActivityBase._0024uIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024BCe(m_level, out _2))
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

	private void OnAffixTabDescButtonClick(int _1)
	{
		Debug.Log("JiuRuCompanionLevelDescUITask.OnAffixTabDescButtonClick");
		m_mainCtrl.ShowOrCloseAffixDescPanel(_1: true);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("JiuRuCompanionLevelDescUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	protected void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_level = uIIntentCustom.GetStructParam<int>("Level");
		}
	}
}
