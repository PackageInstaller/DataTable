using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public sealed class SeasonAchievementDataUITask(string p1) : UITask(typeof(SeasonAchievementDataUITask).Name)
{
	private SeasonAchievementDataUIController m_achieveCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SeasonAchievementDataUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SaiJiShuJuPrefab_ABS/ZhuLuUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SeasonAchievementDataUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SeasonAchievementDataUIController"),
			m_ctrlName = "SeasonAchievementDataUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SeasonAchievementDataUITask StartUITask()
	{
		UIIntentCustom p = new UIIntentCustom("SeasonAchievementDataUITask");
		return UIManager.Instance.StartUITask(p, p2: true) as SeasonAchievementDataUITask;
	}

	private void ExtractParam(UIIntentCustom p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1 as UIIntentCustom);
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
		ExtractParam(p1 as UIIntentCustom);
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
		m_achieveCtrl = m_uiCtrlArray[0] as SeasonAchievementDataUIController;
		if (m_achieveCtrl != null)
		{
			m_achieveCtrl.ActionOnCloseBtnClick = OnBackBtnClick;
			m_achieveCtrl.ActionOnSaveBtnClick = OnSaveBtnClick;
		}
	}

	protected override void UpdateView()
	{
		m_achieveCtrl.ShowUI();
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnBackBtnClick(List<int> p1)
	{
		int count = Math.Max(0, p1.Count - m_achieveCtrl.InitUnlockAchIds.Count);
		List<int> second = m_achieveCtrl.InitUnlockAchIds.Concat(Enumerable.Repeat(0, count)).ToList();
		if (!p1.SequenceEqual(second))
		{
			MessageBox.Show(StringTableId.StringTableId_SeasonDataAchieveTagSaveTip, () =>
			{
				new PeakArenaAchieveTagSetReqNetTask(p1).Send((PeakArenaAchieveTagSetReqNetTask peakArenaAchieveTagSetReqNetTask) =>
				{
					if (peakArenaAchieveTagSetReqNetTask != null && peakArenaAchieveTagSetReqNetTask.Result == 0)
					{
						m_achieveCtrl.CloseUI(Stop);
					}
				});
			}, () =>
			{
				m_achieveCtrl.CloseUI(Stop);
			});
		}
		else
		{
			m_achieveCtrl.CloseUI(Stop);
		}
	}

	private void OnSaveBtnClick(List<int> p1)
	{
		new PeakArenaAchieveTagSetReqNetTask(p1).Send((PeakArenaAchieveTagSetReqNetTask peakArenaAchieveTagSetReqNetTask) =>
		{
			if (peakArenaAchieveTagSetReqNetTask != null && peakArenaAchieveTagSetReqNetTask.Result == 0)
			{
				m_achieveCtrl.ShowUI(p1: false, p2: true);
			}
		});
	}
}
