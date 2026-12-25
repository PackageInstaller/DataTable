using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectPreparePVPMatchUITask(string p1) : UITask(typeof(SBSectPreparePVPMatchUITask).Name)
{
	private int m_selfCurRank;

	private SBSectPreparePVPMatchUIController m_preparePvpMatchUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SBSectPVPPrepareMatchUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVDuelUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectPVPPrepareMatchUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectPreparePVPMatchUIController"),
			m_ctrlName = "SBSectPreparePVPMatchUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectPreparePVPMatchUITask StartUITask(int p1, UIIntent p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(SBSectPreparePVPMatchUITask).Name);
		uIIntentReturnable.SetParam("SelfCurRank", p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as SBSectPreparePVPMatchUITask;
	}

	private void ExtractParam(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_selfCurRank = uIIntentCustom.GetStructParam<int>("SelfCurRank");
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
		return false;
	}

	protected override void UpdateDataCache()
	{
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
		m_preparePvpMatchUICtrl = m_uiCtrlArray[0] as SBSectPreparePVPMatchUIController;
		if (m_preparePvpMatchUICtrl != null)
		{
			m_preparePvpMatchUICtrl.ActionOnCloseBtnClick = OnCloseBtnClick;
			m_preparePvpMatchUICtrl.ActionOnMatchBtnClick = OnMatchBtnClick;
		}
	}

	protected override void UpdateView()
	{
		m_preparePvpMatchUICtrl.ShowUI(m_selfCurRank, !m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseBtnClick()
	{
		m_preparePvpMatchUICtrl.CloseUI(Stop);
	}

	private void OnMatchBtnClick()
	{
		if (!GameStaticVar.gamePlayer._0024ZEe(out var p, out var _))
		{
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
			StartUpdatePipeLine(CurrentIntent);
			return;
		}
		UIIntentReturnable returnableIntent = CurrentIntent as UIIntentReturnable;
		SBSectAttackDefenseUtility.StartSBSectPVPMatch((returnableIntent != null) ? returnableIntent.PrevTaskIntent : CurrentIntent, (bool flag, int p3) =>
		{
			if (!flag)
			{
				TipWindowUITask.ShowTipWindow(p3, TipWindowUITask.TipType.Normal);
			}
			else
			{
				m_preparePvpMatchUICtrl.CloseUI(() =>
				{
					Stop();
					if (returnableIntent != null && returnableIntent.PrevTaskIntent != null)
					{
						UIManager.Instance.PauseUITask(returnableIntent.PrevTaskIntent.TargetTaskName);
					}
				});
			}
		});
	}
}
