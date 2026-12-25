using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HuanShouJieJinPanChooseUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouJieJinPanChooseUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouChooseCrystallizationPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouJieJinPanChooseUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouJieJinPanChooseUICtrl"),
			m_ctrlName = "HuanShouJieJinPanChooseUICtrl"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouJieJinPanChooseUITaskLayer",
			m_attachPath = "./Root/UnlockPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouJieJinPanUnlockCtrl"),
			m_ctrlName = "HuanShouJieJinPanUnlockCtrl"
		}
	};

	private HuanShouJieJinPanChooseUICtrl m_mainCtrl;

	private HuanShouJieJinPanUnlockCtrl m_unLockCtrl;

	private List<ConfigDataSBSectHuanShouCrystalPlateInfo> m_data = new List<ConfigDataSBSectHuanShouCrystalPlateInfo>();

	private int m_selectIndex;

	private int m_crystalPlanId;

	private SBSectHuanShouCrystalPlanInfo m_crystalPlanInfo;

	private const string Param_Index = "p1";

	private const string Param_PlanId = "p2";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouJieJinPanChooseUITask StartTask(UIIntent p1, int p2, int p3 = 0)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(HuanShouJieJinPanChooseUITask).Name);
		uIIntentReturnable.SetParam("p1", p3);
		uIIntentReturnable.SetParam("p2", p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as HuanShouJieJinPanChooseUITask;
	}

	public HuanShouJieJinPanChooseUITask(string p1)
		: base(typeof(HuanShouJieJinPanChooseUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as HuanShouJieJinPanChooseUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackClick);
			m_mainCtrl.SetButtonClickListener("m_conditionButton", OnUnLockConditionClick);
			m_mainCtrl.SetButtonClickListener("m_useButton", OnSelectClick);
			m_mainCtrl.ActionOnToggleClick = OnToggleClick;
		}
		m_unLockCtrl = m_uiCtrlArray[1] as HuanShouJieJinPanUnlockCtrl;
		if (m_unLockCtrl != null)
		{
			m_unLockCtrl.SetButtonClickListener("m_closeButton", OnLockUIClose);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnToggleClick = null;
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
		int curSeasonID = SBSectHomeUIUtil.GetCurSeasonID();
		Dictionary<int, ConfigDataSBSectHuanShouCrystalPlateInfo> allConfigDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalPlateInfo();
		m_data.Clear();
		foreach (KeyValuePair<int, ConfigDataSBSectHuanShouCrystalPlateInfo> item in allConfigDataSBSectHuanShouCrystalPlateInfo)
		{
			if (item.Value.SeasonId == curSeasonID)
			{
				m_data.Add(item.Value);
			}
		}
		List<SBSectHuanShouCrystalPlanInfo> p = GameStaticVar.gamePlayer._0024CEe();
		m_crystalPlanInfo = p.GetValueSafely(m_crystalPlanId);
	}

	protected override void UpdateView()
	{
		if (IsNeedUpdateDataCache())
		{
			UIProcess p = m_mainCtrl.CreateUIProcess(p1: true);
			PlayUIProcess(p);
			m_mainCtrl.UpdateData(m_data, m_crystalPlanInfo);
		}
		m_mainCtrl.UpdateView(m_selectIndex);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_selectIndex = p1.GetStructParam<int>("p1");
		m_crystalPlanId = p1.GetStructParam<int>("p2");
	}

	private void OnToggleClick(int p1)
	{
		if (m_selectIndex != p1)
		{
			m_selectIndex = p1;
			StartUpdatePipeLine();
		}
	}

	private void OnBackClick(UIControllerBase p1)
	{
		UIProcess p2 = m_mainCtrl.CreateUIProcess(p1: false);
		PlayUIProcess(p2, p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnUnLockConditionClick(UIControllerBase p1)
	{
		ConfigDataSBSectHuanShouCrystalPlateInfo valueSafely = m_data.GetValueSafely(m_selectIndex);
		if (valueSafely != null && !GameStaticVar.gamePlayer._0024zee(valueSafely.ID))
		{
			m_unLockCtrl.UpdateInfo(valueSafely);
			m_unLockCtrl.Show(p1: true);
		}
	}

	private void OnSelectClick(UIControllerBase p1)
	{
		ConfigDataSBSectHuanShouCrystalPlateInfo plateConfig = m_data.GetValueSafely(m_selectIndex);
		if (plateConfig == null || !GameStaticVar.gamePlayer._0024zee(plateConfig.ID))
		{
			return;
		}
		SBSectHuanShouCrystalPlanChangePlateNetTask netTask = new SBSectHuanShouCrystalPlanChangePlateNetTask(m_crystalPlanId, plateConfig.ID);
		netTask.EventOnStop += (Task task) =>
		{
			if (netTask.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(netTask.Result);
			}
			else
			{
				UIProcess p2 = m_mainCtrl.CreateUIProcess(p1: false);
				PlayUIProcess(p2, p2: true, (UIProcess uIProcess, bool flag) =>
				{
					Pause();
					ReturnPrevUITask();
					Singleton<EventManager>.Instance._0024cOb(EventID.HuanShou_PlateChooseChg, m_crystalPlanId, plateConfig.ID);
				});
			}
		};
		netTask.Start();
	}

	private void OnLockUIClose(UIControllerBase p1)
	{
		m_unLockCtrl.Show(p1: false);
	}
}
