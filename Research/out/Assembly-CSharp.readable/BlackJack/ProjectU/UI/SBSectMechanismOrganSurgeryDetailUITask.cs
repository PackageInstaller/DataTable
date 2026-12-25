using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganSurgeryDetailUITask(string p1) : UITask(typeof(SBSectMechanismOrganSurgeryDetailUITask).Name)
{
	private static string ParamKey_OrganSurgeryId = "OrganSurgeryId";

	private int m_organSurgeryId;

	private SBSectMechanismOrganSurgeryDetailUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SBSectMechanismOrganSurgeryDetailUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVBeastPopUpPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectMechanismOrganSurgeryDetailUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectMechanismOrganSurgeryDetailUIController"),
			m_ctrlName = "SBSectMechanismOrganSurgeryDetailUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectMechanismOrganSurgeryDetailUITask StartUITask(UIIntent p1, int p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SBSectMechanismOrganSurgeryDetailUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_OrganSurgeryId, p2);
		SBSectMechanismOrganSurgeryDetailUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as SBSectMechanismOrganSurgeryDetailUITask;
		if (obj == null)
		{
			Debug.LogError("start SBSectMechanismOrganSurgeryDetailUITask failed.");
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
			m_mainCtrl.SetButtonClickListener("m_bgBackButton", null);
			m_mainCtrl.SetButtonClickListener("m_cancelButton", null);
			m_mainCtrl.SetButtonClickListener("m_learnButton", null);
			m_mainCtrl.SetButtonClickListener("m_costItemButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SBSectMechanismOrganSurgeryDetailUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_bgBackButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_cancelButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_learnButton", OnLearnButtonClick);
			m_mainCtrl.SetButtonClickListener("m_costItemButton", OnCostItemClick);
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
		m_mainCtrl.UpdatePanel(m_organSurgeryId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("SBSectMechanismOrganSurgeryDetailUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnLearnButtonClick(UIControllerBase p1)
	{
		Debug.Log("SBSectMechanismOrganSurgeryDetailUITask.OnLearnButtonClick");
		SBSectMechanismOrganSurgeryLearnNetTask sBSectMechanismOrganSurgeryLearnNetTask = new SBSectMechanismOrganSurgeryLearnNetTask(m_organSurgeryId);
		sBSectMechanismOrganSurgeryLearnNetTask.EventOnStop += (Task task) =>
		{
			if (task is SBSectMechanismOrganSurgeryLearnNetTask { Result: 0 })
			{
				ConfigDataSelfBuildSectOrganSurgeryInfo organSurgeryConfig = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(m_organSurgeryId);
				StartUpdatePipeLine(null, p2: false, p3: false, p4: true, (bool flag) =>
				{
					PlayUIProcess(m_mainCtrl.GetStudyUIProcess(), p2: true, (UIProcess uIProcess, bool flag2) =>
					{
						TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectOrganUpgradeConditionTip), ConfigDataUtils._0024Shb(organSurgeryConfig.NameStrKey)));
					});
				});
			}
		};
		sBSectMechanismOrganSurgeryLearnNetTask.Start();
	}

	private void OnCostItemClick(UIControllerBase p1)
	{
		Debug.Log("SBSectMechanismOrganSurgeryDetailUITask.OnCostItemClick");
		ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(m_organSurgeryId);
		ItemInfo obj = ((configDataSelfBuildSectOrganSurgeryInfo.StudyCost.Count > 0) ? configDataSelfBuildSectOrganSurgeryInfo.StudyCost.get_Item(0) : null);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(obj?.ItemId ?? 0);
		if (configDataItemInfo != null)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(configDataItemInfo.ItemType, configDataItemInfo.ID, m_mainCtrl.m_costItemButton.gameObject);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_organSurgeryId = uIIntentCustom.GetStructParam<int>(ParamKey_OrganSurgeryId);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
