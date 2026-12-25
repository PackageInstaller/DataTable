using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectDefenseArrayShareUITask(string p1) : UITask(typeof(SBSectDefenseArrayShareUITask).Name)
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

	public static SBSectDefenseArrayShareUITask StartUITask(bool p1, int p2, int p3, string p4 = null, UIIntent p5 = null, Action p6 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p5, typeof(SBSectDefenseArrayShareUITask).Name, p1 ? "Copy" : "Paste");
		uIIntentReturnable.SetParam("cityGateId", p2);
		uIIntentReturnable.SetParam("cityGateLevel", p3);
		uIIntentReturnable.SetParam("stringKey", p4);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p6) as SBSectDefenseArrayShareUITask;
	}

	private void ExtractParam(UIIntent p1)
	{
		if (p1 is UIIntentCustom)
		{
			m_cityGateId = ((UIIntentCustom)p1).GetStructParam<int>("cityGateId");
			m_cityGateLevel = ((UIIntentCustom)p1).GetStructParam<int>("cityGateLevel");
			m_shareCode = ((UIIntentCustom)p1).GetClassParam<string>("stringKey");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1);
		return base.OnResume(p1, p2);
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

	private void OnImportBtnClick(string p1)
	{
		SBSectDefenseImportNetTask sBSectDefenseImportNetTask = new SBSectDefenseImportNetTask(p1);
		sBSectDefenseImportNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is SBSectDefenseImportNetTask { Result: 0, DefenseInfo: not null } sBSectDefenseImportNetTask2) || sBSectDefenseImportNetTask2.DefenseInfo.SeasonId != GameStaticVar.gamePlayer._0024zEe())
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
