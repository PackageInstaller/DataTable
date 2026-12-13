using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCVoiceUITask(string _1) : UITask(_1)
{
	private UnRealSea3DBLZCVoiceUIController m_mainCtrl;

	private int m_settingId;

	private List<ConfigDataUnrealSeaAnniversaryVoiceInfo> m_list = new List<ConfigDataUnrealSeaAnniversaryVoiceInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "UnRealSea3DBLZCVoiceUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BailangzhuchaoPrefab_ABS/VoiceUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnRealSea3DBLZCVoiceUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnRealSea3DBLZCVoiceUIController"),
			m_ctrlName = "UnRealSea3DBLZCVoiceUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(UnRealSea3DBLZCVoiceUITask).Name);
		uIIntentReturnable.SetParam("id", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as UnRealSea3DBLZCVoiceUIController;
		m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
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
		foreach (int voiceId in configDataUnrealSeaAnniversaryExtInfo.VoiceIds)
		{
			ConfigDataUnrealSeaAnniversaryVoiceInfo configDataUnrealSeaAnniversaryVoiceInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryVoiceInfo(voiceId);
			if (configDataUnrealSeaAnniversaryVoiceInfo != null)
			{
				m_list.Add(configDataUnrealSeaAnniversaryVoiceInfo);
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
		UnRealSea3DBLZCUtil.UpdateVoiceLocalData(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId)?.ActivityID ?? 0);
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
}
