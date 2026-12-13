using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using IngameDebugConsole;

namespace BlackJack.ProjectU.UI;

public sealed class PeakArenaSeasonDataMainUITask(string _1) : UITask(typeof(PeakArenaSeasonDataMainUITask).Name)
{
	private int m_rankIdx;

	private PeakArenaSeasonDataMainUIController m_mainUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PeakArenaSeasonDataMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SaiJiShuJuPrefab_ABS/SaiJiShuJuAllPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaSeasonDataMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaSeasonDataMainUIController"),
			m_ctrlName = "PeakArenaSeasonDataMainUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	[ConsoleMethod("pvp_season_data_main", "PVP赛季数据展示主界面", new string[] { "prevIntent" })]
	public static PeakArenaSeasonDataMainUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "PeakArenaSeasonDataMainUITask");
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as PeakArenaSeasonDataMainUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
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
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		RealTimePVPGetTopPlayersNetTask realTimePVPGetTopPlayersNetTask = new RealTimePVPGetTopPlayersNetTask(22);
		realTimePVPGetTopPlayersNetTask.EventOnStop += (Task task) =>
		{
			RealTimePVPGetTopPlayersNetTask realTimePVPGetTopPlayersNetTask2 = task as RealTimePVPGetTopPlayersNetTask;
			if (realTimePVPGetTopPlayersNetTask2 == null || realTimePVPGetTopPlayersNetTask2.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(realTimePVPGetTopPlayersNetTask2?.Result ?? int.MinValue, TipWindowUITask.TipType.Normal);
			}
			else
			{
				m_rankIdx = realTimePVPGetTopPlayersNetTask2?.mCurrentRank ?? 0;
				if (m_mainUICtrl != null)
				{
					m_mainUICtrl.UpdateRank(m_rankIdx);
				}
			}
		};
		realTimePVPGetTopPlayersNetTask.Start();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return new List<string> { ConstDefine.m_characterItemResPath };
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
		m_mainUICtrl = m_uiCtrlArray[0] as PeakArenaSeasonDataMainUIController;
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.ActionOnCloseBtnClick = OnBackBtnClick;
			m_mainUICtrl.ActionOnShareBtnClick = OnShareBtnClick;
			m_mainUICtrl.ActionOnAchieveBtnClick = OnAchieveBtnClick;
		}
	}

	protected override void UpdateView()
	{
		m_mainUICtrl?.ShowUI(m_rankIdx);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		PeakArenaSeasonDataUtils.UpdateAnySeasonHeroDataRedPoint(_1: false);
	}

	private void OnBackBtnClick()
	{
		m_mainUICtrl.CloseUI(Stop);
	}

	private void OnShareBtnClick()
	{
		ShareUITask.StartTask(OnShareCaptureStart, OnShareCaptureEnd, null, OnBeforeShare, null);
	}

	private void OnAchieveBtnClick()
	{
		SeasonAchievementDataUITask.StartUITask();
	}

	private void OnBeforeShare()
	{
	}

	private void OnShareCaptureStart()
	{
		m_mainUICtrl.OnShareCaptureStart();
	}

	private void OnShareCaptureEnd()
	{
		m_mainUICtrl.OnShareCaptureEnd();
	}
}
