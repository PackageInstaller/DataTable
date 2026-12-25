using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CampDiaryShowRewardUITask(string p1) : UITask(typeof(CampDiaryShowRewardUITask).Name)
{
	private CampDiaryShowRewardUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CampDiaryShowRewardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampPrefab_ABS/CampDescUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CampDiaryShowRewardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampDiaryShowRewardUIController"),
			m_ctrlName = "CampDiaryShowRewardUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CampDiaryShowRewardUITask StartUITask()
	{
		UIIntentCustom p = new UIIntentCustom(typeof(CampDiaryShowRewardUITask).Name);
		if (!(UIManager.Instance.StartUITask(p, p2: true) is CampDiaryShowRewardUITask result))
		{
			Debug.LogError("start CampDiaryShowRewardUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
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
		InitFromIntent(p1);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnNewIntent(p1, p2);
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
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		int p = m_playerContext.GamePlayer._0024wmD();
		ConfigDataPlayerCampLevelInfo configDataPlayerCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerCampLevelInfo(p);
		if (configDataPlayerCampLevelInfo != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataPlayerCampLevelInfo.Reward, out var p2);
			UIUtility.CollectItemsSprite(p2, m_assets);
		}
		m_assets.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/WorldImage_ABS/Pattern_EmptyHero.png@Pattern_EmptyHero");
		return m_assets;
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
		if (m_uiCtrlArray.Length == 0)
		{
			return;
		}
		m_mainCtrl = m_uiCtrlArray[0] as CampDiaryShowRewardUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", (UIControllerBase p1) =>
			{
				CloseTask();
			});
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	private void CloseTask()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Stop();
		});
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView();
	}

	private void InitFromIntent(UIIntent p1)
	{
		_ = p1 is UIIntentReturnable;
	}

	protected override void PostUpdateView()
	{
	}
}
