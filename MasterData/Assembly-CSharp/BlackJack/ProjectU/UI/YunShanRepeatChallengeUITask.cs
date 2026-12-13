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

public class YunShanRepeatChallengeUITask(string _1) : UITask(typeof(YunShanRepeatChallengeUITask).Name)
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

	public static YunShanRepeatChallengeUITask StartUITask(UIIntent _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(YunShanRepeatChallengeUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_AreaId, _1);
		YunShanRepeatChallengeUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as YunShanRepeatChallengeUITask;
		if (obj == null)
		{
			Debug.LogError("start YunShanRepeatChallengeUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("YunShanRepeatChallengeUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnBattleButtonClick(int _1)
	{
		Debug.Log("YunShanRepeatChallengeUITask.OnBattleButtonClick");
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024WZD(_1, out _2))
		{
			WorldMapUtil.HanleEnterLevelError(_2);
			return;
		}
		YunShanRepeatChallengeStartBattleNetTask yunShanRepeatChallengeStartBattleNetTask = new YunShanRepeatChallengeStartBattleNetTask(_1);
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
					ConfigDataYunShanRepeatInfo configDataYunShanRepeatInfo = ConfigDataLoader.Instance.GetConfigDataYunShanRepeatInfo(_1);
					Singleton<BattleManager>.Instance.StartBattle(configDataYunShanRepeatInfo.BattleSceneId, false, true);
				}
			}
		};
		yunShanRepeatChallengeStartBattleNetTask.Start();
	}

	private void OnSweepButtonClick(int _1)
	{
		Debug.Log("YunShanRepeatChallengeUITask.OnSweepButtonClick");
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024xZD(_1, out _2))
		{
			WorldMapUtil.HanleEnterLevelError(_2);
			return;
		}
		YunShanRepeatChallengeSweepNetTask yunShanRepeatChallengeSweepNetTask = new YunShanRepeatChallengeSweepNetTask(_1);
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
