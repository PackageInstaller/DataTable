using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class MiniFishGameAchivementUITask(string _1) : CommonActivityAchievementUITask(typeof(MiniFishGameAchivementUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MiniFishGameAchivementUITaskUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFishPrefab_ABS/FishAchievemtUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MiniFishGameAchivementUITaskUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CommonActivityAchievementUIController"),
			m_ctrlName = "CommonActivityAchievementUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, List<int> _1, Action _1 = null, Action _1 = null, string _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(MiniFishGameAchivementUITask).Name);
		uIIntentReturnable.SetParam("id", _1);
		uIIntentReturnable.SetParam("pause", _1);
		uIIntentReturnable.SetParam("get", _1);
		uIIntentReturnable.SetParam("title", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is MiniFishGameAchivementUITask))
		{
			Debug.LogError("MiniFishGameAchivementUITask.StartUITask start fail");
		}
	}
}
