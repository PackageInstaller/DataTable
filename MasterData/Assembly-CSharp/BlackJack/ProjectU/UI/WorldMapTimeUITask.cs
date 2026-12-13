using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public sealed class WorldMapTimeUITask(string _1) : UITask(typeof(WorldMapTimeUITask).Name)
{
	private WorldMapTimeUIController m_mainCtrl;

	private WorldMapTimeUIType m_uiType;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "WorldMapTimeUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/EraUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WorldMapTimeUI",
			m_attachPath = "/",
			m_ctrlName = "WorldMapTimeUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WorldMapTimeUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static WorldMapTimeUITask StartTask(UIIntent _1, WorldMapTimeUIType _1 = WorldMapTimeUIType.Transfer)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(WorldMapTimeUITask).Name);
		uIIntentReturnable.SetParam("WorldMapTimeUIType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is WorldMapTimeUITask result))
		{
			Debug.LogError("start WorldMapTimeUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InintFromIntent(_1 as UIIntentCustom);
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
		InintFromIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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
		m_mainCtrl = m_uiCtrlArray[0] as WorldMapTimeUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_leaveBtn", OnLeaveCb);
			m_mainCtrl.EventOnChange += MainCtrlOnEventOnChange;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnChange -= MainCtrlOnEventOnChange;
		}
		base.ClearAllContextAndRes();
	}

	private void MainCtrlOnEventOnChange(ConfigDataWorldGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		int iD = _1.ID;
		int groupId = WorldMapUtil.GetCurMapInfo().GroupId;
		if (iD == groupId)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WorldMapTimeTip1);
			return;
		}
		Pause();
		ChangeWorldGroupNetTask changeWorldGroupNetTask = new ChangeWorldGroupNetTask(_1.ID);
		changeWorldGroupNetTask.EventOnStop += (Task task) =>
		{
			if (task is ChangeWorldGroupNetTask { IsNetworkError: false } changeWorldGroupNetTask2)
			{
				if (changeWorldGroupNetTask2.Result == 0)
				{
					int curMapId = WorldMapUtil.GetCurMapId();
					WorldMapTask.Instance().ChangeWorldMap(curMapId, WorldMapPipeType.WorldMapTime);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(changeWorldGroupNetTask2.Result);
				}
			}
		};
		changeWorldGroupNetTask.Start();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(m_uiType), _1: true, delegate
			{
				OnProcessEnd();
			});
		}
		m_mainCtrl.UpdateView(m_uiType);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnLeaveCb(UIControllerBase _1)
	{
		Stop();
	}

	private void InintFromIntent(UIIntentCustom _1)
	{
		m_uiType = _1.GetStructParam<WorldMapTimeUIType>("WorldMapTimeUIType");
	}

	private void OnProcessEnd()
	{
		if (m_uiType == WorldMapTimeUIType.Tip)
		{
			Stop();
		}
	}
}
