using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class GDTribulationGroupLevelsUITask(string _1) : UITask(typeof(GDTribulationGroupLevelsUITask).Name)
{
	private static string ParamKey_EntryId = "EntryId";

	private static string ParamKey_GroupId = "id";

	private int m_entryId;

	private int m_groupId;

	private GDTribulationGroupLevelsUIUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GDTribulationGroupLevelsUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/ShenMoJieQiS4LevelUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationGroupLevelsUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationGroupLevelsUIUIController"),
			m_ctrlName = "GDTribulationGroupLevelsUIUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GDTribulationGroupLevelsUITask StartUITask(int _1, int _1, UIIntent _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1) == null)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GDTribulationGroupLevelsUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
		uIIntentReturnable.SetParam(ParamKey_GroupId, _1);
		GDTribulationGroupLevelsUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as GDTribulationGroupLevelsUITask;
		if (obj == null)
		{
			Debug.LogError("start GDTribulationGroupLevelsUITask failed.");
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
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GDTribulationGroupLevelsUIUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.OnBattleClick = OnBattleClick;
			m_mainCtrl.OnAchieveClick = OnAchieveClick;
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
		ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		m_mainCtrl.UpdatePanel(m_entryId, m_groupId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("GDTribulationGroupLevelsUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnBattleClick(ConfigDataGDTribulationLevelInfo _1)
	{
		GDBattleStartNetTask gDBattleStartNetTask = new GDBattleStartNetTask(_1.EntryId, _1.ID);
		Action<GDBattleStartNetTask> action = (GDBattleStartNetTask gDBattleStartNetTask2) =>
		{
			if (gDBattleStartNetTask2 != null && gDBattleStartNetTask2.Result == 0)
			{
				ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(_1.NormalBattleInfo.DeforeDialogueId);
				ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.NormalBattleInfo.BattleSceneID);
				Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_GDTribulation, configDataBattleSceneInfo.ID, configDataDialogueInfo);
				BattleStaticVar.PreIntent = GDTribulationMainUtil.GetBattleReturnIntent(_1.EntryId);
			}
		};
		gDBattleStartNetTask.Send(action);
	}

	private void OnAchieveClick(ConfigDataGDTribulationLevelInfo _1)
	{
		if (_1 != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.NormalBattleInfo.BattleSceneID);
			if (configDataBattleSceneInfo != null)
			{
				AchievementUITask.Show(configDataBattleSceneInfo, _1: true, BattleType.BattleType_GDTribulation);
			}
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			m_groupId = uIIntentCustom.GetStructParam<int>(ParamKey_GroupId);
		}
	}
}
