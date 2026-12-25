using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class YunShanRepeatChallengeUITask(string p1) : UITask(typeof(YunShanRepeatChallengeUITask).Name)
{
	private static string ParamKey_AreaId = "AreaId";

	private int m_areaId;

	private List<int> m_levelIdList = new List<int>();

	private YunShanRepeatChallengeUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "YunShanRepeatChallengeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/XYJChapterPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "YunShanRepeatChallengeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.YunShanRepeatChallengeUIController"),
			m_ctrlName = "YunShanRepeatChallengeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static YunShanRepeatChallengeUITask StartUITask(UIIntent p1, int p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(YunShanRepeatChallengeUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_AreaId, p2);
		YunShanRepeatChallengeUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as YunShanRepeatChallengeUITask;
		if (obj == null)
		{
			Debug.LogError("start YunShanRepeatChallengeUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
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
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
			m_mainCtrl.EventOnBattleButtonClick -= OnBattleButtonClick;
			m_mainCtrl.EventOnSweepButtonClick -= OnSweepButtonClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as YunShanRepeatChallengeUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.EventOnBattleButtonClick += OnBattleButtonClick;
			m_mainCtrl.EventOnSweepButtonClick += OnSweepButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_levelIdList.Clear();
		foreach (ConfigDataYunShanRepeatInfo value in ConfigDataLoader.Instance.GetAllConfigDataYunShanRepeatInfo().Values)
		{
			if (value.Area == m_areaId)
			{
				m_levelIdList.Add(value.ID);
			}
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_levelIdList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("YunShanRepeatChallengeUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnBattleButtonClick(int p1)
	{
		Debug.Log("YunShanRepeatChallengeUITask.OnBattleButtonClick");
		int p2 = 0;
		if (!GameStaticVar.gamePlayer._0024ehe(p1, out p2))
		{
			WorldMapUtil.HanleEnterLevelError(p2);
			return;
		}
		YunShanRepeatChallengeStartBattleNetTask yunShanRepeatChallengeStartBattleNetTask = new YunShanRepeatChallengeStartBattleNetTask(p1);
		yunShanRepeatChallengeStartBattleNetTask.EventOnStop += (Task task) =>
		{
			if (task is YunShanRepeatChallengeStartBattleNetTask yunShanRepeatChallengeStartBattleNetTask2)
			{
				if (yunShanRepeatChallengeStartBattleNetTask2.Result != 0)
				{
					WorldMapUtil.HanleEnterLevelError(yunShanRepeatChallengeStartBattleNetTask2.Result);
				}
				else
				{
					ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(p1);
					Singleton<BattleManager>.Instance.StartBattle(configDataYunShanRepeatInfo.BattleSceneId, p2: false, p3: true);
				}
			}
		};
		yunShanRepeatChallengeStartBattleNetTask.Start();
	}

	private void OnSweepButtonClick(int p1)
	{
		Debug.Log("YunShanRepeatChallengeUITask.OnSweepButtonClick");
		int p2 = 0;
		if (!GameStaticVar.gamePlayer._0024Ehe(p1, out p2))
		{
			WorldMapUtil.HanleEnterLevelError(p2);
			return;
		}
		YunShanRepeatChallengeSweepNetTask yunShanRepeatChallengeSweepNetTask = new YunShanRepeatChallengeSweepNetTask(p1);
		yunShanRepeatChallengeSweepNetTask.EventOnStop += (Task task) =>
		{
			YunShanRepeatChallengeSweepNetTask yunShanRepeatChallengeSweepNetTask2 = task as YunShanRepeatChallengeSweepNetTask;
			if (yunShanRepeatChallengeSweepNetTask2.Result != 0)
			{
				WorldMapUtil.HanleEnterLevelError(yunShanRepeatChallengeSweepNetTask2.Result);
			}
			else
			{
				ShowRewardUITask.StartUITask(yunShanRepeatChallengeSweepNetTask2.RewardList);
				StartUpdatePipeLine();
			}
		};
		yunShanRepeatChallengeSweepNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_areaId = uIIntentCustom.GetStructParam<int>(ParamKey_AreaId);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
