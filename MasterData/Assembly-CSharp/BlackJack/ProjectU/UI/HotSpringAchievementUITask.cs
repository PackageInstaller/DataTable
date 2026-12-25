using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class HotSpringAchievementUITask(string p1) : CommonActivityAchievementUITask(typeof(HotSpringAchievementUITask).Name)
{
	public new const string TaskName = "HotSpringAchievementUITask";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CommonActivityAchievementUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestival2025Prefab_ABS/SpringFestival2025AchievementUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	public new static void StartUITask(UIIntent p1, MissionType p2, Action p3 = null, Action p4 = null, string p5 = null, bool p6 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "HotSpringAchievementUITask");
		uIIntentReturnable.SetParam("type", p2);
		uIIntentReturnable.SetParam("pause", p3);
		uIIntentReturnable.SetParam("get", p4);
		uIIntentReturnable.SetParam("title", p5);
		uIIntentReturnable.SetParam("all", p6);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is HotSpringAchievementUITask))
		{
			Debug.LogError("HotSpringAchievementUITask.StartUITask start fail");
		}
	}

	public new static void StartUITask(UIIntent p1, List<int> p2, Action p3 = null, Action p4 = null, string p5 = null, bool p6 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "HotSpringAchievementUITask");
		uIIntentReturnable.SetParam("id", p2);
		uIIntentReturnable.SetParam("pause", p3);
		uIIntentReturnable.SetParam("get", p4);
		uIIntentReturnable.SetParam("title", p5);
		uIIntentReturnable.SetParam("all", p6);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is HotSpringAchievementUITask))
		{
			Debug.LogError("HotSpringAchievementUITask.StartUITask start fail");
		}
	}
}
