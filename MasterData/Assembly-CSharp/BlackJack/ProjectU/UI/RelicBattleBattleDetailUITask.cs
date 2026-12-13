using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class RelicBattleBattleDetailUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "RelicBattleBattleDetailUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LingQiZhanPrefab_ABS/LingQiZhanLevelPopUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "RelicBattleBattleDetailUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RelicBattleBattleDetailUICtrl"),
			m_ctrlName = "RelicBattleBattleDetailUICtrl"
		}
	};

	private RelicBattleBattleDetailUICtrl m_mainCtrl;

	private RelicBattleLevelInfo m_relicLevelInfo;

	private ConfigDataRelicBattleLevelInfo m_config;

	private int m_entryId;

	private int m_levelId;

	private static string m_entryIdParamKey = "p0";

	private static string m_LevelIdParamKey = "p1";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static RelicBattleBattleDetailUITask StartTask(int _1, int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("RelicBattleBattleDetailUITask");
		uIIntentCustom.SetParam(m_entryIdParamKey, _1);
		uIIntentCustom.SetParam(m_LevelIdParamKey, _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as RelicBattleBattleDetailUITask;
	}

	public RelicBattleBattleDetailUITask(string _1)
		: base("RelicBattleBattleDetailUITask")
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as RelicBattleBattleDetailUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_missionButton", OnMissionClick);
			m_mainCtrl.SetButtonClickListener("m_resetButton", OnResetClick);
			m_mainCtrl.SetButtonClickListener("m_attackButton", GoToBattle);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_relicLevelInfo, m_config);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_entryId = _1.GetStructParam<int>(m_entryIdParamKey);
		m_levelId = _1.GetStructParam<int>(m_LevelIdParamKey);
		m_relicLevelInfo = RelicBattleMainUtil.GetLevelInfo(m_entryId, m_levelId);
		if (m_relicLevelInfo == null)
		{
			Debug.LogError("[RelicBattleDetailUITask error] RelicBattleLevelInfo is null");
		}
		m_config = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(m_levelId);
	}

	private void GoToBattle(UIControllerBase _1)
	{
		if (!m_relicLevelInfo.FirstPass && !m_playerContext.GamePlayer._0024bDD(m_config.FirstPassEnergy))
		{
			TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
			BuyEnergyUITask.StartUITask();
			return;
		}
		RelicBattleStartNetTask relicBattleStartNetTask = new RelicBattleStartNetTask(m_entryId, m_levelId);
		Action<RelicBattleStartNetTask> action = (RelicBattleStartNetTask relicBattleStartNetTask2) =>
		{
			if (relicBattleStartNetTask2.Result == 0)
			{
				Singleton<BattleManager>.Instance.StartBattle(m_config.BattleSceneId);
				BattleStaticVar.PreIntent = RelicBattleMainUtil.GetBattleReturnIntent();
			}
		};
		relicBattleStartNetTask.Send(action);
	}

	private void OnMissionClick(UIControllerBase _1)
	{
		RelicBattleMissionUITask.StartTask(m_relicLevelInfo, m_config);
	}

	private void OnResetClick(UIControllerBase _1)
	{
		if (m_relicLevelInfo.BattleRecordInfo == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RelicBattleNoRecordTip);
		}
		else
		{
			MessageBox.Show(StringTableId.StringTableId_RelicBattleResetRecordTip, OnResetConfirm, null);
		}
	}

	private void OnResetConfirm()
	{
		RelicBattleResetNetTask relicBattleResetNetTask = new RelicBattleResetNetTask(m_entryId, m_levelId);
		Action<RelicBattleResetNetTask> action = (RelicBattleResetNetTask relicBattleResetNetTask2) =>
		{
			if (relicBattleResetNetTask2.Result == 0)
			{
				StartUpdatePipeLine();
			}
		};
		relicBattleResetNetTask.Send(action);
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
}
