using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class MiniFishGameAchivementUITask(string p1) : CommonActivityAchievementUITask(typeof(MiniFishGameAchivementUITask).Name)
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

	public static void StartUITask(UIIntent p1, List<int> p2, Action p3 = null, Action p4 = null, string p5 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(MiniFishGameAchivementUITask).Name);
		uIIntentReturnable.SetParam("id", p2);
		uIIntentReturnable.SetParam("pause", p3);
		uIIntentReturnable.SetParam("get", p4);
		uIIntentReturnable.SetParam("title", p5);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is MiniFishGameAchivementUITask))
		{
			Debug.LogError("MiniFishGameAchivementUITask.StartUITask start fail");
		}
	}
}
