using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleType2UITask(string _1) : UITask(typeof(CTriditionalStyleType2UITask).Name)
{
	private static string ParamKey_EntryId = "EntryId";

	private CTriditionalStyleType2UIController m_mainCtrl;

	private int m_entryId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CTriditionalStyleType2UILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BaiJieWenDaoPrefab_ABS/BaiJieWenDaoUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CTriditionalStyleType2UILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CTriditionalStyleType2UIController"),
			m_ctrlName = "CTriditionalStyleType2UIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CTriditionalStyleType2UITask StartUITask(UIIntent _1, int _1, Action _1 = null)
	{
		EquipSeparatorWrapper.SendEnterEquipSeparator(OperationalActivityType.OperationalActivityType_CTriditionalStyle);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CTriditionalStyleType2UITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
		CTriditionalStyleType2UITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as CTriditionalStyleType2UITask;
		if (obj == null)
		{
			Debug.LogError("start CTriditionalStyleType2UITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_rankButton", null);
			m_mainCtrl.SetButtonClickListener("m_missionButton", null);
			m_mainCtrl.SetButtonClickListener("m_battleButton", null);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", null);
			m_mainCtrl.SetButtonClickListener("m_chiYouButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CTriditionalStyleType2UIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rankButton", OnRankButtonClick);
			m_mainCtrl.SetButtonClickListener("m_missionButton", OnAchievementButtonClick);
			m_mainCtrl.SetButtonClickListener("m_battleButton", OnBattleButtonClick);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", OnPeizhuangClick);
			m_mainCtrl.SetButtonClickListener("m_chiYouButton", OnHeroDetailButtonClick);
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
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.UpdatePanel(m_entryId);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		CTriditionalStyleUtil.UpdateRedPoint();
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask(Pause);
		});
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		int activityId = GetActivityId();
		ConfigDataOperationalActivityDescription configDataOperationalActivityDescription = ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(activityId);
		if (configDataOperationalActivityDescription != null)
		{
			FunctionDescUITask.StartTask(configDataOperationalActivityDescription);
		}
		else
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_CTriditionalStyle);
		}
	}

	private void OnAchievementButtonClick(UIControllerBase _1)
	{
		ConfigDataCTriditionalStyleEntryInfo configDataCTriditionalStyleEntryInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryInfo(m_entryId);
		CommonActivityAchievementUITask.StartUITask(m_currIntent, configDataCTriditionalStyleEntryInfo.MissionIds, null, () =>
		{
			CTriditionalStyleUtil.UpdateRedPoint();
		});
	}

	private void OnRankButtonClick(UIControllerBase _1)
	{
		CTriditionalStyleRankUITask.StartUITask(m_currIntent, m_entryId, 1, null, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnBattleButtonClick(UIControllerBase _1)
	{
		CTriditionalStyleType2SelectTreasureUITask.StartUITask(m_currIntent, m_entryId);
		Pause();
	}

	private void OnPeizhuangClick(UIControllerBase _1)
	{
		EquipSeparatorMainUITask.StartUITask(OperationalActivityType.OperationalActivityType_CTriditionalStyle, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnHeroDetailButtonClick(UIControllerBase _1)
	{
		CTriditionalStyleType2CharListUITask.StartUITask(m_entryId);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
		}
	}

	private int GetActivityId()
	{
		return ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryInfo(m_entryId)?.ActivityID ?? 0;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_DuWanSanQing");
	}
}
