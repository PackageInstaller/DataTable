using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class FengShenMissionUITask(string _1) : CommonActivityAchievementUITask(_1)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FengShenMissionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengshenMissionUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenMissionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CommonActivityAchievementUIController"),
			m_ctrlName = "CommonActivityAchievementUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, Action _1 = null, Action _1 = null, string _1 = null, bool _1 = false)
	{
		if (FengShenGameUtil.CanOpen())
		{
			ConfigDataFengShenEntryInfo entryInfo = FengShenGameUtil.GetEntryInfo();
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "FengShenMissionUITask");
			uIIntentReturnable.SetParam("id", entryInfo.MissionIds);
			uIIntentReturnable.SetParam("pause", _1);
			uIIntentReturnable.SetParam("get", _1);
			uIIntentReturnable.SetParam("title", _1);
			uIIntentReturnable.SetParam("all", _1);
			if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is FengShenMissionUITask))
			{
				Debug.LogError("FengShenMissionUITask.StartUITask start fail");
			}
		}
	}
}
