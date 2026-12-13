using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectDefenseArrayShareUITask(string _1) : UITask(typeof(SBSectDefenseArrayShareUITask).Name)
{
	private bool m_isCopyMode;

	private int m_cityGateId;

	private int m_cityGateLevel;

	private string m_shareCode;

	private SBSectDefenseArrayShareUIController m_arrayShareUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ExportOrImportUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/ExportOrImportWindowUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ExportOrImportUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectDefenseArrayShareUIController"),
			m_ctrlName = "SBSectDefenseArrayShareUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectDefenseArrayShareUITask StartUITask(bool _1, int _1, int _1, string _1 = null, UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectDefenseArrayShareUITask).Name, _1 ? "Copy" : "Paste");
		uIIntentReturnable.SetParam("cityGateId", _1);
		uIIntentReturnable.SetParam("cityGateLevel", _1);
		uIIntentReturnable.SetParam("stringKey", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as SBSectDefenseArrayShareUITask;
	}

	private void ExtractParam(UIIntent _1)
	{
		if (_1 is UIIntentCustom)
		{
			m_cityGateId = ((UIIntentCustom)_1).GetStructParam<int>("cityGateId");
			m_cityGateLevel = ((UIIntentCustom)_1).GetStructParam<int>("cityGateLevel");
			m_shareCode = ((UIIntentCustom)_1).GetClassParam<string>("stringKey");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_isCopyMode = CurrentIntent.TargetMode == "Copy";
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_arrayShareUICtrl = m_uiCtrlArray[0] as SBSectDefenseArrayShareUIController;
		if (m_arrayShareUICtrl != null)
		{
			m_arrayShareUICtrl.ActionOnClose = OnCloseBtnClick;
			m_arrayShareUICtrl.ActionOnImportBtnClick = OnImportBtnClick;
		}
	}

	protected override void UpdateView()
	{
		ConfigDataSelfBuildSectCityInfo configDataSelfBuildSectCityInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectCityInfo(m_cityGateId);
		m_arrayShareUICtrl.ShowUI(m_isCopyMode, m_shareCode, configDataSelfBuildSectCityInfo.Name);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseBtnClick()
	{
		m_arrayShareUICtrl.CloseUI(Pause);
	}

	private void OnImportBtnClick(string _1)
	{
		SBSectDefenseImportNetTask sBSectDefenseImportNetTask = new SBSectDefenseImportNetTask(_1);
		sBSectDefenseImportNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is SBSectDefenseImportNetTask { Result: 0, DefenseInfo: not null } sBSectDefenseImportNetTask2) || sBSectDefenseImportNetTask2.DefenseInfo.SeasonId != GameStaticVar.gamePlayer._0024SyD())
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectShareCodeExpire);
			}
			else if (sBSectDefenseImportNetTask2.DefenseInfo.CityId != m_cityGateId)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectShareCodeNotMatch);
			}
			else
			{
				SBSectDefenseArrayDetailUITask.StartUITask(m_cityGateLevel, sBSectDefenseImportNetTask2.DefenseInfo, CurrentIntent, () =>
				{
					UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(SBSectDefenseArrayDetailUITask).Name);
					if (uITaskBase != null)
					{
						OnCloseBtnClick();
						uITaskBase.ReturnFromRedirectPipLineOnLoadAllResCompleted();
					}
				});
			}
		};
		sBSectDefenseImportNetTask.Start();
	}
}
