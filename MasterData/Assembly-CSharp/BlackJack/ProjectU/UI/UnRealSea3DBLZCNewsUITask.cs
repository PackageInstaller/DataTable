using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCNewsUITask(string _1) : UITask(_1)
{
	private UnRealSea3DBLZCNewsUIController m_mainCtrl;

	private int m_settingId;

	private List<ConfigDataUnrealSeaAnniversaryNewsInfo> m_list = new List<ConfigDataUnrealSeaAnniversaryNewsInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "UnRealSea3DBLZCNewsUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BailangzhuchaoPrefab_ABS/HuangQuanChuanWenUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnRealSea3DBLZCNewsUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnRealSea3DBLZCNewsUIController"),
			m_ctrlName = "UnRealSea3DBLZCNewsUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(UnRealSea3DBLZCNewsUITask).Name);
		uIIntentReturnable.SetParam("id", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as UnRealSea3DBLZCNewsUIController;
		m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
		m_mainCtrl.EventOnGetItemReward = OnGetItemReward;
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
		m_list.Clear();
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		m_settingId = uIIntentCustom.GetStructParam<int>("id");
		ConfigDataUnrealSeaAnniversaryExtInfo configDataUnrealSeaAnniversaryExtInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryExtInfo(m_settingId);
		if (configDataUnrealSeaAnniversaryExtInfo == null)
		{
			return;
		}
		foreach (int newsId in configDataUnrealSeaAnniversaryExtInfo.NewsIds)
		{
			ConfigDataUnrealSeaAnniversaryNewsInfo configDataUnrealSeaAnniversaryNewsInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryNewsInfo(newsId);
			if (configDataUnrealSeaAnniversaryNewsInfo != null)
			{
				m_list.Add(configDataUnrealSeaAnniversaryNewsInfo);
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowUIProcess(_1: true));
		}
		m_mainCtrl.UpdateInfo(m_settingId, m_list);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetCloseUIProcess(), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
			ReturnPrevUITask();
		});
	}

	private void OnGetItemReward(ConfigDataUnrealSeaAnniversaryNewsInfo _1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (configDataUnrealSeaSetting == null || _1 == null)
		{
			Debug.LogError("UnRealSea3DBLZCNewsUITask OnGetItemReward settingCnf is null,id:" + m_settingId);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024fuD(configDataUnrealSeaSetting.ActivityID, _1.ID, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		new UnrealSeaAnniversaryNewGetRewardNetTask(configDataUnrealSeaSetting.ActivityID, _1.ID).Send((UnrealSeaAnniversaryNewGetRewardNetTask unrealSeaAnniversaryNewGetRewardNetTask) =>
		{
			if (unrealSeaAnniversaryNewGetRewardNetTask.Result == 0)
			{
				StartUpdatePipeLine();
				if (unrealSeaAnniversaryNewGetRewardNetTask.Rewards.Count > 0)
				{
					ShowRewardUITask.StartUITask(unrealSeaAnniversaryNewGetRewardNetTask.Rewards);
				}
			}
		});
	}
}
