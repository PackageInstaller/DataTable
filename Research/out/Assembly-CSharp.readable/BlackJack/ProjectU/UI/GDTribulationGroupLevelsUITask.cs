using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class GDTribulationGroupLevelsUITask(string p1) : UITask(typeof(GDTribulationGroupLevelsUITask).Name)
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

	public static GDTribulationGroupLevelsUITask StartUITask(int p1, int p2, UIIntent p3)
	{
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1) == null)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(GDTribulationGroupLevelsUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, p1);
		uIIntentReturnable.SetParam(ParamKey_GroupId, p2);
		GDTribulationGroupLevelsUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as GDTribulationGroupLevelsUITask;
		if (obj == null)
		{
			Debug.LogError("start GDTribulationGroupLevelsUITask failed.");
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationGroupLevelsUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnBattleClick(ConfigDataGDTribulationLevelInfo p1)
	{
		GDBattleStartNetTask gDBattleStartNetTask = new GDBattleStartNetTask(p1.EntryId, p1.ID);
		Action<GDBattleStartNetTask> p2 = (GDBattleStartNetTask gDBattleStartNetTask2) =>
		{
			if (gDBattleStartNetTask2 != null && gDBattleStartNetTask2.Result == 0)
			{
				ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(p1.NormalBattleInfo.DeforeDialogueId);
				ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.NormalBattleInfo.BattleSceneID);
				Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_GDTribulation, configDataBattleSceneInfo.ID, configDataDialogueInfo);
				BattleStaticVar.PreIntent = GDTribulationMainUtil.GetBattleReturnIntent(p1.EntryId);
			}
		};
		gDBattleStartNetTask.Send(p2);
	}

	private void OnAchieveClick(ConfigDataGDTribulationLevelInfo p1)
	{
		if (p1 != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.NormalBattleInfo.BattleSceneID);
			if (configDataBattleSceneInfo != null)
			{
				AchievementUITask.Show(configDataBattleSceneInfo, p2: true, BattleType.BattleType_GDTribulation);
			}
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			m_groupId = uIIntentCustom.GetStructParam<int>(ParamKey_GroupId);
		}
	}
}
